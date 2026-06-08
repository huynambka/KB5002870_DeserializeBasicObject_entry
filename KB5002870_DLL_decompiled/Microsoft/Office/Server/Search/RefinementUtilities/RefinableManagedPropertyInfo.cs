using System;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[Serializable]
internal class RefinableManagedPropertyInfo : IndexedManagedPropertyInfo
{
	public decimal Entropy { get; set; }

	public decimal Score { get; set; }
}
