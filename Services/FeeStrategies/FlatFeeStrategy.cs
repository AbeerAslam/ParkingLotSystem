using ParkingLotSystem.Services.Interfaces;
namespace ParkingLotSystem.Services.FeeStrategies;
public class FlatFeeStrategy:IFeeStrategy{
    public string Name=>"Flat"; 
    public decimal CalculateFee(DateTime e,DateTime x)=>200;
}
