using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yazma_okuma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Dosya oluşturuluyor ve içine yazılıyor");

                StreamWriter sw = new StreamWriter("D:\\Sample.txt");
                sw.WriteLine("Hello World!");
                sw.WriteLine("From the StreamWriter class");
                sw.Close(); 

                Console.WriteLine("Yazma işlemi  tamamlandı.\n");

                StreamReader sr = new StreamReader("D:\\Sample.txt");

                string satir = sr.ReadLine(); 
                while (satir != null)
                {
                    Console.WriteLine(satir); 
                    satir = sr.ReadLine();    
                }

                sr.Close(); 
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA : {0} ", ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
