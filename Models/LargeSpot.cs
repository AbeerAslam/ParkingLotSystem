namespace ParkingLotSystem.Models; 
public class LargeSpot:ParkingSpot{
    public override bool CanFit(Vehicle vehicle)=>vehicle is Motorcycle or Car or Truck;
    }
