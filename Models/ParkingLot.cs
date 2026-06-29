namespace ParkingLotSystem.Models;
public class ParkingLot{
    public int Id{get;set;}
    public string Name{get;set;}=string.Empty;
    public List<Floor> Floors{get;set;}=new();
}
