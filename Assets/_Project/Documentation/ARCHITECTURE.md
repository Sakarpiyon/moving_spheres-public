# Architecture

Moving Shpheres modüler bir Unity mobil uygulaması olarak tasarlanır. Sistemler birbirinden ayrıdır ve gameplay scriptleri doğrudan kayıt, ödeme, localization veya platform API ayrıntılarına bağlanmaz.

## Modül Sınırları

- Core: bootstrap, servis kaydı, sahne geçişleri ve uygulama sabitleri
- Input: touch, flick, gyro ve input mode yönetimi
- Physics: Rigidbody üzerinde tork/kuvvet ve profil uygulama
- Balls: top tanımları, unlock durumu ve profil eşlemesi
- Surfaces: yüzey tanımları ve fizik/görsel/ses profilleri
- Audio: rolling ve impact sesleri
- Haptics: platform güvenli haptik soyutlaması
- UI: ekran controllerları
- Localization: dil seçimi ve metin anahtarları
- Save: lokal kayıt abstraction
- Monetization: gerçek ödeme eklenmeden mock arayüzler
- DebugTools: yalnızca editor ve geliştirme desteği

## Temel Prensipler

- Konfigürasyon ScriptableObject profillerinden gelir.
- UI stringleri hardcoded tutulmaz.
- Platforma özgü kod soyutlanır.
- İlk MVP basit kalır; sınıf sorumlulukları net bırakılır.

