using System;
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
public class ClusteredImage : Image
{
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

	public override Unit Width
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			object obj = ViewState["Width"];
			if (obj == null)
			{
				return Unit.Empty;
			}
			return (Unit)obj;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			ViewState["Width"] = value;
		}
	}

	public override Unit Height
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			object obj = ViewState["Height"];
			if (obj == null)
			{
				return Unit.Empty;
			}
			return (Unit)obj;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			ViewState["Height"] = value;
		}
	}

	public virtual string Float
	{
		get
		{
			object obj = ViewState["Float"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Float"] = value;
		}
	}

	public virtual string ClassName
	{
		get
		{
			object obj = ViewState["ClassName"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ClassName"] = value;
		}
	}

	internal bool UseImportantRule
	{
		get
		{
			object obj = ViewState["UseImportantRule"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["UseImportantRule"] = value;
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		string text = Float;
		string className = ClassName;
		base.Style["position"] = "absolute";
		base.Style["left"] = string.Format(CultureInfo.InvariantCulture, UseImportantRule ? "-{0}px !important" : "-{0}px", new object[1] { OffsetX });
		base.Style["top"] = string.Format(CultureInfo.InvariantCulture, UseImportantRule ? "-{0}px !important" : "-{0}px", new object[1] { OffsetY });
		string text2 = ImageUrl;
		if (!string.IsNullOrEmpty(ThemeKey))
		{
			text2 = SPUtility.GetThemedImageUrl(text2, ThemeKey);
		}
		text2 = SPHttpUtility.HtmlEncode(text2);
		output.Write(string.Format(CultureInfo.InvariantCulture, "<span style=\"height:{0}px;width:{1}px;position:relative;display:inline-block;overflow:hidden;{2}{3}\"{4}{5}>", Convert.ToInt32(Height.Value), Convert.ToInt32(Width.Value), (!string.IsNullOrEmpty(text)) ? "float:" : string.Empty, text, string.IsNullOrEmpty(className) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " class=\"s4-clust {0}\"", new object[1] { className }), string.IsNullOrEmpty(ID) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " id=\"{0}\"", new object[1] { ID })));
		base.Render(output);
		output.Write("</span>");
	}
}
