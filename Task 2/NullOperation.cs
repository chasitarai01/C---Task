namespace Task_2;

public class NullOperation
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
       
            string username = null;

            Console.WriteLine(username == null ? "Username is not available" : username);

            Console.WriteLine(username ?? "Username is not available (checked using ??)");

            username ??= "DefaultUser";
            Console.WriteLine("Updated Username: " + username);
        }
    }
}