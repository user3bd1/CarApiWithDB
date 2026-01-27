namespace CarApiDatabase.Models;
public class CarSpecifications
{
    public int Id {get;set;}
    public string? Engine_type {get;set;}
    public int? Horsepower {get;set;}
    public int? Top_speed_mph {get;set;}
    public int? Fuel_economy_mpg {get;set;}
    public int? Price_usd {get;set;}
}