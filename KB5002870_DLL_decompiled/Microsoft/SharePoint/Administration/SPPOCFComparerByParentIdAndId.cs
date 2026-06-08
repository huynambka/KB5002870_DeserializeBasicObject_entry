using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPPOCFComparerByParentIdAndId : Comparer<SPPersistedObjectContainerFields>
{
	public override int Compare(SPPersistedObjectContainerFields f1, SPPersistedObjectContainerFields f2)
	{
		int num = f1.ParentId.CompareTo(f2.ParentId);
		if (num == 0)
		{
			num = f1.Id.CompareTo(f2.Id);
		}
		return num;
	}
}
