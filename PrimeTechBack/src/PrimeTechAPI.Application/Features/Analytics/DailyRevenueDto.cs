using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Analytics;


public class DailyRevenueDto
{
    public string Date { get; set; } = ""; // "Jun 1"
    public decimal Revenue { get; set; }
    public int Orders { get; set; }
}
