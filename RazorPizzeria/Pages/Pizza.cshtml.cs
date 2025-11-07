using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPizzeria.Models;

namespace RazorPizzeria.Pages
{
    public class PizzaModel : PageModel
    {
        public List<PizzasModel> fakePizzaDB = new List<PizzasModel>()
        {
            new PizzasModel(){ImageTitle="Bolognese", Name="Margarita", BasePrice=5, TomatoSauce=true, Cheese=true, FinalPrice=8},
            new PizzasModel(){ImageTitle="Hawaiian", Name="Hawaiian", BasePrice=6, TomatoSauce=true, Cheese=true, FinalPrice=8, Pineapple=true },
            new PizzasModel(){ImageTitle="Carbonara", Name="Veggie", BasePrice=7, TomatoSauce=true, Cheese=true, FinalPrice=9, Peperoni=true },
            new PizzasModel(){ImageTitle="MeatFeast", Name="BBQ Chicken", BasePrice=8, TomatoSauce=true, Cheese=true, FinalPrice=10  },
            new PizzasModel(){ImageTitle="Seafood", Name="Meat Feast", BasePrice=9, TomatoSauce=true, Cheese=true, FinalPrice=12},
            new PizzasModel(){ImageTitle="Vegetarian", Name="Volcano", BasePrice=10, TomatoSauce=true, Cheese=true, FinalPrice=13, Ham = true, Beef=true}
        };
        public void OnGet()
        {

        }
    }
}
