using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PersistedObjectContextSelector<T> : ContextSelector<T> where T : SPPersistedObject
{
	public override string CurrentName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				T currentItem = base.CurrentItem;
				return currentItem.DisplayName;
			}
			return string.Empty;
		}
	}

	protected override string TypeName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				T currentItem = base.CurrentItem;
				return currentItem.TypeName;
			}
			return base.TypeName;
		}
	}

	protected override T GetItem()
	{
		try
		{
			if (!string.IsNullOrEmpty(base.CurrentId))
			{
				Guid id = new Guid(base.CurrentId);
				SPPersistedObject sPPersistedObject = SPFarm.Local.GetObject(id);
				return sPPersistedObject as T;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}
}
