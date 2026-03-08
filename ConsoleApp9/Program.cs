using System.Numerics;

namespace ConsoleApp9
{
    #region p2

    class Ticket
    {
        public int TicketId { get; set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public decimal PriceAfterTax
        {
            get { return Price * 1.14m; }
        }

        public Ticket(int id, string movie)
        {
            TicketId = id;
            MovieName = movie;
        }

        // Method Overloading
        public void SetPrice(decimal price)
        {
            Price = price;
            Console.WriteLine($"Setting price directly: {price}");
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            Console.WriteLine($"Setting price with multiplier: {basePrice} x {multiplier} = {Price}");
        }

        // Polymorphism
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }
    }

    class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(int id, string movie, string seat)
            : base(id, movie)
        {
            SeatNumber = seat;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"   Seat: {SeatNumber}");
        }
    }

    class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public VIPTicket(int id, string movie, bool lounge, decimal fee)
            : base(id, movie)
        {
            LoungeAccess = lounge;
            ServiceFee = fee;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"   Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
        }
    }

    class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(int id, string movie, bool is3d)
            : base(id, movie)
        {
            Is3D = is3d;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"   IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
    }

    class Cinema
    {
        Ticket[] tickets = new Ticket[10];
        int count = 0;

        public void Open()
        {
            Console.WriteLine("========= Cinema Opened =========");
            Console.WriteLine("Projector started.\n");
        }

        public void Close()
        {
            Console.WriteLine("\n========= Cinema Closed =========");
            Console.WriteLine("Projector stopped.");
        }

        public void AddTicket(Ticket t)
        {
            tickets[count++] = t;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("========= All Tickets =========");

            for (int i = 0; i < count; i++)
            {
                tickets[i].PrintTicket();
            }
        }

        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========= Process Single Ticket =========");
            t.PrintTicket();
        }
    }

    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            /*
             * Static Binding
            بيتم تحديد الميثود التي سيتم استدعاؤها وقت الـ Compile Time.

            يعني المترجم(compiler) يعرف الميثود قبل ما البرنامج يشتغل.

               غالبًا بيحصل  مع

            Method Overloading

            static methods

            private methods

            final / sealed methods


            Dynamic Binding:
            يتم تحديد الميثود وقت تشغيل البرنامج (Run Time).

            يحدث مع:

            Method Overriding

             polymorphism

             استخدام virtual / override

 

            */
            #endregion
            #region q2
            /*
             * method overloading:
             * نفس اسم الميثود لكن Parameters مختلفة
             * Method Overriding:
             * إعادة تعريف ميثود موجودة في الكلاس parent
             * 
             * 
            */
            #endregion
            #region q3
            /*
             * virtual:
             * تستخدم فيParent Class
             * تعني أن الميثود يمكن إعادة تعريفها في الكلاس الابن
             * override:
             * تستخدم فيChild Class
             * تعني أننا نغير تنفيذ الميثود الموجودة في الأب
             * 
             * */
            #endregion
            #region p2

            Cinema cinema = new Cinema();
            cinema.Open();

            Console.WriteLine("========= SetPrice Test =========");

            StandardTicket t1 = new StandardTicket(1, "Inception", "A-5");
            VIPTicket t2 = new VIPTicket(2, "Avengers", true, 50);
            IMAXTicket t3 = new IMAXTicket(3, "Dune", false);

            t1.SetPrice(150);
            t2.SetPrice(100, 1.5m);

            t3.SetPrice(180);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            Console.WriteLine();
            cinema.PrintAllTickets();

            Cinema.ProcessTicket(t2);

            cinema.Close();
            #endregion
        }
    }
}
