namespace RazorPizzeria.Models
{
    public class PizzasModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageTitle { get; set; }
        public float BasePrice { get; set; } = 2;
        public List<Ingredient> Ingredients { get; set; } 
        public bool TomatoSauce { get; set; }
        public bool Cheese { get; set; }
        public bool Peperoni { get; set; }
        public bool Mushroom { get; set; }
        public bool Tuna { get; set; }
        public bool Pineapple { get; set; }
        public bool Ham { get; set; }
        public bool Beef { get; set; }
        public float FinalPrice { get; set; }
    }
}
