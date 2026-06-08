using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.Home;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class MySiteListCacheDelegateControl : Control, IFormDelegateControlSource
{
	private const string PageUniqueIdKey = "PageUniqueId";

	private const string StringBuilderKey = "StringBuilder";

	private const string MySiteUrlKey = "MySiteUrl";

	private const string WebPartCacheDataKey = "Items";

	private const string WebPartCachePropertiesKey = "Properties";

	private const string WebPartCacheFolderName = "WebPartCache";

	private const string WebPartCachePathKey = "WebPartCachePath";

	private const string PageCacheFolderKey = "PageCacheFolderKey";

	private const string CreateWebPartCacheFolderKey = "CreateWebPartCacheFolder";

	private const string CreatePageCacheFolderKey = "CreatePageCacheFolder";

	private const string UtcTimeStampKey = "UtcTimeStamp";

	private const string ModifiedKey = "Modified";

	private const string UniqueIdKey = "UniqueId";

	private const string IDKey = "ID";

	private bool IsSharePointHomeCacheFeatureActiveAfterEnsure;

	private bool CreateWebPartCacheFolder;

	private bool CreatePageCacheFolder;

	private string MySiteCacheListWebPartCacheFolderRelativeUrl = SPUrlUtility.CombineUrl(MySiteCacheListRelativeUrl, "WebPartCache");

	private Dictionary<string, object> WebPartCacheItemsDictionary = new Dictionary<string, object>();

	private Dictionary<string, object> WebPartCachePropertiesDictionary = new Dictionary<string, object>();

	private Dictionary<string, object> SpWebPartDataDictionary = new Dictionary<string, object>();

	private static string MySiteCacheListRelativeUrl = SPUrlUtility.CombineUrl("Lists", "SharePointHomeCacheList");

	private static Dictionary<string, Type> ExpectedArguments = new Dictionary<string, Type>
	{
		{
			"PageUniqueId",
			typeof(Guid)
		},
		{
			"StringBuilder",
			typeof(StringBuilder)
		}
	};

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		if (!MySiteWebPartCacheDependentFlightsEnabled() || objOfInterest == null)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.OnFormSave", TaggingUtilities.ReserveTag(20832857u), TaggingUtilities.ReserveTag(20832858u), TaggingUtilities.ReserveTag(20832859u), (SPLogType)0);
		try
		{
			if (SPContext.Current != null)
			{
				Dictionary<string, object> dictionary = objOfInterest as Dictionary<string, object>;
				if (!ValidateArguments(dictionary))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832860u), "MySiteListCacheDelegateControl::OnFormSave : invalid arguments");
					return;
				}
				StringBuilder stringBuilder = dictionary["StringBuilder"] as StringBuilder;
				CommonUtilities.ConfirmNotNull((object)stringBuilder, "sb");
				if (!Guid.TryParse(dictionary["PageUniqueId"].ToString(), out var result))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832861u), "MySiteListCacheDelegateControl::OnFormSave : Incoming SPListItem GUID is empty.");
					return;
				}
				string text = result.ToString();
				SharePointHomePageRequestProcessor sharePointHomePageRequestProcessor = new SharePointHomePageRequestProcessor();
				string mySiteUrlForCurrentUser = sharePointHomePageRequestProcessor.GetMySiteUrlForCurrentUser();
				if (string.IsNullOrWhiteSpace(mySiteUrlForCurrentUser))
				{
					ULS.SendTraceTag(20832862u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failed to retrieve my site Url.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20832863u), "MySiteListCacheDelegateControl::OnFormSave : Failed to retrieve my site Url.");
					return;
				}
				Uri uri = new Uri(mySiteUrlForCurrentUser);
				string text2 = SPUrlUtility.CombineUrl(uri.AbsolutePath, MySiteCacheListWebPartCacheFolderRelativeUrl);
				if (WexWebPartCacheXGeoServerFlushEnabled())
				{
					string pageCacheFolderPath = SPUrlUtility.CombineUrl("WebPartCache", text);
					WebPartCacheItemsDictionary = GetMySiteWebPartCacheItemsDictionary(pageCacheFolderPath);
				}
				else
				{
					SPSite val = new SPSite(mySiteUrlForCurrentUser);
					try
					{
						SPWeb rootWeb = val.RootWeb;
						try
						{
							SPList val2 = EnsureSharePointHomeMySiteCacheList(val, rootWeb);
							if (val2 == null)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832864u), "MySiteListCacheDelegateControl::OnFormSave : MySiteCacheList Feature cannot be activated.");
								return;
							}
							text2 = SPUrlUtility.CombineUrl(rootWeb.ServerRelativeUrl, MySiteCacheListWebPartCacheFolderRelativeUrl);
							string text3 = SPUrlUtility.CombineUrl(text2, text);
							SPFolder folder = rootWeb.GetFolder(text3);
							if (folder.Exists)
							{
								WebPartCacheItemsDictionary = GetMySiteWebPartCacheItemsDictionary(val2, folder);
							}
							else
							{
								ULS.SendTraceTag(20832865u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "MySiteListCacheDelegateControl::OnFormSave : SPFolder doesn't exist for page cache key {0}, sending signal to create.", text);
								CreatePageCacheFolder = true;
								SPFolder folder2 = rootWeb.GetFolder(text2);
								if (!folder2.Exists)
								{
									ULS.SendTraceTag(20832866u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "MySiteListCacheDelegateControl::AppendMySiteWebPartCacheFoldersToStringBuilder : SPFolder doesn't exist for {0}, sending signal to create.", "WebPartCache");
									CreateWebPartCacheFolder = true;
								}
							}
						}
						finally
						{
							((IDisposable)rootWeb)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				WebPartCachePropertiesDictionary.Add("MySiteUrl", mySiteUrlForCurrentUser);
				WebPartCachePropertiesDictionary.Add("WebPartCachePath", text2);
				WebPartCachePropertiesDictionary.Add("PageCacheFolderKey", text);
				WebPartCachePropertiesDictionary.Add("CreateWebPartCacheFolder", CreateWebPartCacheFolder);
				WebPartCachePropertiesDictionary.Add("CreatePageCacheFolder", CreatePageCacheFolder);
				WebPartCachePropertiesDictionary.Add("UtcTimeStamp", DateTime.Now.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
				SpWebPartDataDictionary.Add("Items", WebPartCacheItemsDictionary);
				SpWebPartDataDictionary.Add("Properties", WebPartCachePropertiesDictionary);
				JsonSerializerSettings val3 = new JsonSerializerSettings();
				val3.StringEscapeHandling = (StringEscapeHandling)2;
				JsonSerializerSettings val4 = val3;
				stringBuilder.Append(JsonConvert.SerializeObject((object)SpWebPartDataDictionary, val4));
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832867u), "MySiteListCacheDelegateControl::OnFormSave : SPContext.Current is NULL.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20832896u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::OnFormSave : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832897u), ex);
		}
	}

	private bool ValidateArguments(Dictionary<string, object> arguments)
	{
		if (arguments == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, Type> expectedArgument in ExpectedArguments)
		{
			if (!arguments.ContainsKey(expectedArgument.Key) || arguments[expectedArgument.Key].GetType() != ExpectedArguments[expectedArgument.Key])
			{
				return false;
			}
		}
		return true;
	}

	private static Dictionary<string, object> GetMySiteWebPartCacheItemsDictionary(SPList list, SPFolder folder)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.GetMySiteWebPartCacheItemsDictionary", TaggingUtilities.ReserveTag(20832898u), TaggingUtilities.ReserveTag(20832899u), TaggingUtilities.ReserveTag(20832900u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull((object)list, "list");
			CommonUtilities.ConfirmNotNull((object)folder, "folder");
			SPQuery val = new SPQuery();
			val.Folder = folder;
			val.ViewFields = "<FieldRef Name='Title' /><FieldRef Name='UniqueId' /><FieldRef Name='ID' />" + string.Format("<FieldRef Name='{0}' /><FieldRef Name='{1}' /><FieldRef Name='{2}' /><OrderBy><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>", "Value", "HashCode", "CacheVersion");
			SPListItemCollection items = list.GetItems(val);
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			List<string> list2 = new List<string>();
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val2 = item;
				if (dictionary.ContainsKey(val2.Title))
				{
					object obj = dictionary[val2.Title];
					list2.Add((obj as IDictionary<string, string>)["ID"]);
					dictionary[val2.Title] = GetMySiteWebPartCacheItemPropertyDictionary(val2);
				}
				else
				{
					dictionary.Add(val2.Title, GetMySiteWebPartCacheItemPropertyDictionary(val2));
				}
			}
			if (list2.Count > 0)
			{
				DeleteSPListItemsBatchAsync(list.ParentWeb.Url, list.ID.ToString(), list2);
			}
			sPReliabilityMonitor.Success();
			return dictionary;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20832901u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::GetMySiteWebPartCacheItemsDictionary : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832902u), ex);
			return new Dictionary<string, object>();
		}
	}

	private static Dictionary<string, object> GetMySiteWebPartCacheItemsDictionary(string pageCacheFolderPath)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.GetMySiteWebPartCacheItemsDictionary", TaggingUtilities.ReserveTag(36811607u), TaggingUtilities.ReserveTag(36811608u), TaggingUtilities.ReserveTag(36811609u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNullOrEmptyString(pageCacheFolderPath, "pageCacheFolderPath");
			PersonalCache personalCache = new PersonalCache();
			PersonalCacheItem[] array = personalCache.ReadCacheOrCreateOrderById(SPResourcePath.FromDecodedUrl(pageCacheFolderPath), null, createIfMissing: true);
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			List<PersonalCacheItem> list = new List<PersonalCacheItem>();
			PersonalCacheItem[] array2 = array;
			foreach (PersonalCacheItem personalCacheItem in array2)
			{
				if (dictionary.ContainsKey(personalCacheItem.CacheKey))
				{
					object obj = dictionary[personalCacheItem.CacheKey];
					list.Add(GetPersonalCacheItemFromDictionary(personalCacheItem.CacheKey, obj as IDictionary<string, string>));
					dictionary[personalCacheItem.CacheKey] = GetMySiteWebPartCacheItemPropertyDictionary(personalCacheItem);
				}
				else
				{
					dictionary.Add(personalCacheItem.CacheKey, GetMySiteWebPartCacheItemPropertyDictionary(personalCacheItem));
				}
			}
			if (list.Count > 0)
			{
				personalCache.DeleteCacheItemsAsync(list.ToArray());
			}
			sPReliabilityMonitor.Success();
			return dictionary;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(36811610u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::GetMySiteWebPartCacheItemsDictionary : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36811611u), ex);
			return new Dictionary<string, object>();
		}
	}

	private static void DeleteSPListItemsBatchAsync(string webUrl, string listId, List<string> itemIdsToDelete)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(webUrl, "webUrl");
		CommonUtilities.ConfirmNotNullOrEmptyString(listId, "listId");
		CommonUtilities.ConfirmNotNull((object)itemIdsToDelete, "itemIdsToDelete");
		Task.Factory.StartNew(delegate
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.DeleteSPListItemsBatchAsync", TaggingUtilities.ReserveTag(22078148u), TaggingUtilities.ReserveTag(22078149u), TaggingUtilities.ReserveTag(22078150u), (SPLogType)0);
			try
			{
				SPSite val = new SPSite(webUrl);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						val2.ProcessBatchData(BuildBatchDeleteCommand(listId, itemIdsToDelete, returnOnError: true));
						sPReliabilityMonitor.Success();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22078151u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::DeleteSPListItemsBatchAsync : exception occurred.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22078152u), ex);
			}
		});
	}

	private static string BuildBatchDeleteCommand(string listId, List<string> itemIdsToDelete, bool returnOnError)
	{
		int capacity = checked(70 + 143 * itemIdsToDelete.Count);
		StringBuilder stringBuilder = new StringBuilder(capacity);
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch OnError=\"{0}\">", new object[1] { returnOnError ? "Return" : "Continue" }));
		string format = string.Format(CultureInfo.InvariantCulture, "<Method><SetList>{0}</SetList><SetVar Name=\"ID\">{{0}}</SetVar><SetVar Name=\"Cmd\">Delete</SetVar></Method>", new object[1] { listId });
		foreach (string item in itemIdsToDelete)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, format, new object[1] { item }));
		}
		stringBuilder.Append("</Batch>");
		return stringBuilder.ToString();
	}

	private static Dictionary<string, string> GetMySiteWebPartCacheItemPropertyDictionary(SPListItem item)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.GetMySiteWebPartCacheItemPropertyDictionary", TaggingUtilities.ReserveTag(21308352u), TaggingUtilities.ReserveTag(21308353u), TaggingUtilities.ReserveTag(21308354u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull((object)item, "item");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("UniqueId", item[SPBuiltInFieldId.UniqueId].ToString());
			dictionary.Add("ID", item[SPBuiltInFieldId.ID].ToString());
			dictionary.Add("Value", (string)((SPItem)item)["Value"]);
			dictionary.Add("HashCode", (string)((SPItem)item)["HashCode"]);
			dictionary.Add("CacheVersion", (string)((SPItem)item)["CacheVersion"]);
			dictionary.Add("Modified", item.Web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)item[SPBuiltInFieldId.Modified]).ToString("o", CultureInfo.InvariantCulture));
			sPReliabilityMonitor.Success();
			return dictionary;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21308355u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::GetMySiteWebPartCacheItemPropertyDictionary : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21308356u), ex);
			return new Dictionary<string, string>();
		}
	}

	private static Dictionary<string, string> GetMySiteWebPartCacheItemPropertyDictionary(PersonalCacheItem item)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.GetMySiteWebPartCacheItemPropertyDictionary", TaggingUtilities.ReserveTag(36811612u), TaggingUtilities.ReserveTag(36811613u), TaggingUtilities.ReserveTag(36811614u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull((object)item, "item");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("UniqueId", item.ListItemUniqueId.ToString());
			dictionary.Add("ID", item.ListItemId.ToString());
			dictionary.Add("Value", item.CacheValue);
			dictionary.Add("HashCode", item.CacheValueHash);
			dictionary.Add("CacheVersion", item.CacheVersion);
			dictionary.Add("Modified", item.ModifiedTimeUtc.ToString("o", CultureInfo.InvariantCulture));
			sPReliabilityMonitor.Success();
			return dictionary;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(36811615u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::GetMySiteWebPartCacheItemPropertyDictionary : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36811616u), ex);
			return new Dictionary<string, string>();
		}
	}

	private static PersonalCacheItem GetPersonalCacheItemFromDictionary(string cacheKey, IDictionary<string, string> item)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.GetPersonalCacheItemFromDictionary", TaggingUtilities.ReserveTag(36811617u), TaggingUtilities.ReserveTag(36811618u), TaggingUtilities.ReserveTag(36811619u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNullOrEmptyString(cacheKey, "cacheKey");
			CommonUtilities.ConfirmNotNull((object)item, "item");
			PersonalCacheItem personalCacheItem = new PersonalCacheItem();
			personalCacheItem.ListItemId = int.Parse(item["ID"]);
			personalCacheItem.ListItemUniqueId = item["UniqueId"];
			personalCacheItem.CacheKey = cacheKey;
			personalCacheItem.CacheValue = item["Value"];
			personalCacheItem.CacheValueHash = item["HashCode"];
			personalCacheItem.CacheVersion = item["CacheVersion"];
			personalCacheItem.ModifiedTimeUtc = DateTime.MinValue;
			sPReliabilityMonitor.Success();
			return personalCacheItem;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(36811648u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::GetPersonalCacheItemFromDictionary : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36811649u), ex);
			return new PersonalCacheItem();
		}
	}

	private static bool MySiteWebPartCacheDependentFlightsEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching);
	}

	private static bool WexWebPartCacheXGeoServerFlushEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexWebPartCacheXGeoServerFlush);
	}

	private SPList EnsureSharePointHomeMySiteCacheList(SPSite site, SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.EnsureMySiteCacheList", TaggingUtilities.ReserveTag(20832903u), TaggingUtilities.ReserveTag(20832904u), TaggingUtilities.ReserveTag(20832905u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull((object)site, "site");
			CommonUtilities.ConfirmNotNull((object)web, "web");
			SPList val = TryGetSharePointHomeCacheList(web);
			if (val == null)
			{
				IsSharePointHomeCacheFeatureActiveAfterEnsure = SharePointHomePageRequestProcessor.ActivateSharePointHomeCacheFeature(site);
				if (IsSharePointHomeCacheFeatureActiveAfterEnsure)
				{
					val = TryGetSharePointHomeCacheList(web);
				}
			}
			sPReliabilityMonitor.Success();
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20832906u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::EnsureMySiteCacheList : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832907u), ex);
			return null;
		}
	}

	private static SPList TryGetSharePointHomeCacheList(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteListCacheDelegateControl.TryGetSharePointHomeCacheList", TaggingUtilities.ReserveTag(20832908u), TaggingUtilities.ReserveTag(20832909u), TaggingUtilities.ReserveTag(20832910u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull((object)web, "web");
			SPList result = web.Lists.TryGetList("SharePointHomeCacheList");
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20832911u, ULSCat.msoulscat_SPS_BusinessData, ex, "MySiteListCacheDelegateControl::TryGetSharePointHomeCacheList : exception occurred.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20832912u), ex);
			return null;
		}
	}
}
