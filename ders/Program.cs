using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ders
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tek satırlık açıklama yazarken kullanılır.

            /*
             Birden fazla satırlık açıklama da kullanılır.
            */

            // Ekrana Yazdırma
            /*Console.WriteLine("Hellp World!");

            Console.ReadKey(); // ReadKey aslında sen bir tuşuna basana kadar programı durdurmaz genellikle 2019 sürümleri için kullanılır.

            Console.WriteLine("Programlama Temelleri");
            Console.WriteLine("C# Programlama");

            Console.Write("Osmaniye");
            Console.Write("Korkut Ata");
            Console.Write("Üniversitesi");

            Console.WriteLine("************************************");
            Console.WriteLine("Proglama Temelleri");
            Console.WriteLine("************************************");
            Console.WriteLine("Adı Soyadı: Melih Mahmut Sarıçiçek");
            Console.WriteLine("Bölümü: Bilgisayar Teknolojileri");
            Console.WriteLine("Programı: Bilgisayar Programcılığı");
            Console.WriteLine("************************************");

            // Ödev
            Console.WriteLine("************************************");
            Console.WriteLine("Proglama Temelleri");
            Console.WriteLine("************************************");
            Console.Write("Adı Soyadı: ");
            Console.WriteLine("Melih Mahmut SARIÇİÇEK");
            Console.Write("Bölümü");
            Console.WriteLine("Bilgisayar Teknolojileri");
            Console.Write("Programı: ");
            Console.WriteLine("Bilgisayar Programcılığı");
            Console.WriteLine("************************************");

            /*
             
                DEĞİŞKENLER

                int ---> Tam Sayı
                double ---> ondalıklı sayı
                string ---> metinsel değerler
                char -----> tek karakter
                bool -----> TRUE FALSE
            */

            // veri tipi değişken_adı = değer;
            /*int sayi = 5;
            /*
             int ---> veri tipidir
             sayi --> değişken adı
             5 -----> değer
            değişkenler sayi ıle başlamaz ve araya boşluk bırakılmaz
            pi_sayi böyle yapabiliriz ana pi sayi şeklinde olmaz
            */

            /*int rakam = 7; // int tam sayı
            double pi = 3.14; // double ondalıklı sayı
            string metin = "Programlama";
            char karakter = 'P'; // char komutunda karakterler her zaman tırnak (') içerisinde yazılır
            bool durumm = false; // bool mantıksal


            // Kullanıcıdan değer alma (konsol üzerinden)
            Console.Write("İsminizi giriniz: ");
            string isim = Console.ReadLine();

            Console.WriteLine("İsminiz: " + isim);
            

            Console.Write("Ders Adını Giriniz: ");
            string dersAdi = Console.ReadLine();

            Console.WriteLine("Ders Adı: " + dersAdi);
            

            Console.Write("Yaşınızı Giriniz: ");
            int yas = Convert.ToInt32(Console.ReadLine()); //Convert ile parantez içindeki değeleri çevirir.
            Console.WriteLine("Yaşınız: " + yas);
            

            Console.Write("Diploma Notunuz: ");
            double diplomaNotu = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Diploma Notu: " + diplomaNotu);
            

            // Kullanıcı tarafından girilen 2 sayının toplamını
            // ekrana yazdıran programı yazınız

            Console.Write("1. sayı: ");
            int sayi1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("2. sayı: ");
            int sayi2 = Convert.ToInt32(Console.ReadLine());

            int toplam = sayi1 + sayi2;
            Console.WriteLine("Toplam: " + toplam);
            
            /*
             1. Başla
             2. sayi1 değerini oku
             3. sayi2 değerini oku
             4. sayi1 ve sayi2 topla toplam değişkenine aktar
             5. toplam değerini ekrana yazdır
             6. Bitir
            */
            /*
            Console.Write("Kısa kenarı giriniz: ");
            int KısaKenar = Convert.ToInt32(Console.ReadLine());
            Console.Write("Uzun kenarı giriniz: ");
            int UzunKenar = Convert.ToInt32(Console.ReadLine());

            int cevre = 2 * (KısaKenar + UzunKenar);
            int alan = KısaKenar + UzunKenar;

            Console.WriteLine("Çevre: " + cevre);
            Console.WriteLine("Alan: " + alan);
            


            /*
            1. Başla
            2. birim fiyatı değerini oku
            3. adeti değerini oku
            4. KDV oranı değerini oku
            5. AraToplam = BirimFiyat * Adet
            6. KDVTutar = AraToplam * KDVOranı / 100
            7. GenelToplam = AraToplam + KDVTutarı
            8. AraToplam değerini yaz
            9. KDV Tutarı değerini yaz
            10. GenelToplam deperini yaz
            11. bitir.
            */

            /*Console.Write("Birim Fiyatı Giriniz: ");
            int birimFiyat = Convert.ToInt32(Console.ReadLine());

            Console.Write("Adeti Giriniz: ");
            int adet = Convert.ToInt32(Console.ReadLine());

            int araToplam = birimFiyat * adet;

            Console.Write("KDV Oranını Giriniz: ");
            int kdvOrani = Convert.ToInt32(Console.ReadLine());

            int aratoplam = birimFiyat * adet;
            int kdvtutar = araToplam * kdvOrani / 100;
            int genelToplam = araToplam + kdvtutar;

            Console.WriteLine("Ara Toplam: " + araToplam);
            Console.WriteLine("KDV Tutarı: " + kdvtutar);
            Console.WriteLine("Genel Toplam: " + genelToplam);
            
            // Kullanıcı tarafından girilen saniye değerini dakika ve saniye şeklinde çıktı veren kodu yazınız.
            // celcius değerini fahrenayt'a çeviren programı yazınız
            // Üçgenin alanını hesaplayan kodu yazınız.
            // toplam mesafe ve benzin lt fiyatına göre toplam seyahat masrafını hesaplayan programı yazınız
            // günlük işçi ücretini hesaplayan programı yazınız (gunlukucret = saatucreti * calısılansaat + yemek)

            //1. MADDE
            /*Console.Write("Saniye Değerini Giriniz: ");
            int saniyeDegeri = Convert.ToInt16(Console.ReadLine());   

            Console.Write("Dakika Değerini Giriniz: ");
            int dakikaDegeri = Convert.ToInt16(Console.ReadLine());

            //2. MADDE
            Console.Write("Celsius Değerini Giriniz: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            // Dönüşüm formülü: (Celsius * 9 / 5) +32
            double fahrenheit = (celsius * 9 / 5) + 32;

            Console.WriteLine("Fahrenheit Değeri: " + fahrenheit);


            //3. madde
            /*Console.Write("Üçgenin taban uzunluğunu giriniz: ");
            int tabanUzunluk = Convert.ToInt16(Console.ReadLine());

            Console.Write("Üçgenin yüksekliğini giriniz: ");
            int yukseklik = Convert.ToInt16(Console.ReadLine());

            int alan1 = (tabanUzunluk * yukseklik) / 2;

            Console.WriteLine("Üçgenin Alanı: " + alan1);

            //4. madde
            /*Console.Write("Toplam mesafe (km) değerini giriniz: ");
            double toplamMesafe = Convert.ToDouble(Console.ReadLine());

            Console.Write("Benzin litre fiyatını giriniz (TL): ");
            double benzinFiyat = Convert.ToDouble(Console.ReadLine());

            Console.Write("100 km'de tüketilen ortalama yakıt miktarını giriniz (litre): ");
            double ortalamaTuketim = Convert.ToDouble(Console.ReadLine());

            double toplamYakitLitre = (toplamMesafe * ortalamaTuketim) / 100;
            double toplamMasraf = toplamYakitLitre * benzinFiyat;

            Console.WriteLine("Toplam Seyehat Masrafı: " + toplamMasraf + " TL");

            //5. madde
            Console.Write("Günlük çalışlan saati giriniz: ");
            int calismaSaati = Convert.ToInt16(Console.ReadLine());

            Console.Write("Saatlik ücretinizi giriniz (TL): ");
            double saatlikUcret = Convert.ToDouble(Console.ReadLine());

            double gunlukUcret = calismaSaati * saatlikUcret;

            Console.WriteLine("Günlük Toplam Üçret: " + gunlukUcret + " TL");


            // Karar Yapıları

            /*
                if (Koşul)
                {
                    Koşul sonucu TRUE ise çalışacak kodlar
                }
                else
                {
                    Koşul sonucu FALSE ise çalışacak kodlar
                }
            */

            /*int sayi3 = 8;
            if (sayi3 > 0)
            {
                sayi3--;  // -- koyarsak bir azaltır
                Console.WriteLine(sayi3);
            }
            else
            {
                sayi3++; // ++ koyarsak bir artar
                Console.WriteLine(sayi3);
            }
            
            int sayi4 = 0;
            if (sayi4 > 0)
            {
                Console.WriteLine("Pozitif");
            }
            else if (sayi4 < 0) // else if (değil mi?)
            {
                Console.WriteLine("Negatif");
            }
            else
            {
                Console.WriteLine("Sayı SIFIR'dır");
            }

            string kullanici = "Melih";
            if (kullanici == "admin")
            {
                Console.WriteLine("Hoşgeldin ADMİN");
            }
            else
            {
                Console.WriteLine("Hoşgeldin" + kullanici);

            }
            */
            /* Kullanıcdan alınan yas degeri
               eger 18den büyük eşit ise
               ehliyet alabilir degilse alamaz
               sonucunu veren programı yazınız
            */

            /*Console.Write("Lütfen yaşınızı giriniz: ");
            int yas = Convert.ToInt32(Console.ReadLine());

            if (yas >= 18)
            {
                Console.WriteLine("Ehliyet alabilir");
            }
            else
            {
                Console.WriteLine("Ehliyet alamaz");
            }

            /*
                Kullanıcıdan alınan değerin Tek mi çift mi olduğunu gösteren programı yazınız.
            */
            /*Console.Write("Bir sayı giriniz: ");
            int sayi1 = Convert.ToInt16(Console.ReadLine());

            if (sayi1 % 2 == 0)
            {
                Console.WriteLine("Çift");
            }
            else
            {
                Console.WriteLine("Tek");
            }
            */
            /*
             Kullanıcıdan alınan Vize (%40) ve Final (%60) notlarının
             Ortalamasını hesaplayan ve ortlamaya göre
             harf notuna ceviren programı yazınız
            */

            Console.Write("Vize notunuz giriniz: ");
            double vize = Convert.ToDouble(Console.ReadLine());

            Console.Write("Final notunuzu giriniz: ");
            double finalNotu = Convert.ToDouble(Console.ReadLine());

            double ortalama = vize * 0.4 + finalNotu * 0.6;

            Console.WriteLine("Ortlamanız: " + ortalama);

            if (ortalama >= 90)
            {
                Console.WriteLine("Harf Notu: AA");
                Console.WriteLine("Katsayı: 4,00");
            }
            else if (ortalama >= 80)
            {
                Console.WriteLine("Harf Notu: BA");
                Console.WriteLine("Katsayı: 3,50");
            }
            else if (ortalama >= 70)
            {
                Console.WriteLine("Harf Notu: BB");
                Console.WriteLine("Katsayı: 3,00");
            }
            else if (ortalama >= 60)
            {
                Console.WriteLine("Harf Notu: CB");
                Console.WriteLine("Katsayı: 2,50");
            }
            else if (ortalama >= 50)
            {
                Console.WriteLine("Harf Notu: CC");
                Console.WriteLine("Katsayı: 2,00");
            }
            else if (ortalama >= 45)
            {
                Console.WriteLine("Harf Notu: DC");
                Console.WriteLine("Katsayı: 1,50");
            }
            else if (ortalama >= 40)
            {
                Console.WriteLine("Harf Notu: DD");
                Console.WriteLine("Katsayı: 1,00");
            }
            else if (ortalama >= 30)
            {
                Console.WriteLine("Harf Notu: FD");
                Console.WriteLine("Katsayı: 0,50");
            }
            else
            {
                Console.WriteLine("Harf Notu: FF");
                Console.WriteLine("Katsayı: 0,00");
            }
        }
    }
}
