using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AlphaImage : SPControl
{
	private string m_imageUrl;

	private string m_alt;

	private int m_width;

	private int m_height;

	public virtual string Src
	{
		get
		{
			return m_imageUrl;
		}
		set
		{
			m_imageUrl = value;
		}
	}

	public string Alt
	{
		get
		{
			return m_alt;
		}
		set
		{
			m_alt = value;
		}
	}

	public int Width
	{
		get
		{
			return m_width;
		}
		set
		{
			m_width = value;
		}
	}

	public int Height
	{
		get
		{
			return m_height;
		}
		set
		{
			m_height = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ImageLink.AddImageToPage(Src);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("AlphaImage Control Render"))
		{
			string src = Src;
			if (!string.IsNullOrEmpty(src))
			{
				OutputImageTag(output, Context.Request, base.InDesign, ClientID, src, Width, Height, Alt);
			}
		}
	}

	private static void OutputImageTag(HtmlTextWriter output, HttpRequest req, bool inDesign, string id, string imageUrl, int width, int height, string alt)
	{
		string text = SPHttpUtility.UrlPathEncodeEx(imageUrl, allowHashParameter: true);
		if (imageUrl.EndsWith(".png", ignoreCase: true, CultureInfo.InvariantCulture) && !inDesign && SPUtility.IEVersion(req, out var majorVersion, out var _) && majorVersion <= 6)
		{
			output.Write("<script type=\"text/javascript\">");
			if (!string.IsNullOrEmpty(id))
			{
				output.Write("displayPNGImage(\"" + id + "\",\"");
			}
			else
			{
				output.Write("displayPNGImage(null,\"");
			}
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			output.Write("\",");
			output.Write(width);
			output.Write(",");
			output.Write(height);
			output.Write(",\"");
			if (!string.IsNullOrEmpty(alt))
			{
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(alt)));
			}
			output.Write("\"");
			output.Write(");</script>");
			return;
		}
		output.Write("<img ");
		if (!string.IsNullOrEmpty(id))
		{
			output.Write("id=\"" + id + "\" ");
		}
		if (width > 0)
		{
			output.Write("width=\"");
			output.Write(width);
			output.Write("\" ");
		}
		if (height > 0)
		{
			output.Write("height=\"");
			output.Write(height);
			output.Write("\" ");
		}
		output.Write("src=\"");
		output.Write(SPHttpUtility.HtmlUrlAttributeEncode(text));
		output.Write("\" ");
		output.Write("alt=\"");
		if (!string.IsNullOrEmpty(alt))
		{
			output.Write(SPHttpUtility.HtmlEncode(alt));
		}
		output.Write("\" ");
		output.Write("/>");
	}
}
