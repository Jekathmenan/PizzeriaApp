using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPizzeria.Models;

namespace RazorPizzeria.Pages.Forms
{
    public class CustomPizzaModel : PageModel
    {
        [BindProperty]
        public PizzasModel Pizza { get; set; }
        public float PizzaPrice { get; set; }
        public void OnGet()
        {
            Pizza = new PizzasModel();
        }

        public IActionResult OnPost()
        {
            PizzaPrice = Pizza.BasePrice;

            PizzaPrice += Pizza.Ingredients
                         .Where(i => i.IsSelected)
                         .Sum(i => i.Price);

            return RedirectToPage("/Checkout/Checkout", new { Pizza.Name, PizzaPrice });
        }
    }
}
