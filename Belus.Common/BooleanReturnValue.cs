using System;
using System.Collections.Generic;
using System.Text;

namespace Belus.Common
{
    public class BooleanReturnValue
    {
        public BooleanReturnValue(bool value)
        {
            Value = value;
        }

        public bool Value { get; init; }
        public List<string> Messages { get; set; } = new();
    }
}
