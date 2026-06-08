using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[DataContract]
internal sealed class SPAppSiteContexts
{
	internal const int MaxSiteContextsCount = 5;

	[ClientCallableProperty(SetProperty = false)]
	[DataMember]
	internal List<SPAppSiteContext> SiteContexts { get; private set; }

	internal SPAppSiteContexts()
	{
		SiteContexts = null;
	}

	internal bool PushSiteContext(string siteUrl)
	{
		bool flag = true;
		if (SiteContexts == null)
		{
			SiteContexts = new List<SPAppSiteContext>();
		}
		for (int i = 0; i < SiteContexts.Count; i++)
		{
			if (SiteContexts[i].SiteUrl == siteUrl)
			{
				if (i == 0)
				{
					flag = false;
				}
				else
				{
					SiteContexts.RemoveAt(i);
				}
				break;
			}
		}
		if (flag)
		{
			SPAppSiteContext item = new SPAppSiteContext(siteUrl);
			SiteContexts.Insert(0, item);
			for (int i = 5; i < SiteContexts.Count; i++)
			{
				SiteContexts.RemoveAt(i);
			}
		}
		return flag;
	}
}
