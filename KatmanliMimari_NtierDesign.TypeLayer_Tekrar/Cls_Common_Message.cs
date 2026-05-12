using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NtierDesign.TypeLayer_Tekrar
{
    public class Cls_Common_Message
    {

        public static string Dont_Choose_From_List = "LİSTEDEN SEÇİM YAPMADINIZ...";

        public static string Info = "İ Akademi A.Ş - Telefon No:+90 232 547 45 26";

      
        public static string CRUD_Message(string TableName, bool SuccessOrFailure, string CRUD)
        {
            //save=insert
            //update=güncelleme
            //delete=silme
            //hata parametre
            string message = " ";

            if (SuccessOrFailure == true)
            {
                //başarılı mesajlar buraya gelecek
                

                if (CRUD == "insert")
                {
                    message = TableName + " Tablosuna Başarıyla Kaydedildi.";
                }
                else if (CRUD == "update")
                {
                    message = TableName + " Tablosunda Güncellendi.";
                }
                else if (CRUD == "delete")
                {
                    message = TableName + " Tablosundan Başarıyla Silindi";
                }
                else
                {
                    message = TableName + " " + CRUD + " Yanlış Parametre";
                }
            }
            else
            {
                //başarısız olanlar da buraya gelsin


                if (CRUD == "insert")
                {
                    message = TableName + " Tablosuna Kaydedilemedi. HATA";
                }
                else if (CRUD == "update")
                {
                    message = TableName + " Tablosunda Güncellenemedi. HATA";
                }
                else if (CRUD == "delete")
                {
                    message = TableName + " Tablosundan Silinemedi";
                }
                else
                {
                    message = TableName + " " + CRUD + "Yanlış Parametre";
                }
            }

            return message.ToUpper();
        }


        //FORMLARIN ADINI YAKALAYACAĞIMIZ metod yazalım.
        public static string Find_Formname(string TableName)
        {
            string find = "";                             //Sonucu tutacağımız boş bir find oluşturuyoruz.

            for (int i = 0; i < TableName.Length; i++)              //Tablo isminin her harfini tek tek geziyoruz.
            {
                find += TableName[i];     //Sıradaki harfi kutuya ekliyoruz.

                if (TableName[i] == ' ')                //Eğer boşluk karakterine rastlarsak...
                {
                    break;                  //Döngüden çık (çünkü kelime bitti).
                }
            }
            return find;
        }
    }
}
    