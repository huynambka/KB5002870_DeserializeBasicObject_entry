using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;

namespace Microsoft.SharePoint.Publishing;

internal class CachedMobileChannelBase
{
	internal const string IsAnyMobileDeviceToken = "$FALLBACKMOBILEUSERAGENTS;";

	public readonly bool IsAnyMobileDevice;

	private static Regex allWhiteSpaceOrEmpty = new Regex("^$", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);

	public int ID { get; private set; }

	public string Alias { get; private set; }

	public string Name { get; private set; }

	public bool IsActive { get; private set; }

	public string[] UserAgentSubstrings { get; private set; }

	public CachedMobileChannelBase(DeviceChannel mobileChannel)
	{
		ID = mobileChannel.ID;
		Alias = mobileChannel.Alias;
		Name = mobileChannel.Name;
		IsActive = mobileChannel.IsActive;
		List<string> list = new List<string>();
		string[] array = mobileChannel.UserAgentSubstrings.ToUpperInvariant().Split("\r\n".ToCharArray());
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!allWhiteSpaceOrEmpty.IsMatch(text))
			{
				list.Add(text);
			}
		}
		ULS.SendTraceTag(6369482u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Number of user agent substrings cached for mobile channel '{0}' is {1}.", Name, list.Count);
		UserAgentSubstrings = list.ToArray();
		IsAnyMobileDevice = UserAgentSubstrings.Length == 1 && UserAgentSubstrings[0].Equals("$FALLBACKMOBILEUSERAGENTS;", StringComparison.Ordinal);
	}

	internal int EstimateSize()
	{
		if (CacheManagerFactory.ObjectCachePerRequestEnabled())
		{
			return 0;
		}
		checked
		{
			int num = CachedObjectUtils.EstimateSize(ID) + CachedObjectUtils.EstimateSize(Alias) + CachedObjectUtils.EstimateSize(Name) + CachedObjectUtils.EstimateSize(IsActive);
			string[] userAgentSubstrings = UserAgentSubstrings;
			foreach (string value in userAgentSubstrings)
			{
				num += CachedObjectUtils.EstimateSize(value);
			}
			return num;
		}
	}
}
