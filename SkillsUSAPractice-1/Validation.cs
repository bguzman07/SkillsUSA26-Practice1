using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillsUSAPractice_1
{
    public class Validation
    {
        // Checks if value is entered
        public string isValid(string text, string name)
        {
            string msg = "";

            if (text == "")
            {
                msg = $"{name} is required. \r\n";
            }

            return msg ;
        }
    }
}
