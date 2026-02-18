using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var app = builder.Build();

var products = new List<Product>
{
	new Product
	{
		Id = 1,
		Name = "Laptop",
		Price = 1200.50,
		Stock = 25,
		Category = new Category { Id = 101, Name = "Electronics" }
	},
	new Product
	{
		Id = 2,
		Name = "Headphones",
		Price = 50.00,
		Stock = 100,
		Category = new Category { Id = 102, Name = "Accessories" }
	}
};

app.MapGet("/api/products", () =>
{
	// Return products without category info for legacy endpoint
	return products.Select(p => new {
		p.Id,
		p.Name,
		p.Price,
		p.Stock
	});
});

app.MapGet("/api/productlist", () => products);

public class Product
{
	public int Id { get; set; }
	public string? Name { get; set; }
	public double Price { get; set; }
	public int Stock { get; set; }
	public Category? Category { get; set; }
}

public class Category
{
	public int Id { get; set; }
	public string? Name { get; set; }
}

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
