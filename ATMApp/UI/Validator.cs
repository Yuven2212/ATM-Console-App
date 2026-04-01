using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ATMApp.UI
{
    internal class Validator
    {
        public static T Convert<T>(string prompt)
        {
            bool value = false;
            string userinput;

            while (!value)
            {
                userinput = Utility.GetUserInput(prompt);

                try
                {
                    var converter = TypeDescriptor.GetConverter(typeof(T));
                    if (converter != null)
                    {
                        return (T)converter.ConvertFromString(userinput);
                    }
                    else
                    {
                        return default;
                    }
                }
                catch
                {
                    Utility.PrintMessage("Invalied Input. Try Again.", false);
                }
            }
            return default;
        }
    }
}
