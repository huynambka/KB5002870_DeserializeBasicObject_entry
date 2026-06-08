using System;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SPAndroidAppManifest : UnsecuredLayoutsPageBase
{
	private static Guid spAndroidAppManifestKillSwitch = new Guid("4295C1E2-19BD-4923-8193-7B16BCC9DB8C");

	protected override bool AllowAnonymousAccess => true;

	protected override void OnPreRender(EventArgs e)
	{
		SetHeaders();
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!SPKillSwitch.IsActivated(spAndroidAppManifestKillSwitch, "2/27/2017", "spAndroidAppManifestKillSwitch"))
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			SPAndroidAppManifestResponse obj = new SPAndroidAppManifestResponse();
			string value = javaScriptSerializer.Serialize(obj);
			writer.Write(value);
		}
	}

	private void SetHeaders()
	{
		((Page)this).Response.ContentType = "application/manifest+json";
	}
}
