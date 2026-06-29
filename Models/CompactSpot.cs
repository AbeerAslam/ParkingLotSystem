namespace ParkingLotSystem.Models; 
public class CompactSpot:ParkingSpot{
    public override bool CanFit(Vehicle vehicle)=>vehicle is Motorcycle or Car;
    }
