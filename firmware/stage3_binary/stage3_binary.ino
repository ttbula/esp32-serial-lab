const int POT_PIN = 4;

uint16_t crc16(const uint8_t* data, size_t len) {
  uint16_t crc = 0xFFFF;
  for (size_t i = 0; i < len; i++) {
    crc ^= (uint16_t)data[i] << 8;
    for (int b = 0; b < 8; b++)
      crc = (crc & 0x8000) ? (crc << 1) ^ 0x1021 : (crc << 1);
  }
  return crc;
}

void sendSample(uint32_t ms, uint16_t raw) {
  uint8_t f[12];
  f[0] = 0xAA;
  f[1] = 0x55;
  f[2] = 6;     // payload length
  f[3] = 0x01;  // type: sample
  memcpy(&f[4], &ms, 4);
  memcpy(&f[8], &raw, 2);
  uint16_t crc = crc16(&f[2], 8);  // LEN + TYPE + payload
  f[10] = crc & 0xFF;
  f[11] = crc >> 8;
  Serial.write(f, 12);
}

void setup() {
  Serial.begin(115200);
}

void loop() {
  sendSample(millis(), analogRead(POT_PIN));
  delay(100);
}