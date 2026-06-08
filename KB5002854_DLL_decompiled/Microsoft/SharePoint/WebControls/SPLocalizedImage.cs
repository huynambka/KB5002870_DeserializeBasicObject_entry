using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPLocalizedImage : Image
{
	public string ImageFileName
	{
		get
		{
			return ViewState["ImageFileName"] as string;
		}
		set
		{
			ViewState["ImageFileName"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (ImageFileName != null)
		{
			ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(string.Format(CultureInfo.InvariantCulture, "/" + SPUtility.ContextLayoutsFolder + "/{0}/images/{1}", new object[2]
			{
				Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
				ImageFileName
			}), allowHashParameter: false));
		}
	}
}
