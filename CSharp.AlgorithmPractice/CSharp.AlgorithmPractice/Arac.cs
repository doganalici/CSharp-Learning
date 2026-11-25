using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class Arac
    {
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }

        public Arac(int id, string marka, string model)
        {
            Id = id;
            Marka = marka;
            Model = model;
        }
        public void BilgiGoster()
        {
            Console.WriteLine($"Araç Bilgileri: Id: {Id}, Marka: {Marka}, Model: {Model}");
        }
    }
}
