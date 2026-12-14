# Setup

## Gereksinimler

- Unity 6 LTS veya mobil için uygun en güncel kararlı Unity sürümü
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK
- iOS build için ileride macOS üzerinde iOS Build Support

## İlk Açılış

1. Unity Hub içinde `C:\src\moving_spheres` klasörünü proje olarak ekle.
2. Projeyi Unity 6 ile aç.
3. Package Manager içinde şu paketlerin kurulu olduğunu doğrula:
   - Input System
   - Localization
   - Addressables
   - Unity UI
4. Project Settings > Player altında Android hedef ayarlarını daha sonra `BUILD_ANDROID.md` dokümanına göre düzenle.

## MVP Notları

- İlk geliştirme Android odaklıdır.
- Gereksiz izin, reklam, backend veya gerçek satın alma entegrasyonu eklenmeyecektir.
- İlk prototipte sahne Unity Editor içinde manuel kurularak scriptler bağlanabilir.

