using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

public sealed class DalyMenuService
{
    private readonly DalyOrderRepository _repository;
    public DalyMenuService(DalyOrderRepository repository) => _repository = repository;

    public List<DalyBakeryProduct> GetAvailableProducts(DateOnly date) => _repository.LoadProducts()
        .Where(p => p.IsActive && p.IsInSeason(date)).OrderBy(p => p.Category).ThenBy(p => p.Name).ToList();

    public List<DalyBakeryProduct> GetCategory(string category, DateOnly date) => GetAvailableProducts(date)
        .Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();

    public void SaveMenu(List<DalyBakeryProduct> products) => _repository.SaveProducts(products);

    public static List<DalyBakeryProduct> CreateSeedMenu()
    {
        static DalyBakeryProduct P(string name, string category, decimal price, string description, bool cookieMuffin=false, bool pie=false, bool cake=false) =>
            new() { Name=name, Category=category, Price=price, Description=description, IsCookieOrMuffin=cookieMuffin, IsPie=pie, IsCake=cake };
        var menu = new List<DalyBakeryProduct>
        {
            P("Sourdough loaf","Breads",7.50m,"Crusty artisan sourdough."),
            P("Pumpkin bread loaf","Breads",8.50m,"Spiced seasonal-style quick bread."),
            P("Cinnamon swirl loaf","Breads",8.00m,"Soft loaf with cinnamon swirl."),
            P("Chocolate chip cookie","Cookies",2.25m,"Classic cookie with chocolate chips.",true),
            P("Oatmeal raisin cookie","Cookies",2.00m,"Oats, raisins, and warm spice.",true),
            P("Sugar cookie","Cookies",1.75m,"Buttery sugar cookie.",true),
            P("Blueberry muffin","Muffins",3.00m,"Muffin with blueberries.",true),
            P("Banana nut muffin","Muffins",3.00m,"Banana muffin with walnuts.",true),
            P("Lemon poppy seed muffin","Muffins",3.00m,"Bright lemon and poppy seed.",true),
            P("Cinnamon roll","Pastries",3.75m,"Soft roll with cinnamon sugar."),
            P("Apple pie 9 inch","Pies",22.00m,"Apple filling in a flaky crust.",false,true),
            P("Pecan pie 9 inch","Pies",24.00m,"Classic pecan pie.",false,true),
            P("Vanilla celebration cake","Cakes",38.00m,"Vanilla cake with buttercream.",false,false,true),
            P("Custom decorated cake","Cakes",45.00m,"Cake with customer decoration request.",false,false,true),
            P("Honey butter jar","Extras",5.00m,"Small jar of honey butter."),
            P("Brownie","Bars",3.25m,"Fudgy chocolate brownie."),
            new DalyBakeryProduct { Name="Sweet potato pie 9 inch", Category="Pies", Price=21.00m, Description="Sweet potato pie with a flaky crust.", IsPie=true, SeasonStart=new DateOnly(2000,11,1), SeasonEnd=new DateOnly(2000,12,31) }
        };
        return menu;
    }
}
