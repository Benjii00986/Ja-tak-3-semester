namespace JaTak.WebApi.DTOs
{
    /// <summary>
    /// Represents the result of an image upload, containing the saved file name.
    /// </summary>
    public class ImageUploadDto
    {
        public string FileName { get; set; } = string.Empty;
    }
}