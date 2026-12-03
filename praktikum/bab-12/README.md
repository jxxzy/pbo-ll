# GudangMonitorApp — Bab 12

Modul: Desktop GUI dan Komunikasi Serial ESP32. Target asli .NET 8, Windows 10/11; Visual Studio 2022 dengan workload .NET desktop atau .NET 8 SDK. WinForms tidak berjalan dalam Linux Docker, Codespaces, atau compiler browser.

1. Unduh seluruh file atau export ZIP dari C# Studio Bab 12. Pertahankan folder esp32.
2. Di Windows: `dotnet restore PraktikumBab12.csproj`, lalu `dotnet run --project PraktikumBab12.csproj`.
3. Tanpa ESP32: klik Simulasi; data sintetis berubah setiap 2 detik. Klik Stop simulasi untuk berhenti.
4. Dengan ESP32: buka esp32/esp32.ino di Arduino IDE, pilih board dan port, upload, tutup Serial Monitor agar COM tidak terkunci. Hubungkan kabel data USB, refresh COM, pilih port, Connect. Baud 9600 di kedua sisi. Sketch mengirim nilai tetap 36.2 setiap dua detik; bukan pembacaan sensor fisik.
5. Start Logging, pilih lokasi CSV (file lama ditimpa hanya setelah konfirmasi Save dialog). Stop Logging mengakhiri pencatatan. Dataset berisi timestamp ISO, suhu numerik, label, ambang, sumber.
6. Uji disconnect, COM kosong/salah, baris invalid dan baud mismatch. Threshold 40°C hanyalah contoh latihan yang bisa diubah, bukan batas keselamatan gudang dari modul. Data simulasi harus dipisahkan dari data sensor nyata sebelum ML.

Format serial: `Suhu: 36.2\n`. Event DataReceived membaca potongan data; pemrosesan baris/UI dilakukan dengan BeginInvoke. Tidak ada model ML terlatih; CSV hanya persiapan dataset.

Browser: buka ../../playground/?bab=12; simulator virtual bukan kompilasi C# atau koneksi ESP32 fisik.

Laporan: lampirkan hasil nyata screenshot GUI, contoh CSV, pengujian dengan/ tanpa ESP32, kesimpulan dan keterbatasan. Jangan mengklaim pengukuran fisik jika menggunakan simulasi.

Validasi tambahan menerima rentang contoh -50 sampai 150°C dan menyimpan presisi numerik agar label CSV konsisten. Uji tanpa hardware pada Windows: `dotnet build` lalu jalankan executable dengan `--self-test <path-hasil.txt>`; tidak menguji UART fisik. Dataset browser tetap tersimpan dalam memori selama tab terbuka (ekspor sebelum reload).

## Pengujian fisik lengkap

Ikuti tutorial praktik fisik 1–8 pada halaman Bab 12. Upload `esp32/esp32.ino` untuk baseline; `esp32_uat/esp32_uat.ino` untuk uji batas/invalid. Upload bergantian. Gunakan checklist interaktif atau `LAPORAN-UAT-ESP32.md`. Kedua firmware bersifat sintetis.

Referensi resmi:
- https://www.arduino.cc/en/software
- https://docs.espressif.com/projects/arduino-esp32/en/latest/installing.html
- https://docs.espressif.com/projects/arduino-esp32/en/latest/guides/tools_menu.html
- https://docs.espressif.com/projects/esp-idf/en/latest/esp32/get-started/establish-serial-connection.html
- https://docs.arduino.cc/software/ide-v2/tutorials/getting-started/ide-v2-uploading-a-sketch/
- https://docs.arduino.cc/software/ide-v2/tutorials/ide-v2-serial-monitor
- https://learn.microsoft.com/en-us/dotnet/core/install/windows

## Pengembangan lanjutan (di luar modul)

- ESP32 Live Lab: `../../playground/esp32.html` — Web Serial lokal, demo, grafik 60 sampel, CSV dan regresi logistik sintetis. Pengguna memilih port sendiri. Browser tanpa Web Serial memakai demo atau aplikasi Windows.
- WPF: `dotnet run --project wpf/GudangMonitorWpf.csproj` (.NET 8 Windows). Jangan jalankan WinForms dan WPF pada COM yang sama.
- Sensor DS18B20: putuskan daya, gunakan VDD 3V3, GND, DQ ke GPIO4 contoh board klasik dan resistor 4.7 kΩ DQ ke 3V3. Periksa pinout masing-masing board dan sensor. Instal OneWire dan DallasTemperature melalui Library Manager, upload esp32_sensor/esp32_sensor.ino. Nilai bukan pengukuran tervalidasi sebelum dibandingkan dengan termometer referensi; sensor terputus ditolak. Lihat https://make.cs.umass.edu/uc/ds18b20.html dan https://developer.mozilla.org/en-US/docs/Web/API/Web_Serial_API .
- ML: training sintetis terpisah dari holdout, label contoh 40°C. Bukan model keselamatan, tidak ada klaim akurasi pada data riil.
- Bukti hardware: simpan dalam folder evidence hanya jika benar-benar dilakukan dan sudah menghapus data pribadi. Template dan matriks bukan hasil nyata.

## Versi project VS Code pengguna

Versi alternatif hasil import dan adaptasi pbo praktikum 12.rar: [vscode/README.md](vscode/README.md). Form1/Designer, firmware asli, ambang contoh 37.5°C dan CSV tiga kolom dipertahankan. Project utama tetap menggunakan ambang contoh 40°C dan format CSV lima kolom.
