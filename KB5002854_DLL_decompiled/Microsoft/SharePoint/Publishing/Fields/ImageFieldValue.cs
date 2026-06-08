using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImageFieldValue : HtmlTagValue
{
	public string ImageUrl
	{
		get
		{
			return base[HtmlTextWriterAttribute.Src];
		}
		set
		{
			base[HtmlTextWriterAttribute.Src] = value;
		}
	}

	public string Hyperlink
	{
		get
		{
			return base[HtmlTextWriterAttribute.Href];
		}
		set
		{
			base[HtmlTextWriterAttribute.Href] = value;
		}
	}

	public bool OpenHyperlinkInNewWindow
	{
		get
		{
			return !string.IsNullOrEmpty(base[HtmlTextWriterAttribute.Target]);
		}
		set
		{
			base[HtmlTextWriterAttribute.Target] = (value ? "_blank" : string.Empty);
		}
	}

	public string Alignment
	{
		get
		{
			return base[HtmlTextWriterAttribute.Align];
		}
		set
		{
			base[HtmlTextWriterAttribute.Align] = value;
		}
	}

	public string AlternateText
	{
		get
		{
			return base[HtmlTextWriterAttribute.Alt];
		}
		set
		{
			base[HtmlTextWriterAttribute.Alt] = value;
		}
	}

	public int BorderWidth
	{
		get
		{
			return Serializer.Int32FromString(base[HtmlTextWriterAttribute.Border]);
		}
		set
		{
			string value2 = Serializer.Int32ToString(value, 0);
			base[HtmlTextWriterAttribute.Border] = value2;
		}
	}

	public int Height
	{
		get
		{
			return Serializer.Int32FromString(base[HtmlTextWriterAttribute.Height]);
		}
		set
		{
			base[HtmlTextWriterAttribute.Height] = Serializer.Int32ToString(value, 1);
		}
	}

	public int HorizontalSpacing
	{
		get
		{
			return Serializer.Int32FromString(base["HSpace"]);
		}
		set
		{
			base["HSpace"] = Serializer.Int32ToString(value, 0);
		}
	}

	public int VerticalSpacing
	{
		get
		{
			return Serializer.Int32FromString(base["VSpace"]);
		}
		set
		{
			base["VSpace"] = Serializer.Int32ToString(value, 0);
		}
	}

	public int Width
	{
		get
		{
			return Serializer.Int32FromString(base[HtmlTextWriterAttribute.Width]);
		}
		set
		{
			base[HtmlTextWriterAttribute.Width] = Serializer.Int32ToString(value, 1);
		}
	}

	public ImageFieldValue()
		: base(HtmlTextWriterTag.Img)
	{
	}

	public ImageFieldValue(string inputHtml)
		: base(inputHtml, HtmlTextWriterTag.Img)
	{
	}

	private void UpdateStyleProperty()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "BORDER: {0}px solid; ", new object[1] { base[HtmlTextWriterAttribute.Border] });
		if ((SPContext.Current == null || SPContext.Current.Web.UIVersion >= 4) && (HorizontalSpacing > 0 || VerticalSpacing > 0))
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "MARGIN: {0}px {1}px; ", new object[2]
			{
				base["VSpace"],
				base["HSpace"]
			});
			text += text2;
		}
		base[HtmlTextWriterAttribute.Style] = text;
	}

	internal override HtmlControl getHtmlControl()
	{
		UpdateStyleProperty();
		if (!string.IsNullOrEmpty(Hyperlink))
		{
			HtmlControl htmlControl = new HtmlGenericControl(HtmlTextWriterTag.A.ToString());
			htmlControl.Controls.Add(base.getHtmlControl());
			htmlControl.Attributes[HtmlTextWriterAttribute.Href.ToString()] = Hyperlink;
			htmlControl.Attributes[HtmlTextWriterAttribute.Target.ToString()] = base[HtmlTextWriterAttribute.Target];
			return htmlControl;
		}
		return base.getHtmlControl();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		if (string.IsNullOrEmpty(ImageUrl))
		{
			return string.Empty;
		}
		UpdateStyleProperty();
		if (string.IsNullOrEmpty(Hyperlink))
		{
			return base.ToString();
		}
		HtmlTagValue htmlTagValue = new HtmlTagValue(HtmlTextWriterTag.A);
		htmlTagValue[HtmlTextWriterAttribute.Href] = Hyperlink;
		htmlTagValue[HtmlTextWriterAttribute.Target] = base[HtmlTextWriterAttribute.Target];
		string innerText = base.ToString();
		return htmlTagValue.ToStringInternal(innerText);
	}
}
