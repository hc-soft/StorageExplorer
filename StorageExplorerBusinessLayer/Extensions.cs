using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StorageExplorer.Helper
{
    public static  class Extensions
    {
        private static string[] Units = new string[] { "", "KB", "MB", "GB" };
        public static string FormatFileLength(this long val)
        {
            int unit = 0;
            float currentVal = val;
            while (currentVal >= 2000 && unit<Units.Length-1)
            { 
                unit++;
                currentVal /= 1024;
            }
            return $"{Math.Round(currentVal,2).ToString()} {Units[unit]}";
        }

        public static string FirstCharToUpper(this string input)
        {
            switch (input)
            {
                case null: throw new ArgumentNullException(nameof(input));
                case "": throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input));
                default: return input.First().ToString().ToUpper() + input.Substring(1);
            }
        }
        
    }
}
