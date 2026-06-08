using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class VariationsRootLandingDesignTime : WebControl
{
	protected override void Render(HtmlTextWriter output)
	{
		if (SPUtility.IsDesignTimeRender())
		{
			output.Write(Resources.GetString("VariationsRootLandingDesignTimeMsg"));
		}
		base.Render(output);
	}
}
