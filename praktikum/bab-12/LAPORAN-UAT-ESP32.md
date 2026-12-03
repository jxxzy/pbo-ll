# Laporan UAT ESP32 fisik

Nama/NPM:
Tanggal:
Board/core:
Windows/SDK:
COM/USB:
Firmware:

| Pengujian | Ekspektasi | Hasil aktual | Status | Bukti |
|---|---|---|---|---|
| Identifikasi board dan COM | Board dan port terdeteksi; catat model dan COM. | | Belum diuji | |
| Upload sketch asli | Upload berhasil tanpa error. | | Belum diuji | |
| Serial Monitor 9600 | Suhu: 36.2 muncul sekitar setiap dua detik. | | Belum diuji | |
| Connect WinForms | Data serial muncul tanpa crash. | | Belum diuji | |
| Logging baseline | Minimal 10 baris valid; header dan sumber serial benar. | | Belum diuji | |
| Stop Logging | CSV tidak bertambah. | | Belum diuji | |
| Batas klasifikasi | 36.2/39.99 normal; 40/41.5 bahaya. | | Belum diuji | |
| Data invalid | BAD, NaN, 999 ditolak dan tidak masuk CSV. | | Belum diuji | |
| COM sibuk | Gagal terkendali dan pulih saat port bebas. | | Belum diuji | |
| Baud mismatch | USB-UART gagal terbaca/valid, pulih pada 9600; native USB CDC bisa N/A. | | Belum diuji | |
| Cabut dan sambung ulang | Data berhenti; Disconnect/Refresh/Connect memulihkan data. | | Belum diuji | |
| Penutupan aplikasi | COM dapat dibuka ulang. | | Belum diuji | |
| Bukti laporan | Foto, screenshot, CSV dan batasan tersedia. | | Belum diuji | |

## Bukti
Foto board, screenshot Device Manager, upload, Serial Monitor, GUI, CSV asli, log error.

## Kesimpulan
Jelaskan hasil aktual, kegagalan dan batasan. Kedua sketch bawaan mengirim data sintetis melalui board fisik, bukan pengukuran sensor.
