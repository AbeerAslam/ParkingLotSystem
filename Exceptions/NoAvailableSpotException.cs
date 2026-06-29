namespace ParkingLotSystem.Exceptions; 
public class NoAvailableSpotException:Exception{
    public NoAvailableSpotException():base("No available parking spot was found for this vehicle.")
    {}
    }
