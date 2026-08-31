# 🌿 Organik Market — Design Patterns Case

Bu proje **Murat Yücedağ** eğitmenliğinde geliştirilmiş organik gıda satışı yapan, ürün kataloğundan sipariş tamamlamaya kadar tüm akışı kapsayan bir ASP.NET Core MVC e-ticaret uygulamasıdır. Proje kapsamında **beş tasarım deseni** uygulanmıştır. Tüm veriler MSSQL üzerinden dinamik olarak gelir.

## 📋 Proje Hakkında

Uygulama iki taraftan oluşur: müşterinin gezdiği mağaza ve yöneticinin katalogla siparişleri yönettiği panel.

Projenin ayırt edici yanı, tasarım desenlerinin yerleştirildiği noktalardır. Sepete ürün ekleme altı halkalı bir doğrulama zincirinden geçer, sipariş oluşturma tek transaction içinde stok düşme ve loglama işlemlerini tetikler, indirim ve kargo hesabı çalışma anında seçilen algoritmalarla yapılır.


## 🎯 Öne Çıkan Özellikler

### 🧩 Tasarım Desenleri

**Chain of Responsibility** — Sepete ekleme doğrulaması altı bağımsız halkaya bölünür: ürün var mı, satışta mı, adet geçerli mi, sipariş limiti aşıldı mı, stok yeterli mi, sepette kaç farklı ürün var. Bir halka takılırsa zincir orada kırılır ve kullanıcı hangi kuralda takıldığını görür. Yeni kural eklemek için tek bir sınıf yazmak yeterlidir.

**Unit of Work** — Sipariş oluşturma akışı tek transaction içinde ilerler: sipariş kaydı, sipariş kalemleri, stoktan düşme, log yazma ve sepet temizleme. Herhangi bir adım hata verirse tamamı geri alınır. Tüm repository'ler aynı `DbContext` örneğini paylaşır, kaydetme yetkisi yalnızca Unit of Work'tedir.

**Observer** — Sipariş oluşunca dört gözlemci tetiklenir: stok düşme, veritabanına log, dosyaya log ve bildirim e-postası. Gözlemciler birbirinden habersizdir. `ICriticalObserver` ayrımı sayesinde e-posta hatası siparişi iptal etmez, ama stok düşme hatası siparişi geri alır.

**Strategy** — İndirim hesabı kuponun tipine (yüzde/sabit tutar), kargo hesabı sepet tutarına göre çalışma anında seçilir. Kupon yoksa `NoDiscountStrategy` döner, böylece çağıran tarafta tek bir null kontrolü bile bulunmaz.

**Singleton** — Uygulama boyunca tek bir log yazıcısı bulunur. `Lazy<T>` ile thread-safe kurulur, dosyaya yazarken kendi kilidini yönetir, son 200 kaydı bellekte tutar ve admin panelde gösterir.

### 🛒 Mağaza

**Anasayfa** — Kategori sekmeli ürün listesi, öne çıkan ürünler, geri sayımlı kampanya bölümü; sekmeler veritabanındaki kategorilerden üretilir

**Ürün Listesi** — Kategori filtresi, fiyat aralığı slider'ı, arama, beş farklı sıralama ve sunucu taraflı sayfalama; tüm filtreler tek `IQueryable` üzerinde zincirlenip tek SQL sorgusuna çevrilir

**Filtre Kalıcılığı** — Aktif filtreler query string'de taşınır, sayfa değiştirince korunur ve link olarak paylaşılabilir

**Ürün Detay** — Görsel galerisi, stok durumu, sipariş limitine bağlı adet seçici, açıklama ve yorum sekmeleri, aynı kategoriden benzer ürünler

**Sepet** — Adet güncelleme, satır silme, sepeti tamamen boşaltma; tüm işlemler AJAX ile sayfa yenilenmeden

**Kupon Sistemi** — Kod doğrulama, minimum sepet tutarı ve son kullanma tarihi kontrolü; uygulanan indirim ve seçilen kargo stratejisi sepet özetinde adıyla gösterilir

**Açılır Sepet Paneli** — Header'daki sepet ikonundan açılır, her sayfada gerçek sepeti gösterir; rozet sepete ekleme sonrası anında güncellenir

**Misafir Sepeti** — Üye olmayan kullanıcının sepeti çerezdeki `Guid` ile aynı tabloda tutulur

**Sipariş Akışı** — Teslimat bilgileri formu, sunucu taraflı tutar doğrulaması ve sipariş numarasıyla onay ekranı

### 🗂️ Yönetim Paneli

**Genel Bakış** — Ciro, sipariş sayısı, ortalama sepet ve stok uyarısı kartları

**Stok Sağlığı Şeridi** — Her ürün bir çubuk; yüksekliği stok miktarını, rengi durumunu gösterir. Tükenen kırmızı, kritik seviye sarı, yeterli olan yeşil. Envanterin tamamı tek bakışta okunur

**Çok Satanlar** — Sipariş kalemlerinden hesaplanan gerçek satış sıralaması, adet ve ciro kırılımıyla

**Ürün Yönetimi** — CRUD, arama, görsel yükleme ve mevcut görsel kütüphanesinden seçme, detay sayfası galerisi düzenleme

**İş Kuralları** — İndirimli fiyat liste fiyatını aşamaz; siparişlerde kullanılmış ürün silinmez, yayından kaldırılır; içinde ürün olan kategori silinemez

**Sipariş Yönetimi** — Duruma göre filtreleme, kalem dökümü, tutar detayı ve durum güncelleme

**Kayıt Ekranı** — Observer'ın yazdığı veritabanı logları ile Singleton'ın yazdığı dosya logları yan yana

**Rol Bazlı Erişim** — Tüm panel `[Authorize(Roles = "Admin")]` ile korunur, yetkisiz kullanıcı ayrı bir sayfaya yönlendirilir

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| **ASP.NET Core 8** | MVC mimarisi, Areas ile yönetim paneli |
| **Entity Framework Core 8** | Code First yaklaşımı, Fluent API eşlemeleri |
| **MSSQL Server** | İlişkisel veritabanı |
| **ASP.NET Core Identity** | Kimlik doğrulama, rol yönetimi, int anahtarlı yapı |
| **Generic Repository + Unit of Work** | Veri erişim soyutlaması ve transaction yönetimi |
| **View Components** | Header sepet sayacı ve açılır sepet paneli |


## 📷 Ekran Görüntüleri

<img width="1920" height="7309" alt="01_Homepage" src="https://github.com/user-attachments/assets/6f5b3fac-4037-4bbe-9367-c357e27acc40" />

<img width="1920" height="2629" alt="02_ProductList" src="https://github.com/user-attachments/assets/f908741e-e397-4c58-b816-91335ce61119" />

<img width="1919" height="941" alt="03_CardList1" src="https://github.com/user-attachments/assets/7c265842-a9e8-4e15-9f75-a1025f1fc3f9" />

<img width="1920" height="2485" alt="04_Cardlist2" src="https://github.com/user-attachments/assets/1a6f1a1b-acc3-4b9a-89d5-8c547d7af6a0" />

<img width="1920" height="1793" alt="05_Approve" src="https://github.com/user-attachments/assets/1233279c-e4a9-4a1d-8571-a37dca9480f0" />

<img width="1920" height="1241" alt="06_Information" src="https://github.com/user-attachments/assets/058105ed-0750-4474-80f5-5442b8f7754d" />

<img width="1920" height="1084" alt="07_AdminDashboard" src="https://github.com/user-attachments/assets/9ff778ec-e30b-4d0b-9948-84b2d822b861" />

<img width="1920" height="2109" alt="08_AdminProduct" src="https://github.com/user-attachments/assets/04ffa869-690f-42c2-90bf-f13ea49dfe02" />

<img width="1920" height="945" alt="09_AdminProductEdit" src="https://github.com/user-attachments/assets/9689dfd2-a989-4b68-b858-844603c03ece" />

<img width="1920" height="945" alt="10_AdminCategories" src="https://github.com/user-attachments/assets/1281fecd-72ef-4765-8d19-d49cdbe776d8" />

<img width="1920" height="945" alt="11_AdminOrders" src="https://github.com/user-attachments/assets/f6dd5efe-a106-41ec-8d95-8a816c68ac4a" />

<img width="1920" height="945" alt="12_AdminLogs" src="https://github.com/user-attachments/assets/8c2ed4ed-3a59-4c2b-bd30-b393e1ecff1c" />

