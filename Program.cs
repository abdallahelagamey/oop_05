#region part01
#region question01
//An interface is a contract that defines methods, properties, events without providing the implementation.
//We use interfaces to achieve loose coupling. Depending on an interface instead of a concrete class allows us to change the implementation without affecting the code that depends on it.
//Three Benefits: 
//Multiple Inheritance
//Polymorphism
//Abstraction
#endregion
#region question02
//a) The Problem:both Greet() methods are merged into one implementation
//b) void IEnglishSpeaker.Greet() => Console.WriteLine("Hello");
//   void IArabicSpeaker.Greet () => Console.WriteLine("Ahlan");
//c)  (IEnglishSpeaker)translator).Greet();
#endregion
#region question03
//Shallow Copy: Copies the object's value-type fields and the references
//Deep Copy: Copies the object's value-type fields and creates new instances of the reference-type fields
//risks:The risk of a shallow copy is that changing a reference-type property in the copy will transformation  the original object
#endregion
#region question04

//Dev - Testing
//QA - Testing
#endregion

#endregion
#region part02
/*
Cinema cinema = new Cinema();
cinema.Open();

VIPTicket vip = new VIPTicket { Id = 2, MovieName = "7dogs", BasePrice = 200, Fee = 50 };
vip.Book();
cinema.AddTicket(vip);

cinema.PrintAllTickets();


Console.WriteLine("--- Clone Test ---");
VIPTicket clonedVip = (VIPTicket)vip.Clone();
clonedVip.MovieName = "fast&ferious";

vip.Print();        
clonedVip.Print();  


Console.WriteLine("--- BookingHelper.PrintAll ---");
BookingHelper.PrintAll(new IPrintable[] { vip, clonedVip });

cinema.Close();


public interface IPrintable
{
    void Print();
}


public interface IBookable
{
    bool IsBooked { get; }
    void Book();
    void Cancel();
}
public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    public int Id { get; set; }
    public string MovieName { get; set; }
    public double BasePrice { get; set; }
    public bool IsBooked { get; private set; }

    public virtual void Book()
    {
        if (IsBooked) throw new Exception("Already booked!");
        IsBooked = true;
    }

    public virtual void Cancel()
    {
        if (!IsBooked) throw new Exception("Not booked!");
        IsBooked = false;
    }

    public abstract void Print();

  
    public abstract object Clone();
}

public class VIPTicket : Ticket
{
    public bool HasLoungeAccess { get; set; }
    public double Fee { get; set; }

    public override void Print() =>
        Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Price: {BasePrice + Fee} | Booked: {(IsBooked ? "Yes" : "No")}");

    public override object Clone()
    {
        
        return new VIPTicket
        {
            Id = this.Id + 2, 
            MovieName = this.MovieName,
            BasePrice = this.BasePrice,
            HasLoungeAccess = this.HasLoungeAccess,
            Fee = this.Fee,
          
        };
    }
}
public static class BookingHelper
{

    public static void PrintAll(IPrintable[] items)
    {
        foreach (var item in items) item.Print();
    }
}

public class Cinema
{
    private List<Ticket> tickets = new List<Ticket>();
    public void Open() => Console.WriteLine("=== Cinema Opened ===");
    public void Close() => Console.WriteLine("=== Cinema Closed ===");
    public void AddTicket(Ticket t) => tickets.Add(t);

    public void PrintAllTickets()
    {
        Console.WriteLine("--- All Tickets ---");
        foreach (var t in tickets) t.Print();
    }
}
*/
#endregion