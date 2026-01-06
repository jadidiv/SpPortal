using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SpPortal.Models
{
    public class SpResponse<T>
    {
        public D<T> d { get; set; }
    }
    public class D<T>
    {
        public List<T> results { get; set; }
    }
}