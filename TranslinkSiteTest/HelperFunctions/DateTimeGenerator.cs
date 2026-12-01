using System; 

namespace TranslinkSiteTest.HelperFunctions
{
    public class DateTimeGenerator
    {
        //Function returns System Date and Time. User may use dates/times are either past, current, or future relative to current date/time

        public static string GetAdjustedDate(string days)
        {
            int dayInteger;

            //Verify string is an integer
            if (!int.TryParse(days, out _))
            {
                throw new Exception("String must be integer type only, i.e. '8' for +8 days or '-3' for -3 days");
            }

            else
            {
                dayInteger = Convert.ToInt32(days);
            }

            DateTime today = DateTime.Today;
            string date = today.AddDays(dayInteger).ToString("yyyy/MM/dd");

            Console.WriteLine($"Today's date: {today:yyyy/MM/dd}");
            Console.WriteLine($"Adjusted date ({dayInteger:+0;-0;0} days): {date}");

            return date;
        }
    }
}
