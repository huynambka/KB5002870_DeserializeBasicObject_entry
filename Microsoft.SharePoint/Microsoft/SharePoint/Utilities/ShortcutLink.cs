using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002000 RID: 8192
	[ClientCallableType(Name = "ShortcutLink", ServerTypeId = "{3703EE23-B792-4E69-B1ED-56826521AFEA}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableType]
	internal static class ShortcutLink
	{
		// Token: 0x06014347 RID: 82759 RVA: 0x007D09F4 File Offset: 0x007CEBF4
		internal static void UpdateIfShortcutLink(SPFile file)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShortcutLink2))
			{
				try
				{
					if (ShortcutLink.IsShortcutLink(file.Url))
					{
						ShortcutLink.UpdateShortcutLinkField(file);
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(8722203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not update shortcut");
				}
			}
		}

		// Token: 0x06014348 RID: 82760 RVA: 0x007D0A58 File Offset: 0x007CEC58
		internal static bool IsShortcutLink(string shortcutPath)
		{
			return !string.IsNullOrEmpty(shortcutPath) && (shortcutPath.EndsWith(".url", StringComparison.OrdinalIgnoreCase) || shortcutPath.EndsWith(".website", StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06014349 RID: 82761 RVA: 0x007D0A80 File Offset: 0x007CEC80
		internal static ShortcutTargetInfo UpdateShortcutLinkField(SPFile file)
		{
			ShortcutTargetInfo shortcutTargetInfo = ShortcutLink.ParseShortcutFile(file);
			if (!string.IsNullOrEmpty(shortcutTargetInfo.url))
			{
				bool flag = ShortcutLink.ValidateUrl(shortcutTargetInfo.url);
				if (flag)
				{
					shortcutTargetInfo = ShortcutLink.TryProcessSharePointUrl(shortcutTargetInfo);
				}
				else
				{
					shortcutTargetInfo.url = file.ServerRelativeUrl;
				}
				ShortcutLink.LogHostTelemetryForSpecificHosts(new Uri(shortcutTargetInfo.url).Host);
				ShortcutLink.TrySaveToShortcut(file, shortcutTargetInfo);
			}
			return shortcutTargetInfo;
		}

		// Token: 0x0601434A RID: 82762 RVA: 0x007D0AE4 File Offset: 0x007CECE4
		private static void LogHostTelemetryForSpecificHosts(string host)
		{
			Regex regex = new Regex("^(?:[a-zA-Z0-9\\-]+\\.)?youtube\\.com$", RegexOptions.Singleline | RegexOptions.CultureInvariant);
			if (host == "youtu.be" || regex.IsMatch(host))
			{
				SPUserEngagement.WriteLog("ShortcutLink_Youtube_Parse", new Dictionary<string, object> { { "host", host } });
			}
			Regex regex2 = new Regex("^(?:[a-zA-Z0-9\\-]+\\.)?vine\\.co$", RegexOptions.Singleline | RegexOptions.CultureInvariant);
			if (regex2.IsMatch(host))
			{
				SPUserEngagement.WriteLog("ShortcutLink_Vine_Parse", new Dictionary<string, object> { { "host", host } });
			}
		}

		// Token: 0x0601434B RID: 82763 RVA: 0x007D0B6C File Offset: 0x007CED6C
		private static ShortcutTargetInfo ParseShortcutFile(SPFile file)
		{
			ShortcutTargetInfo shortcutTargetInfo = new ShortcutTargetInfo();
			try
			{
				SPUserEngagement.WriteLog("ShortcutLink_Parse", null);
				ULS.SendTraceTag(8722204U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Parsing shortcut on item {0}", new object[] { file.Url });
				if (file != null && file.Length > 0L && file.Length < 8192L)
				{
					using (Stream stream = file.OpenBinaryStream())
					{
						using (StreamReader streamReader = new StreamReader(stream))
						{
							string text;
							while ((text = streamReader.ReadLine()) != null)
							{
								if (text.StartsWith("URL=", StringComparison.OrdinalIgnoreCase))
								{
									shortcutTargetInfo.url = text.Substring(4);
									return shortcutTargetInfo;
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(17101327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not parse shortcut file path {0}", new object[] { file.Url });
			}
			return shortcutTargetInfo;
		}

		// Token: 0x0601434C RID: 82764 RVA: 0x007D0C7C File Offset: 0x007CEE7C
		private static bool ValidateUrl(string targetUrl)
		{
			if (SPKillSwitch.IsActivated(new Guid("79F1B99D-0A41-4D13-A820-C9D412EE3D89"), "1/21/2016", "STS_ValidateShortcutUrls"))
			{
				return true;
			}
			if (targetUrl.StartsWith("\\\\", StringComparison.OrdinalIgnoreCase) || targetUrl.StartsWith("//", StringComparison.OrdinalIgnoreCase))
			{
				targetUrl = "file:" + targetUrl;
			}
			if (targetUrl.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
			{
				targetUrl = targetUrl.Replace("\\", "/");
			}
			return SPUrlUtility.IsProtocolAllowed(targetUrl, false);
		}

		// Token: 0x0601434D RID: 82765 RVA: 0x007D0DFC File Offset: 0x007CEFFC
		private static ShortcutTargetInfo TryProcessSharePointUrl(ShortcutTargetInfo targetInfo)
		{
			ULS.SendTraceTag(17101328U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Will try to detect if SharePoint shortcut on {0}", new object[] { targetInfo.url });
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(targetInfo.url))
					{
						using (SPWeb spweb = spsite.OpenWeb())
						{
							if (ShortcutLink.IsSameSubscriptionAsContext(spsite))
							{
								SPUserEngagement.WriteLog("ShortcutLink_Internal_Parse", null);
								if (spweb.Exists)
								{
									targetInfo = ShortcutLink.TryGetFileUsing(spweb, targetInfo, new ShortcutLink.GetUniqueIdMethod(ShortcutLink.GetFolderPath));
									if (targetInfo.uniqueId == Guid.Empty)
									{
										targetInfo = ShortcutLink.TryGetFileUsing(spweb, targetInfo, new ShortcutLink.GetUniqueIdMethod(ShortcutLink.GetFileByUrl));
									}
									targetInfo.siteId = spsite.ID;
									targetInfo.webId = spweb.ID;
								}
							}
							else
							{
								SPUserEngagement.WriteLog("ShortcutLink_External_Parse", null);
							}
						}
					}
				});
				return targetInfo;
			}
			catch (Exception)
			{
				SPUserEngagement.WriteLog("ShortcutLink_External_Parse", null);
				ULS.SendTraceTag(17101329U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not process sharepoint url with {0}", new object[] { targetInfo.url });
			}
			return targetInfo;
		}

		// Token: 0x0601434E RID: 82766 RVA: 0x007D0EB8 File Offset: 0x007CF0B8
		internal static bool IsSameSubscriptionAsContext(SPSite site)
		{
			SPSite site2 = SPContext.Current.Site;
			return site != null && site2 != null && ((site2.SiteSubscription != null && site.SiteSubscription != null && site2.SiteSubscription.Id.Id == site.SiteSubscription.Id.Id) || (!SPGlobal.IsSPO && site2.SiteSubscription == null && site.SiteSubscription == null));
		}

		// Token: 0x0601434F RID: 82767 RVA: 0x007D0F2C File Offset: 0x007CF12C
		private static ShortcutTargetInfo TryGetFileUsing(SPWeb web, ShortcutTargetInfo targetInfo, ShortcutLink.GetUniqueIdMethod getMethod)
		{
			try
			{
				return getMethod(web, targetInfo);
			}
			catch (Exception)
			{
			}
			return targetInfo;
		}

		// Token: 0x06014350 RID: 82768 RVA: 0x007D0F5C File Offset: 0x007CF15C
		private static ShortcutTargetInfo GetFileByUrl(SPWeb web, ShortcutTargetInfo targetInfo)
		{
			SPFile fileByUrl = web.GetFileByUrl(targetInfo.url);
			if (fileByUrl.Exists)
			{
				targetInfo.uniqueId = fileByUrl.UniqueId;
			}
			return targetInfo;
		}

		// Token: 0x06014351 RID: 82769 RVA: 0x007D0F8C File Offset: 0x007CF18C
		private static ShortcutTargetInfo GetFolderPath(SPWeb web, ShortcutTargetInfo targetInfo)
		{
			SPFolder folder = web.GetFolder(targetInfo.url);
			if (folder.Exists)
			{
				targetInfo.uniqueId = folder.UniqueId;
			}
			return targetInfo;
		}

		// Token: 0x06014352 RID: 82770 RVA: 0x007D1010 File Offset: 0x007CF210
		private static void TrySaveToShortcut(SPFile file, ShortcutTargetInfo targetInfo)
		{
			ShortcutLink.<>c__DisplayClass7 CS$<>8__locals1 = new ShortcutLink.<>c__DisplayClass7();
			CS$<>8__locals1.file = file;
			CS$<>8__locals1.targetInfo = targetInfo;
			ULS.SendTraceTag(8722205U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Saving shortcut on item {0}", new object[] { CS$<>8__locals1.file.Url });
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("TrySaveToShortcut", TaggingUtilities.ReserveTag(19280257U), TaggingUtilities.ReserveTag(19280258U), TaggingUtilities.ReserveTag(19280259U), SPLogType.Engagement, null))
			{
				try
				{
					if (CS$<>8__locals1.file.EffectiveRawPermissions.HasFlag(SPBasePermissions.EditListItems))
					{
						SPWeb spweb = null;
						try
						{
							spweb = CS$<>8__locals1.file.Web;
							ShortcutLink.TrySaveToShortcutWithWeb(spweb, CS$<>8__locals1.file, CS$<>8__locals1.targetInfo);
							monitor.Success(null);
							goto IL_0110;
						}
						finally
						{
							if (spweb != null && spweb != SPContext.Current.Web)
							{
								spweb.Dispose();
							}
						}
					}
					SPSecurity.RunWithElevatedSiteAndWeb(CS$<>8__locals1.file.Web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						SPFile file2 = elevatedWeb.GetFile(CS$<>8__locals1.file.Url);
						ShortcutLink.TrySaveToShortcutWithWeb(elevatedWeb, file2, CS$<>8__locals1.targetInfo);
						monitor.Success(null);
					});
					IL_0110:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8722206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not save shortcut on {0}", new object[] { CS$<>8__locals1.file.Url });
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19280260U), ex, null);
				}
			}
		}

		// Token: 0x06014353 RID: 82771 RVA: 0x007D1308 File Offset: 0x007CF508
		private static void TrySaveToShortcutWithWeb(SPWeb web, SPFile file, ShortcutTargetInfo targetInfo)
		{
			if (file == null || !file.Exists)
			{
				return;
			}
			SPSecurity.RunWithAllowUnsafeUpdates(web, delegate
			{
				file.Properties["vti_shortcuturl"] = targetInfo.url;
				if (targetInfo.uniqueId != Guid.Empty)
				{
					file.Properties["vti_shortcutsiteid"] = targetInfo.siteId.ToString();
					file.Properties["vti_shortcutwebid"] = targetInfo.webId.ToString();
					file.Properties["vti_shortcutuniqueid"] = targetInfo.uniqueId.ToString();
				}
				string text = (string)file.Properties["vti_asynccachedcustomprops"];
				if (string.IsNullOrEmpty(text))
				{
					file.Properties["vti_asynccachedcustomprops"] = "vti_shortcuturl vti_shortcutsiteid vti_shortcutwebid vti_shortcutuniqueid";
				}
				else
				{
					file.Properties["vti_asynccachedcustomprops"] = text + " vti_shortcuturl vti_shortcutsiteid vti_shortcutwebid vti_shortcutuniqueid";
				}
				file.SystemUpdate(file.ETag, false);
			});
		}

		// Token: 0x06014354 RID: 82772 RVA: 0x007D1354 File Offset: 0x007CF554
		[ClientCallableMethod(Name = "GetShortcutLink", OperationType = OperationType.Read)]
		internal static ShortcutTargetInfo GetShortcutLink(string shortcutPath)
		{
			ShortcutTargetInfo shortcutTargetInfo = new ShortcutTargetInfo();
			shortcutTargetInfo.url = shortcutPath;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShortcutLink2))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetShortcutLink", TaggingUtilities.ReserveTag(17651610U), TaggingUtilities.ReserveTag(17651611U), TaggingUtilities.ReserveTag(17651612U), SPLogType.Engagement, null))
				{
					try
					{
						ULS.SendTraceTag(8722207U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found shortcut file {0}", new object[] { shortcutPath });
						SPFile file = SPContext.Current.Web.GetFile(shortcutPath);
						if (file == null || !file.Exists)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17651613U), "Shortcut file does not exist", null);
							return shortcutTargetInfo;
						}
						ShortcutTargetInfo shortcutTargetInfo2 = ShortcutLink.GetShortcutTargetFromField(file);
						if (string.IsNullOrEmpty(shortcutTargetInfo2.url))
						{
							ULS.SendTraceTag(8722208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Shortcut information missing on item {0}", new object[] { shortcutPath });
							shortcutTargetInfo2 = ShortcutLink.UpdateShortcutLinkField(file);
						}
						else if (!ShortcutLink.ValidateUrl(shortcutTargetInfo2.url))
						{
							shortcutTargetInfo2.url = file.ServerRelativeUrl;
							ULS.SendTraceTag(17916318U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Shortcut target url from properties invalid on shortcut {0}", new object[] { file.ServerRelativeUrl });
							ShortcutLink.TrySaveToShortcut(file, shortcutTargetInfo2);
						}
						if (!string.IsNullOrEmpty(shortcutTargetInfo2.url))
						{
							spreliabilityMonitor.Success(null);
							return shortcutTargetInfo2;
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17651614U), "Unable to extract shortcut target", null);
						return shortcutTargetInfo;
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17651615U), ex, null);
					}
				}
				return shortcutTargetInfo;
			}
			return shortcutTargetInfo;
		}

		// Token: 0x06014355 RID: 82773 RVA: 0x007D1534 File Offset: 0x007CF734
		private static ShortcutTargetInfo GetShortcutTargetFromField(SPFile file)
		{
			ShortcutTargetInfo shortcutTargetInfo = new ShortcutTargetInfo();
			if (file != null)
			{
				SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue((string)file.Properties["vti_shortcuturl"]);
				shortcutTargetInfo.url = spfieldUrlValue.Url;
				string text = (string)file.Properties["vti_shortcutuniqueid"];
				if (!string.IsNullOrEmpty(text))
				{
					shortcutTargetInfo.siteId = new Guid((string)file.Properties["vti_shortcutsiteid"]);
					shortcutTargetInfo.webId = new Guid((string)file.Properties["vti_shortcutwebid"]);
					shortcutTargetInfo.uniqueId = new Guid(text);
				}
			}
			return shortcutTargetInfo;
		}

		// Token: 0x06014356 RID: 82774 RVA: 0x007D15E0 File Offset: 0x007CF7E0
		internal static string GetUrlForItem(string siteId, string webId, string uniqueId, string query)
		{
			try
			{
				if (SPContext.Current.Site.ID == new Guid(siteId) && SPContext.Current.Web.ID == new Guid(webId))
				{
					return ShortcutLink.GetUrlForItem(SPContext.Current.Web, uniqueId, query);
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					using (SPSite spsite = new SPSite(new Guid(siteId), SPContext.Current.Site.Zone))
					{
						using (SPWeb spweb = spsite.OpenWeb(new Guid(webId)))
						{
							return ShortcutLink.GetUrlForItem(spweb, uniqueId, query);
						}
					}
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(17101330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not find target of shortcut for {0}/{1}/{2}", new object[] { siteId, webId, uniqueId });
			}
			return null;
		}

		// Token: 0x06014357 RID: 82775 RVA: 0x007D1708 File Offset: 0x007CF908
		private static string GetUrlForItem(SPWeb web, string uniqueId, string query)
		{
			string text = web.GetServerRelativeUrlFromUniqueId(new Guid(uniqueId));
			if (!string.IsNullOrEmpty(text))
			{
				if (!string.IsNullOrEmpty(query))
				{
					text += query;
				}
				Uri uri = new Uri(web.Site.ServerUrl);
				uri = new Uri(uri, text);
				return uri.ToString();
			}
			return text;
		}

		// Token: 0x0400D3C6 RID: 54214
		internal const string ShortcutTargetFieldName = "_ShortcutUrl";

		// Token: 0x0400D3C7 RID: 54215
		internal const string ShortcutSiteIdFieldName = "_ShortcutSiteId";

		// Token: 0x0400D3C8 RID: 54216
		internal const string ShortcutWebIdFieldName = "_ShortcutWebId";

		// Token: 0x0400D3C9 RID: 54217
		internal const string ShortcutUniqueIdFieldName = "_ShortcutUniqueId";

		// Token: 0x0400D3CA RID: 54218
		internal const long MIN_PARSE_SIZE = 0L;

		// Token: 0x0400D3CB RID: 54219
		internal const long MAX_PARSE_SIZE = 8192L;

		// Token: 0x0400D3CC RID: 54220
		internal const string ShortcutAsyncCacheCustomProps = "vti_shortcuturl vti_shortcutsiteid vti_shortcutwebid vti_shortcutuniqueid";

		// Token: 0x02002001 RID: 8193
		// (Invoke) Token: 0x06014359 RID: 82777
		private delegate ShortcutTargetInfo GetUniqueIdMethod(SPWeb web, ShortcutTargetInfo targetInfo);
	}
}
