# First Prototype Scene Setup

Unity Editor içinde ilk prototip sahnesini otomatik üretmek için:

1. Projeyi Unity Editor ile aç.
2. Üst menüden `Moving Shpheres > Build First Prototype Scene` komutunu çalıştır.
3. Script `Assets/_Project/Scenes/02_Experience.unity` sahnesini üretir.

Otomatik builder kullanmadan manuel kurulum gerekirse:

1. `Assets/_Project/Scenes/02_Experience.unity` sahnesini oluştur.
2. Bir sphere GameObject ekle, `Rigidbody`, `SphereCollider` ve `BallPhysicsController` bağla.
3. Basit bir bowl veya ramp için collider içeren yüzey oluştur.
4. Bir empty GameObject üzerinde `InputManager`, `TouchInputProvider`, `ForceApplier`, `ExperienceUIController` ve `DebugPanelController` bileşenlerini bağla.
5. Reset butonunu `ExperienceUIController.ResetExperience` metoduna bağla.
6. Debug text alanlarını `DebugPanelController` içine ata.
