using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ItemInvariantValidation : ValidationMarker
{
	public ItemInvariantValidation(ValidationStore store, ValidationItemType itemsTypes)
		: base(store, itemsTypes)
	{
	}

	public override bool Matches(ValidationStore store, ValidationItemType itemsType)
	{
		bool flag = false;
		foreach (ValidationItemType value in Enum.GetValues(typeof(ValidationItemType)))
		{
			if (value == itemsType && value == ItemType)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			flag = flag && (Store & store) == store;
		}
		return flag;
	}
}
