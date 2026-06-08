using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ToolbarWithStatus : RepeatedControls
{
	private const string ToolbarBeginButtonBarHtml14 = "<div class=\"ms-toolbarContainer\" width=\"100%\">";

	private const string ToolbarBeginButtonBarHtml = "<div width=\"100%\">";

	private const string ToolbarEndButtonBarHtml = "";

	private const string ToolbarBeginStatusBarHtml = "<div {0} style=\"{1}\" nowrap=\"nowrap\" class=\"ms-consolestatus\" width=\"100%\">";

	private const string ToolbarEndHtml = "</div><div style=\"clear:both\"></div></div>";

	private string statusText;

	private bool showStatus;

	private string statusClientID;

	public string StatusText
	{
		set
		{
			statusText = value;
		}
	}

	public bool ShowStatus
	{
		get
		{
			return showStatus;
		}
		set
		{
			showStatus = value;
		}
	}

	public string StatusBarClientId
	{
		set
		{
			statusClientID = value;
		}
	}

	private string displayStyle
	{
		get
		{
			if (ShowStatus)
			{
				return "display: inline";
			}
			return "display: none";
		}
	}

	private string statusIdString
	{
		get
		{
			if (string.IsNullOrEmpty(statusClientID))
			{
				return "";
			}
			return "id=" + statusClientID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write((SPUtility.ContextCompatibilityLevel >= 15) ? "<div width=\"100%\">" : "<div class=\"ms-toolbarContainer\" width=\"100%\">");
		((RepeatedControls)this).Render(writer);
		writer.Write("");
		writer.Write(string.Format(CultureInfo.InvariantCulture, "<div {0} style=\"{1}\" nowrap=\"nowrap\" class=\"ms-consolestatus\" width=\"100%\">", new object[2]
		{
			SPHttpUtility.HtmlEncode(statusIdString),
			displayStyle
		}));
		writer.Write(SPHttpUtility.HtmlEncode(statusText));
		writer.Write("</div><div style=\"clear:both\"></div></div>");
	}
}
