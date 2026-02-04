using Inheritance;

class Program
{
    static void Main()
    {
        Manager mgr = new Manager();

        mgr.Id = 101;              
        mgr.Name = "Aravind";     

        mgr.Work();               
        mgr.Manage();         
    }
}

