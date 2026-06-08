using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ImageWebPartMobileAdapter : WebPartMobileAdapter
{
	public new ImageWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.Control as ImageWebPart;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private Alignment CurrentAlignment
	{
		get
		{
			StringComparison comparisonType = StringComparison.InvariantCultureIgnoreCase;
			string text = Control.HorizontalAlignment.ToString();
			if (text.Equals(Alignment.Left.ToString(), comparisonType))
			{
				return Alignment.Left;
			}
			if (text.Equals(Alignment.Center.ToString(), comparisonType))
			{
				return Alignment.Center;
			}
			if (text.Equals(Alignment.Right.ToString(), comparisonType))
			{
				return Alignment.Right;
			}
			return Alignment.NotSet;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
		System.Web.UI.MobileControls.Image image = CreateWebPartIcon(WebPartIconLink.NoLink);
		image.BreakAfter = false;
		base.Controls.Add(image);
		base.Controls.Add(CreateWebPartLabel());
		SPMobileUtility.CreateImageChildControl(Control.AlternativeText, Control.ImageLink, CurrentAlignment, base.Controls);
	}

	protected override void CreateControlsForSummaryViewAdv()
	{
		if (!string.IsNullOrEmpty(Control.ImageLink))
		{
			base.Controls.Add(CreateWebPartLabelAdv());
			base.Controls.Add(new Literal
			{
				Text = "<br />"
			});
			SPMobileUtility.CreateImageChildControlAdv(Control.AlternativeText, Control.ImageLink, base.Controls);
		}
	}
}
