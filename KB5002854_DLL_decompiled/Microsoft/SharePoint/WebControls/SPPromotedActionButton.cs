using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class SPPromotedActionButton : LinkButton
{
	private ClusteredImage m_image;

	public virtual string ImageUrl
	{
		get
		{
			object obj = ViewState["ImageUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ImageUrl"] = value;
		}
	}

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
		}
	}

	public virtual int HoverOffsetX
	{
		get
		{
			object obj = ViewState["HoverOffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["HoverOffsetX"] = value;
		}
	}

	public virtual int HoverOffsetY
	{
		get
		{
			object obj = ViewState["HoverOffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["HoverOffsetY"] = value;
		}
	}

	public override Unit Width
	{
		get
		{
			object obj = ViewState["Width"];
			if (obj == null)
			{
				return Unit.Empty;
			}
			return (Unit)obj;
		}
		set
		{
			ViewState["Width"] = value;
		}
	}

	public override Unit Height
	{
		get
		{
			object obj = ViewState["Height"];
			if (obj == null)
			{
				return Unit.Empty;
			}
			return (Unit)obj;
		}
		set
		{
			ViewState["Height"] = value;
		}
	}

	public virtual string ThemeKey
	{
		get
		{
			object obj = ViewState["ThemeKey"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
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

	public override string Text
	{
		get
		{
			object obj = ViewState["Text"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!string.IsNullOrEmpty(ImageUrl))
		{
			m_image = new ClusteredImage();
			m_image.Width = Width;
			m_image.Height = Height;
			m_image.OffsetX = OffsetX;
			m_image.OffsetY = OffsetY;
			m_image.ImageUrl = ImageUrl;
			m_image.ThemeKey = ThemeKey;
			m_image.ClassName = "ms-promotedActionButton-icon";
			m_image.AlternateText = (string.IsNullOrEmpty(AlternateText) ? Text : AlternateText);
			m_image.UseImportantRule = false;
			Controls.Add(m_image);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssClass = "ms-promotedActionButton";
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (m_image != null)
		{
			writer.AddAttribute("onmouseover", string.Format(CultureInfo.InvariantCulture, "this.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.style.top='-{1}px';", new object[2] { HoverOffsetX, HoverOffsetY }));
			writer.AddAttribute("onmouseout", string.Format(CultureInfo.InvariantCulture, "this.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.style.top='-{1}px';", new object[2] { OffsetX, OffsetY }));
		}
		base.AddAttributesToRender(writer);
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		if (m_image != null)
		{
			m_image.RenderControl(output);
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-promotedActionButton-text");
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.Write(SPHttpUtility.HtmlEncode(Text));
		output.RenderEndTag();
	}
}
