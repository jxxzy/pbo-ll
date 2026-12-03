# Project VS Code / Copilot pengguna — Bab 12
Diadaptasi dari unggahan pbo praktikum 12.rar. Form1, Designer, Program, project .NET 8 dan firmware dipertahankan sebagai alternatif, bukan pengganti lab sebelumnya. Folder bin/obj, executable, DLL, PDB, .csproj.user dan cache tidak disalin.

## Jalankan di Windows
Buka folder GudangMonitorApp di VS Code atau Visual Studio. Dari folder vscode:
```powershell
dotnet restore GudangMonitorApp/GudangMonitorApp.csproj
dotnet build GudangMonitorApp/GudangMonitorApp.csproj
dotnet run --project GudangMonitorApp/GudangMonitorApp.csproj
```
Upload esp32_suhu/esp32_suhu.ino dengan Arduino IDE, tutup Serial Monitor, Refresh COM, pilih port, Hubungkan. Klik Mulai Logging dan pilih lokasi CSV. Ambang contoh pengguna 37.5°C (>= bahaya), berbeda dari 40°C pada project utama; bukan standar keselamatan. Firmware asli mengirim suhu sintetis 36.2 tiap 2 detik.

## Adaptasi
Nama kontrol dan layout asli dipertahankan; ditambahkan Refresh COM, parsing ketat, buffer terbatas, penanganan gagal connect/disconnect, Save dialog, log terbatas dan self-test. CSV versi pengguna tetap 3 kolom, timestamp ISO, status NORMAL/BAHAYA. Pisahkan CSV ini dari dataset utama lima kolom; data serial bisa berasal dari firmware sintetis.

## Bukti
Arsip memuat build lokal, tetapi tidak memuat CSV atau screenshot UAT fisik. Self-test CI bukan pengujian UART. PDF sama dengan modul asli (SHA256 8908369e0e40ffb8bec5b747d775c18419443fe8b824401834eedf8b76b58f38); file biner perlu diunggah tersendiri ke Materi/bab12.pdf.
