using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace TimerDateList
{
    public class TimerExample
    {
        static Timer _timer;
        static List<DateTime> _dates;

        public static string DateList
        {
            get
            {
                // Lazily initialize the list and timer.
                if (_dates == null)
                {
                    _dates = new List<DateTime>() { DateTime.Now };
                    // Run timer every 3 seconds.
                    _timer = new Timer(3000);
                    _timer.Elapsed += new ElapsedEventHandler(_timer_Elapsed);
                    _timer.Enabled = true;
                }
                // Return string containing all our times.
                var builder = new StringBuilder();
                foreach (var date in _dates)
                {
                    builder.Append(date).Append('\n');
                }
                return builder.ToString();
            }
        }

        static void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // Add date on each timer event.
            _dates.Add(DateTime.Now);
        }
    }
}
