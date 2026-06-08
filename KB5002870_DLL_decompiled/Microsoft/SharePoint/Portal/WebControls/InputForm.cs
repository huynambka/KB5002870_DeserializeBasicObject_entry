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
public class InputForm : Control
{
	public string BackToUrl
	{
		get
		{
			object obj = ViewState["BackToUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["BackToUrl"] = value;
		}
	}

	public string BackToUrlFileName
	{
		get
		{
			object obj = ViewState["BackToUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["BackToUrlFileName"] = value;
			BackToUrlFileContext = BackToUrlFileContext;
		}
	}

	public ResourceFileContext BackToUrlFileContext
	{
		get
		{
			object obj = ViewState["BackToUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["BackToUrlFileContext"] = value;
			if (BackToUrlFileName != null && BackToUrlFileName.Length > 0)
			{
				BackToUrl = ResourceFilePath.GetResourceFileUrl(value, BackToUrlFileName);
			}
			else
			{
				BackToUrl = string.Empty;
			}
		}
	}

	public string BackToTextAtTop
	{
		get
		{
			object obj = ViewState["BackToTextAtTop"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["BackToTextAtTop"] = value;
		}
	}

	public LocStringId BackToTextAtTopLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["BackToTextAtTopLocId"];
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
			ViewState["BackToTextAtTopLocId"] = value;
			BackToTextAtTop = StringResourceManager.GetString(value);
		}
	}

	public int BackToTextAtTopLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)BackToTextAtTopLocId;
		}
		set
		{
			BackToTextAtTopLocId = (LocStringId)value;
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

	public bool ShowRequiredText
	{
		get
		{
			object obj = ViewState["ShowRequiredText"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowRequiredText"] = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<table cellpadding='0' cellspacing='0' border='0' width=\"100%\">");
		if (Description != null && Description.Length > 0)
		{
			output.Write("<tr><td colspan='3' class='ms-descriptiontext' style=\"padding-bottom: 10px;\">");
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Description, (TextWriter)output);
			if (!string.IsNullOrEmpty(HelpLinkText))
			{
				output.Write(" <a href='javascript:HelpWindowKey(\"");
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(HelpLinkKey));
				output.Write("\")'>");
				output.Write(SPHttpUtility.HtmlEncode(HelpLinkText));
				output.Write("</a>");
			}
			if (ShowRequiredText)
			{
				output.Write("<br/><br/><span class='ms-formvalidation'>*</span> ");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)5167), (TextWriter)output);
			}
			output.Write("</td></tr>");
		}
		else if (ShowRequiredText)
		{
			output.Write("<tr><td colspan='3' class='ms-descriptiontext' style=\"padding-top: 8px; padding-bottom: 10px;\">");
			output.Write("<br/><br/><span class='ms-formvalidation'>*</span> ");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)5167), (TextWriter)output);
			output.Write("</td></tr>");
		}
		if (BackToTextAtTop != null && BackToTextAtTop.Length > 0 && BackToUrl != null && BackToUrl.Length > 0)
		{
			output.Write("<tr><td colspan='3' style=\"padding-top: 8px; padding-bottom: 10px;\">");
			output.Write("<table border='0'><tr><td class='ms-propertysheet' width='1'><a id=goBackLinkImgAtTop");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", BackToUrl, output);
			output.Write("><img border=0");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedImageUrl("back.gif"), output);
			output.Write("/></a></td><td class='ms-propertysheet'><a id='goBackLinkTextAtTop'");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", BackToUrl, output);
			output.Write(">");
			SPHttpUtility.HtmlEncode(BackToTextAtTop, (TextWriter)output);
			output.Write("</a></td></tr></table></td><tr>");
		}
		base.Render(output);
		output.Write("</table>");
	}
}
