# GitHub'a Yükleme Talimatları

## Hızlı Yöntem (GitHub Web)

1. https://github.com/new adresine gidin
2. Repository adı: `MollymawkApp`
3. Public veya Private seçin
4. **"Initialize this repository with a README" seçeneğini İŞARETLEMEYİN**
5. "Create repository" butonuna tıklayın
6. GitHub size bir URL verecek (örnek: `https://github.com/kullaniciadi/MollymawkApp.git`)

## Sonra Bu Komutları Çalıştırın

PowerShell'de şu komutları çalıştırın (GitHub'dan aldığınız URL'yi kullanın):

```powershell
cd C:\Users\icevik\Documents\a\MollymawkApp
git remote add origin https://github.com/KULLANICI_ADINIZ/MollymawkApp.git
git branch -M main
git push -u origin main
```

**ÖNEMLİ:** `KULLANICI_ADINIZ` kısmını GitHub kullanıcı adınızla değiştirin!

