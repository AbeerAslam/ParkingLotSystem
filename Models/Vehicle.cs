namespace ParkingLotSystem.Models;
public abstract class Vehicle{
    public int Id{get;set;}
    public string LicensePlate{get;set;}=string.Empty;
    public List<ParkingTicket> Tickets{get;set;}=new();
}
