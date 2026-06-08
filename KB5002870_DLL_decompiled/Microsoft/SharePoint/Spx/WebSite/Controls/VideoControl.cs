using System;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("Content")]
[ToolboxData("<{0}:VideoControl runat=\"server\" />")]
public class VideoControl : FloatableControl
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
	public string UICultureName
	{
		get
		{
			if (!string.IsNullOrEmpty(cultureName))
			{
				return cultureName;
			}
			return CultureInfo.CurrentUICulture.Name;
		}
		set
		{
			if (value != null)
			{
				cultureName = value.Trim();
			}
		}
	}

	public int CultureID => CultureInfo.GetCultureInfo(UICultureName).LCID;

	public VideoControl()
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
		if (base.DesignMode && Unit.Empty.Equals(Width))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline");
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
			Page.ClientScript.RegisterClientScriptResource(GetType(), "Microsoft.SharePoint.Spx.WebSite.Controls.VideoControl.js.VideoControl.js");
		}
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
			writer.Write(HttpUtility.HtmlEncode(FloatableControl.GetString("VideoControl.NoScriptMsg")));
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
			writer.Write(AntiXss.JavaScriptEncode("VideoControlJS.loadFrame('" + AntiXss.JavaScriptEncode(ClientID, false) + "', '" + AntiXss.JavaScriptEncode(Content, false) + "'," + CultureID + ", '" + Constants.AssemblyFileVersion + "');", false));
			writer.Write("', 0);");
			writer.RenderEndTag();
		}
	}
}
