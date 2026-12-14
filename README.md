# Moving Shpheres

Moving Shpheres, Unity ile Android ve ileride iOS için geliştirilecek rahatlatıcı, dokunsal ve fizik tabanlı bir mobil deneyim projesidir.

Uygulamanın amacı rekabetçi bir oyun üretmek değil; cam, seramik, metal, kauçuk, basketbol topu, bilardo topu, bowling topu, mermer ve çelik gibi farklı malzemelerden kürelerle sakin, ASMR benzeri ve fidget odaklı bir etkileşim deneyimi sunmaktır.

## Platform ve Teknoloji

- Engine: Unity 6 LTS veya mobil için uygun en güncel kararlı Unity sürümü
- Dil: C#
- Hedef platform: Android ilk, iOS daha sonra
- UI: Mobil MVP için güvenli tercih olarak Unity Canvas veya ihtiyaç halinde UI Toolkit
- Input: Unity Input System
- Fizik: Unity built-in 3D physics, Rigidbody, Collider, Physics Material
- Yerelleştirme: Unity Localization, başlangıçta Türkçe ve İngilizce
- Kayıt sistemi: JSON veya PlayerPrefs üzerinde soyutlanmış lokal kayıt servisi
- Ses: AudioSource tabanlı modüler ses sistemi
- Haptics: Android/iOS güvenli soyutlama ve desteklenmeyen cihazlar için fallback

## Ana Deneyimler

- Kullanıcı tek parmakla kaseye aynı anda eğim ve dairesel döndürme etkisi uygulayabilir.
- Kullanıcı küreyi rampada yukarı itebilir; küre yerçekimiyle geri döner ve sürtünme/sürükleme ile yavaşlar.
- Kullanıcı küreyi bir kase içinde dokunmatik girişle hareket ettirebilir.
- Kullanıcı telefon jiroskobu/eğimi ile küreyi kontrol edebilir.
- Farklı küreler kütle, drag, angular drag, sürtünme, sekme, ses ve haptik açısından farklı hissettirmelidir.
- Farklı yüzeyler/kaseler cam, seramik, metal, ahşap, kauçuk ve taş gibi farklı hissiyatlar sağlamalıdır.
- Çoklu dil mimarisi baştan kurulmalı; ilk diller Türkçe ve İngilizce olmalıdır.

## MVP Kapsamı

İlk oynanabilir prototipte hedef:

- Tek sahne
- Tek küre
- Tek kase veya rampa
- Tek parmak/mouse ile kase eğimi ve dairesel spin uygulama
- Hız ve açısal hız gösteren debug UI
- Reset butonu
- TR/EN yerelleştirmeye hazır UI etiketleri

Bu aşamada gerçek mağaza ödemeleri, reklam, backend ve gereksiz asset eklenmeyecektir.

## Modüller

- Core: bootstrap, servis kaydı, sahne yükleme, global sabitler, uygulama durumu
- Input: touch, flick, gyro/tilt, input mode switching
- Physics: küre fizik kontrolü, kuvvet/tork, rampa/kase davranışı, fizik profilleri
- Ball System: küre tanımları, unlock durumu, görsel/fizik/ses/haptik profil eşlemesi
- Surface System: yüzey tanımları, prefablar, physics material, ses ve görsel profil
- Audio: rolling loop, impact, temas sesi, hız bazlı volume/pitch
- Haptics: rolling ve impact titreşimleri, materyal bazlı yoğunluk, kullanıcı ayarı
- UI: ana menü, deneyim ekranı, seçim ekranları, ayarlar, dil seçici, store placeholder
- Localization: TR/EN string table yapısı, hardcoded UI metni olmadan genişletilebilir yapı
- Save System: kullanıcı ayarları ve unlock verisi için temiz kayıt soyutlaması
- Monetization Placeholder: Unity IAP için ileride bağlanabilecek arayüzler
- Debug Tools: editor debug paneli, hız/açısal hız/kütle/drag bilgileri ve reset

## İlk Kilometre Taşları

1. Proje temeli: Unity proje yapısı, klasörler, dokümantasyon, bootstrap, servis kaydı, TR/EN localization yapısı, save skeleton.
2. İlk fizik prototipi: tek küre/kase, Rigidbody, tek parmak/mouse ile eğim + spin, reset, debug display.
3. Gyroscope Mode: telefon eğimi ile kase eğimi, hassasiyet ayarı ve touch spin ile birlikte çalışma.
4. Hybrid Mode: hafif gyro tabanlı eğim + parmakla ek baskı/spin override modeli.
5. Ball/surface profilleri: ScriptableObject tabanlı küre ve yüzey tanımları.
6. Ses ve haptik: rolling/impact sesleri, velocity bazlı volume/pitch, haptik soyutlama.
7. Mobil UI: ana menü, seçim ekranları, ayarlar, dil seçici, store placeholder.
8. Android build: package, orientation, minimum SDK ve APK üretim adımları.
9. IAP hazırlığı: product ID yapısı, mock purchase flow, unlock sistemi.

## Geliştirme Kuralları

- Tüm mantık tek bir MonoBehaviour içinde toplanmayacak.
- Konfigüre edilebilir değerler ScriptableObject profillerinde tutulacak.
- UI metinleri hardcoded olmayacak.
- Fizik değerleri controller içine gömülmeyecek; uygun profillerden gelecek.
- Input, fizik, ses, haptik, UI, kayıt ve monetization ayrı tutulacak.
- Büyük sınıflar net ve tekil sorumluluğa sahip olacak.
- Yorumlar yalnızca neden bilgisini açıklamak için kullanılacak.
- MVP basit tutulacak, ancak mimari genişletilebilir olacak.

## Git Stratejisi

Ana dallar:

- `main`
- `develop`

Planlanan özellik dalları:

- `feature/prototype-physics`
- `feature/localization`
- `feature/audio-haptics`
- `feature/mobile-build`

Örnek commit mesajları:

- `init: create Unity project structure`
- `feat: add touch spin physics`
- `feat: add gyro bowl control`
- `feat: add localization system`
- `chore: add Android build settings`
