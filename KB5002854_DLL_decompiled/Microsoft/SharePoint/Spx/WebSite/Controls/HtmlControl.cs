using System;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("Content")]
[ToolboxData("<{0}:HtmlControl runat=\"server\" />")]
public class HtmlControl : FloatableControl
{
	private string content = string.Empty;

	private bool isWHEncoded;

	private string cultureName;

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This attribute contains the HTML that will be rendered into the page in an IFRAME element.")]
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
	[DefaultValue(false)]
	[Description("This attribute is set to true if the content has been encoded.")]
	[Localizable(false)]
	public bool WHEncoded
	{
		get
		{
			return isWHEncoded;
		}
		set
		{
			isWHEncoded = value;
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

	public int CultureID => CultureInfo.GetCultureInfo(CultureName).LCID;

	public HtmlControl()
		: base(HtmlTextWriterTag.Iframe)
	{
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (WHEncoded)
		{
			Content = HtmlUtility.WHDecodeControlAttribute(Content);
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		if (Unit.Empty.Equals(Width))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		}
		if (!base.DesignMode)
		{
			writer.AddAttribute("frameborder", "0");
			writer.AddAttribute("scrolling", "no");
			writer.AddAttribute("allowTransparency", "true");
			if (Unit.Empty.Equals(Height))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "0px");
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible && Page != null)
		{
			string resourceName = ((SPUtility.ContextCompatibilityLevel >= 15) ? "Microsoft.SharePoint.Spx.WebSite.Controls.HtmlControl.js.HtmlControl.js" : "Microsoft.SharePoint.Spx.WebSite.Controls.HtmlControl.js.HtmlControl14.js");
			Page.ClientScript.RegisterClientScriptResource(GetType(), resourceName);
		}
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		base.RenderContents(writer);
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (!base.DesignMode)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Noscript);
			writer.Write(HttpUtility.HtmlEncode(FloatableControl.GetString("HtmlControl.NoScriptMsg")));
			writer.RenderEndTag();
			base.RenderBeginTag(writer);
		}
		else
		{
			AddAttributesToRender(writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.RenderEndTag(writer);
		if (!base.DesignMode)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/javascript");
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.Write("setTimeout('");
			writer.Write(AntiXss.JavaScriptEncode("HtmlControlJS.loadFrame('" + AntiXss.JavaScriptEncode(ClientID, false) + "', '" + AntiXss.JavaScriptEncode(Content, false) + "'," + CultureID + ", '" + Constants.AssemblyFileVersion + "');", false));
			writer.Write("', 0);");
			writer.RenderEndTag();
		}
	}
}
