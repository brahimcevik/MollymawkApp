# GitHub'a Push Yapma Talimatları

## Authentication Sorunu Çözümü

GitHub'a push yapmak için authentication gerekiyor. İki yöntem var:

### Yöntem 1: Personal Access Token (Önerilen)

1. **Token Oluşturun:**
   - https://github.com/settings/tokens adresine gidin
   - "Generate new token (classic)" tıklayın
   - Token adı: `MollymawkApp Push`
   - Expiration: İstediğiniz süre
   - **Scopes:** `repo` seçin (tüm repo izinleri)
   - "Generate token" tıklayın
   - **Token'ı kopyalayın** (bir daha gösterilmez!)

2. **Push Yapın:**
   ```powershell
   cd C:\Users\icevik\Documents\a\MollymawkApp
   git push -u origin main
   ```
   
   İstendiğinde:
   - **Username:** `brahimcevik`
   - **Password:** (token'ı buraya yapıştırın, şifre değil!)

### Yöntem 2: GitHub Desktop

GitHub Desktop kullanıyorsanız:
1. GitHub Desktop'ı açın
2. File > Add Local Repository
3. `C:\Users\icevik\Documents\a\MollymawkApp` klasörünü seçin
4. "Publish repository" butonuna tıklayın

### Yöntem 3: SSH Key (İleri Seviye)

SSH key kullanmak isterseniz:
1. SSH key oluşturun
2. GitHub'a ekleyin
3. Remote URL'yi SSH'ye çevirin:
   ```powershell
   git remote set-url origin git@github.com:brahimcevik/MollymawkApp.git
   git push -u origin main
   ```

## Hızlı Çözüm

En hızlı yöntem: **Personal Access Token**

1. Token oluştur: https://github.com/settings/tokens
2. `git push -u origin main` komutunu çalıştır
3. Username: `brahimcevik`
4. Password: (token'ı yapıştır)

## Sorun Giderme

**403 Forbidden Hatası:**
- Token'ın `repo` scope'una sahip olduğundan emin olun
- Token'ın süresi dolmamış olmalı
- Doğru kullanıcı adını kullandığınızdan emin olun

**Permission Denied:**
- Repository'nin sahibi olduğunuzdan emin olun
- Token'ın doğru olduğundan emin olun

