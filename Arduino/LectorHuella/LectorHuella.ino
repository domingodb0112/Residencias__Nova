#include <Adafruit_Fingerprint.h>
#include <SoftwareSerial.h>

// Mismos pines que en el sketch de enrolar
SoftwareSerial mySerial(2, 3); // RX, TX

Adafruit_Fingerprint finger = Adafruit_Fingerprint(&mySerial);

void setup() {
  Serial.begin(9600);
  while (!Serial) { delay(10); }

  Serial.println("Iniciando sensor de huellas AS608 en modo LECTOR...");

  finger.begin(57600);
  if (!finger.verifyPassword()) {
    Serial.println("ERROR: no se detecta el sensor.");
    while (1) { delay(1); }
  }

  Serial.println("Sensor listo. Esperando huellas...");
}

void loop() {
  int id = getFingerprintID();
  if (id >= 0) {
    // ENVÍO SIMPLE PARA PC
    Serial.print("FINGER:");
    Serial.println(id);

    // Pequeña pausa para no repetir en bucle muy rápido
    delay(1000);
  }

  delay(50);
}

/**
 * Intenta leer una huella y buscarla en la base interna del sensor.
 * Devuelve:
 *   >=0 : ID de la huella encontrada
 *   -1  : no se encontró o no hay dedo
 */
int getFingerprintID() {
  uint8_t p = finger.getImage();
  if (p != FINGERPRINT_OK) {
    // No hay dedo / error
    return -1;
  }

  p = finger.image2Tz();
  if (p != FINGERPRINT_OK) {
    Serial.println("Error convirtiendo imagen.");
    return -1;
  }

  p = finger.fingerSearch();
  if (p == FINGERPRINT_OK) {
    Serial.print("Huella encontrada, ID #");
    Serial.print(finger.fingerID);
    Serial.print(" (confianza ");
    Serial.print(finger.confidence);
    Serial.println(")");

    return finger.fingerID;
  } else if (p == FINGERPRINT_NOTFOUND) {
    Serial.println("Huella NO encontrada en el sensor.");
    return -1;
  } else {
    Serial.print("Error buscando huella: ");
    Serial.println(p);
    return -1;
  }
}
