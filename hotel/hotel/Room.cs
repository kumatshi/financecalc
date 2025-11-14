public abstract class Room
{
    public int RoomId { get; set; }
    public decimal Price { get; set; }
    public RoomStatus Status { get; set; }

    
    public virtual string GetRoomType()
    {
        
        return "Unknown";
    }
}
public class Guest
{
    public int GuestId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public int? RoomId { get; set; }
    public Room Room { get; set; }
}

public class Reservation
{
    public int ReservationId { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public Guest Guest { get; set; }
    public Room Room { get; set; }
}

public class StandardRoom : Room
{
    public override string GetRoomType() => "Standard";
}

public class DeluxeRoom : Room
{
    public override string GetRoomType() => "Deluxe";
}

public class Suite : Room
{
    public override string GetRoomType() => "Suite";
}