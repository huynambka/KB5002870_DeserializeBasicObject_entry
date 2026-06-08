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
public sealed class ApplicationPageLink : HyperLink
{
	public string ApplicationPageFileName
	{
		get
		{
			if (!(ViewState["ApplicationPageFileName"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		set
		{
			ViewState["ApplicationPageFileName"] = value;
		}
	}

	public bool AppendCurrentPageUrl
	{
		get
		{
			object obj = ViewState["AppendCurrentPageUrl"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AppendCurrentPageUrl"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (ApplicationPageFileName.Length > 0)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			string text = contextWeb.Url + "/" + SPUtility.ContextLayoutsFolder + "/" + ApplicationPageFileName;
			if (AppendCurrentPageUrl && (base.Site == null || !base.Site.DesignMode))
			{
				text = text + "?" + SPHttpUtility.UrlKeyValueEncode("Source", Page.Request.RawUrl);
			}
			base.NavigateUrl = SPHttpUtility.UrlPathEncode(text, allowHashParameter: false, encodeUnicodeCharacters: false);
		}
		base.Render(output);
	}
}
