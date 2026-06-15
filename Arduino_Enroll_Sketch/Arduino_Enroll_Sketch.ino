#include <Adafruit_Fingerprint.h>
#include <SoftwareSerial.h>

// Pines para el sensor: TX->2, RX->3
SoftwareSerial mySerial(2, 3);
Adafruit_Fingerprint finger = Adafruit_Fingerprint(&mySerial);

void setup()
{
  Serial.begin(9600);
  while (!Serial);
  delay(100);
  
  finger.begin(57600);
  
  if (finger.verifyPassword()) {
    Serial.println("SENSOR_OK");
  } else {
    Serial.println("SENSOR_ERROR");
    while (1) { delay(1); }
  }
}

void loop()
{
  // 1. Revisar si hay comando desde C# (ej: "ENROLL:10")
  if (Serial.available() > 0) {
    String cmd = Serial.readStringUntil('\n');
    cmd.trim();
    if (cmd.startsWith("ENROLL:")) {
      String idStr = cmd.substring(7); // Quitar "ENROLL:"
      int id = idStr.toInt();
      if (id > 0) {
         Serial.println("ENROLL_START");
         handleEnroll(id);
      }
    }
  }

  // 2. Modo normal: escanear huella para acceso
  checkFinger();
  delay(50);
}

// ----------------------------------------------------
// Lógica para enrolar una nueva huella (bloqueante)
// ----------------------------------------------------
void handleEnroll(int id) 
{
  int p = -1;
  
  // Paso 1: Poner dedo
  Serial.println("MSG:Pon el dedo en el sensor...");
  while (p != FINGERPRINT_OK) {
    p = finger.getImage();
    if (p == FINGERPRINT_NOFINGER) {
       // Esperando...
    } else if (p == FINGERPRINT_PACKETRECIEVEERR) {
       Serial.println("ERROR:Comunicacion");
       return;
    } else if (p == FINGERPRINT_IMAGEFAIL) {
       Serial.println("ERROR:Imagen");
       return;
    }
  }

  // Paso 2: Convertir imagen (slot 1)
  p = finger.image2Tz(1);
  if (p != FINGERPRINT_OK) {
    Serial.println("ENROLL_FAIL:Convert1");
    return;
  }
  
  Serial.println("MSG:Quita el dedo...");
  delay(2000);
  p = 0;
  while (p != FINGERPRINT_NOFINGER) {
    p = finger.getImage();
  }
  
  // Paso 3: Poner dedo de nuevo
  Serial.println("MSG:Pon el mismo dedo otra vez...");
  p = -1;
  while (p != FINGERPRINT_OK) {
    p = finger.getImage();
  }

  // Paso 4: Convertir imagen (slot 2)
  p = finger.image2Tz(2);
  if (p != FINGERPRINT_OK) {
    Serial.println("ENROLL_FAIL:Convert2");
    return;
  }

  // Paso 5: Crear modelo
  p = finger.createModel();
  if (p != FINGERPRINT_OK) {
     Serial.println("ENROLL_FAIL:Model");
     return;
  }

  // Paso 6: Guardar
  p = finger.storeModel(id);
  if (p == FINGERPRINT_OK) {
    Serial.println("ENROLL_OK");
  } else {
    Serial.println("ENROLL_FAIL:Store");
  }
}

// ----------------------------------------------------
// Lógica para verificar huella (modo lectura)
// ----------------------------------------------------
void checkFinger() 
{
  uint8_t p = finger.getImage();
  if (p != FINGERPRINT_OK) return;

  p = finger.image2Tz();
  if (p != FINGERPRINT_OK) return;

  p = finger.fingerFastSearch();
  if (p == FINGERPRINT_OK) {
    // Encontrado!
    Serial.print("FINGER:");
    Serial.println(finger.fingerID);
  } else {
    // No encontrado o error
    // Serial.println("FINGER:UNKNOWN"); // Opcional
  }
}
