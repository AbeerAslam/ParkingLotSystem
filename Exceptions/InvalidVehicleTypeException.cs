namespace ParkingLotSystem.Exceptions; 
public class InvalidVehicleTypeException:Exception{
    public InvalidVehicleTypeException(string t):base($"Invalid vehicle type: {t}. Allowed values are Motorcycle, Car, Truck.")
    {}
    }
