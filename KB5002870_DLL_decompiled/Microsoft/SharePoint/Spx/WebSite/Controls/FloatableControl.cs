using System;
using System.ComponentModel;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public class FloatableControl : WebControl
{
	private string floatValue = "none";

	private string overflow = "hidden";

	[Category("Misc")]
	[DefaultValue("none")]
	[Description("")]
	[Localizable(false)]
	public string Float
	{
		get
		{
			return floatValue;
		}
		set
		{
			if (value != null)
			{
				value = value.ToLowerInvariant();
				if (value.Equals("left"))
				{
					floatValue = value;
					return;
				}
				if (value.Equals("right"))
				{
					floatValue = value;
					return;
				}
			}
			floatValue = "none";
		}
	}

	[Category("Misc")]
	[DefaultValue("hidden")]
	[Description("")]
	[Localizable(false)]
	public string Overflow
	{
		get
		{
			return overflow;
		}
		set
		{
			overflow = value;
		}
	}

	protected string BiDiLeft
	{
		get
		{
			if (!Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				return "left";
			}
			return "right";
		}
	}

	protected string BiDiRight
	{
		get
		{
			if (!Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				return "right";
			}
			return "left";
		}
	}

	public FloatableControl()
	{
	}

	public FloatableControl(HtmlTextWriterTag tag)
		: base(tag)
	{
	}

	public FloatableControl(string tag)
		: base(tag)
	{
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.RenderBeginTag(writer);
		if (TagKey == HtmlTextWriterTag.Span && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox") && !Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Overflow, Overflow);
			writer.AddStyleAttribute(HtmlTextWriterStyle.Height, Height.ToString());
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString());
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
			writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "text-bottom");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
		}
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (TagKey == HtmlTextWriterTag.Span && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox") && !Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height))
		{
			writer.RenderEndTag();
		}
		base.RenderEndTag(writer);
	}

	protected static string GetString(string resName)
	{
		return Loc.Get(resName, Loc.Culture);
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		if (!base.DesignMode)
		{
			writer.AddStyleAttribute("float", Float);
			if (Float.Equals("left"))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginLeft, "0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginTop, "12px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginRight, "12px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginBottom, "12px");
			}
			else if (Float.Equals("right"))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginLeft, "12px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginTop, "12px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginRight, "0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginBottom, "12px");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginLeft, "0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginTop, "0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginRight, "0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.MarginBottom, "0px");
			}
			if (TagKey == HtmlTextWriterTag.Span)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, BiDiLeft);
			}
			if ((TagKey != HtmlTextWriterTag.Span || Page == null || !Page.Request.Browser.Browser.Contains("Firefox")) && !Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Overflow, Overflow);
			}
		}
		else if (Overflow.Equals("auto"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Overflow, Overflow);
		}
	}
}
