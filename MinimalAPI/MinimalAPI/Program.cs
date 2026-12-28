using Microsoft.EntityFrameworkCore;
using MinimalAPI.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddValidation();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.CreateMap<Catergores, CategoriesDTO>().ReverseMap();
});
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapOpenApi();

app.MapScalarApiReference();
app.UseHttpsRedirection();
app.MapGet(
    "/categories",
    async (AppDbContext db) =>
    {
        var categories = await db.Catergores.AsNoTracking().ToListAsync();
        return Results.Ok(categories);
    }
);
app.MapGet(
    "/categories/{id:int}",
    async (AppDbContext db, int id) =>
    {
        var categories = await db.Catergores.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return categories is null ? Results.NotFound() : Results.Ok(categories);
    }
);
app.MapPost(
        "/categories",
        async (AppDbContext db, CategoriesDTO categoriesDTO) =>
        {
            var catergores = new Catergores
            {
                Name = categoriesDTO.Name,
                CreatedAt = DateTime.UtcNow,
            };
            db.Catergores.Add(catergores);
            await db.SaveChangesAsync();
            var returnDTO = new CategoriesDTO { Name = catergores.Name };
            return Results.Created($"/categories/{catergores.Id}", returnDTO);
        }
    )
    .WithName("CreateCategory")
    .Accepts<CategoriesDTO>("application/json")
    .Produces<CategoriesDTO>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest);
app.Run();
