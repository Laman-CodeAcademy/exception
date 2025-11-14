namespace ConsoleApp7
{
    internal class Program
    {
        public delegate int Calculate(int x, int y);
        static void Main(string[] args)
        {
            Console.WriteLine("username yazin");
            string username = Console.ReadLine();
            Console.WriteLine("parol yazin");
            string password = Console.ReadLine();


            try
            {
                User user = new User(username, password);
                //Console.WriteLine(user.Username);
                //Console.WriteLine(user.Password);
                Console.WriteLine("user ugurla daxil oldu");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }



        }

    }
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message)
        {
            

        }
    }

    class User
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public User(string username, string password)
        {
            Username = username;

            if (password.Contains(username))
            {
                throw new ValidationException("password daxilinde username istofade etmek olmaz");
            }
            else
            {
                Password = password;
            }
        }
    }
}
