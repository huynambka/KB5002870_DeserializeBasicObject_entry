using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[Serializable]
internal class IndexedManagedPropertyInfo
{
	public long PropertyHitCount { get; set; }

	public long HitCount { get; set; }

	public ManagedPropertyInfo ManagedPropertyInfo { get; set; }
}
