using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileLinkNavigation : SPMobileNavigation
{
	private string m_CssStyle = string.Empty;

	private string m_Url = string.Empty;

	internal int WebTitleLimit => SPMobileUtility.GetMobileConfigValueAsInt(Web, "mobile_webtitlelimit");

	public override string Text
	{
		get
		{
			if (AppendWebTitleToText && !string.IsNullOrEmpty(base.Text) && Web != null)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNavigationTextWithWebTitle");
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

	public virtual string CssStyle
	{
		get
		{
			return m_CssStyle;
		}
		set
		{
			m_CssStyle = value;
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
		Control control = CreateLinkControl();
		if (control != null)
		{
			Controls.Add(control);
			Controls.Add(new LiteralControl("<br/>"));
		}
	}

	protected virtual Control CreateLinkControl()
	{
		Control result = null;
		if (DisplayNavigation && !string.IsNullOrEmpty(Text))
		{
			if (!string.IsNullOrEmpty(Url))
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.Text = Text;
				hyperLink.NavigateUrl = Url;
				hyperLink.CssClass = CssClass;
				if (!string.IsNullOrEmpty(CssStyle))
				{
					hyperLink.Attributes.Add("style", CssStyle);
				}
				result = hyperLink;
			}
			else
			{
				Label label = new Label();
				label.Text = Text;
				label.CssClass = CssClass;
				if (!string.IsNullOrEmpty(CssStyle))
				{
					label.Attributes.Add("style", CssStyle);
				}
				result = label;
			}
		}
		return result;
	}
}
