const int POT_PIN = 4;

void setup() {
  Serial.begin(115200);
}

void loop() {
  Serial.printf("P,%lu,%d\n", millis(), analogRead(POT_PIN));
  delay(100);
}