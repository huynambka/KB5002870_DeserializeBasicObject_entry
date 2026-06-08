using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("Content")]
[ToolboxData("<{0}:PayPalControl runat=\"server\" />")]
public class PayPalControl : FloatableControl
{
	private static string classId = "PayPalControl";

	private string content = string.Empty;

	private string cultureName;

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This attribute contains the HTML that has been entered as a paypal button.")]
	[Localizable(false)]
	[MergableProperty(false)]
	public string Content
	{
		get
		{
			return content;
		}
		set
		{
			content = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("en-US")]
	[Description("A string representing the name for the culture that is used to identify the local and language in which to reder results.  The default value for the property is \"en-US\".")]
	[Localizable(false)]
	public string CultureName
	{
		get
		{
			if (!string.IsNullOrEmpty(cultureName))
			{
				return cultureName;
			}
			return CultureInfo.CurrentCulture.Name;
		}
		set
		{
			if (value != null)
			{
				cultureName = value.Trim();
			}
		}
	}

	public PayPalControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Content = HtmlUtility.WHDecodeControlAttribute(Content);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible && Page != null)
		{
			Page.ClientScript.RegisterClientScriptResource(GetType(), "Microsoft.SharePoint.Spx.WebSite.Controls.PayPalControl.js.PayPalControl.js");
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		try
		{
			string text = Content;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			Match match = Regex.Match(text, "<form\\s[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
			if (match.Success)
			{
				int num = match.Index + match.Length;
				int num2 = text.IndexOf("</form>", num, StringComparison.OrdinalIgnoreCase) - num;
				if (num2 < 0)
				{
					num2 = text.Length - num;
				}
				stringBuilder2.Append(text.Substring(match.Index, 5));
				stringBuilder2.Append(" id=\"" + ClientID + "_form\"");
				stringBuilder2.Append(text.Substring(match.Index + 5, match.Length - 5));
				stringBuilder2.Append("</form>");
				Match match2 = Regex.Match(text, "<input\\s[^>]*type=\"image\"[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
				if (match2.Success && match2.Index >= num && match2.Index < num + num2)
				{
					stringBuilder.Append(text.Substring(0, match.Index));
					stringBuilder.Append(text.Substring(num, match2.Index - num));
					stringBuilder.Append(text.Substring(match2.Index, 6));
					if (!base.DesignMode)
					{
						stringBuilder.Append(" onclick=\"submitform('" + ClientID + "', '" + HttpUtility.HtmlAttributeEncode(AntiXss.JavaScriptEncode(stringBuilder2.ToString(), false)) + "'); return false;\"");
					}
					stringBuilder.Append(text.Substring(match2.Index + 6, match2.Length - 6));
					stringBuilder.Append(text.Substring(match2.Index + match2.Length, num + num2 - (match2.Index + match2.Length)));
					stringBuilder.Append(text.Substring(num + num2 + "</form>".Length));
					writer.Write(stringBuilder.ToString());
					return;
				}
				throw new WebSiteException("Input element of type \"image\" not found.");
			}
			throw new WebSiteException("Form element not found.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606889u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "RenderContents", "Exception parsing PayPal HTML"), SPXDiagnosticCategory.GetExceptionString(ex));
			writer.Write(HttpUtility.HtmlEncode(FloatableControl.GetString("L_ParseErrorServer_AlertMessage")));
		}
	}
}
