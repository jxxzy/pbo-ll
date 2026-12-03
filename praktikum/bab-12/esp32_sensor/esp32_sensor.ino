// Tambahan pembelajaran DS18B20, bukan sensor yang ditentukan modul.
#include <OneWire.h>
#include <DallasTemperature.h>
#include <math.h>
#ifndef SENSOR_PIN
#define SENSOR_PIN 4 // contoh ESP32 DevKit klasik; periksa pinout board aktual
#endif
OneWire bus(SENSOR_PIN);
DallasTemperature sensors(&bus);
void setup() {
  Serial.begin(9600);
  sensors.begin();
}
void loop() {
  sensors.requestTemperatures();
  float t = sensors.getTempCByIndex(0);
  if (t == DEVICE_DISCONNECTED_C || !isfinite(t) || t < -50 || t > 125) {
    Serial.println("ERROR: sensor disconnected/out of range");
  } else {
    Serial.print("Suhu: ");
    Serial.println(t, 2);
  }
  delay(2000);
}
