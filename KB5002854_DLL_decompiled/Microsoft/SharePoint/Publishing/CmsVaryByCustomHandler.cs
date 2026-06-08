using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class CmsVaryByCustomHandler : IVaryByCustomHandler
{
	internal const string AuthenticatedMarker = "AUTH:";

	internal const string AnonymousMarker = "ANON:";

	internal const string AuthenticatedVaryByCustom = "authenticated";

	internal const string ConsoleVaryByCustom = "console";

	internal const string RightsBucketVaryByCustom = "rights";

	internal const string UserCanEdit = "editing";

	internal const string FileLevel = "filelevel";

	internal const string HasWPCustomization = "wpcustomized";

	internal const string CachingEnabled = "cachingenabled";

	internal const string SiteId = "SITEID";

	internal const string AudienceTargeting = "audiencetargeting";

	internal const string FeedResultsVaryByCustom = "feedresults";

	internal const string AnonymousToken = "Anonymous";

	internal const string Browser = "Browser";

	internal const string HostName = "HostName";

	internal const string MobileToken = "mobile";

	internal const string MUI = "MUI";

	private static ThreadSafeCache<Guid, DateTime> sitesWithCacheEnabled = new ThreadSafeCache<Guid, DateTime>();

	private static ThreadSafeCache<Guid, DateTime> sitesWithCacheDisabled = new ThreadSafeCache<Guid, DateTime>();

	internal static void SetCacheEnabled(Guid siteId)
	{
		sitesWithCacheDisabled.RemoveKey(siteId);
		sitesWithCacheEnabled[siteId] = DateTime.Now;
	}

	internal static void SetCacheDisabled(Guid siteId)
	{
		sitesWithCacheEnabled.RemoveKey(siteId);
		sitesWithCacheDisabled[siteId] = DateTime.Now;
	}

	private static void EnsureCacheManagerAclCache(SPSite site, ref ICacheManager cm)
	{
		if (cm == null)
		{
			cm = CacheManagerFactory.GetManager(site, useContextSite: false, allowContextSiteOptimization: false);
		}
		IAclCache aclCache = cm.AclCache;
		if (aclCache != null && !aclCache.ContainsAllAcls)
		{
			aclCache.LoadAllAcls(cm.ObjectFactory.SuperReaderSite);
		}
	}

	public string GetVaryByCustomString(HttpApplication app, HttpContext context, string custom)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected I8, but got Unknown
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Invalid comparison between Unknown and I8
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Invalid comparison between Unknown and I8
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Expected O, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Expected O, but got Unknown
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected O, but got Unknown
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Expected O, but got Unknown
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0935: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1630763577u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "VaryByCustom for url {0} called with custom = {1}.", CommonUtilities.CurrentUri.AbsoluteUri, custom);
			custom = RemoveUnneccesaryPartOfCustomString(custom, context.Request.IsAuthenticated);
			Guid siteId = Guid.Empty;
			SPSite val = new SPSite(CommonUtilities.CurrentUri.ToString());
			try
			{
				siteId = val.ID;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			string text = null;
			int num = custom.IndexOf("audiencetargeting", StringComparison.Ordinal);
			if (num > 0)
			{
				int num2 = custom.IndexOf(';', num);
				text = checked(custom.Substring(num + "audiencetargeting".Length, num2 - (num + "audiencetargeting".Length)));
			}
			StringBuilder stringBuilder = new StringBuilder();
			SPSite val2 = null;
			SPWeb val3 = null;
			bool value = false;
			SPFileLevel val4 = (SPFileLevel)255;
			ICacheManager cm = null;
			if (context.Items["useContext"] != null)
			{
				val2 = SPContext.Current.Site;
				val3 = SPContext.Current.Web;
				try
				{
					val3.GetFilePersonalizationInformation(CommonUtilities.CurrentUri.ToString(), ref value, ref val4);
				}
				catch (DirectoryNotFoundException)
				{
				}
				catch (FileNotFoundException)
				{
				}
			}
			bool flag = false;
			bool value2 = false;
			bool flag2 = false;
			string[] array = custom.Split(';');
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				switch (array2[i])
				{
				case "HostName":
					ULS.SendTraceTag(1701673529u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for HostName.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(CommonUtilities.CurrentUri.Host);
					break;
				case "cachingenabled":
				{
					CodeToRunElevated val6 = null;
					ULS.SendTraceTag(1630763617u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for CachingEnabled.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					bool found = false;
					DateTime value4 = DateTime.MinValue;
					if (sitesWithCacheEnabled.TryGetValue(siteId, out value4) || !sitesWithCacheDisabled.ContainsKey(siteId))
					{
						found = true;
						if (value4.AddMinutes(1.0) < DateTime.Now)
						{
							if (val6 == null)
							{
								val6 = (CodeToRunElevated)delegate
								{
									//IL_000d: Unknown result type (might be due to invalid IL or missing references)
									//IL_0013: Expected O, but got Unknown
									SPSite val8 = null;
									try
									{
										val8 = new SPSite(siteId);
										SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(val8);
										if (siteCacheSettings.EnableCache)
										{
											SetCacheEnabled(siteId);
											found = true;
										}
										else
										{
											SetCacheDisabled(siteId);
											found = false;
										}
									}
									catch (FileNotFoundException)
									{
										SetCacheDisabled(siteId);
										found = false;
									}
									finally
									{
										if (val8 != null)
										{
											val8.Close();
										}
									}
								};
							}
							SPSecurity.RunWithElevatedPrivileges(val6);
						}
					}
					stringBuilder.Append(found);
					break;
				}
				case "rights":
				{
					ULS.SendTraceTag(1630763618u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for RightsBucketVaryByCustom.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					if (!context.User.Identity.IsAuthenticated)
					{
						stringBuilder.Append("Anonymous");
						break;
					}
					if (val2 == null)
					{
						val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
						context.Items["cacheSite"] = val2;
						val3 = val2.OpenWeb();
						try
						{
							val3.GetFilePersonalizationInformation(CommonUtilities.CurrentUri.ToString(), ref value, ref val4);
						}
						catch (FileNotFoundException)
						{
						}
						catch (DirectoryNotFoundException)
						{
						}
						context.Items["cacheWeb"] = val3;
					}
					EnsureCacheManagerAclCache(val2, ref cm);
					if (cm.AclCache.TooManyAcls)
					{
						stringBuilder.Append(Guid.NewGuid());
						break;
					}
					Dictionary<Guid, SPBasePermissions> effectiveRightsForAllAcls2 = cm.AclCache.GetEffectiveRightsForAllAcls(val2, val3);
					flag2 = true;
					foreach (KeyValuePair<Guid, SPBasePermissions> item in effectiveRightsForAllAcls2)
					{
						stringBuilder.Append(item.Key);
						stringBuilder.Append((ulong)(long)item.Value);
						if ((long)(item.Value & 4) == 4)
						{
							value2 = true;
						}
					}
					break;
				}
				case "filelevel":
					ULS.SendTraceTag(1630763619u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for FileLevel.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					if (val2 == null)
					{
						val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
						context.Items["cacheSite"] = val2;
						val3 = val2.OpenWeb();
						try
						{
							val3.GetFilePersonalizationInformation(CommonUtilities.CurrentUri.ToString(), ref value, ref val4);
						}
						catch (FileNotFoundException)
						{
						}
						catch (DirectoryNotFoundException)
						{
						}
						context.Items["cacheWeb"] = val3;
					}
					stringBuilder.Append(val4);
					break;
				case "editing":
					ULS.SendTraceTag(1630763620u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for UserCanEdit.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					if (!context.User.Identity.IsAuthenticated)
					{
						stringBuilder.Append(value: false);
						continue;
					}
					if (!flag2)
					{
						if (val2 == null)
						{
							val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
							context.Items["cacheSite"] = val2;
							val3 = val2.OpenWeb();
							try
							{
								val3.GetFilePersonalizationInformation(CommonUtilities.CurrentUri.ToString(), ref value, ref val4);
							}
							catch (FileNotFoundException)
							{
							}
							catch (DirectoryNotFoundException)
							{
							}
							context.Items["cacheWeb"] = val3;
						}
						EnsureCacheManagerAclCache(val2, ref cm);
						if (cm.AclCache.TooManyAcls)
						{
							stringBuilder.Append(Guid.NewGuid());
						}
						else
						{
							Dictionary<Guid, SPBasePermissions> effectiveRightsForAllAcls = cm.AclCache.GetEffectiveRightsForAllAcls(val2, val3);
							foreach (KeyValuePair<Guid, SPBasePermissions> item2 in effectiveRightsForAllAcls)
							{
								if ((long)(item2.Value & 4) == 4)
								{
									value2 = true;
									break;
								}
							}
						}
					}
					stringBuilder.Append(value2);
					break;
				case "wpcustomized":
					ULS.SendTraceTag(1630763621u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for HasWPCustomization.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					if (!context.User.Identity.IsAuthenticated)
					{
						stringBuilder.Append(value: false);
						continue;
					}
					if (val2 == null)
					{
						val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
						context.Items["cacheSite"] = val2;
						val3 = val2.OpenWeb();
						try
						{
							val3.GetFilePersonalizationInformation(CommonUtilities.CurrentUri.ToString(), ref value, ref val4);
						}
						catch (FileNotFoundException)
						{
						}
						catch (DirectoryNotFoundException)
						{
						}
						context.Items["cacheWeb"] = val3;
					}
					stringBuilder.Append(value);
					break;
				case "authenticated":
					ULS.SendTraceTag(1630763622u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for AuthenticationVaryByCustom.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(context.User.Identity.IsAuthenticated.ToString());
					break;
				case "console":
					ULS.SendTraceTag(1630763623u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for ConsoleVaryByCustom.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(ConsoleVisibleUtilities.GetConsoleVisibleCookieValue(siteId).ToString());
					break;
				case "feedresults":
				{
					ULS.SendTraceTag(1630763624u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for FeedResultsVaryByCustom.");
					if (flag)
					{
						stringBuilder.Append(';');
					}
					object obj = context.Cache.Get("SyndicationEnabled");
					if (obj == null)
					{
						SPWebApplication val7 = SPWebApplication.Lookup(CommonUtilities.CurrentUri);
						context.Cache.Insert("SyndicationEnabled", val7.SyndicationEnabled, null, DateTime.Now.AddSeconds(30.0), TimeSpan.Zero);
						obj = val7.SyndicationEnabled;
					}
					if (!(bool)obj)
					{
						context.Response.StatusCode = 404;
						context.Response.End();
					}
					if (!context.User.Identity.IsAuthenticated)
					{
						stringBuilder.Append("Anonymous");
						break;
					}
					DataTable dataTable = (DataTable)context.Items["cacheFeedResults"];
					if (dataTable == null)
					{
						string web = context.Request.QueryString["web"];
						Guid page = new Guid(context.Request.QueryString["page"]);
						Guid webpart = new Guid(context.Request.QueryString["wp"]);
						int cacheTime = Convert.ToInt32(ConfigurationManager.AppSettings["FeedCacheTime"], CultureInfo.InvariantCulture);
						CbqQueryCache cbqQueryCache = new CbqQueryCache(context.Cache, web, page, webpart, cacheTime, CommonUtilities.CurrentUri.Query);
						if (val2 == null)
						{
							val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
							context.Items["cacheSite"] = val2;
							val3 = val2.OpenWeb();
							try
							{
								val3.GetFilePersonalizationInformation(CommonUtilities.CurrentUri.ToString(), ref value, ref val4);
							}
							catch (FileNotFoundException)
							{
							}
							catch (DirectoryNotFoundException)
							{
							}
							context.Items["cacheWeb"] = val3;
						}
						dataTable = cbqQueryCache.GetSiteData(val2);
						if (cbqQueryCache.UserQueryVersionInfo.ProcessDataDelegate != null)
						{
							dataTable = cbqQueryCache.UserQueryVersionInfo.ProcessDataDelegate(dataTable);
						}
						context.Items["cacheFeedResults"] = dataTable;
						context.Items["cacheFeedTitle"] = cbqQueryCache.UserQueryVersionInfo.FeedTitle;
						context.Items["cacheFeedDescription"] = cbqQueryCache.UserQueryVersionInfo.FeedDescription;
						context.Items["cacheFeedUseCopyUtil"] = cbqQueryCache.UserQueryVersionInfo.UseCopyUtil;
						context.Items["cacheFeedDataColumnRenames"] = cbqQueryCache.UserQueryVersionInfo.DataColumnRenames;
						context.Items["cacheFeedDataMappings"] = cbqQueryCache.UserQueryVersionInfo.DataMappings;
						context.Items["cacheFeedListGuid"] = FeedPage.GetListGuidFromListsOverrideXml(FeedPage.EncodeForListsOverride(cbqQueryCache.UserQueryVersionInfo.VersionCrossListQueryInfo.Lists));
						context.Items["cacheFeedWebUrl"] = cbqQueryCache.UserQueryVersionInfo.VersionCrossListQueryInfo.WebUrl;
					}
					foreach (DataRow row in dataTable.Rows)
					{
						stringBuilder.Append(row["ID"].ToString());
						stringBuilder.Append(row["ListId"].ToString());
						stringBuilder.Append(row["WebId"].ToString());
						stringBuilder.Append(row["_Level"].ToString());
					}
					break;
				}
				case "Browser":
				{
					ULS.SendTraceTag(1630763625u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for Browser.");
					HttpBrowserCapabilities browser = context.Request.Browser;
					if (browser != null)
					{
						stringBuilder.Append(DeviceChannel.DetermineCurrentChannel(inVaryByCustom: true, useMappingsDataToDetermineIfDefaultChannel: false));
						if (SPMobileUtility.IsMobilePageRequest(context, (HttpCapabilitiesBase)browser))
						{
							stringBuilder.Append("mobile");
						}
						if (browser.Browser != null)
						{
							stringBuilder.Append(browser.Browser + browser.MajorVersion.ToString(CultureInfo.InvariantCulture));
						}
					}
					break;
				}
				case "MUI":
				{
					ULS.SendTraceTag(1718892904u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for MUI.");
					Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
					if (val2 == null)
					{
						val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
					}
					foreach (SPLanguage item3 in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(val2.CompatibilityLevel))
					{
						SPLanguage val5 = item3;
						dictionary[val5.LCID] = false;
					}
					if (flag)
					{
						stringBuilder.Append(';');
					}
					HttpCookie httpCookie = context.Request.Cookies["lcid"];
					if (httpCookie != null && int.TryParse(httpCookie.Value, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result) && dictionary.TryGetValue(result, out var value3))
					{
						stringBuilder.Append(result.ToString(NumberFormatInfo.InvariantInfo));
						dictionary[result] = true;
					}
					for (int j = 0; j < context.Request.UserLanguages.Length; j = checked(j + 1))
					{
						string text2 = context.Request.UserLanguages[j];
						int num3 = text2.IndexOf(';');
						if (num3 >= 0)
						{
							text2 = text2.Substring(0, num3).Trim();
						}
						if (string.IsNullOrEmpty(text2))
						{
							continue;
						}
						try
						{
							CultureInfo cultureInfo = new CultureInfo(text2, useUserOverride: false);
							if (dictionary.TryGetValue(cultureInfo.LCID, out value3) && !value3)
							{
								stringBuilder.Append(';');
								stringBuilder.Append(cultureInfo.LCID.ToString(NumberFormatInfo.InvariantInfo));
								dictionary[cultureInfo.LCID] = true;
							}
						}
						catch (ArgumentException)
						{
						}
					}
					break;
				}
				default:
					continue;
				}
				flag = true;
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1630763626u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calculating VaryByCustom for AudieceTargeting.");
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(";");
				AudienceLoader audienceLoader = AudienceLoader.GetAudienceLoader();
				if (audienceLoader != null)
				{
					array2 = text.Split('|');
					foreach (string text3 in array2)
					{
						if (text3.Length > 0)
						{
							switch (text3[0])
							{
							case 'A':
								stringBuilder2.Append(audienceLoader.IsUserMemberOfGlobalAudience(text3.Substring(1)));
								break;
							case 'D':
								stringBuilder2.Append(audienceLoader.IsUserMemberOfDL(text3.Substring(1)));
								break;
							case 'G':
								stringBuilder2.Append(audienceLoader.IsUserMemberOfSharePointGroup(text3.Substring(1)));
								break;
							default:
								ULS.SendTraceTag(913846375u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Audience Targeting got unexpected audience type {0}.", text3);
								break;
							}
						}
					}
					stringBuilder.Append(stringBuilder2);
				}
			}
			ULS.SendTraceTag(1701720112u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "VaryByCustom for url {0} with varybycustom of {1} is {2}.  First pass == {3}", CommonUtilities.CurrentUri.AbsoluteUri, custom, stringBuilder.ToString(), (context.Items["useContext"] == null).ToString());
			return stringBuilder.ToString();
		}
		catch (Exception ex14)
		{
			ULS.SendTraceTag(959736437u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "VaryByCustom for url {0} had error {1}", CommonUtilities.CurrentUri.AbsoluteUri, ex14.Message.ToString());
			return "VaryByCustomException" + Guid.NewGuid().ToString();
		}
	}

	private static string RemoveUnneccesaryPartOfCustomString(string custom, bool isAuthenticated)
	{
		int num = custom.IndexOf("ANON:", StringComparison.Ordinal);
		int num2 = custom.IndexOf("AUTH:", StringComparison.Ordinal);
		if (isAuthenticated)
		{
			if (num2 != -1)
			{
				custom = custom.Remove(num2, "AUTH:".Length);
				if (num != -1)
				{
					custom = custom.Remove(num, checked(num2 - num));
				}
			}
			else if (num != -1)
			{
				custom = custom.Remove(num);
			}
		}
		else if (num != -1)
		{
			if (num2 != -1)
			{
				custom = custom.Remove(num2);
			}
			custom = custom.Remove(num, "ANON:".Length);
		}
		else if (num2 != -1)
		{
			custom = custom.Remove(num2);
		}
		return custom;
	}
}
