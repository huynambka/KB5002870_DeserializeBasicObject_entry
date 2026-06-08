using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPPOCRComparer : Comparer<SPPersistedObjectClassRecord>
{
	public override int Compare(SPPersistedObjectClassRecord r1, SPPersistedObjectClassRecord r2)
	{
		int num = r1.BaseClassId.CompareTo(r2.BaseClassId);
		if (num == 0)
		{
			num = r1.Id.CompareTo(r2.Id);
		}
		return num;
	}
}
