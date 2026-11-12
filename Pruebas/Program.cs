using TicketLibrary;

Console.WriteLine("Probando EFCore desde consola");

var db = new SQLiteDBContext();
db.Database.EnsureCreated();
db.SaveChanges();