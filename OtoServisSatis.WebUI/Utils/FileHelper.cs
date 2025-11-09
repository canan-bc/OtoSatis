
namespace OtoServisSatis.WebUI.Utils
{
    public class FileHelper
    {
        public static async Task<string> FileLoderAsync(IFormFile formFile,string filePath="/Img/")
            //formfile kontrol mekanizması
        {

            var fileName = "";
            if (formFile !=null && formFile.Length >0)
            {

                fileName=formFile.FileName;
                string directory =Directory.GetCurrentDirectory()+"/wwwroot/"+filePath+fileName;

                using var stream = new FileStream(directory, FileMode.Create); //dosya yazma okuma işlemi
                await formFile.CopyToAsync(stream); 
                // hem editte hemde create de kullanacağız
                
                //sadece resim dosyası kabul etmiyor 
                //genel dosya yaspısı üzerinde çalışıyoruz
                //tekrar et
            }

            return (fileName);
        }

        internal static async Task<string> FileLoderAsync(object resim1, string v)
        {
            throw new NotImplementedException();
        }
    }
}
