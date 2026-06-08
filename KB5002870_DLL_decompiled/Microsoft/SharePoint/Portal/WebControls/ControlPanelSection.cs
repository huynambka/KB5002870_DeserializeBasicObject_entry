using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ControlPanelSection : Control
{
	protected string ImageUrl;

	public string Title
	{
		get
		{
			object obj = ViewState["Title"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Title"] = value;
		}
	}

	public LocStringId TitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TitleLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TitleLocId"] = value;
			Title = StringResourceManager.GetString(value);
		}
	}

	public int TitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TitleLocId;
		}
		set
		{
			TitleLocId = (LocStringId)value;
		}
	}

	public string Description
	{
		get
		{
			object obj = ViewState["Description"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Description"] = value;
		}
	}

	public LocStringId DescriptionLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["DescriptionLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["DescriptionLocId"] = value;
			Description = StringResourceManager.GetString(value);
		}
	}

	public int DescriptionLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)DescriptionLocId;
		}
		set
		{
			DescriptionLocId = (LocStringId)value;
		}
	}

	public string ImageUrlFileName
	{
		get
		{
			object obj = ViewState["ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrlFileName"] = value;
			ImageUrlFileContext = ImageUrlFileContext;
		}
	}

	public ResourceFileContext ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrlFileContext"] = value;
			if (ImageUrlFileName != null && ImageUrlFileName.Length > 0)
			{
				ImageUrl = ResourceFilePath.GetResourceFileUrl(value, ImageUrlFileName);
			}
			else
			{
				ImageUrl = string.Empty;
			}
		}
	}

	public string HelpLinkText
	{
		get
		{
			object obj = ViewState["HelpLinkText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["HelpLinkText"] = value;
		}
	}

	public LocStringId HelpLinkTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["HelpLinkTextLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["HelpLinkTextLocId"] = value;
			HelpLinkText = StringResourceManager.GetString(value);
		}
	}

	public int HelpLinkTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)HelpLinkTextLocId;
		}
		set
		{
			HelpLinkTextLocId = (LocStringId)value;
		}
	}

	public string HelpLinkKey
	{
		get
		{
			object obj = ViewState["HelpLinkKey"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["HelpLinkKey"] = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr><td colspan=5\theight=10></td></tr>");
		output.Write("<tr><td colspan=5\twidth=\"100%\" class=ms-sectionheader>");
		if (Title != null)
		{
			SPHttpUtility.HtmlEncode(Title, (TextWriter)output);
		}
		output.Write("</td></tr>");
		output.Write("<tr><td colspan=5\theight=2></td></tr>");
		output.Write("<tr><td colspan=5\tclass=ms-sectionline height=1></td></tr>");
		output.Write("<tr><td colspan=5\theight=2></td></tr>");
		output.Write("<tr valign=top><td width=1>");
		if (ImageUrl != null && ImageUrl.Length > 0)
		{
			output.Write("<img alt=\"\"\t");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl, output);
			output.Write(" hspace=5\tvspace=5>");
		}
		output.Write("</td><td colspan=4 class=ms-descriptiontext>");
		if (Description != null)
		{
			SPHttpUtility.HtmlEncode(Description, (TextWriter)output);
			if (!string.IsNullOrEmpty(HelpLinkText))
			{
				output.Write(" <a href=javascript:HelpWindowKey(\"");
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(HelpLinkKey));
				output.Write("\")>");
				output.Write(SPHttpUtility.HtmlEncode(HelpLinkText));
				output.Write("</a>");
			}
		}
		output.Write("</td></tr>");
		base.Render(output);
		output.Write("<tr><td></td><td>&nbsp;</td></tr>");
	}
}
