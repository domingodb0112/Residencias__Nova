#include <Adafruit_Fingerprint.h>
#include <SoftwareSerial.h>

// Pines para el sensor (ajusta si usas otros)
SoftwareSerial mySerial(2, 3); // RX, TX

Adafruit_Fingerprint finger = Adafruit_Fingerprint(&mySerial);

// Cambia este ID PARA CADA HUELLA que quieras grabar
// (entre 1 y 127 normalmente)
uint16_t id = 1;

void setup() {
  Serial.begin(9600);
  while (!Serial) { delay(10); }

  Serial.println("Iniciando sensor de huellas AS608 para ENROLAR...");

  finger.begin(57600);
  if (!finger.verifyPassword()) {
    Serial.println("ERROR: no se detecta el sensor.");
    while (1) { delay(1); }
  }

  Serial.println("Sensor detectado correctamente.");
  Serial.print("Enrolando huella con ID ");
  Serial.println(id);
}

void loop() {
  // Ejecuta el enrolamiento una vez
  enrollFingerprint();
  Serial.println("Proceso terminado. Si quieres enrolar otra huella, cambia el ID en el código y vuelve a subir.");
  while (1) { delay(1000); }
}

void enrollFingerprint() {
  int p = -1;
  Serial.println("Coloca el dedo...");
  // Esperar hasta que haya imagen
  while (p != FINGERPRINT_OK) {
    p = finger.getImage();
    if (p == FINGERPRINT_NOFINGER) {
      // nada
    } else if (p == FINGERPRINT_PACKETRECIEVEERR) {
      Serial.println("Error de comunicación.");
    } else if (p == FINGERPRINT_IMAGEFAIL) {
      Serial.println("Error de imagen.");
    }
    delay(100);
  }

  // Convertir imagen a template (buffer 1)
  p = finger.image2Tz(1);
  if (p != FINGERPRINT_OK) {
    Serial.println("Error convirtiendo imagen (intenta otra vez).");
    return;
  }

  Serial.println("Retira el dedo...");
  delay(2000);
  while (finger.getImage() != FINGERPRINT_NOFINGER) {
    delay(100);
  }

  Serial.println("Coloca el MISMO dedo otra vez...");
  // Esperar segunda imagen
  p = -1;
  while (p != FINGERPRINT_OK) {
    p = finger.getImage();
    if (p == FINGERPRINT_NOFINGER) {
      // nada
    } else if (p == FINGERPRINT_PACKETRECIEVEERR) {
      Serial.println("Error de comunicación.");
    } else if (p == FINGERPRINT_IMAGEFAIL) {
      Serial.println("Error de imagen.");
    }
    delay(100);
  }

  // Convertir imagen a template (buffer 2)
  p = finger.image2Tz(2);
  if (p != FINGERPRINT_OK) {
    Serial.println("Error convirtiendo segunda imagen (intenta de nuevo).");
    return;
  }

  // Crear modelo comparando los dos templates
  p = finger.createModel();
  if (p == FINGERPRINT_OK) {
    Serial.println("Las imágenes coinciden, creando modelo...");
  } else if (p == FINGERPRINT_PACKETRECIEVEERR) {
    Serial.println("Error de comunicación al crear modelo.");
    return;
  } else if (p == FINGERPRINT_ENROLLMISMATCH) {
    Serial.println("Las imágenes NO coinciden. Intenta de nuevo.");
    return;
  } else {
    Serial.print("Error desconocido al crear modelo: ");
    Serial.println(p);
    return;
  }

  // Guardar modelo en la posición id
  p = finger.storeModel(id);
  if (p == FINGERPRINT_OK) {
    Serial.println("Huella guardada correctamente!");
  } else if (p == FINGERPRINT_PACKETRECIEVEERR) {
    Serial.println("Error de comunicación al guardar.");
  } else if (p == FINGERPRINT_BADLOCATION) {
    Serial.println("No se puede guardar en esa posición (BADLOCATION).");
  } else if (p == FINGERPRINT_FLASHERR) {
    Serial.println("Error escribiendo en la memoria FLASH del sensor.");
  } else {
    Serial.print("Error desconocido al guardar: ");
    Serial.println(p);
  }
}
