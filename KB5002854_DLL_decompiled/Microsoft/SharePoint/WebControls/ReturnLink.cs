using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ReturnLink : SPControl
{
	protected string m_url;

	public string Text { get; set; }

	public string Icon { get; set; }

	public string IconHover { get; set; }

	public string Alt { get; set; }

	public string CssClass { get; set; }

	protected virtual string AtagCssClass => "ms-calloutLink";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ReturnLink Control Render"))
		{
			SetUrl();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (!string.IsNullOrEmpty(Icon))
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<img src=\"{0}\" id=\"{1}\" alt=\"{2}\" />", new object[3]
				{
					SPHttpUtility.HtmlEncode(Icon),
					SPHttpUtility.HtmlEncode(ClientID + "-image"),
					SPHttpUtility.HtmlEncode(Alt)
				}));
				flag = true;
			}
			if (!string.IsNullOrEmpty(Text))
			{
				if (flag)
				{
					stringBuilder.Append(" ");
				}
				stringBuilder.Append(SPHttpUtility.HtmlEncode(Text));
			}
			string text = stringBuilder.ToString();
			string text2 = "";
			if (!string.IsNullOrEmpty(IconHover))
			{
				text2 = string.Format(CultureInfo.InvariantCulture, " onmouseover=\"SwapImage('{0}', '{1}');\" onmouseout=\"SwapImage('{0}', '{2}');\"", new object[3]
				{
					SPHttpUtility.HtmlEncode(ClientID + "-image"),
					IconHover,
					Icon
				});
			}
			if (SPContext.Current != null && SPContext.Current.IsPopUI)
			{
				text2 += string.Format(CultureInfo.InvariantCulture, " onclick=\"window.frameElement.cancelPopUp(); return false;\"");
			}
			output.Write("<a href=\"{0}\" class='{1}' id=\"{2}\"{3}>{4}</a>", SPHttpUtility.HtmlUrlAttributeEncode(m_url), SPHttpUtility.HtmlEncode(string.IsNullOrEmpty(CssClass) ? AtagCssClass : CssClass), SPHttpUtility.NoEncode(ClientID), text2, text);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void SetUrl()
	{
		try
		{
			m_url = SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl;
		}
		catch
		{
			try
			{
				m_url = SPControl.GetContextSite(HttpContext.Current).ServerRelativeUrl;
			}
			catch
			{
				m_url = "/";
			}
		}
	}
}
