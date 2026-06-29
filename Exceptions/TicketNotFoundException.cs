namespace ParkingLotSystem.Exceptions; 
public class TicketNotFoundException:Exception{
    public TicketNotFoundException(int id):base($"Ticket with Id {id} was not found.")
    {}
    }
