using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Gateway;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

internal class RefinerData
{
	public decimal Entropy { get; set; }

	public long RefinerTotalCount { get; set; }

	public List<Refinement> RefinementEntries { get; set; }

	public string RefinerName { get; set; }

	public decimal Score { get; set; }
}
