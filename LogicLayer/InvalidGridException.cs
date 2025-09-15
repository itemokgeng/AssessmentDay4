using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class InvalidGridException : Exception
    {
        public InvalidGridException(string message, Exception? inner = null)
            : base(message, inner)
        {

        }
    }
}
