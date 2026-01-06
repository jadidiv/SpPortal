using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SpPortal.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Body { get; set; }
        public SpImageField Image { get; set; }
        public string Category { get; set; }
        public bool Featured { get; set; }
        public bool Publish { get; set; }
        public string Created { get; set; }
    }
}