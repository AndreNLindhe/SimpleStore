namespace SimpleStore.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string ItemName { get; set; }
        public string ItemDesc { get; set; }
        public string ImgSrc { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
    }
}