using ParkingLotSystem.Services.Interfaces;
namespace ParkingLotSystem.Services.FeeStrategies;
public class HourlyFeeStrategy:IFeeStrategy{
    public string Name=>"Hourly"; 
    public decimal CalculateFee(DateTime e,DateTime x){
        var h=Math.Ceiling((x-e).TotalHours);
        if(h<1)h=1;
        return (decimal)h*50;
    }
}
