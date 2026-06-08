using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ListTab : Tab
{
	private const string ToolTipViewStateKey = "ToolTip";

	private int _UnSelectedTabTrimLength = 15;

	public int UnselectedTabTrimLength
	{
		get
		{
			return _UnSelectedTabTrimLength;
		}
		set
		{
			_UnSelectedTabTrimLength = value;
		}
	}

	public string Url
	{
		get
		{
			object obj = ViewState["Url"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
				ULS.SendTraceTag(926508905u, ULSCat.msoulscat_sitedirectoryutil_cs, ULSTraceLevel.High, "Invalid URI: URI does not have valid protocol. URL: {0} ", value);
				throw ex;
			}
			ViewState["Url"] = value;
		}
	}

	public string ToolTip
	{
		get
		{
			object obj = ViewState["ToolTip"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ToolTip"] = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (base.IsSelected)
		{
			SPHttpUtility.HtmlEncode(base.Text, (TextWriter)output);
			return;
		}
		ListBoundTabStrip listBoundTabStrip = Parent as ListBoundTabStrip;
		string text = string.Empty;
		output.Write("<a ");
		HttpEncodingUtility.HtmlAttributeEncode("id", UniqueID, output);
		HttpEncodingUtility.HtmlAttributeEncode("title", ToolTip, output);
		HttpEncodingUtility.HtmlUrlAttributeEncode("href", Url, output);
		output.Write('>');
		if (listBoundTabStrip != null)
		{
			if (base.IsSelected)
			{
				text = StringResourceManager.GetString((LocStringId)7310);
			}
			else
			{
				text = StringResourceManager.GetString((LocStringId)7311);
				if (UnselectedTabTrimLength > 0 && base.Text.Length > UnselectedTabTrimLength)
				{
					base.Text = base.Text.Substring(0, UnselectedTabTrimLength);
					base.Text += "...";
				}
			}
		}
		SPHttpUtility.HtmlEncode(base.Text, (TextWriter)output);
		if (!string.IsNullOrEmpty(text))
		{
			output.Write("<label class=\"ms-hidden\">");
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
			output.Write("</label>");
		}
		output.Write("</a>");
	}
}
