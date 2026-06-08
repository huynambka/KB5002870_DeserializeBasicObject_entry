using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Utilities;

public sealed class SiteSubscriptionLookup : ISiteSubscriptionLookup
{
	private readonly byte[] orgIdToSiteSubMappings;

	private readonly byte[] siteSubToOrgIdMappings;

	public SiteSubscriptionLookup()
		: this(ReadDefaultSiteSubscriptionMap())
	{
	}

	internal SiteSubscriptionLookup(byte[] orgIdToSiteSubMappings)
	{
		if (orgIdToSiteSubMappings != null && orgIdToSiteSubMappings.Length % 32 == 0)
		{
			this.orgIdToSiteSubMappings = orgIdToSiteSubMappings;
			siteSubToOrgIdMappings = ReverseMap(orgIdToSiteSubMappings);
		}
		else
		{
			ULS.SendTraceTag(21501763u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Site subscription map for SiteSubscriptionLookup is missing or corrupted");
		}
	}

	public Guid GetSiteSubscription(Guid orgId)
	{
		return GetGuidMapping(orgId, orgIdToSiteSubMappings);
	}

	public Guid GetOrgId(Guid siteSubscriptionId)
	{
		return GetGuidMapping(siteSubscriptionId, siteSubToOrgIdMappings);
	}

	private static byte[] ReadDefaultSiteSubscriptionMap()
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Resources\\Onboarding");
		if (!string.IsNullOrEmpty(currentGenericSetupPath))
		{
			string text = Path.Combine(currentGenericSetupPath, "sitesubmap.bin");
			if (File.Exists(text))
			{
				return File.ReadAllBytes(text);
			}
			ULS.SendTraceTag(21501764u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "SiteSubscriptionLookup could not find site subscription map at {0}", new object[1] { text });
		}
		else
		{
			ULS.SendTraceTag(21501765u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "SiteSubscriptionLookup could not resolve folder with site subscription map");
		}
		return null;
	}

	private byte[] ReverseMap(byte[] map)
	{
		List<Tuple<Guid, int>> list = new List<Tuple<Guid, int>>(map.Length / 32);
		for (int i = 0; i < map.Length / 32; i++)
		{
			byte[] array = new byte[16];
			Buffer.BlockCopy(map, i * 32 + 16, array, 0, 16);
			list.Add(Tuple.Create(new Guid(array), i));
		}
		list.Sort((Tuple<Guid, int> tuple, Tuple<Guid, int> other) => tuple.Item1.CompareTo(other.Item1));
		byte[] array2 = new byte[map.Length];
		int num = 0;
		foreach (Tuple<Guid, int> item in list)
		{
			Buffer.BlockCopy(map, item.Item2 * 32 + 16, array2, num, 16);
			Buffer.BlockCopy(map, item.Item2 * 32, array2, num + 16, 16);
			num += 32;
		}
		return array2;
	}

	private Guid GetGuidMapping(Guid key, byte[] mappings)
	{
		if (mappings == null || mappings.Length % 32 != 0)
		{
			throw new InvalidDataException("Requested map is missing or corrupted!");
		}
		return BinarySearchForGuidMapping(key, mappings, 0, mappings.Length / 32);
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
