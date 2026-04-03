using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelStatistics.Tools
{
    public static class LogTools
    {

        private static Action<string>? logInfoAction;
        public static Action<string> LogInfoAction
        {
            get
            {
                if (logInfoAction == null)
                {
                    logInfoAction = msg => Console.WriteLine(msg);
                }
                return logInfoAction;
            }
            set { logInfoAction = value; }
        }
        private static Action<string>? logErrorAction;

        public static Action<string> LogErrorAction
        {
            get
            {
                if (logErrorAction == null)
                {
                    logErrorAction = msg => Console.WriteLine(msg);
                }
                return logErrorAction;
            }
            set { logErrorAction = value; }
        }



        public static string Format(params object[] node)
        {
            var sb= new StringBuilder();
            sb.AppendLine("---------------------begin-----------------------");
            foreach (var item in node)
            {
                if(item == null) continue;
                sb.AppendLine(item?.ToString());
            }
            sb.AppendLine(DateTime.Now.ToString());
            sb.AppendLine("====================end========================");
            return sb.ToString();
        }
    }
}
