import cv2
import easyocr

# Inicializamos EasyOCR (español e inglés para mayor precisión)
reader = easyocr.Reader(['es', 'en'])

def extraer_datos_dni(ruta_imagen):
    img = cv2.imread(ruta_imagen)

    if img is None:
        print("⚠️ No se pudo cargar la imagen")
        return None

    # --- Aquí podrías definir un ROI si quieres (ejemplo fijo) ---
    # roi = img[100:600, 100:800]  # Ajustar según tu DNI
    roi = img  # Por defecto, toda la imagen

    # Verificamos que el ROI tenga contenido
    if roi is None or roi.size == 0:
        print("⚠️ ROI vacío, usando la imagen completa.")
        roi = img

    # Guardamos ROI para depuración
    cv2.imwrite("debug_roi.jpg", roi)

    # Convertir a RGB y forzar a uint8
    roi = cv2.cvtColor(roi, cv2.COLOR_BGR2RGB)
    roi = roi.astype("uint8")

    # Pasamos por OCR
    results = reader.readtext(roi)

    datos = {}
    for (bbox, texto, prob) in results:
        print(f"Detectado: {texto} (confianza {prob:.2f})")
        if "Nombre" in texto or "NOMBRE" in texto:
            datos["Nombre"] = texto
        if "CI" in texto or "DNI" in texto:
            datos["Documento"] = texto

    return datos

def main():
    ruta_imagen = "dni2.jpg"  # 👈 Usa tu imagen aquí
    info = extraer_datos_dni(ruta_imagen)
    print("📋 Datos extraídos:", info)

if __name__ == "__main__":
    main()
