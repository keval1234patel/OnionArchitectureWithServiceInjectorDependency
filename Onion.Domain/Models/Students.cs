using System;
using System.Collections.Generic;
using System.Text;

namespace Onion.Domain.Models
{
    public class Students : BaseEntity
    {
        public string? Name
        {
            get;
            set;
        }
        public int? Age
        {
            get;
            set;
        }
        public string? Standard { get; set; }
    }
}
