# AbisShell

AbisShell, ABİS Teknoloji'deki staj sürecinde üzerinde çalışılan daha kapsamlı bir projenin belirli bölümlerini içeren, .NET tabanlı bir web uygulamasıdır.

Bu repository, staj projesinin tamamını temsil etmemektedir. Şirket içi geliştirmelere, özel iş kurallarına ve kurum bünyesinde kullanılan bazı bileşenlere yer verilmemiş; yalnızca paylaşılabilir ve genel yapıyı gösterebilecek belirli kısımlar projeye dahil edilmiştir.

## Projenin Amacı

Proje kapsamında, ASP.NET tabanlı bir web uygulamasının temel backend ve web geliştirme süreçleri üzerinde çalışılmıştır.

Amaç; katmanlı uygulama geliştirme, veritabanı işlemleri, kullanıcı doğrulama süreçleri ve HTTP isteklerinin yönetimi gibi konularda gerçek bir proje yapısı içerisinde deneyim kazanmaktır.

## Kullanılan Teknolojiler

* **C#** — Uygulamanın temel programlama dili
* **.NET** — Uygulamanın geliştirme platformu
* **ASP.NET MVC** — Web uygulamasının MVC mimarisiyle geliştirilmesi
* **Entity Framework Core** — Veritabanı işlemleri ve veri erişim katmanı
* **Microsoft SQL Server** — Uygulama verilerinin saklanması
* **JWT (JSON Web Token)** — Kimlik doğrulama ve yetkilendirme süreçleri
* **Middleware** — HTTP istek ve yanıt süreçlerinin merkezi olarak yönetilmesi

## Temel Özellikler

Projenin bu repository'de yer alan bölümleri genel olarak aşağıdaki konulara odaklanmaktadır:

* Kullanıcı ve veri yönetimi
* Veritabanı işlemleri
* Entity Framework Core ile veri erişimi
* MVC tabanlı uygulama yapısı
* Kimlik doğrulama ve yetkilendirme işlemleri
* JWT tabanlı authentication yapısı
* HTTP isteklerinin middleware üzerinden işlenmesi
* Backend ile veritabanı arasındaki veri akışının yönetilmesi

## Proje Yapısı

Uygulama, MVC yaklaşımına uygun şekilde farklı sorumlulukların birbirinden ayrılması hedeflenerek geliştirilmiştir.

**Model** katmanı uygulamanın veri yapılarını, **Controller** katmanı gelen isteklerin ve uygulama akışının yönetimini, **View** katmanı ise kullanıcıya sunulan web arayüzünü içerir.

Veritabanı işlemleri Entity Framework Core üzerinden gerçekleştirilirken, SQL Server uygulamanın kalıcı veri kaynağı olarak kullanılmaktadır.

Kimlik doğrulama ve güvenlikle ilgili süreçlerde JWT ve middleware yapılarından yararlanılmıştır.

## Staj Projesi Hakkında

Bu repository, ABİS Teknoloji'deki staj döneminde geliştirilen projenin yalnızca belirli ve paylaşılabilir bölümlerini içermektedir.

Staj sırasında üzerinde çalışılan sistemin tamamı bu repository içerisinde bulunmamaktadır. Şirkete ait özel kodlar, iş kuralları, yapılandırmalar ve kurum içi bileşenler gizlilik ve paylaşım kapsamı nedeniyle projeye dahil edilmemiştir.

Bu nedenle AbisShell, ana staj projesinin birebir veya eksiksiz bir kopyası olarak değil; staj sürecinde üzerinde çalışılan teknik yapının belirli bölümlerini gösteren sınırlı bir sürüm olarak değerlendirilmelidir.

## Kazanımlar

Proje üzerinde çalışırken özellikle aşağıdaki konularda uygulamalı deneyim kazanılmıştır:

* C# ve .NET ile web uygulaması geliştirme
* ASP.NET MVC mimarisinin kullanımı
* Entity Framework Core ile veritabanı işlemleri
* SQL Server üzerinde veri yönetimi
* Authentication ve authorization süreçleri
* JWT kullanımı
* Middleware yapısı
* Backend, veritabanı ve web arayüzü arasındaki ilişkinin yönetilmesi

## Not

Repository eğitim ve portföy amacıyla paylaşılmaktadır. ABİS Teknoloji'ye ait gizli veya kurum içi kaynak kodlar bu repository içerisinde yer almamaktadır.
