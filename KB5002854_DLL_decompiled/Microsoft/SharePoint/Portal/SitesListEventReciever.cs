using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SitesListEventReciever : SPListEventReceiver
{
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public override void FieldAdded(SPListEventProperties properties)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (properties == null)
		{
			return;
		}
		SPList list = properties.List;
		SPView val = null;
		SPView val2 = null;
		if (list != null)
		{
			foreach (SPView item in (SPBaseCollection)list.Views)
			{
				SPView val3 = item;
				if (val3 != null)
				{
					if (val3.Title.Equals(SiteDirectoryUtil.CategoriesViewDisplayName, StringComparison.OrdinalIgnoreCase))
					{
						val = val3;
					}
					if (val3.Title.Equals(SiteDirectoryUtil.GetCaptureViewDisplayName(SiteDirectoryUtil.SiteDirWebLanguage), StringComparison.OrdinalIgnoreCase))
					{
						val2 = val3;
					}
				}
			}
			if (val != null)
			{
				val.ViewFields.Add(properties.FieldName);
				val.Update();
			}
			if (val2 != null)
			{
				val2.ViewFields.Add(properties.FieldName);
				val2.Update();
			}
		}
		((SPListEventReceiver)this).FieldAdded(properties);
	}
}
