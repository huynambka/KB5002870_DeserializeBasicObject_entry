using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.SocialData;

internal sealed class SocialSecurityTrimmer : ISocialSecurityTrimmer
{
	internal class UrlsZoneConvertor
	{
		public Dictionary<string, string> ConvertedUrlMap
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public UrlsZoneConvertor()
		{
		}

		public UrlsZoneConvertor(SPSite site, Dictionary<string, List<SPUrlZone>> hosts)
		{
		}

		public void ConvertAllUrlsToCurrentZone(IEnumerator<string> urls)
		{
		}
	}

	internal static Dictionary<Guid, Dictionary<string, List<SPUrlZone>>> alternateHosts;

	internal static object alternateHostsMapLock;

	public SocialSecurityTrimmer()
	{
	}

	internal SocialSecurityTrimmer(SPServiceContext spServiceContext)
	{
	}

	public List<Uri> Trim(List<Uri> target)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Initialize(NameValueCollection nv)
	{
	}

	internal static Dictionary<string, List<SPUrlZone>> GetAlternateHosts(SPWebApplication webApplication)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
