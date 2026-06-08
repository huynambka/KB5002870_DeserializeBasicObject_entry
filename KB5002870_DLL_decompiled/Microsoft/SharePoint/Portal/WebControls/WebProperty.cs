using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.  Please use SharePoint:ProjectProperty instead.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class WebProperty : Control, IDesignTimeHtmlProvider
{
	public string Property
	{
		get
		{
			object obj = ViewState["Property"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Property"] = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	protected override void Render(HtmlTextWriter output)
	{
		SiteInfo siteInfo = SiteInfo.GetSiteInfo();
		if (siteInfo != null)
		{
			string text = string.Empty;
			if (StringSupport.StringCompareInvariantCulture(Property, "LocaleLCID", ignoreCase: true) == 0)
			{
				text = siteInfo.SiteUICulture.LCID.ToString(CultureInfo.CurrentCulture);
			}
			else if (StringSupport.StringCompareInvariantCulture(Property, "LocaleID", ignoreCase: true) == 0)
			{
				text = siteInfo.SiteUICulture.Name;
			}
			else if (StringSupport.StringCompareInvariantCulture(Property, "UIDirection", ignoreCase: true) == 0)
			{
				text = SiteInfo.GetSiteUIDirection;
			}
			else if (StringSupport.StringCompareInvariantCulture(Property, "SiteTitle", ignoreCase: true) == 0)
			{
				text = siteInfo.SiteTitle;
			}
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
		}
	}
}
