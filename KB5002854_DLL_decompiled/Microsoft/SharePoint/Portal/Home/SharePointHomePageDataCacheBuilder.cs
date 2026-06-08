using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal.Home;

internal static class SharePointHomePageDataCacheBuilder
{
	public static Dictionary<string, SharePointHomeDataCacheEntry> Build(SPSite mySite, string mySiteUrl)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		if (mySite == null || string.IsNullOrWhiteSpace(mySiteUrl))
		{
			return null;
		}
		Dictionary<string, SharePointHomeDataCacheEntry> dictionary = new Dictionary<string, SharePointHomeDataCacheEntry>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageDataCacheBuilder-Build", TaggingUtilities.ReserveTag(19739405u), TaggingUtilities.ReserveTag(19739406u), TaggingUtilities.ReserveTag(19739407u), (SPLogType)0))
		{
			try
			{
				SPList val = mySite.RootWeb.Lists["SharePointHomeCacheList"];
				SPQuery val2 = new SPQuery();
				val2.Query = CacheListQueryBuilder();
				val2.ViewFields = "<FieldRef Name='Title'/><FieldRef Name='Value'/><FieldRef Name='HashCode'/><FieldRef Name='CacheVersion'/>";
				val2.ViewFieldsOnly = true;
				SPListItemCollection items = val.GetItems(val2);
				if (items == null)
				{
					ULS.SendTraceTag(19739408u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "An exception occurred in SharePointHomePageDataCacheBuilder-Build in query from mySite.RootWeb.Lists[{0}]", "SharePointHomeCacheList");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739409u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageAspx-BuildSharePointHomePageDataCache: mySite.RootWeb.Lists[{0}] is empty", new object[1] { "SharePointHomeCacheList" }));
					return null;
				}
				for (int i = 0; i < ((SPBaseCollection)items).Count; i = checked(i + 1))
				{
					SharePointHomeDataCacheEntry sharePointHomeDataCacheEntry = new SharePointHomeDataCacheEntry();
					sharePointHomeDataCacheEntry.cacheValue = ((SPItem)items[i])["Value"] as string;
					sharePointHomeDataCacheEntry.cacheContext = new SharePointHomeDataCacheContext
					{
						ListItemId = ((SPItem)items[i]).ID,
						Hash = (((SPItem)items[i])["HashCode"] as string),
						Version = (((SPItem)items[i])["CacheVersion"] as string),
						Time = DateTime.SpecifyKind((DateTime)items[i][SPBuiltInFieldId.Modified], DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture),
						MySiteUrl = mySiteUrl
					};
					SharePointHomeDataCacheEntry value = sharePointHomeDataCacheEntry;
					dictionary.Add(items[i][SPBuiltInFieldId.Title].ToString(), value);
				}
				if (((SPBaseCollection)items).Count < SharePointHomePageConstants.SharePointHomeCacheKeys.Length)
				{
					bool allowUnsafeUpdates = mySite.RootWeb.AllowUnsafeUpdates;
					mySite.RootWeb.AllowUnsafeUpdates = true;
					string[] sharePointHomeCacheKeys = SharePointHomePageConstants.SharePointHomeCacheKeys;
					foreach (string text in sharePointHomeCacheKeys)
					{
						if (!dictionary.ContainsKey(text))
						{
							SPListItem val3 = val.AddItem();
							val3[SPBuiltInFieldId.Title] = text;
							try
							{
								((SPItem)val3).Update();
								dictionary.Add(text, new SharePointHomeDataCacheEntry
								{
									cacheContext = new SharePointHomeDataCacheContext
									{
										ListItemId = ((SPItem)val3).ID,
										Time = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
										MySiteUrl = mySiteUrl
									}
								});
							}
							catch (Exception ex)
							{
								ULS.SendExceptionTag(19739410u, ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in SharePointHomePageDataCacheBuilder-Build while updating mySite.RootWeb");
							}
						}
					}
					mySite.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(19739411u, ULSCat.msoulscat_SPS_BusinessData, ex2, "An exception occurred in SharePointHomePageDataCacheBuilder-Build");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739412u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageDataCacheBuilder-Build Exception: {0}", new object[1] { ex2.Message }));
			}
		}
		return dictionary;
	}

	public static Dictionary<string, SharePointHomeDataCacheEntry> BuildFromPersonalCache()
	{
		Dictionary<string, SharePointHomeDataCacheEntry> dictionary = new Dictionary<string, SharePointHomeDataCacheEntry>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageDataCacheBuilder-BuildFromPersonalCache", TaggingUtilities.ReserveTag(22054434u), TaggingUtilities.ReserveTag(22054435u), TaggingUtilities.ReserveTag(22054464u), (SPLogType)0))
		{
			try
			{
				PersonalCache personalCache = new PersonalCache();
				PersonalCacheItem[] array = personalCache.ReadCacheOrCreate(SPResourcePath.FromDecodedUrl(string.Empty), SharePointHomePageConstants.SharePointHomeCacheKeys, createIfMissing: true);
				PersonalCacheItem[] array2 = array;
				foreach (PersonalCacheItem personalCacheItem in array2)
				{
					dictionary.Add(personalCacheItem.CacheKey, new SharePointHomeDataCacheEntry
					{
						cacheContext = new SharePointHomeDataCacheContext
						{
							ListItemId = personalCacheItem.ListItemId,
							Hash = personalCacheItem.CacheValueHash,
							Version = personalCacheItem.CacheVersion,
							Time = personalCacheItem.ModifiedTimeUtc.ToString("o", CultureInfo.InvariantCulture)
						},
						cacheValue = personalCacheItem.CacheValue
					});
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22054465u, ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in SharePointHomePageDataCacheBuilder-BuildFromPersonalCache");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22054466u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageDataCacheBuilder-BuildFromPersonalCache Exception: {0}", new object[1] { ex.Message }));
			}
		}
		return dictionary;
	}

	private static string CacheListQueryBuilder()
	{
		if (SharePointHomePageConstants.SharePointHomeCacheKeys.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		Stack<StringBuilder> stack = new Stack<StringBuilder>();
		string[] sharePointHomeCacheKeys = SharePointHomePageConstants.SharePointHomeCacheKeys;
		foreach (string text in sharePointHomeCacheKeys)
		{
			stack.Push(new StringBuilder("<Eq><FieldRef Name='Title'/><Value Type='Text'><![CDATA[" + text + "]]></Value></Eq>"));
		}
		StringBuilder value = new StringBuilder();
		while (stack.Count > 0)
		{
			value = stack.Pop();
			if (stack.Count > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder("<Or>");
				stringBuilder2.Append(value).Append(stack.Pop()).Append("</Or>");
				stack.Push(stringBuilder2);
			}
		}
		stringBuilder.Append(value);
		stringBuilder.Append("</Where>");
		return stringBuilder.ToString();
	}
}
