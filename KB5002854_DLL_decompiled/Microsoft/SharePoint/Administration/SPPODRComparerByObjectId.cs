using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPPODRComparerByObjectId : Comparer<SPPersistedObjectDependencyRecord>
{
	public override int Compare(SPPersistedObjectDependencyRecord r1, SPPersistedObjectDependencyRecord r2)
	{
		int num = r1.ObjectId.CompareTo(r2.ObjectId);
		if (num == 0)
		{
			num = r1.DependantId.CompareTo(r2.DependantId);
		}
		return num;
	}
}
