using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoServisSatis.Entities
{
    public class Musteri:IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Araç ")]
        public int AracId { get; set; }
        [StringLength(50)]
        [Display(Name = "Adı"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string Adi { get; set; }
        [StringLength(50)]
        [Display(Name = "Soyadi"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string Soyadi { get; set; }
        [StringLength(11)]
        [Display(Name = "T.C.Numarası"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string? TcNo { get; set; }
        [Display(Name = "Email")]
        public string Email { get; set; }
        [StringLength(500)]
        public string? Adres { get; set; }
        [StringLength(15)]
        public string? Telefon { get; set; }

        [Display(Name = "Notlar ")]
        public string Notlar { get; set; }
        public Arac? Arac { get; set; }


    }
}
