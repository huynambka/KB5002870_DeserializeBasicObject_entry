using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPPOCFComparerById : Comparer<SPPersistedObjectContainerFields>
{
	public override int Compare(SPPersistedObjectContainerFields f1, SPPersistedObjectContainerFields f2)
	{
		return f1.Id.CompareTo(f2.Id);
	}
}
