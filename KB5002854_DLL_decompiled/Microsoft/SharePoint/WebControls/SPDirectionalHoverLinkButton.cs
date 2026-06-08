using System.Globalization;
using System.IO;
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
public class SPDirectionalHoverLinkButton : SPLinkButton
{
	public int OffsetX
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTROffsetX;
			}
			return RTLOffsetX;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTROffsetX = (RTLOffsetX = value);
			LTROffsetX = lTROffsetX;
		}
	}

	public int OffsetY
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTROffsetY;
			}
			return RTLOffsetY;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTROffsetY = (RTLOffsetY = value);
			LTROffsetY = lTROffsetY;
		}
	}

	public int LTROffsetX
	{
		get
		{
			if (ViewState["LTROffsetX"] == null)
			{
				return 0;
			}
			return (int)ViewState["LTROffsetX"];
		}
		set
		{
			ViewState["LTROffsetX"] = value;
		}
	}

	public int LTROffsetY
	{
		get
		{
			if (ViewState["LTROffsetY"] == null)
			{
				return 0;
			}
			return (int)ViewState["LTROffsetY"];
		}
		set
		{
			ViewState["LTROffsetY"] = value;
		}
	}

	public int RTLOffsetX
	{
		get
		{
			if (ViewState["RTLOffsetX"] == null)
			{
				return 0;
			}
			return (int)ViewState["RTLOffsetX"];
		}
		set
		{
			ViewState["RTLOffsetX"] = value;
		}
	}

	public int RTLOffsetY
	{
		get
		{
			if (ViewState["RTLOffsetY"] == null)
			{
				return 0;
			}
			return (int)ViewState["RTLOffsetY"];
		}
		set
		{
			ViewState["RTLOffsetY"] = value;
		}
	}

	public int HoverOffsetX
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRHoverOffsetX;
			}
			return RTLHoverOffsetX;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTRHoverOffsetX = (RTLHoverOffsetX = value);
			LTRHoverOffsetX = lTRHoverOffsetX;
		}
	}

	public int HoverOffsetY
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRHoverOffsetY;
			}
			return RTLHoverOffsetY;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTRHoverOffsetY = (RTLHoverOffsetY = value);
			LTRHoverOffsetY = lTRHoverOffsetY;
		}
	}

	public int LTRHoverOffsetX
	{
		get
		{
			if (ViewState["LTRHoverOffsetX"] == null)
			{
				return 0;
			}
			return (int)ViewState["LTRHoverOffsetX"];
		}
		set
		{
			ViewState["LTRHoverOffsetX"] = value;
		}
	}

	public int LTRHoverOffsetY
	{
		get
		{
			if (ViewState["LTRHoverOffsetY"] == null)
			{
				return 0;
			}
			return (int)ViewState["LTRHoverOffsetY"];
		}
		set
		{
			ViewState["LTRHoverOffsetY"] = value;
		}
	}

	public int RTLHoverOffsetX
	{
		get
		{
			if (ViewState["RTLHoverOffsetX"] == null)
			{
				return 0;
			}
			return (int)ViewState["RTLHoverOffsetX"];
		}
		set
		{
			ViewState["RTLHoverOffsetX"] = value;
		}
	}

	public int RTLHoverOffsetY
	{
		get
		{
			if (ViewState["RTLHoverOffsetY"] == null)
			{
				return 0;
			}
			return (int)ViewState["RTLHoverOffsetY"];
		}
		set
		{
			ViewState["RTLHoverOffsetY"] = value;
		}
	}

	public int PressedOffsetX
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRPressedOffsetX;
			}
			return RTLPressedOffsetX;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTRPressedOffsetX = (RTLPressedOffsetX = value);
			LTRPressedOffsetX = lTRPressedOffsetX;
		}
	}

	public int PressedOffsetY
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRPressedOffsetY;
			}
			return RTLPressedOffsetY;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTRPressedOffsetY = (RTLPressedOffsetY = value);
			LTRPressedOffsetY = lTRPressedOffsetY;
		}
	}

	public int LTRPressedOffsetX
	{
		get
		{
			if (ViewState["LTRPressedOffsetX"] == null)
			{
				return 0;
			}
			return (int)ViewState["LTRPressedOffsetX"];
		}
		set
		{
			ViewState["LTRPressedOffsetX"] = value;
		}
	}

	public int LTRPressedOffsetY
	{
		get
		{
			if (ViewState["LTRPressedOffsetY"] == null)
			{
				return 0;
			}
			return (int)ViewState["LTRPressedOffsetY"];
		}
		set
		{
			ViewState["LTRPressedOffsetY"] = value;
		}
	}

	public int RTLPressedOffsetX
	{
		get
		{
			if (ViewState["RTLPressedOffsetX"] == null)
			{
				return 0;
			}
			return (int)ViewState["RTLPressedOffsetX"];
		}
		set
		{
			ViewState["RTLPressedOffsetX"] = value;
		}
	}

	public int RTLPressedOffsetY
	{
		get
		{
			if (ViewState["RTLPressedOffsetY"] == null)
			{
				return 0;
			}
			return (int)ViewState["RTLPressedOffsetY"];
		}
		set
		{
			ViewState["RTLPressedOffsetY"] = value;
		}
	}

	public Unit ImageWidth
	{
		get
		{
			if (ViewState["ImageWidth"] == null)
			{
				return 0;
			}
			return (Unit)ViewState["ImageWidth"];
		}
		set
		{
			ViewState["ImageWidth"] = value;
		}
	}

	public Unit ImageHeight
	{
		get
		{
			if (ViewState["ImageHeight"] == null)
			{
				return 0;
			}
			return (Unit)ViewState["ImageHeight"];
		}
		set
		{
			ViewState["ImageHeight"] = value;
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

	public string LabelClass
	{
		get
		{
			return ViewState["LabelClass"] as string;
		}
		set
		{
			ViewState["LabelClass"] = value;
		}
	}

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

	public bool RenderImageAfterText
	{
		get
		{
			object obj = ViewState["RenderImageAfterText"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["RenderImageAfterText"] = value;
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
			ClusteredDirectionalImage clusteredDirectionalImage = new ClusteredDirectionalImage();
			clusteredDirectionalImage.ImageUrl = imageUrl;
			clusteredDirectionalImage.Width = ImageWidth;
			clusteredDirectionalImage.Height = ImageHeight;
			clusteredDirectionalImage.LTROffsetX = LTROffsetX;
			clusteredDirectionalImage.LTROffsetY = LTROffsetY;
			clusteredDirectionalImage.RTLOffsetX = RTLOffsetX;
			clusteredDirectionalImage.RTLOffsetY = RTLOffsetY;
			clusteredDirectionalImage.ClassName = ImageClass;
			clusteredDirectionalImage.UseImportantRule = false;
			clusteredDirectionalImage.Style.Add(HtmlTextWriterStyle.BorderWidth, "0px");
			if (!string.IsNullOrEmpty(altText))
			{
				clusteredDirectionalImage.AlternateText = SPHttpUtility.HtmlEncode(altText);
			}
			clusteredDirectionalImage.RenderControl(writer);
			clusteredDirectionalImage = null;
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		string format = "this.querySelector('img').style.left='-{0}px'; this.querySelector('img').style.top='-{1}px';";
		writer.AddAttribute("onmouseover", string.Format(CultureInfo.InvariantCulture, format, new object[2] { HoverOffsetX, HoverOffsetY }));
		writer.AddAttribute("onmouseout", string.Format(CultureInfo.InvariantCulture, format, new object[2] { OffsetX, OffsetY }));
		writer.AddAttribute("onmousedown", string.Format(CultureInfo.InvariantCulture, format, new object[2] { PressedOffsetX, PressedOffsetY }));
		base.AddAttributesToRender(writer);
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		if (HasControls())
		{
			base.RenderContents(output);
			return;
		}
		if (RenderImageAfterText)
		{
			RenderTextCore(output);
		}
		else
		{
			RenderImageCore(output);
		}
		if (!string.IsNullOrEmpty(base.ImageUrl) && !string.IsNullOrEmpty(base.Text))
		{
			output.Write("&#160;");
		}
		if (RenderImageAfterText)
		{
			RenderImageCore(output);
		}
		else
		{
			RenderTextCore(output);
		}
	}

	private void RenderImageCore(HtmlTextWriter output)
	{
		if (!string.IsNullOrEmpty(ToolTip))
		{
			RenderImage(output, ToolTip, null);
		}
		else
		{
			RenderImage(output, null, null);
		}
	}

	private void RenderTextCore(HtmlTextWriter output)
	{
		if (!string.IsNullOrEmpty(LabelClass))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, LabelClass);
		}
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.Write(SPHttpUtility.HtmlEncode(base.Text));
		output.RenderEndTag();
	}
}
