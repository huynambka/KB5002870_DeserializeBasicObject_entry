using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.ApplicationPages;

internal class SPAndroidAppManifestResponse
{
	public string short_name { get; private set; }

	public string name { get; private set; }

	public List<SPAndroidAppIcon> icons { get; private set; }

	public string start_url { get; private set; }

	public string display { get; private set; }

	public bool prefer_related_applications { get; private set; }

	public List<SPMobileAppEntry> related_applications { get; private set; }

	public SPAndroidAppManifestResponse()
	{
		short_name = "Microsoft SharePoint";
		name = "Microsoft SharePoint";
		display = "standalone";
		icons = new List<SPAndroidAppIcon>();
		icons.Add(new SPAndroidAppIcon());
		prefer_related_applications = true;
		related_applications = new List<SPMobileAppEntry>();
		related_applications.Add(new SPMobileAppEntry());
		string value = HttpContext.Current.Request.QueryString["ReferrerUrl"];
		if (!string.IsNullOrWhiteSpace(value))
		{
			start_url = value;
		}
		else
		{
			start_url = string.Empty;
		}
	}
}
