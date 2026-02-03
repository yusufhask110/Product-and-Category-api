using System;
using System.Collections.Generic;

namespace ProductCategoryAPI.Models;

//linq 
public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;  // ✅ not CategoryName

    public string? Description { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
