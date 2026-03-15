using System;
using System.Collections.Generic;

namespace TP_Mod4_103022400108
{
    public class KodePos
    {
        private static readonly Dictionary<string, string> tabelKodePos = new Dictionary<string, string>
        {
            {"Batununggal", "40266"}, {"Kujangsari", "40287"}, {"Mengger", "40267"},
            {"Wates", "40256"}, {"Cijaura", "40287"}, {"Jatisari", "40286"},
            {"Margasari", "40286"}, {"Sekejati", "40286"}, {"Kebonwaru", "40272"}, {"Maleer", "40274"}
        };

        public string getKodePos(string kelurahan)
        {
            return tabelKodePos.ContainsKey(kelurahan) ? tabelKodePos[kelurahan] : "Tidak ditemukan";
        }

        
        static void Main(string[] args)
        {
           
            Console.WriteLine("--- Output Kode Pos ---");
            KodePos kpos = new KodePos();
            string kel = "Batununggal";
            Console.WriteLine($"Kelurahan {kel}: {kpos.getKodePos(kel)}");
            Console.WriteLine();

           
            Console.WriteLine("--- Output Perubahan State Pintu ---");
            DoorMachine pintu = new DoorMachine(); 
            pintu.PerubahanState("BukaPintu");   
            pintu.PerubahanState("KunciPintu");  

            Console.WriteLine("\nTekan sembarang tombol untuk keluar...");
            Console.ReadKey();
        }
    }
}