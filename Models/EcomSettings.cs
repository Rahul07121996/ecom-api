namespace EcomAPI.Models
{
    public class EcomSettings
    {
        public const string SectionName = "EcomSettings1";
        public string StoreName { get; set; } = "My Ecom Store";
        public int MaxProductsPerPage { get; set; } = 20;
        public bool EnableNewCheckout { get; set; } = false;
    }
}
