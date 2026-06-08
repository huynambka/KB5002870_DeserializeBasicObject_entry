using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileCreatedModifiedPanel : SPMobileComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!CreatedFieldExists)
			{
				return ModifiedFieldExists;
			}
			return true;
		}
	}

	private bool CreatedFieldExists
	{
		get
		{
			if (ListItem != null)
			{
				if (!ListItem.Fields.ContainsField("Created"))
				{
					return ListItem.Fields.ContainsField("Author");
				}
				return true;
			}
			return false;
		}
	}

	private bool ModifiedFieldExists
	{
		get
		{
			if (ListItem != null)
			{
				if (!ListItem.Fields.ContainsField("Modified"))
				{
					return ListItem.Fields.ContainsField("Editor");
				}
				return true;
			}
			return false;
		}
	}
}
