# CalculatorApp — Tugas Pertemuan 3 PBKK C (2026)

Aplikasi desktop **Kalkulator Windows Forms (`CalculatorApp`)** berbasis **C# / `.NET 10`** untuk memenuhi Hands-On Lab Pertemuan 3 mata kuliah **Pemrograman Berbasis Kerangka Kerja (PBKK C)**.

- **Nama:** Aminudin Wijaya
- **NRP:** `5025241242`
- **Kelas:** PBKK C - 2026

---

## Fitur

- Seluruh **19 kontrol standar HOL** (`lblTitle`, `txtDisplay`, `btn0`–`btn9`, `btnPlus`, `btnMinus`, `btnMultiply`, `btnDivide`, `btnDecimal`, `btnClear`, `btnEquals`) dengan *shared event handlers* (`NumberButton_Click`, `OperatorButton_Click`).
- 4 operasi dasar (`+`, `−`, `×`, `÷`), operasi berantai (*chained operations*), dan angka desimal berbasis `CultureInfo.InvariantCulture`.
- Validasi pembagian nol (`DivideByZeroException`) & `try-catch` dengan dialog `MessageBox` + pemulihan state otomatis agar aplikasi tidak crash.
- **Fitur Pengembangan (Section 5 HOL):**
  - Pemisahan logika ke `Services/CalculatorService.cs` & `Services/CalculatorEngine.cs`
  - Tombol `±` (sign toggle), `%` (persentase), `⌫` (backspace)
  - Panel **History** (klik ganda entri untuk memuat ulang hasil) + tombol `Clear History`
  - Input keyboard penuh (`0–9`, NumPad, `.`, `+`, `-`, `*`, `/`, `Enter`, `Escape`, `Backspace`)

---

## Cara Menjalankan & Menguji

```powershell
# Build (Release)
dotnet build CalculatorApp.sln --configuration Release

# Jalankan seluruh automated unit tests
dotnet test CalculatorApp.sln --configuration Release --no-build --verbosity normal

# Jalankan aplikasi desktop Windows Forms
dotnet run --project CalculatorApp
```

---

## Refleksi Mahasiswa (PDF HOL Section 6)

1. **Apa fungsi `object sender` pada event handler?**
   `object sender` mereferensikan objek kontrol UI (mis. `Button`) yang memicu event, sehingga method handler dapat mengidentifikasi tombol mana yang diklik dan membaca teks/propertinya.
2. **Mengapa semua tombol angka dapat memakai satu `NumberButton_Click`?**
   Karena kesepuluh tombol angka (`0`–`9`) menjalankan perilaku yang sama persis — mengambil karakter digit dari `((Button)sender).Text` dan mengirimkannya ke display/engine — sehingga kode lebih ringkas dan mudah dipelihara.
3. **Apa perbedaan `firstNumber`, `secondNumber`, dan `result`?**
   `firstNumber` menyimpan operan pertama sebelum operator dipilih, `secondNumber` menyimpan operan kedua sebelum evaluasi (`=`), dan `result` menyimpan hasil operasi keduanya.
4. **Mengapa pembagian dengan nol perlu divalidasi?**
   Pembagian dengan nol tidak terdefinisi secara matematis; tanpa validasi eksplisit, tipe `double` akan menghasilkan `Infinity` atau `NaN` yang membingungkan pengguna.
5. **Bagaimana `try-catch` membantu menjaga aplikasi tetap stabil?**
   `try-catch` menangkap pengecualian runtime (seperti `DivideByZeroException` atau `FormatException`), menampilkan pesan kesalahan yang informatif melalui `MessageBox`, dan mengembalikan kalkulator ke state aman tanpa menyebabkan crash.
