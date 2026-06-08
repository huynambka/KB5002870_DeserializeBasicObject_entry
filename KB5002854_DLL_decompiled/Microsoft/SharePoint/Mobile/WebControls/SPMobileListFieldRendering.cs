using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListFieldRendering : SPMobileComponent
{
	public override string DefaultTemplateName
	{
		get
		{
			string result = string.Empty;
			if (IsView)
			{
				result = "Adv_MobileListFieldViewRendering";
			}
			else if (IsForm)
			{
				result = "Adv_MobileListFieldFormRendering";
			}
			return result;
		}
	}
}
