using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileLinkNavigation : SPMobileNavigation
{
	private string m_Url = string.Empty;

	internal int WebTitleLimit => SPMobileUtility.GetMobileConfigValueAsInt(Web, "mobile_webtitlelimit");

	public override string Text
	{
		get
		{
			if (AppendWebTitleToText && !string.IsNullOrEmpty(base.Text) && Web != null)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString("MobileNavigationTextWithWebTitle");
				string ellipsisString = SPMobileUtility.GetEllipsisString(Web.Title, WebTitleLimit);
				return string.Format(invariantCulture, format, new object[2] { base.Text, ellipsisString });
			}
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	public virtual bool AppendWebTitleToText { get; set; }

	protected virtual string PageFileName => string.Empty;

	public virtual string Url
	{
		get
		{
			if (string.IsNullOrEmpty(m_Url))
			{
				m_Url = GenerateUrl();
			}
			return m_Url;
		}
		set
		{
			m_Url = value;
		}
	}

	protected virtual string ContentTypeUrl => string.Empty;

	protected virtual string GenerateUrl()
	{
		return string.Empty;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		MobileControl mobileControl = AddAccessKey(CreateLinkControl());
		if (mobileControl != null)
		{
			Controls.Add(mobileControl);
		}
	}

	protected virtual MobileControl CreateLinkControl()
	{
		MobileControl result = null;
		if (DisplayNavigation && !string.IsNullOrEmpty(Text))
		{
			if (!string.IsNullOrEmpty(Url))
			{
				Link link = new Link();
				link.Text = TextWithAccessKey;
				link.NavigateUrl = Url;
				link.BreakAfter = BreakAfter;
				link.Alignment = Alignment;
				result = link;
			}
			else
			{
				Label label = new Label();
				label.Text = Text;
				label.BreakAfter = BreakAfter;
				result = label;
			}
		}
		return result;
	}
}
