# Flappy Bird - C# Oyunu

Bu proje C# ile yazılmış basit bir Flappy Bird oyunudur. Windows Forms kullanılarak geliştirilmiştir.

## Özellikler

- 🐦 Sarı kuş karakteri (gölge ve kanat animasyonu ile)
- 🌿 Yeşil borular (detaylı tasarım ile)
- ☁️ Gradient arka plan ve bulutlar
- 📊 Skor sistemi
- 🎮 SPACE tuşu ile kontrol
- 🔄 Oyun yeniden başlatma

## Nasıl Çalıştırılır

### Gereksinimler
- .NET 6.0 SDK veya üzeri
- Windows işletim sistemi

### Adımlar

1. **.NET SDK'yı indirin:**
   - [.NET SDK İndirme Sayfası](https://dotnet.microsoft.com/download)
   - .NET 6.0 veya üzeri sürümü indirin ve yükleyin

2. **Projeyi derleyin:**
```bash
   dotnet build
```

3. **Oyunu çalıştırın:**
```bash
   dotnet run
```

## Oyun Kontrolleri

- **SPACE**: Kuşu yukarı zıplat
- **SPACE** (oyun bittiğinde): Yeniden başlat

## Oyun Kuralları

- Kuş sürekli düşer, SPACE tuşuna basarak yukarı zıplatabilirsiniz
- Yeşil borulardan kaçınmalısınız
- Her boru çiftini geçtiğinizde 1 puan kazanırsınız
- Boruya çarparsanız veya ekranın dışına çıkarsanız oyun biter

## Proje Yapısı

- `Program.cs` - Ana program giriş noktası
- `GameForm.cs` - Ana oyun formu ve oyun döngüsü
- `Bird.cs` - Kuş karakteri sınıfı
- `Pipe.cs` - Boru sınıfı
- `PipeManager.cs` - Boru yönetimi ve çarpışma algılama

## Geliştirici Notları

Bu oyun eğitim amaçlı geliştirilmiştir ve temel C# programlama kavramlarını öğretmek için tasarlanmıştır:
- Sınıf ve nesne yönelimli programlama
- Windows Forms kullanımı
- Grafik çizimi (Graphics sınıfı)
- Timer kullanımı
- Event handling
- Çarpışma algılama algoritmaları

İyi oyunlar! 🎮

## Destek

Bu proje geliştirilirken yapay zekadan (GPT tabanlı asistan) destek alınmıştır.
