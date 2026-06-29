namespace ParkingLotSystem.Services.Interfaces;
public interface IFeeStrategy{
    string Name{get;}
     decimal CalculateFee(DateTime entryTime,DateTime exitTime);
     }

