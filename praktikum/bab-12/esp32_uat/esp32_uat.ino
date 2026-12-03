// UAT fisik: data sintetis, bukan sensor. Upload bergantian dengan sketch asli.
const char* cases[] = {
  "Suhu: 36.2", "Suhu: 39.99", "Suhu: 40", "Suhu: 41.5",
  "BAD", "Suhu: NaN", "Suhu: 999"
};
size_t indexCase = 0;
void setup() { Serial.begin(9600); }
void loop() {
  Serial.println(cases[indexCase]);
  indexCase = (indexCase + 1) % (sizeof(cases) / sizeof(cases[0]));
  delay(2000);
}
