namespace ParkingLotSystem.Exceptions; 
public class InvalidFeeTypeException:Exception{
    public InvalidFeeTypeException(string t):base($"Invalid fee type: {t}. Allowed values are Hourly, Daily, Flat.")
    {}
    }
