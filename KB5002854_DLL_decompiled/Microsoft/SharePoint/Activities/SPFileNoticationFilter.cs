using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal class SPFileNoticationFilter : INotificationFilter
{
	internal SPFileNoticationFilter()
	{
	}

	public virtual bool FilterOutNotification(SPListItem spListItem)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		bool flag = false;
		string text = "";
		switch (spListItem.Level)
		{
		case SPFileLevel.Checkout:
			flag = true;
			text = "item is checked out";
			break;
		case SPFileLevel.Draft:
			if (spListItem.ParentList.DraftVersionVisibility != DraftVisibilityType.Reader)
			{
				flag = true;
				text = "list draft item settings";
			}
			break;
		}
		if (flag)
		{
			ULS.SendTraceTag(20067092u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Omitting notification due to {0}", text);
		}
		return flag;
	}
}
