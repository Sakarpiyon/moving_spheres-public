# AGENTS.md

Bu dosya Moving Shpheres projesinde çalışan ajanlar ve Codex oturumları için bağlayıcı çalışma kurallarını tanımlar.

## İletişim Dili

- Kullanıcıyla her zaman Türkçe konuş.
- Teknik terimleri gerektiğinde İngilizce bırakabilirsin, ancak açıklamaları Türkçe yap.
- Kullanıcı açıkça başka bir dil istemedikçe final yanıtları, ara durum güncellemeleri ve soru metinleri Türkçe olmalıdır.

## Araştırma Görevleri

- Araştırma, karşılaştırma, güncel dokümantasyon inceleme, paket/Unity sürümü kontrolü, platform gereksinimi araştırması ve benzeri işleri her zaman alt ajanlara devret.
- Alt ajanlardan gelen bulguları doğrudan kopyalamak yerine doğrula, özetle ve projeye uygulanabilir karar maddelerine dönüştür.
- Güncel bilgi gerektiren konularda resmi kaynakları tercih et; Unity, Android, Apple, OpenAI ve GitHub gibi üretici dokümantasyonlarını önceliklendir.

## Mimari Kurallar

- Proje Unity-only mobil uygulama olarak kalmalıdır; Flutter, React Native veya hibrit framework kullanılmayacaktır.
- Kod modüler olacak; input, fizik, ses, haptik, UI, kayıt, yerelleştirme ve monetization sınırları karıştırılmayacaktır.
- Tüm yeni sistemler gelecekte değiştirilebilir ve genişletilebilir olacak şekilde arayüz veya profil tabanlı tasarlanmalıdır.
- Tek bir MonoBehaviour içine büyük akışlar yığılmayacaktır.
- ScriptableObject tabanlı profil sistemi fizik, top, yüzey, ses ve haptik ayarları için temel yaklaşım olacaktır.

## Çoklu Dil Kuralları

- Çoklu dil yapısı hiçbir aşamada atlanmayacaktır.
- İlk desteklenecek diller Türkçe (`tr`) ve İngilizce (`en`) olacaktır.
- UI metinleri hardcoded yazılmayacaktır; localization string table veya proje standardı olan localization abstraction kullanılacaktır.
- Yeni UI eklenirken aynı iş içinde localization anahtarları ve TR/EN karşılıkları da hazırlanacaktır.

## MVP Sınırları

- İlk MVP Android odaklıdır; iOS yapısı uyumlu tutulur ancak iOS build sonraki aşamadır.
- Gerçek ödeme, reklam, backend, kamera, mikrofon, konum, kişiler, storage ve notification izinleri eklenmeyecektir.
- Unity IAP için yalnızca arayüz, placeholder ve mock akış hazırlanacaktır.
- Analytics için sadece arayüz hazırlanır; harici servis bağlanmaz.

## Kod Kalitesi

- Sınıflar net sorumluluğa sahip olmalıdır.
- Konfigürasyon değerleri controller içine gömülmemelidir.
- Yorumlar yalnızca karmaşık kararların nedenini açıklamalıdır.
- Kayıt sistemi gameplay scriptlerine doğrudan yazılmamalı; save abstraction kullanılmalıdır.
- Platforma özgü kodlar güvenli fallback ile soyutlanmalıdır.

## Git ve Dosya Kuralları

- Unity tarafından üretilen `Library`, `Temp`, `Obj`, `Build`, `Builds`, `Logs` ve gereksiz kullanıcı ayarları commitlenmeyecektir.
- Commit mesajları kısa, açık ve conventional commit stiline yakın olmalıdır.
- Kullanıcıya ait mevcut değişiklikler geri alınmayacaktır.
- Büyük veya ikili asset eklemeden önce kullanıcıdan onay alınacaktır.

