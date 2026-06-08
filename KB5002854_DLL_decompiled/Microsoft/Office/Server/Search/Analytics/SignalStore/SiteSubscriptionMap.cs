using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

public sealed class SiteSubscriptionMap : ISiteSubscriptionMap
{
	private readonly byte[] siteSubMap;

	public SiteSubscriptionMap()
	{
		string text = Path.Combine(SPUtility.GetCurrentGenericSetupPath("Resources\\Onboarding"), "sitesubmap.bin");
		if (File.Exists(text))
		{
			siteSubMap = File.ReadAllBytes(text);
			return;
		}
		ULS.SendTraceTag(20722339u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "SiteSubscriptionLookup: Could not find the site subscription map at {0}", text);
	}

	public bool TryGetSiteSubscription(Guid orgId, out Guid siteSubscriptionId)
	{
		if (siteSubMap == null)
		{
			siteSubscriptionId = Guid.Empty;
			return false;
		}
		try
		{
			siteSubscriptionId = GetSiteSubscription(orgId, siteSubMap);
		}
		catch (InvalidDataException ex)
		{
			ULS.SendTraceTag(20722368u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "SiteSubscriptionLookup: Site subscription map is corrupted: {0}", ex);
			siteSubscriptionId = Guid.Empty;
			return false;
		}
		return true;
	}

	private Guid GetSiteSubscription(Guid companyId, byte[] siteSubMappings)
	{
		if (siteSubMappings.Length % 32 != 0)
		{
			throw new InvalidDataException("bytes length should be a multiple of 32");
		}
		return BinarySearchForGuidMapping(companyId, siteSubMappings, 0, siteSubMappings.Length / 32);
	}

	private Guid BinarySearchForGuidMapping(Guid key, byte[] bytes, int startIndex, int endIndex)
	{
		if (startIndex == endIndex)
		{
			return key;
		}
		int num = startIndex + (endIndex - startIndex) / 2;
		byte[] array = new byte[16];
		Buffer.BlockCopy(bytes, num * 32, array, 0, 16);
		Guid value = new Guid(array);
		int num2 = key.CompareTo(value);
		if (num2 > 0)
		{
			return BinarySearchForGuidMapping(key, bytes, num + 1, endIndex);
		}
		if (num2 < 0)
		{
			return BinarySearchForGuidMapping(key, bytes, startIndex, num);
		}
		byte[] array2 = new byte[16];
		Buffer.BlockCopy(bytes, num * 32 + 16, array2, 0, 16);
		return new Guid(array2);
	}
}
