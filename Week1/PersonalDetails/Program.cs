namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // todo 1 and 2 one variable per detail
            string name          = "Pranish Badgami";
            string address    = "Pokhara, Nepal";
            string contactNumber = "9887654321";
            string email  = "ram@gmail.com";
            string college  = "infirmatics College";
            string course  = "Bit";
            int yearOfStudy   = 1;

            // todo 3 and 4 heading, then one labelled line per detail
            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");
            MotivationalQuote quote = new MotivationalQuote("Your motivational quote goes here.");
            quote.PrintQuote();
        }
    }
}