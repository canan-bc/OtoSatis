

using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace OtoServisSatis.Entities
{
    public class Arac:IEntity
    {
        public int Id { get; set; }
        [StringLength(50)]
        [Display(Name = "Marka Adı"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string MarkaId { get; set; }
        [StringLength(50), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string Renk{ get; set; }
        public decimal Fiyati { get; set; }
        [StringLength(50), Required(ErrorMessage = "{0}Boş Bırakılamaz")] // BOYUTU
        public string Modeli { get; set; }
        [StringLength(50), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        [Display(Name = "Kasa Tipi mı")]
        public string KasaTipi { get; set; }
        [Display(Name = "Model yılı")]
        public int ModelYili { get; set; }
        [Display(Name = "Satışta mı")]

        public bool SatistaMi { get; set; }
       [ Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public int Notlar { get; set; }
        public Marka? Marka { get; set; }



    }
}
