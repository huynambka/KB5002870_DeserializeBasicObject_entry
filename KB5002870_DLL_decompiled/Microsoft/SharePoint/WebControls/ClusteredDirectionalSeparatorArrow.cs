using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ClusteredDirectionalSeparatorArrow : WebControl
{
	private string m_alternateText = ":";

	public string ClassName { get; set; }

	public string AlternateText
	{
		get
		{
			return m_alternateText;
		}
		set
		{
			m_alternateText = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		ClusteredDirectionalImage clusteredDirectionalImage = new ClusteredDirectionalImage();
		clusteredDirectionalImage.AlternateText = AlternateText;
		if (ClassName != null)
		{
			clusteredDirectionalImage.ClassName = ClassName;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			clusteredDirectionalImage.ImageUrl = SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon");
			clusteredDirectionalImage.LTRHeight = 16;
			clusteredDirectionalImage.LTROffsetX = 109;
			clusteredDirectionalImage.LTROffsetY = 232;
			clusteredDirectionalImage.LTRWidth = 16;
			clusteredDirectionalImage.RTLHeight = 16;
			clusteredDirectionalImage.RTLOffsetX = 235;
			clusteredDirectionalImage.RTLOffsetY = 228;
			clusteredDirectionalImage.RTLWidth = 16;
		}
		else
		{
			clusteredDirectionalImage.ImageUrl = "/_layouts/images/fgimg.png";
			clusteredDirectionalImage.LTRHeight = 11;
			clusteredDirectionalImage.LTROffsetX = 0;
			clusteredDirectionalImage.LTROffsetY = 585;
			clusteredDirectionalImage.LTRWidth = 11;
			clusteredDirectionalImage.RTLHeight = 11;
			clusteredDirectionalImage.RTLOffsetX = 0;
			clusteredDirectionalImage.RTLOffsetY = 596;
			clusteredDirectionalImage.RTLWidth = 11;
		}
		Controls.Add(clusteredDirectionalImage);
	}
}
