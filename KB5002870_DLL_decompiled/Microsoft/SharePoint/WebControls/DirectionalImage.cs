using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DirectionalImage : Image
{
	public override string ImageUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRImageUrl;
			}
			return RTLImageUrl;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			string lTRImageUrl = (RTLImageUrl = value);
			LTRImageUrl = lTRImageUrl;
		}
	}

	public string LTRImageUrl { get; set; }

	public string RTLImageUrl { get; set; }
}
