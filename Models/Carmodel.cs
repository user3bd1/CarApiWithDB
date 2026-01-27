namespace CarApiDatabase.Models;
public class Carmodel
{
     public int Id {get;set;}
     public string? Model {get;set;}
     public List<CarSpecifications> Carspecifications {get;set;} = new();
     public string? Image {get;set;}
      
}