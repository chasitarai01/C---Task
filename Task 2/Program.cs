// See https://aka.ms/new-console-template for more information
using System;

public class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;

        // Using ternary operator
        Console.WriteLine(username == null ? "Username is not available" : username);

        // Using null-coalescing operator
        Console.WriteLine(username ?? "Username is not available");

        // Using null-coalescing assignment operator
        username ??= "GuestUser";
        Console.WriteLine(username);
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        // Step 6: Call the PerformNullChecks method
        NullOperations obj = new NullOperations();
        obj.PerformNullChecks();
    }
}

