using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LayoutsPageHeadTags : Control, IDesignTimeHtmlProvider
{
	public string OldExpires
	{
		get
		{
			object obj = ViewState["OldExpires"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["OldExpires"] = value;
		}
	}

	public int RefreshInterval
	{
		get
		{
			object obj = ViewState["RefreshInterval"];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}
		set
		{
			ViewState["RefreshInterval"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<meta ");
		HtmlAttributeEncode("http-equiv", "content-type", output);
		HtmlAttributeEncode("content", "text/html; charset=" + output.Encoding.HeaderName, output);
		output.Write(">");
		if (RefreshInterval >= 0)
		{
			output.Write("<meta ");
			HtmlAttributeEncode("http-equiv", "REFRESH", output);
			HtmlAttributeEncode("content", RefreshInterval.ToString(CultureInfo.CurrentCulture), output);
			output.Write(">");
		}
	}

	public static void HtmlAttributeEncode(string attributeName, string attributeToEncode, TextWriter output)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		output.Write(' ');
		output.Write(attributeName);
		output.Write("=\"");
		SPHttpUtility.HtmlEncode(attributeToEncode, output);
		output.Write('"');
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnLoad(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}
}
