

using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace OtoServisSatis.Entities
{
    public class Arac:IEntity
    {
        public int Id { get; set; }
        public string Markaıd { get; set; }
        [StringLength(50)]
        public string Renk{ get; set; }
        public decimal Fiyati { get; set; }
        [StringLength(50)] // BOYUTU
        public string Modeli { get; set; }
        [StringLength(50)]
        public string KasaTipi { get; set; }
        public int ModelYili { get; set; }
        public bool SatistaMi { get; set; }
        public int Notlar { get; set; }
        public Marka? Marka { get; set; }



    }
}
