using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class WebSiteAgentInstance : ServiceInstance
{
	public class SiteApplication
	{
		public string SiteName { get; set; }

		public string ApplicationPath { get; set; }
	}

	public IEnumerable<SiteApplication> SiteApplications { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(base.ToString());
		stringBuilder.AppendFormat("\tSiteAplications: ");
		if (SiteApplications != null)
		{
			foreach (SiteApplication siteApplication in SiteApplications)
			{
				stringBuilder.AppendFormat(" {0}:{1}", siteApplication.SiteName, siteApplication.ApplicationPath);
			}
		}
		return stringBuilder.ToString();
	}
}
