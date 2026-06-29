using ParkingLotSystem.Services.Interfaces;
namespace ParkingLotSystem.Services.FeeStrategies;
public class DailyFeeStrategy:IFeeStrategy{
    public string Name=>"Daily"; 
    public decimal CalculateFee(DateTime e,DateTime x)
    {
        var d=Math.Ceiling((x-e).TotalDays);
     if(d<1)d=1; return (decimal)d*500;
    }
}
