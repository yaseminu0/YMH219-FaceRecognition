# YMH219 Face Recognition

## Proje Hakkında

YMH219 Face Recognition, C# ve Windows Forms kullanılarak geliştirilmiş bir masaüstü yüz algılama uygulamasıdır. Uygulama, kullanıcının seçtiği görsel üzerinde OpenCV ve Haar Cascade modeliyle yüzleri tespit eder, tespit edilen yüzleri dikdörtgenlerle işaretler ve yüz sayısını ekranda gösterir.

> **Not:** Bu uygulama kişilerin kimliğini tanımaz. Yalnızca görsellerde yüz algılama işlemi gerçekleştirir.

## Kullanılan Teknolojiler

- C#
- .NET 10
- Windows Forms
- OpenCvSharp
- OpenCV Haar Cascade Classifier

## Özellikler

- Bilgisayardan görsel seçme
- Seçilen görseli uygulama içinde önizleme
- Görsel üzerindeki yüzleri algılama
- Algılanan yüzleri dikdörtgen ve etiket ile işaretleme
- Algılanan yüz sayısını gösterme
- Görseli temizleyerek yeni bir görsel seçebilme

## Proje Yapısı

```text
YMH219-FaceRecognition-New/
├── Models/
│   └── haarcascade_frontalface_default.xml
├── Services/
│   └── FaceDetectionService.cs
├── Screenshots/
│   ├── face-detection-before.png
│   └── face-detection-result.png
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
├── .gitignore
└── YMH219-FaceRecognition-New.csproj
```

## Ekran Görüntüleri

### Görsel Seçimi

![Görsel seçimi](Screenshots/face-detection-before.png)

### Yüz Algılama Sonucu

![Yüz algılama sonucu](Screenshots/face-detection-result.png)

## Gereksinimler

- Windows işletim sistemi
- .NET 10 SDK
- NuGet paketlerini geri yüklemek için internet bağlantısı

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:

   ```bash
   git clone https://github.com/yaseminu0/YMH219-FaceRecognition.git
   ```

2. Proje klasörüne gidin:

   ```bash
   cd YMH219-FaceRecognition
   ```

3. NuGet paketlerini geri yükleyin:

   ```bash
   dotnet restore
   ```

4. Projeyi derleyin:

   ```bash
   dotnet build
   ```

5. Uygulamayı başlatın:

   ```bash
   dotnet run
   ```

## Yüz Algılama Modeli

Projede `Models/haarcascade_frontalface_default.xml` dosyasında bulunan Haar Cascade modeli kullanılmaktadır. Algılama sonuçları görselin çözünürlüğüne, yüzlerin boyutuna, açılarına ve ışık koşullarına göre değişebilir.

## Geliştirici

YMH219 Nesne Tabanlı Programlama dersi kapsamında geliştirilmiştir.
