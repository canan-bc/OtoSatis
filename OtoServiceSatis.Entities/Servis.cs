


using System.ComponentModel.DataAnnotations;

namespace OtoServisSatis.Entities
{
    public class Servis: IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Serviş Geliş Tarihi"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public DateTime ServisGelisTarihi { get; set; }
        [Display(Name = "Araç Sorunu"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string AracSorunu { get; set; }
        [Display(Name = "Servis Ücreti")]
        public decimal ServisUcreti{ get; set; }
        [Display(Name = "Servis Çıkış Tarihi")]
        public DateTime ServisCikisTarihi { get; set; }
        [Display(Name = "Yapılan İşlemler")]
        public string YapilanIslemler  { get; set; }
        [Display(Name = "Garanti Kapsamında mı")]
        public bool GarantiKapsamındaMi { get; set; }
        [StringLength(15)]
        [Display(Name = "Araç Plaka"), Required(ErrorMessage = "{0}Boş Bırakılamaz")]
        public string AracPlaka { get; set; }
        [StringLength(15)]
       
        public string Marka { get; set; }
        [StringLength(50)]
        [Display(Name = "Model")]
        public string? Model { get; set; }
        [StringLength(50)]
        [Display(Name = "Kasa Tipi")]
        public string? KasaTipi { get; set; }
        [StringLength(50)]
        [Display(Name = "Sase NO")]
        public string? SaseNo { get; set; }
        public string? Notlar { get; set; }    


    }
}
