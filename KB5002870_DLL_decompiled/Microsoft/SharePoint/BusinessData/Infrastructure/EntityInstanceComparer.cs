using System.Collections.Generic;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class EntityInstanceComparer : Comparer<IEntityInstance>
{
	private string TitleName;

	public EntityInstanceComparer(string titleName)
	{
		TitleName = titleName;
	}

	public override int Compare(IEntityInstance x, IEntityInstance y)
	{
		int result = 0;
		if (x == null && y != null)
		{
			result = -1;
		}
		else if (x != null && y == null)
		{
			result = 1;
		}
		else if (x != null && y != null && !string.IsNullOrEmpty(TitleName))
		{
			string displayName = ResolverPickerBDCAccessor.GetDisplayName(x, TitleName, string.Empty);
			string displayName2 = ResolverPickerBDCAccessor.GetDisplayName(y, TitleName, string.Empty);
			result = displayName.CompareTo(displayName2);
		}
		return result;
	}
}
