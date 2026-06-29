using ParkingLotSystem.DTOs;
namespace ParkingLotSystem.Services.Interfaces;
public interface IParkingService{
    Task<ParkingTicketResponseDTO> ParkAsync(ParkVehicleRequestDTO dto); 
    Task<ExitVehicleResponseDTO> ExitAsync(int ticketId); 
    Task<List<ActiveVehicleResponseDTO>> GetActiveVehiclesAsync(); 
    Task<ParkingTicketResponseDTO> GetTicketByIdAsync(int ticketId);
    }
