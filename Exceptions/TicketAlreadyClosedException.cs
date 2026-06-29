namespace ParkingLotSystem.Exceptions; 
public class TicketAlreadyClosedException:Exception{
    public TicketAlreadyClosedException(int id):base($"Ticket with Id {id} is already closed.")
    {}
    }
