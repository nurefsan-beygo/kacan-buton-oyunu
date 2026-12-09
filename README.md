# C# Windows Forms Uygulamaları ve Kaçan Buton Oyunu

Bu proje, **C#** ve **Windows Forms** kullanılarak geliştirilmiş; formlar arası veri aktarımını, nesne yönelimli form geçişlerini ve fare (mouse) olaylarını (event handling) uygulamalı olarak gösteren bir masaüstü uygulamasıdır[cite: 11, 12, 13].

## Özellikler
* **Kullanıcı Girişi ve Formlar Arası Veri Aktarımı (`frmGiris`):** Kullanıcının girdiği Ad ve Soyad bilgilerini referans/nesne aktarımı yoluyla oyun ekranına taşıma[cite: 11, 12, 13]
* **Kaçan Buton Oyunu (`frmKacanButon`):** Fare imleci butonun üzerine geldiğinde form sınırları içerisinde rastgele yeni koordinatlar üreterek konum değiştiren dinamik buton mekaniği[cite: 11, 13]
* **Anlık Koordinat ve Skor Takibi:** Form başlığında anlık `X` ve `Y` koordinatlarının gösterilmesi, sağ bilgi panelinde aktif oyuncu bilgisinin ve yakalama skorunun güncellenmesi[cite: 13]
* **Çoklu Form Yapısı:** Giriş, toplama ve farklı pencere geçişlerini içeren modüler Windows Forms mimarisi[cite: 11]

## Kullanılan Teknolojiler
* **Programlama Dili:** C# (.NET)
* **Arayüz:** Windows Forms (WinForms)
* **Geliştirme Ortamı:** Visual Studio

## Uygulama Görünümü
<img width="815" height="605" alt="Oyun Ekranı" src="https://github.com/user-attachments/assets/30ee3611-1de4-49cc-a164-90f3291e3097" />

### 1. Kullanıcı Giriş Ekranı
<img width="497" height="431" alt="frmgiris" src="https://github.com/user-attachments/assets/13e099fd-0d12-4f97-a7e9-3142d103f6d1" />

### 2. Kaçan Buton Oyun Ekranı
<img width="815" height="605" alt="Oyun Ekranı" src="https://github.com/user-attachments/assets/30ee3611-1de4-49cc-a164-90f3291e3097" />

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza indirin (`Code` > `Download ZIP`).
2. Klasör içerisindeki `Sube2.HelloWindowsApp.slnx` (veya `.sln`) dosyasını **Visual Studio** ile açın.
3. Üst menüden **Start** (veya `F5`) tuşuna basarak uygulamayı başlatın.
