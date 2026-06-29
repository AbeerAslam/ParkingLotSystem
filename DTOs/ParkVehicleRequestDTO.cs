using System.ComponentModel.DataAnnotations;
namespace ParkingLotSystem.DTOs;
public class ParkVehicleRequestDTO{
    [Required]
    public string LicensePlate{get;set;}=string.Empty; 
    [Required]
    public string VehicleType{get;set;}=string.Empty; 
    [Required]
    public string FeeType{get;set;}=string.Empty;
}
