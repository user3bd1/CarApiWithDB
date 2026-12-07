using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using CarApiDatabase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;


var builder = WebApplication.CreateBuilder(args);
var ConnectionString = builder.Configuration.GetConnectionString("Carbrands") ?? "Data Source=Carbrands.db";

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSqlite<CarbrandDb>(ConnectionString);

builder.Services.AddSwaggerGen(c=>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Car API",
         Description = "Car brands, models and specifications API",
         Version = "v1"
    });
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI(c =>
   {
      c.SwaggerEndpoint("/swagger/v1/swagger.json", "Car API V1");
   });
}

app.MapGet("/GetCar", async (CarbrandDb db) =>
{
    var cars = await db.Carbrands.Include(b => b.Allcarmodel).ThenInclude(m => m.Carspecifications).ToListAsync();

    return Results.Ok(cars);
});
app.MapGet("/GetCar/{id}",async(CarbrandDb db, int id)=>
{
    var car = await db.Carbrands
        .Include(b => b.Allcarmodel)
        .ThenInclude(m => m.Carspecifications)
        .FirstOrDefaultAsync(b => b.Id == id);

    return car is null ? Results.NotFound() : Results.Ok(car);
});
app.MapPost("/AddCar", async(CarbrandDb db,  Carbrand Carbrand)=>
{
    await db.Carbrands.AddAsync(Carbrand);
    await db.SaveChangesAsync();
    return Results.Created($"/AddCar/{Carbrand.Id}",Carbrand);
});

app.MapPost("/AddModel/{id}", async(CarbrandDb db,int id,  Carmodel carmodel)=>
{
    var Carbrand1 = await db.Carbrands.Include(x=> x.Allcarmodel).ThenInclude(x=>x.Carspecifications).FirstOrDefaultAsync(x=>x.Id == id);
    if (Carbrand1 is null) return Results.NotFound();

    Carbrand1.Allcarmodel.Add(carmodel);
    await db.SaveChangesAsync();
    return Results.Created($"/AddCar/{carmodel.Id}",carmodel);
});

app.MapPut("/UpdateModel/{id}/{idmodel}", async(CarbrandDb db, Carmodel car, int id, int idmodel)=>
{
    
var getbrand = await db.Carbrands
        .Include(b => b.Allcarmodel)
            .ThenInclude(m => m.Carspecifications)
        .FirstOrDefaultAsync(b => b.Id == id);
 if(getbrand is null)
    {
        return Results.NotFound("brand not found");
    }

    var getmodel = getbrand.Allcarmodel?.FirstOrDefault(p=> p.Id == idmodel);

    if(getmodel is null)
    {
        return Results.NotFound("model not found");
    }


    getmodel.Model = car.Model;
    getmodel.Image = car.Image;

    var getspec = getmodel.Carspecifications?.FirstOrDefault();

    if(getspec is null)
    {
        return Results.NotFound();
    }

    getspec.Engine_type = car.Carspecifications?[0].Engine_type;
    getspec.Horsepower = car.Carspecifications?[0].Horsepower;
    getspec.Top_speed_mph = car.Carspecifications?[0].Top_speed_mph;
    getspec.Fuel_economy_mpg = car.Carspecifications?[0].Fuel_economy_mpg;
    getspec.Price_usd = car.Carspecifications?[0].Price_usd;

    await db.SaveChangesAsync();
    return Results.Ok();
    
});


app.MapDelete("/DeleteModel/{id}/{idmodel}", async(CarbrandDb db, int id,int idmodel)=>
{
    
var getbrand = await db.Carbrands
        .Include(b => b.Allcarmodel)
            .ThenInclude(m => m.Carspecifications)
        .FirstOrDefaultAsync(b => b.Id == id);
 if(getbrand is null)
    {
        return Results.NotFound();
    }

     var getmodel = getbrand.Allcarmodel?.FirstOrDefault(p=> p.Id == idmodel);


    if(getmodel is null)
    {
        return Results.NotFound();
    }

    getbrand.Allcarmodel?.Remove(getmodel);
    await db.SaveChangesAsync();
    return Results.Ok(getmodel);

});

app.Run();
