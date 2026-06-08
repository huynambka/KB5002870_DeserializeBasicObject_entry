using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class StringValue : WebControl, IDesignTimeHtmlProvider
{
	public LocStringId LocId
	{
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			EncodedText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(value));
		}
	}

	public string EncodedText
	{
		get
		{
			return ViewState["EncodedText"] as string;
		}
		set
		{
			ViewState["EncodedText"] = value;
		}
	}

	public string TitleId
	{
		get
		{
			return ViewState["TitleId"] as string;
		}
		set
		{
			ViewState["TitleId"] = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		if (EncodedText != null)
		{
			return EncodedText;
		}
		return string.Empty;
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (EncodedText != null)
		{
			if (TitleId != null && TitleId.Length > 0)
			{
				output.Write("<SPAN");
				HttpEncodingUtility.HtmlAttributeEncode("ID", TitleId, output);
				output.Write("/>");
			}
			output.Write(EncodedText);
		}
	}
}
