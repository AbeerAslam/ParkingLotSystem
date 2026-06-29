namespace ParkingLotSystem.Models; 
public class HandicappedSpot:ParkingSpot{
    public override bool CanFit(Vehicle vehicle)=>vehicle is Motorcycle or Car;
    }
