using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PublishingInformationControlDesigner : ContainerControlDesigner
{
	private Style frameStyle;

	public override string FrameCaption
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return Resources.GetString("PublishingInformationControlFrameCaption");
		}
	}

	public override Style FrameStyle
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (frameStyle == null)
			{
				frameStyle = new Style();
				frameStyle.Font.Name = "Tahoma";
				frameStyle.Font.Size = new FontUnit("XSmall", CultureInfo.CurrentUICulture);
				frameStyle.BackColor = Color.White;
				frameStyle.ForeColor = Color.Black;
			}
			return frameStyle;
		}
	}
}
