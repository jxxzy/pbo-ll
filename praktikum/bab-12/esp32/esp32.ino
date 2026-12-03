void setup() {
  Serial.begin(9600);
}

void loop() {
  float suhu = 36.2; // simulasi, bukan sensor fisik
  Serial.print("Suhu: ");
  Serial.println(suhu, 1);
  delay(2000);
}
