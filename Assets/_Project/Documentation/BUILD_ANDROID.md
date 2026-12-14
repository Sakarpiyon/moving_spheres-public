# Android Build

## Hedef

İlk cihaz testleri Android APK/AAB üzerinden yapılacaktır.

## Planlanan Ayarlar

- Package name: `com.sakarpiyon.movingshpheres`
- Orientation: Portrait veya deneyim testlerine göre Landscape
- Minimum Android version: MVP cihaz desteğine göre Unity Player Settings içinde seçilecek
- Internet permission: MVP'de eklenmeyecek
- Vibration permission: haptics aktifse Android manifest üzerinden eklenecek

## Editor Build Akışı

1. Unity Hub ile projeyi aç.
2. File > Build Profiles veya Build Settings ekranından Android'i seç.
3. Switch Platform çalıştır.
4. Player Settings altında package, orientation ve minimum SDK ayarlarını yap.
5. Development Build açıkken test APK üret.

## CLI Notu

Unity CLI build komutları ileride eklenecek. MVP bu aşamada yalnızca CLI'ye bağımlı olmayacaktır.

