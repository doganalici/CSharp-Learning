using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public abstract class Arac
    {
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        protected decimal Kilometre { get; set; }

        public Arac(int id, string marka, string model)
        {
            Id = id;
            Marka = marka;
            Model = model;
        }
        public virtual void BilgiGoster()
        {
            Console.WriteLine($"Araç Bilgileri: Id: {Id}, Marka: {Marka}, Model: {Model}, Kilometre: {Kilometre}");
        }

        public void KilometreArtir(int mesafe)
        {
            if (mesafe > 0)
            {
                Kilometre += mesafe;
            }
            else
            {
                Console.WriteLine("Mesafe pozitif bir değer olmalıdır.");
            }
        }
        public abstract void YakitTuruGoster();
    }
}
