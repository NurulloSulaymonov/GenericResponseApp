namespace WebApi.Data.Enitites;


    public class Product
    {
        public int Id { get; set; }              // Уникальный идентификатор
        public string Name { get; set; }         // Название продукта
        public decimal Price { get; set; }       // Цена
        public int StockQuantity { get; set; }   // Количество на складе
    }
