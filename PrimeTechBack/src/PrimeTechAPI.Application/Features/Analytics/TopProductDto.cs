using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Analytics;

public class TopProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int SalesCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal Price { get; set; }
}
