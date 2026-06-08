using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("Title")]
[ParseChildren(true, "Images")]
[PersistChildren(false)]
[ToolboxData("<{0}:SlideShowControl runat=\"server\" Title=\"Your Slide Show\"></{0}:SlideShowControl>")]
public class SlideShowControl : FloatableControl
{
	public enum LayoutType
	{
		Basic,
		Carousel
	}

	private static string[] resourcesInJavascript = new string[5] { "SlideShowControl.Msg.Missing_Image", "SlideShowControl.Msg.Loading_Image", "SlideShowControl.TxtBtn.Close.Text", "SlideShowControl.ImgBtn.Play.ToolTip", "SlideShowControl.ImgBtn.Pause.ToolTip" };

	private string title;

	private SlideShowItemList images = new SlideShowItemList();

	private double interval = 5.0;

	private bool showControls = true;

	private string cultureName;

	private LayoutType layout;

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This is an optional attribute that contains the title text to display above all the images that are displayed.")]
	[Localizable(true)]
	public string Title
	{
		get
		{
			if (title != null)
			{
				return title;
			}
			return string.Empty;
		}
		set
		{
			title = value?.Trim();
		}
	}

	[Category("Misc")]
	[DefaultValue("5")]
	[Description("The interval in whole or fractions of a second that an image is displayed before the next image is displayed.  The default interval value is 5 seconds.")]
	public string Interval
	{
		get
		{
			return interval.ToString(CultureInfo.InvariantCulture);
		}
		set
		{
			if (value == null)
			{
				interval = 5.0;
				return;
			}
			value = value.Trim();
			if (value.Length == 0)
			{
				interval = 5.0;
				return;
			}
			try
			{
				interval = double.Parse(value, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				interval = 5.0;
			}
		}
	}

	[Category("Misc")]
	[DefaultValue(true)]
	[Description("This is a Boolean attribute with valid values of “True” and “False”.  If it is true then the slide show controls will appear below the images that are being displayed, allowing the page viewer to control the slide show, otherwise the controls will not be displayed.  The default value of this attribute is “True”.")]
	public bool ShowControls
	{
		get
		{
			return showControls;
		}
		set
		{
			if (layout != LayoutType.Basic)
			{
				showControls = false;
				return;
			}
			try
			{
				showControls = value;
			}
			catch (FormatException)
			{
				showControls = true;
			}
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
			if (cultureName != null && cultureName.Length != 0)
			{
				return cultureName;
			}
			return "en-US";
		}
		set
		{
			cultureName = value;
			if (cultureName != null)
			{
				cultureName = cultureName.Trim();
			}
		}
	}

	[Category("Misc")]
	[DefaultValue("Basic")]
	[Description("A LayoutType value representing the layout of the control. The default value for the property is Basic.")]
	[Localizable(false)]
	public LayoutType Layout
	{
		get
		{
			return layout;
		}
		set
		{
			try
			{
				layout = value;
				if (layout != LayoutType.Basic)
				{
					showControls = false;
				}
			}
			catch
			{
				throw new WebSiteException("Invalid Layout value specified");
			}
		}
	}

	[Category("Misc")]
	[DefaultValue(null)]
	[Description("This is a collection of SlideShowItem elements that represent the images that will be displayed.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[MergableProperty(false)]
	[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
	public SlideShowItemList Images => images;

	public SlideShowControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Page != null)
		{
			Page.ClientScript.RegisterClientScriptBlock(GetType(), "Resources", ResourcesToJavaScript(resourcesInJavascript), addScriptTags: true);
			Page.ClientScript.RegisterClientScriptResource(GetType(), "Microsoft.SharePoint.Spx.WebSite.Controls.SlideShowControl.js.SlideShowControl.js");
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		if (Unit.Empty.Equals(Width))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "block");
		}
		else if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
			writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "text-bottom");
		}
		else
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
		}
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_Container");
		if (Unit.Empty.Equals(Width))
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		}
		else if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString());
		}
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		int num = 0;
		try
		{
			if (!base.DesignMode)
			{
				string text = Page.Request.QueryString[ClientID + "_StartIndex"];
				if (text != null)
				{
					text = text.Trim();
					if (text.Length != 0)
					{
						try
						{
							num = int.Parse(text, CultureInfo.InvariantCulture);
						}
						catch (FormatException)
						{
						}
					}
					if (num > Images.Count || num < 0)
					{
						num = 0;
					}
				}
			}
		}
		catch (HttpException)
		{
		}
		if (Title.Length != 0)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_Title");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteEncodedText(Title);
			output.RenderEndTag();
		}
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_Image");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (base.DesignMode)
		{
			output.WriteBreak();
			output.WriteBreak();
			output.Write(HttpUtility.HtmlEncode(FloatableControl.GetString("SlideShowControl.Msg.DesignTime")));
		}
		else
		{
			output.RenderBeginTag(HtmlTextWriterTag.Noscript);
			output.WriteBreak();
			output.WriteBreak();
			output.Write(HttpUtility.HtmlEncode(FloatableControl.GetString("SlideShowControl.Msg.JavaScript_Required")));
			output.RenderEndTag();
		}
		output.RenderEndTag();
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		output.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "hidden");
		output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_Cap");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.RenderEndTag();
		if (ShowControls)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_Controls");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "left");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "clip22x19 slideshow_button");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Title, "");
			output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:void(0)");
			if (!base.DesignMode)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, ClientID + ".pause_play();");
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_PausePlayButton");
			string value = ResourceUtility.GetResourceUrl((ResourceType)2, "/" + SPUtility.ContextLayoutsFolder + "/#LCID#/wh/images/spxpubc2.png", true, false).ToString();
			output.AddAttribute(HtmlTextWriterAttribute.Src, value);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "spxpubc2_button_pause");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, FloatableControl.GetString("SlideShowControl.ImgBtn.Pause.ToolTip"));
			output.AddAttribute(HtmlTextWriterAttribute.Title, FloatableControl.GetString("SlideShowControl.ImgBtn.Pause.ToolTip"));
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.Write("&nbsp;");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "clip22x19 slideshow_button");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Title, "");
			output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:void(0)");
			if (!base.DesignMode)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, ClientID + ".stop();");
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_StopButton");
			output.AddAttribute(HtmlTextWriterAttribute.Src, value);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "spxpubc2_button_stop");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, FloatableControl.GetString("SlideShowControl.ImgBtn.Stop.ToolTip"));
			output.AddAttribute(HtmlTextWriterAttribute.Title, FloatableControl.GetString("SlideShowControl.ImgBtn.Stop.ToolTip"));
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.Write("&nbsp;");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "clip22x19 slideshow_button");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Title, "");
			output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:void(0)");
			if (!base.DesignMode)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, ClientID + ".prev();");
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_PrevButton");
			output.AddAttribute(HtmlTextWriterAttribute.Src, value);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "spxpubc2_button_prev");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, FloatableControl.GetString("SlideShowControl.ImgBtn.Prev.ToolTip"));
			output.AddAttribute(HtmlTextWriterAttribute.Title, FloatableControl.GetString("SlideShowControl.ImgBtn.Prev.ToolTip"));
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.Write("&nbsp;");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "clip22x19 slideshow_button");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Title, "");
			output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:void(0)");
			if (!base.DesignMode)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, ClientID + ".next();");
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_NextButton");
			output.AddAttribute(HtmlTextWriterAttribute.Src, value);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "spxpubc2_button_next");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, FloatableControl.GetString("SlideShowControl.ImgBtn.Next.ToolTip"));
			output.AddAttribute(HtmlTextWriterAttribute.Title, FloatableControl.GetString("SlideShowControl.ImgBtn.Next.ToolTip"));
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&nbsp;");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "clip19x19 slideshow_button");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Title, "");
			output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:void(0)");
			if (!base.DesignMode)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, ClientID + ".show_full();");
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_FullButton");
			output.AddAttribute(HtmlTextWriterAttribute.Src, value);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "spxpubc2_button_full");
			output.AddAttribute(HtmlTextWriterAttribute.Alt, FloatableControl.GetString("SlideShowControl.ImgBtn.FullSize.ToolTip"));
			output.AddAttribute(HtmlTextWriterAttribute.Title, FloatableControl.GetString("SlideShowControl.ImgBtn.FullSize.ToolTip"));
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.WriteLine();
		}
		if (!base.DesignMode)
		{
			if (layout == LayoutType.Basic)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Type, "text/javascript");
				output.AddAttribute("defer", "defer");
				output.RenderBeginTag(HtmlTextWriterTag.Script);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(ClientID);
				stringBuilder.Append(" = new iws.SlideShowControl('");
				stringBuilder.Append(ClientID);
				stringBuilder.Append("', '");
				stringBuilder.Append(AntiXss.JavaScriptEncode(CultureName, false));
				stringBuilder.Append("', '");
				stringBuilder.Append(AntiXss.JavaScriptEncode(Title, false));
				stringBuilder.Append("', ");
				stringBuilder.Append(Interval);
				stringBuilder.Append(", 1, ");
				stringBuilder.Append(num);
				for (int i = 0; i < Images.Count; i++)
				{
					SlideShowItem slideShowItem = Images[i];
					stringBuilder.Append(", '");
					stringBuilder.Append(AntiXss.JavaScriptEncode(slideShowItem.ImageURL, false));
					stringBuilder.Append("' , '");
					stringBuilder.Append(AntiXss.JavaScriptEncode(slideShowItem.Caption, false));
					stringBuilder.Append("'");
				}
				stringBuilder.Append(");");
				output.Write("var " + ClientID + ";");
				output.Write("setTimeout('");
				output.Write(AntiXss.JavaScriptEncode(stringBuilder.ToString(), false));
				output.Write("', 150);");
				output.RenderEndTag();
			}
			else if (layout == LayoutType.Carousel)
			{
				string text2 = "/" + SPUtility.ContextLayoutsFolder + "/wh/xap/SilverlightSlideShowControl.xap";
				double num2 = 300.0;
				Uri url = HttpContext.Current.Request.Url;
				string text3 = url.AbsoluteUri.Replace(url.PathAndQuery, string.Empty);
				StringBuilder stringBuilder2 = new StringBuilder();
				string text4 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { ClientID, base.IdSeparator, "imageListSpan" });
				output.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				output.AddAttribute(HtmlTextWriterAttribute.Id, text4);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				foreach (SlideShowItem image in Images)
				{
					string value2 = text3 + image.ImageURL.Replace("/images/", "/images/thumbnails/");
					output.AddAttribute(HtmlTextWriterAttribute.Src, value2);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, image.Caption);
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
				}
				output.RenderEndTag();
				stringBuilder2.AppendFormat("{0}={1},", "imageListSpanId", text4);
				output.WriteLine(string.Format(CultureInfo.InvariantCulture, "<div style='height: {0}px; width: {1}px'>\n   <object data='data:application/x-silverlight,' type='application/x-silverlight-2' width='100%' height='100%'>\n       <param name='source' value='{2}'/>\n       <param name='minRuntimeVersion' value='{3}' />\n       <param name='autoUpgrade' value='true' />\n       <param name='initParams' value='{4}' />\n       <a href='https://go.microsoft.com/fwlink/?LinkID=124807' style='text-decoration: none;'>\n           <img src='https://go.microsoft.com/fwlink/?LinkId=108181' alt='{5}' style='border-style: none'/>\n       </a>\n   </object>\n   <iframe style='visibility:hidden;height:0;width:0;border:0px'></iframe>\n</div>", Height.IsEmpty ? num2 : Height.Value, Width.IsEmpty ? 600.0 : Width.Value, text2, "2.0.31005.0", stringBuilder2.ToString(), FloatableControl.GetString("GetSilverlight")));
			}
		}
		output.RenderEndTag();
	}

	private static string ResourcesToJavaScript(string[] resourceKeys)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (resourceKeys != null)
		{
			foreach (string text in resourceKeys)
			{
				stringBuilder.Append("var ");
				stringBuilder.Append(text.Replace('.', '_'));
				stringBuilder.Append("='");
				stringBuilder.Append(AntiXss.JavaScriptEncode(FloatableControl.GetString(text), false));
				stringBuilder.AppendLine("';");
			}
		}
		return stringBuilder.ToString();
	}
}
