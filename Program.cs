using coffeeshop.Data;
using CoffeeShop.Models.Services;
using CoffeeShop.Models.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<CoffeeshopDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CoffeeShopDbContextConnection"),
        sqlOptions =>
        {
            
            sqlOptions.EnableRetryOnFailure();
        }
    )
);


builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); 

app.UseRouting();

app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Shop}/{id?}");

app.Run();