using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.IO;
using Newtonsoft.Json;

namespace ProyectoHotel.Controllers
{
    public class LoginController : Controller
    {
        // GET: pantalla de inicio
        public ActionResult Index()
        {
            return View();
        }

        // verificar credenciales del usuario
        [HttpPost]
        public ActionResult Index(string user, string clave)
        {
            bool Estado = true;

            Usuario ousuario = UsuarioLogica.Instancia.Listar().Where(u => u.User == user && u.Clave == clave && u.Estado == Estado && u.oTipoUsuario.IdTipoUsuario != 3).FirstOrDefault();

           // Debug.WriteLine("Esto se muestra en la ventana de salida de Visual Studio" + correo + "  "  + clave);

            if (ousuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrecta";
                return View();
            }

            Session["Usuario"] = ousuario;

            return RedirectToAction("Index", "Inicio");
        }


        // Acción para ejecutar el script Python
        // prueba 1 del python
        [HttpGet]
        public JsonResult EjecutarPython()
        {
            try
            {
                string pythonExe = @"C:\Users\Usuario\AppData\Local\Programs\Python\Python38\python.exe";
                string scriptPath = @"C:\Users\Usuario\Desktop\sistema-mvc\ProyectoT3\ProyectoHotel\ia\camara.py";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = $"\"{scriptPath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    string salida = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(error))
                    {
                        return Json(new { success = false, message = error }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { success = true, message = salida }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        // prueba 2 del python
        [HttpGet]
        public JsonResult EjecutarPython2()
        {
            try
            {
                string pythonExe = @"C:\Users\Usuario\AppData\Local\Programs\Python\Python38\python.exe";
                string scriptPath = @"C:\Users\Usuario\Desktop\sistema-mvc\ProyectoT3\ProyectoHotel\ia\camara.py";

                var psi = new System.Diagnostics.ProcessStartInfo();
                psi.FileName = pythonExe;
                psi.Arguments = $"\"{scriptPath}\"";
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.CreateNoWindow = true;

                var process = System.Diagnostics.Process.Start(psi);
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                // Limpiar saltos de línea
                output = output.Trim();

                // Enviar la cadena JSON tal cual
                return Json(new { success = true, data = output }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }






    }
}
