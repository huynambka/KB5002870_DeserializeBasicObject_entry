using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class CacheProfile : ICacheProfile
{
	internal static string globalVaryByHeader = "";

	internal static string globalVaryByParam = "";

	internal static string globalVaryByCustom = "";

	internal static bool globalVaryByRights;

	internal static bool globalCacheForEditRights;

	private string url;

	private string title;

	private bool enableCache = true;

	private int duration;

	private HttpCacheability cacheability;

	private bool checkForUpdates;

	private bool checkForRights;

	private string varyByParam = "";

	private string varyByHeader = "";

	private string description;

	private string varyByCustom;

	private bool varyByRights;

	private bool safeForAuthenticatedUse;

	private bool cacheForEditRights;

	private int id;

	internal static bool UsingWebAppSettingOverrides => CacheProfileFactory.UseCacheProfileOverrides;

	public string Url => url;

	public int ID => id;

	public string Title => title;

	public string Description => description;

	public bool EnableCache => enableCache;

	public int Duration => duration;

	public HttpCacheability Cacheability => cacheability;

	public string VaryByHeader => varyByHeader;

	public bool CheckForRights => checkForRights;

	public bool CheckForUpdates => checkForUpdates;

	public string VaryByParam => varyByParam;

	public string VaryByCustom => varyByCustom;

	public bool VaryByRights => varyByRights;

	public bool SafeForAuthenticatedUse => safeForAuthenticatedUse;

	public bool CacheForEditRights => cacheForEditRights;

	internal static void LoadStaticCacheProfiles(Hashtable webConfigSettings)
	{
		if (webConfigSettings != null)
		{
			try
			{
				CacheProfileFactory.UseCacheProfileOverrides = bool.Parse((string)webConfigSettings["useCacheProfileOverrides"]);
				globalVaryByHeader = (string)webConfigSettings["varyByHeader"];
				globalVaryByParam = (string)webConfigSettings["varyByParam"];
				globalVaryByCustom = (string)webConfigSettings["varyByCustom"];
				globalVaryByRights = bool.Parse((string)webConfigSettings["varyByRights"]);
				globalCacheForEditRights = bool.Parse((string)webConfigSettings["cacheForEditRights"]);
			}
			catch (ArgumentNullException)
			{
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal static Dictionary<string, ICacheProfile> InternalGetCacheProfiles(SPSite site)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ICacheManager cacheManager = CacheManagerFactory.GetManager(site);
		Dictionary<string, ICacheProfile> profiles = cacheManager.CacheProfilesListCache["Cache Profiles"] as Dictionary<string, ICacheProfile>;
		if (profiles == null)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e2: Expected O, but got Unknown
					//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
					//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
					SPSite val2 = null;
					try
					{
						val2 = new SPSite(site.ID);
						string text = val2.RootWeb.AllProperties["__CacheProfileListId"] as string;
						bool flag = false;
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(913323110u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Cache profile list id not in root web.");
							flag = true;
						}
						SPList val3 = null;
						if (!flag)
						{
							try
							{
								Guid guid = new Guid(text);
								val3 = val2.RootWeb.Lists[guid];
							}
							catch (ArgumentException)
							{
								ULS.SendTraceTag(913323111u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Cache profile list id doesn't match with a list.");
								flag = true;
							}
						}
						if (flag)
						{
							ULS.SendTraceTag(913323112u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Trying to find cache profile list.");
							foreach (SPList item in (SPBaseCollection)site.RootWeb.Lists)
							{
								SPList list = item;
								bool flag2 = false;
								try
								{
									list.GetDirectChildContentType(ContentTypeId.PageOutputCache);
									flag2 = true;
								}
								catch (ArgumentException)
								{
								}
								if (flag2)
								{
									ULS.SendTraceTag(913323113u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Found cache profile list.  Updating root web property.");
									SPWeb rootWeb = val2.RootWeb;
									CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
									{
										rootWeb.AllProperties["__CacheProfileListId"] = list.ID.ToString();
										rootWeb.Update();
									});
									ULS.SendTraceTag(913323114u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Updated root web property for cache profiles list.");
									val3 = list;
									break;
								}
							}
						}
						if (val3 == null)
						{
							ULS.SendTraceTag(913323115u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Cache profiles list not provisioned.");
							throw new InvalidPublishingWebException();
						}
						profiles = new Dictionary<string, ICacheProfile>(val3.ItemCount);
						ContentIterator contentIterator = new ContentIterator();
						contentIterator.ProcessListItems(val3, delegate(SPListItem item)
						{
							profiles.Add(item.Url, new CacheProfile(item));
						}, null);
						cacheManager.CacheProfilesListCache["Cache Profiles"] = profiles;
					}
					finally
					{
						val2.Close();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return profiles;
	}

	public static ICacheProfile GetCacheProfile(SPSite site, string cacheProfileUrl)
	{
		ICacheProfile value = null;
		InternalGetCacheProfiles(site).TryGetValue(cacheProfileUrl, out value);
		return value;
	}

	internal static int GetCacheProfileIdFromUrl(SPSite site, string cacheProfileUrl)
	{
		if (string.IsNullOrEmpty(cacheProfileUrl))
		{
			return -1;
		}
		return GetCacheProfile(site, cacheProfileUrl)?.ID ?? (-1);
	}

	internal static string GetCacheProfileUrlFromId(SPSite site, int cacheProfileId)
	{
		if (cacheProfileId == -1)
		{
			return "";
		}
		CacheProfile cacheProfile = GetCacheProfile(site, cacheProfileId);
		if (cacheProfile != null)
		{
			return cacheProfile.Url;
		}
		return "";
	}

	public static CacheProfile GetCacheProfile(SPSite site, int profileId)
	{
		foreach (CacheProfile value in InternalGetCacheProfiles(site).Values)
		{
			if (value.id == profileId)
			{
				return value;
			}
		}
		return null;
	}

	public static Dictionary<string, ICacheProfile>.ValueCollection GetCacheProfiles(SPSite site)
	{
		return InternalGetCacheProfiles(site).Values;
	}

	private CacheProfile(SPListItem profileItem)
	{
		id = ((SPItem)profileItem).ID;
		url = profileItem.Url;
		title = profileItem.Title;
		description = profileItem[FieldId.CacheDisplayDescription] as string;
		enableCache = GetBool(profileItem[FieldId.CacheEnabled], defaultVal: true);
		duration = GetInt(profileItem[FieldId.CacheDuration], 0);
		cacheability = GetCacheability(profileItem[FieldId.CacheCacheability] as string, HttpCacheability.Server);
		checkForUpdates = GetBool(profileItem[FieldId.CacheCheckForChanges], defaultVal: false);
		checkForRights = GetBool(profileItem[FieldId.CachePerformAclCheck], defaultVal: false);
		safeForAuthenticatedUse = GetBool(profileItem[FieldId.CacheAuthenticatedUse], defaultVal: false);
		if (!CacheProfileFactory.UseCacheProfileOverrides)
		{
			varyByParam = profileItem[FieldId.CacheVaryByParam] as string;
			varyByHeader = profileItem[FieldId.CacheVaryByHeader] as string;
			varyByCustom = profileItem[FieldId.CacheVaryByCustom] as string;
			varyByRights = GetBool(profileItem[FieldId.CacheVaryByRights], defaultVal: false);
			cacheForEditRights = GetBool(profileItem[FieldId.CacheAllowWriters], defaultVal: false);
		}
		else
		{
			varyByParam = globalVaryByParam;
			varyByHeader = globalVaryByHeader;
			varyByCustom = globalVaryByCustom;
			varyByRights = globalVaryByRights;
			cacheForEditRights = globalCacheForEditRights;
		}
	}

	private static bool GetBool(object o, bool defaultVal)
	{
		if (o == null)
		{
			return defaultVal;
		}
		return (bool)o;
	}

	private static int GetInt(object o, int defaultVal)
	{
		if (o == null)
		{
			return defaultVal;
		}
		return int.Parse(o.ToString(), CultureInfo.InvariantCulture);
	}

	private static HttpCacheability GetCacheability(string value, HttpCacheability defaultVal)
	{
		HttpCacheability result = defaultVal;
		if (value == null)
		{
			return defaultVal;
		}
		try
		{
			result = (HttpCacheability)Enum.Parse(typeof(HttpCacheability), value);
		}
		catch (ArgumentException)
		{
		}
		return result;
	}
}
