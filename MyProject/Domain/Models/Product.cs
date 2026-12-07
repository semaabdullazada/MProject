using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }= string.Empty;
        public int Count { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; } = null;
    }
}
