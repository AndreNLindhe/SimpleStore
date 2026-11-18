namespace SimpleStore.Models
{
    public class DataBase
    {
        public List<Item> ItemTable { get; set; } = new();

        public DataBase() //Metod som körs när objektet skapas
        {
            ItemTable.AddRange(
                new Item()
                {
                    Id = 1,
                    ItemDesc = "Lotem ipsum dolor sit amet cositador reksanum",
                    Category = "Electronics",
                    ImgSrc = "/imgs/toffla.png",
                    ItemName = "Radio",
                    Price = 450
                },
                new Item()
                {
                    Id = 2,
                    ItemDesc = "Lotem ipsum dolor sit amet cositador reksanum",
                    Category = "Electronics",
                    ImgSrc = "/imgs/toffla.png",
                    ItemName = "Popcorn Maker",
                    Price = 300
                },
                new Item()
                {
                    Id = 3,
                    ItemDesc = "Lotem ipsum dolor sit amet cositador reksanum",
                    Category = "Bath",
                    ImgSrc = "/imgs/toffla.png",
                    ItemName = "Shampoo",
                    Price = 30
                },
                new Item()
                {
                    Id = 4,
                    ItemDesc = "Lotem ipsum dolor sit amet cositador reksanum",
                    Category = "Bath",
                    ImgSrc = "/imgs/toffla.png",
                    ItemName = "Hair Balm",
                    Price = 30
                },
                new Item()
                {
                    Id = 5,
                    ItemDesc = "Lotem ipsum dolor sit amet cositador reksanum",
                    Category = "Personal",
                    ImgSrc = "/imgs/toffla.png",
                    ItemName = "Hair Dryer",
                    Price = 900
                });
        }
    }
}