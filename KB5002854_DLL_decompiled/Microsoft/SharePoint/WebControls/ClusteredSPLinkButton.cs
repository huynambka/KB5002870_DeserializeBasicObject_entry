using System.Globalization;
using System.IO;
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
public class ClusteredSPLinkButton : SPLinkButton
{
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

	public string ImageClass
	{
		get
		{
			return ViewState["ImageClass"] as string;
		}
		set
		{
			ViewState["ImageClass"] = value;
		}
	}

	public int ImageWidth
	{
		get
		{
			if (!int.TryParse(ViewState["ImageWidth"] as string, out var result))
			{
				return 0;
			}
			return result;
		}
		set
		{
			ViewState["ImageWidth"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public int ImageHeight
	{
		get
		{
			if (!int.TryParse(ViewState["ImageHeight"] as string, out var result))
			{
				return 0;
			}
			return result;
		}
		set
		{
			ViewState["ImageHeight"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public int OffsetX
	{
		get
		{
			if (!int.TryParse(ViewState["OffsetX"] as string, out var result))
			{
				return 0;
			}
			return result;
		}
		set
		{
			ViewState["OffsetX"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public int OffsetY
	{
		get
		{
			if (!int.TryParse(ViewState["OffsetY"] as string, out var result))
			{
				return 0;
			}
			return result;
		}
		set
		{
			ViewState["OffsetY"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	internal override void RenderImageInternal(TextWriter output, string altText, string extraAttribute)
	{
		if (!(output is HtmlTextWriter writer))
		{
			return;
		}
		string imageUrl = base.ImageUrl;
		if (!string.IsNullOrEmpty(imageUrl))
		{
			imageUrl = ResolveClientUrl(SPUtility.GetServerRelativeUrlFromPrefixedUrl(imageUrl));
			if (!string.IsNullOrEmpty(ThemeKey))
			{
				imageUrl = SPUtility.GetThemedImageUrl(imageUrl, ThemeKey);
			}
			ClusteredImage clusteredImage = new ClusteredImage();
			clusteredImage.ImageUrl = imageUrl;
			clusteredImage.Width = ImageWidth;
			clusteredImage.Height = ImageHeight;
			clusteredImage.OffsetX = OffsetX;
			clusteredImage.OffsetY = OffsetY;
			clusteredImage.ClassName = ImageClass;
			clusteredImage.Style.Add(HtmlTextWriterStyle.BorderWidth, "0px");
			if (!string.IsNullOrEmpty(altText))
			{
				clusteredImage.AlternateText = SPHttpUtility.HtmlEncode(altText);
			}
			clusteredImage.RenderControl(writer);
			clusteredImage = null;
		}
	}
}
