namespace ParkingLotSystem.Models;
public class Floor{
    public int Id{get;set;} 
    public int FloorNumber{get;set;} 
    public int ParkingLotId{get;set;} 
    public ParkingLot ParkingLot{get;set;}=null!; 
    public List<ParkingSpot> Spots{get;set;}=new();
    }
