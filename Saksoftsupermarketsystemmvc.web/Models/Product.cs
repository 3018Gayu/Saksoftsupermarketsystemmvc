
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Saksoftsupermarketsystemmvc.web.Models;

public partial class Product
{
    [Key]
    [Display(Name="Product ID")]
    public int ProductId { get; set; }


    [Display(Name = "Product Name")]
    public string Name { get; set; } = null!;


    [Display(Name = "Category ID")]
    public int CategoryId { get; set; }


    [Display(Name = "Product Price")]
    public decimal UnitPrice { get; set; }


    [Display(Name = "No.of.Products")]
    public int? StockQty { get; set; }


    [Display(Name = "Expiry Date")]
    public DateTime? ExpiryDate { get; set; }

    // Make navigation property nullable to avoid validation issues
    public virtual Category? Category { get; set; }

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}