namespace ParkingLotSystem.Models;
public abstract class ParkingSpot{
    public int Id{get;set;}
    public int SpotNumber{get;set;}
    public bool IsOccupied{get;private set;}
    public int FloorId{get;set;}
    public Floor Floor{get;set;}=null!;
    public abstract bool CanFit(Vehicle vehicle);
    public void Occupy(){
        if(IsOccupied)
            throw new InvalidOperationException("Spot is already occupied.");
        IsOccupied=true;
    }
    public void Free(){
        if(!IsOccupied)
            throw new InvalidOperationException("Spot is already free.");
        IsOccupied=false;
    }
}
