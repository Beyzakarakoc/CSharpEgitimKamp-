using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Değişkenler
            //double number;

            //number = 4.85;

            //Console.WriteLine(number);
            //Console.Read();

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 45;
            //potatoPrice = 9.74;
            //tomatoPrice = 6.88;

            //Console.WriteLine("----Elma Birim Fiyatı:" + applePrice + "TL");
            //Console.WriteLine("----Portakal Birim Fiyatı:" + orangePrice + "TL");
            //Console.WriteLine("----Çilek Birim Fiyatı:" + strawberryPrice + "TL");
            //Console.WriteLine("----Patates Birim Fiyatı:" + potatoPrice + "TL");
            //Console.WriteLine("----Domates Birim Fiyatı:" + tomatoPrice + "TL");

            //Console.WriteLine();

            //double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram;

            //appleGram = 1.245;
            //orangeGram = 2.650;
            //strawberryGram = 0.75;
            //potatoGram = 4.859;
            //tomatoGram = 3.745;


            //double appleTotalPrice = appleGram * applePrice;
            //double orangeTotalPrice = orangeGram * orangePrice;
            //double strawberryTotalPrice = strawberryGram * strawberryPrice;
            //double potatoTotalPrice = potatoGram * potatoPrice;
            //double tomatoTotalPrice = tomatoGram * tomatoPrice;

            //Console.WriteLine("Alınan Ürün: Elma -" + "Birim Fİyat: " + applePrice + " - Gramaj: " + appleGram + " Toplam Tutar: " + appleTotalPrice);
            //Console.WriteLine("Alınan Ürün: Portakal -" + "Birim Fİyat: " + orangePrice + " - Gramaj: " + orangeGram + " Toplam Tutar: " + orangeTotalPrice);
            //Console.WriteLine("Alınan Ürün: Çilek -" + "Birim Fİyat: " + strawberryPrice + " - Gramaj: " + strawberryGram + " Toplam Tutar: " + strawberryTotalPrice);
            //Console.WriteLine("Alınan Ürün: Patates -" + "Birim Fİyat: " + potatoPrice + " - Gramaj: " + potatoGram + " Toplam Tutar: " + potatoTotalPrice);
            //Console.WriteLine("Alınan Ürün: Domates -" + "Birim Fİyat: " + tomatoPrice + " - Gramaj: " + tomatoGram + " Toplam Tutar: " + tomatoTotalPrice);

            //Console.WriteLine(); 
            //Console.WriteLine();

            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;

            //Console.WriteLine("Alışveriş Toplam Tutar: " + shoppingTotalPrice + " TL");

            #endregion

            #region Char Değişkenler

            //char sembol;
            //sembol = 'a';

            //Console.WriteLine(sembol);

            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler

            //Console.WriteLine("***** Csharp Hava Yolları Yolcu Bilgisi *****");
            //Console.WriteLine();

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;

            //Console.Write("Yolcu Adı:");
            //passengerName= Console.ReadLine();

            //Console.Write("Yolcu Soyadı:");
            //passengerSurname= Console.ReadLine();

            //Console.Write("İlçe Bilgisi:");
            //passengerDistrict= Console.ReadLine();

            //Console.Write("Şehir Bilgisi:");
            //passengerCity= Console.ReadLine();

            //Console.Write("Yolcu Yaş:");
            //passengerAge= Console.ReadLine();

            //Console.Write("Yolcu TC Kimlik No:");
            //passengerIdentityNumber= Console.ReadLine();

            //Console.WriteLine();

            //Console.WriteLine("---------------------------------");

            //Console.WriteLine("Yolcu TC Kimlik No: " + passengerIdentityNumber + "- Yolcu Ad Soyad: " + passengerName + " " + passengerSurname + " " + passengerDistrict +  "/" + passengerCity+ " " + passengerAge);


            #endregion

            #region Klavyeden Tam Sayı Girişleri ve Dönüşümler

            //int shoesPrice, computerPrice,chairPrice, tvPrice;
            //shoesPrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //tvPrice = 12000;

            //int shoesCount, computerCount,chairCount,tvCount;

            //Console.Write("Lütfen aldığınız ayakkabı sayısını giriniz:");
            //shoesCount = int.Parse(Console.ReadLine());


            //Console.Write("Lütfen aldığınız bilgisayar sayısını giriniz:");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız sandalye sayısını giriniz:");
            //chairCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız televizyon sayısını giriniz:");
            //tvCount = int.Parse(Console.ReadLine());

            //Console.WriteLine();

            //int totalPrice= shoesPrice*shoesCount+ computerPrice*computerCount+ chairPrice*chairCount+ tvPrice* tvCount;

            //Console.WriteLine("Toplam ödemeniz gereken tutar: " + totalPrice);


            #endregion

            #region Klavyeden Ondaklı Sayı İşlemleri

            //double exam1, exam2, exam3,result;

            //Console.Write("Lütfen 1.sınav notunu giriniz:");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.sınav notunu giriniz:");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3.sınav notunu giriniz:");
            //exam3 = double.Parse(Console.ReadLine());

            //result= (exam1+exam2+ exam3)/3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalamanız:" +result);




            #endregion

            #region Klavyeden Karakter Girişleri

            //char gender;
            //Console.Write("Lütfen cinsiyet seçiniz:");
            //gender =char.Parse(Console.ReadLine());

            //Console.Write("Seçtiğiniz Cinsiyet:" + gender); 

            #endregion



            Console.Read();


        }
    }
}
