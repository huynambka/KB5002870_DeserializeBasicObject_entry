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

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "ShortcutLink", ServerTypeId = "{3703EE23-B792-4E69-B1ED-56826521AFEA}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[SubsetCallableType]
internal static class ShortcutLink
{
	private delegate ShortcutTargetInfo GetUniqueIdMethod(SPWeb web, ShortcutTargetInfo targetInfo);

	internal const string ShortcutTargetFieldName = "_ShortcutUrl";

	internal const string ShortcutSiteIdFieldName = "_ShortcutSiteId";

	internal const string ShortcutWebIdFieldName = "_ShortcutWebId";

	internal const string ShortcutUniqueIdFieldName = "_ShortcutUniqueId";

	internal const long MIN_PARSE_SIZE = 0L;

	internal const long MAX_PARSE_SIZE = 8192L;

	internal const string ShortcutAsyncCacheCustomProps = "vti_shortcuturl vti_shortcutsiteid vti_shortcutwebid vti_shortcutuniqueid";

	internal static void UpdateIfShortcutLink(SPFile file)
	{
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShortcutLink2))
		{
			return;
		}
		try
		{
			if (IsShortcutLink(file.Url))
			{
				UpdateShortcutLinkField(file);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(8722203u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not update shortcut");
		}
	}

	internal static bool IsShortcutLink(string shortcutPath)
	{
		if (string.IsNullOrEmpty(shortcutPath))
		{
			return false;
		}
		if (!shortcutPath.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
		{
			return shortcutPath.EndsWith(".website", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static ShortcutTargetInfo UpdateShortcutLinkField(SPFile file)
	{
		ShortcutTargetInfo shortcutTargetInfo = ParseShortcutFile(file);
		if (!string.IsNullOrEmpty(shortcutTargetInfo.url))
		{
			if (ValidateUrl(shortcutTargetInfo.url))
			{
				shortcutTargetInfo = TryProcessSharePointUrl(shortcutTargetInfo);
			}
			else
			{
				shortcutTargetInfo.url = file.ServerRelativeUrl;
			}
			LogHostTelemetryForSpecificHosts(new Uri(shortcutTargetInfo.url).Host);
			TrySaveToShortcut(file, shortcutTargetInfo);
		}
		return shortcutTargetInfo;
	}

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

	private static ShortcutTargetInfo ParseShortcutFile(SPFile file)
	{
		ShortcutTargetInfo shortcutTargetInfo = new ShortcutTargetInfo();
		try
		{
			SPUserEngagement.WriteLog("ShortcutLink_Parse");
			ULS.SendTraceTag(8722204u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Parsing shortcut on item {0}", file.Url);
			if (file != null && file.Length > 0 && file.Length < 8192)
			{
				using Stream stream = file.OpenBinaryStream();
				using StreamReader streamReader = new StreamReader(stream);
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
		catch (Exception)
		{
			ULS.SendTraceTag(17101327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not parse shortcut file path {0}", file.Url);
		}
		return shortcutTargetInfo;
	}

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
		return SPUrlUtility.IsProtocolAllowed(targetUrl, allowRelativeUrl: false);
	}

	private static ShortcutTargetInfo TryProcessSharePointUrl(ShortcutTargetInfo targetInfo)
	{
		ULS.SendTraceTag(17101328u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Will try to detect if SharePoint shortcut on {0}", targetInfo.url);
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(targetInfo.url);
				using SPWeb sPWeb = sPSite.OpenWeb();
				if (IsSameSubscriptionAsContext(sPSite))
				{
					SPUserEngagement.WriteLog("ShortcutLink_Internal_Parse");
					if (sPWeb.Exists)
					{
						targetInfo = TryGetFileUsing(sPWeb, targetInfo, GetFolderPath);
						if (targetInfo.uniqueId == Guid.Empty)
						{
							targetInfo = TryGetFileUsing(sPWeb, targetInfo, GetFileByUrl);
						}
						targetInfo.siteId = sPSite.ID;
						targetInfo.webId = sPWeb.ID;
					}
				}
				else
				{
					SPUserEngagement.WriteLog("ShortcutLink_External_Parse");
				}
			});
			return targetInfo;
		}
		catch (Exception)
		{
			SPUserEngagement.WriteLog("ShortcutLink_External_Parse");
			ULS.SendTraceTag(17101329u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not process sharepoint url with {0}", targetInfo.url);
		}
		return targetInfo;
	}

	internal static bool IsSameSubscriptionAsContext(SPSite site)
	{
		SPSite site2 = SPContext.Current.Site;
		if (site != null && site2 != null)
		{
			if (site2.SiteSubscription == null || site.SiteSubscription == null || !(site2.SiteSubscription.Id.Id == site.SiteSubscription.Id.Id))
			{
				if (!SPGlobal.IsSPO && site2.SiteSubscription == null)
				{
					return site.SiteSubscription == null;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static ShortcutTargetInfo TryGetFileUsing(SPWeb web, ShortcutTargetInfo targetInfo, GetUniqueIdMethod getMethod)
	{
		try
		{
			return getMethod(web, targetInfo);
		}
		catch (Exception)
		{
			return targetInfo;
		}
	}

	private static ShortcutTargetInfo GetFileByUrl(SPWeb web, ShortcutTargetInfo targetInfo)
	{
		SPFile fileByUrl = web.GetFileByUrl(targetInfo.url);
		if (fileByUrl.Exists)
		{
			targetInfo.uniqueId = fileByUrl.UniqueId;
		}
		return targetInfo;
	}

	private static ShortcutTargetInfo GetFolderPath(SPWeb web, ShortcutTargetInfo targetInfo)
	{
		SPFolder folder = web.GetFolder(targetInfo.url);
		if (folder.Exists)
		{
			targetInfo.uniqueId = folder.UniqueId;
		}
		return targetInfo;
	}

	private static void TrySaveToShortcut(SPFile file, ShortcutTargetInfo targetInfo)
	{
		ULS.SendTraceTag(8722205u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Saving shortcut on item {0}", file.Url);
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("TrySaveToShortcut", TaggingUtilities.ReserveTag(19280257u), TaggingUtilities.ReserveTag(19280258u), TaggingUtilities.ReserveTag(19280259u));
		try
		{
			if (file.EffectiveRawPermissions.HasFlag(SPBasePermissions.EditListItems))
			{
				SPWeb sPWeb = null;
				try
				{
					sPWeb = file.Web;
					TrySaveToShortcutWithWeb(sPWeb, file, targetInfo);
					monitor.Success();
					return;
				}
				finally
				{
					if (sPWeb != null && sPWeb != SPContext.Current.Web)
					{
						sPWeb.Dispose();
					}
				}
			}
			SPSecurity.RunWithElevatedSiteAndWeb(file.Web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPFile file2 = elevatedWeb.GetFile(file.Url);
				TrySaveToShortcutWithWeb(elevatedWeb, file2, targetInfo);
				monitor.Success();
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8722206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not save shortcut on {0}", file.Url);
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19280260u), ex);
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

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
			file.SystemUpdate(file.ETag, incrementItemVersion: false);
		});
	}

	[ClientCallableMethod(Name = "GetShortcutLink", OperationType = OperationType.Read)]
	internal static ShortcutTargetInfo GetShortcutLink(string shortcutPath)
	{
		ShortcutTargetInfo shortcutTargetInfo = new ShortcutTargetInfo();
		shortcutTargetInfo.url = shortcutPath;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShortcutLink2))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetShortcutLink", TaggingUtilities.ReserveTag(17651610u), TaggingUtilities.ReserveTag(17651611u), TaggingUtilities.ReserveTag(17651612u));
			try
			{
				ULS.SendTraceTag(8722207u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found shortcut file {0}", shortcutPath);
				SPFile file = SPContext.Current.Web.GetFile(shortcutPath);
				if (file == null || !file.Exists)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17651613u), "Shortcut file does not exist");
					return shortcutTargetInfo;
				}
				ShortcutTargetInfo shortcutTargetInfo2 = GetShortcutTargetFromField(file);
				if (string.IsNullOrEmpty(shortcutTargetInfo2.url))
				{
					ULS.SendTraceTag(8722208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Shortcut information missing on item {0}", shortcutPath);
					shortcutTargetInfo2 = UpdateShortcutLinkField(file);
				}
				else if (!ValidateUrl(shortcutTargetInfo2.url))
				{
					shortcutTargetInfo2.url = file.ServerRelativeUrl;
					ULS.SendTraceTag(17916318u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Shortcut target url from properties invalid on shortcut {0}", file.ServerRelativeUrl);
					TrySaveToShortcut(file, shortcutTargetInfo2);
				}
				if (!string.IsNullOrEmpty(shortcutTargetInfo2.url))
				{
					sPReliabilityMonitor.Success();
					return shortcutTargetInfo2;
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17651614u), "Unable to extract shortcut target");
				return shortcutTargetInfo;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17651615u), ex);
			}
		}
		return shortcutTargetInfo;
	}

	private static ShortcutTargetInfo GetShortcutTargetFromField(SPFile file)
	{
		ShortcutTargetInfo shortcutTargetInfo = new ShortcutTargetInfo();
		if (file != null)
		{
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue((string)file.Properties["vti_shortcuturl"]);
			shortcutTargetInfo.url = sPFieldUrlValue.Url;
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

	internal static string GetUrlForItem(string siteId, string webId, string uniqueId, string query)
	{
		try
		{
			if (SPContext.Current.Site.ID == new Guid(siteId) && SPContext.Current.Web.ID == new Guid(webId))
			{
				return GetUrlForItem(SPContext.Current.Web, uniqueId, query);
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				using SPSite sPSite = new SPSite(new Guid(siteId), SPContext.Current.Site.Zone);
				using SPWeb web = sPSite.OpenWeb(new Guid(webId));
				return GetUrlForItem(web, uniqueId, query);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(17101330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not find target of shortcut for {0}/{1}/{2}", siteId, webId, uniqueId);
		}
		return null;
	}

	private static string GetUrlForItem(SPWeb web, string uniqueId, string query)
	{
		string text = web.GetServerRelativeUrlFromUniqueId(new Guid(uniqueId));
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty(query))
			{
				text += query;
			}
			Uri baseUri = new Uri(web.Site.ServerUrl);
			baseUri = new Uri(baseUri, text);
			return baseUri.ToString();
		}
		return text;
	}
}
