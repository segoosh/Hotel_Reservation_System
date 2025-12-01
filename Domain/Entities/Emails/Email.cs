using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Emails
{
    public class Email
    {
        public string Value { get; private set; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email cannot be empty");

            Value = value;
        }

        public override string ToString() => Value;
    }
}
