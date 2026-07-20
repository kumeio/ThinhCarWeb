namespace ThinhCarWeb.Models
{
    public class UsedCarImage
    {
        public int Id { get; set; }

        public int UsedCarListingId { get; set; }
        public UsedCarListing? UsedCarListing { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public int SortOrder { get; set; } = 0;
    }
}
