using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class OneJSPage : LayoutsPageBase
{
	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (SPContext.Current != null)
			{
				return SPContext.Current.Web.RoleDefinitions.GetByType((SPRoleType)1).BasePermissions;
			}
			return ((LayoutsPageBase)this).RightsRequired;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}
}
