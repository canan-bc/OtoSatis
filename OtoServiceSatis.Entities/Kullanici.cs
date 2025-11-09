using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OtoServisSatis.Entities
{
    public class Kullanici:IEntity
    {
        public int Id { get; set; }
        [StringLength(50)]
        [Display(Name = "Ad"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string Adi { get; set; }
        [StringLength(50), Display(Name = "Soyad"),  Required(ErrorMessage ="{0}Boş Bırakılamaz")]

        public string Soyadi { get; set; }
        [StringLength(50), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string Email { get; set; }
        [StringLength(30)]
        public string Telefon { get; set; }
        [StringLength(50),  Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        [Display(Name = "Kullanıcı Adı"), ScaffoldColumn(false)]
        public string KullaniciAdi { get; set; }
  
        [ Display(Name = "Soyad"), StringLength(50), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string Sifre { get; set; }
        public bool AktifMi { get; set; }
        [Display(Name ="Ekleme Tarihi"),ScaffoldColumn(false)]
        public DateTime? EklemeTarihi { get; set; }=DateTime.Now;
        [ Display(Name = "Kullanıcı Rolü"),Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public int RolId { get; set; }
        [Display(Name = "Kullanıcı Rolü")]
        public Rol? Rol { get; set; } 






    }
}
