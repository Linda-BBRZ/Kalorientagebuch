namespace Kalorientagebuch.Interfaces
{
    public interface IImageService
    {
        //public byte[] ResizeUserPicture(MemoryStream memoryStream);
        public byte[]? ResizeUserPicture(IFormFile pictureFile);
    }
}
