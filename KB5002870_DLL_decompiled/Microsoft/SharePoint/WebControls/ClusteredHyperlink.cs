using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ClusteredHyperlink : HyperLink
{
	private bool m_IsClustered;

	public virtual int OffsetX
	{
		get
		{
			object obj = ViewState["OffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["OffsetX"] = value;
			m_IsClustered = true;
		}
	}

	public virtual int OffsetY
	{
		get
		{
			object obj = ViewState["OffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["OffsetY"] = value;
			m_IsClustered = true;
		}
	}

	public bool TouchMode { get; set; }

	public int TouchModeHeight { get; set; }

	public int TouchModeWidth { get; set; }

	public int TouchModePaddingLeft { get; set; }

	public int TouchModePaddingTop { get; set; }

	public int TouchModePaddingRight { get; set; }

	public int TouchModePaddingBottom { get; set; }

	public string ThemeKey
	{
		get
		{
			return ViewState["ThemeKey"] as string;
		}
		set
		{
			ViewState["ThemeKey"] = value;
		}
	}

	public virtual string AlternateText
	{
		get
		{
			object obj = ViewState["AlternateText"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["AlternateText"] = value;
		}
	}

	protected virtual bool UseImportant => true;

	public virtual string OuterCssClass
	{
		get
		{
			object obj = ViewState["OuterCssClass"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["OuterCssClass"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (m_IsClustered)
		{
			if (!TouchMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Height, Height.Value.ToString(CultureInfo.InvariantCulture));
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.Value.ToString(CultureInfo.InvariantCulture));
				output.AddStyleAttribute(HtmlTextWriterStyle.Position, "relative");
				output.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
				output.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "hidden");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "s4-clust" + (string.IsNullOrEmpty(OuterCssClass) ? string.Empty : (" " + SPHttpUtility.HtmlEncode(OuterCssClass))));
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				base.RenderBeginTag(output);
				if (!string.IsNullOrEmpty(ImageUrl))
				{
					string altText = GetAltText();
					string imageUrl = GetImageUrl();
					output.AddAttribute(HtmlTextWriterAttribute.Src, imageUrl);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(altText));
					output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0");
					output.AddStyleAttribute(HtmlTextWriterStyle.Position, "absolute");
					output.AddStyleAttribute(HtmlTextWriterStyle.Left, string.Format(CultureInfo.InvariantCulture, "-{0}px{1}", new object[2]
					{
						OffsetX.ToString(CultureInfo.InvariantCulture),
						UseImportant ? " !important" : string.Empty
					}));
					output.AddStyleAttribute(HtmlTextWriterStyle.Top, string.Format(CultureInfo.InvariantCulture, "-{0}px{1}", new object[2]
					{
						OffsetY.ToString(CultureInfo.InvariantCulture),
						UseImportant ? " !important" : string.Empty
					}));
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
					base.RenderChildren(output);
					base.RenderEndTag(output);
					output.RenderEndTag();
				}
				return;
			}
			double value = Height.Value;
			double value2 = Width.Value;
			Height = TouchModeHeight;
			Width = TouchModeWidth;
			if (!string.IsNullOrEmpty(OuterCssClass))
			{
				if (string.IsNullOrWhiteSpace(CssClass))
				{
					CssClass = SPHttpUtility.HtmlEncode(OuterCssClass);
				}
				else
				{
					CssClass = CssClass + " " + SPHttpUtility.HtmlEncode(OuterCssClass);
				}
			}
			base.RenderBeginTag(output);
			output.Write(string.Format(CultureInfo.InvariantCulture, "<span style=\"display:inline-block;overflow:hidden;height:{0}px;width:{1}px;padding-left:{2}px;padding-top:{3}px;padding-right:{4}px;padding-bottom:{5}px;\">", value.ToString(CultureInfo.InvariantCulture), value2.ToString(CultureInfo.InvariantCulture), TouchModePaddingLeft, TouchModePaddingTop, TouchModePaddingRight, TouchModePaddingBottom));
			if (!string.IsNullOrEmpty(ImageUrl))
			{
				string altText2 = GetAltText();
				string imageUrl2 = GetImageUrl();
				output.Write(string.Format(CultureInfo.InvariantCulture, "<span style=\"height:{0}px;width:{1}px;position:relative;display:inline-block;overflow:hidden;\" class=\"s4-clust\">", new object[2]
				{
					value.ToString(CultureInfo.InvariantCulture),
					value2.ToString(CultureInfo.InvariantCulture)
				}));
				output.Write(string.Format(CultureInfo.InvariantCulture, "<img src=\"{0}\"{1} style=\"border:0;position:absolute;left:-{2}px{4};top:-{3}px{4};\" />", imageUrl2, string.Format(CultureInfo.InvariantCulture, " alt=\"{0}\"", new object[1] { SPHttpUtility.HtmlEncode(altText2) }), OffsetX, OffsetY, UseImportant ? " !important" : string.Empty));
				output.Write("</span>");
				output.Write("</span>");
			}
			base.RenderChildren(output);
			base.RenderEndTag(output);
		}
		else
		{
			CssClass = CssClass + " " + OuterCssClass;
			base.Render(output);
		}
	}

	private string GetImageUrl()
	{
		string text = SPUtility.GetUrlFromLCIDTokenUrl(ImageUrl);
		if (!string.IsNullOrEmpty(ThemeKey))
		{
			text = SPUtility.GetThemedImageUrl(text, ThemeKey);
		}
		return SPHttpUtility.HtmlEncode(text);
	}

	private string GetAltText()
	{
		if (!string.IsNullOrEmpty(AlternateText))
		{
			return AlternateText;
		}
		if (!string.IsNullOrEmpty(Text))
		{
			return Text;
		}
		return string.Empty;
	}
}
