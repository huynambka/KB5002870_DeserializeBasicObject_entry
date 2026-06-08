using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class Subscriber : IDisposable
{
	private class DownloadedHubData
	{
		private Dictionary<DateTime, DownloadedData> data;

		internal Dictionary<DateTime, DownloadedData> Data
		{
			get
			{
				if (data == null)
				{
					data = new Dictionary<DateTime, DownloadedData>();
				}
				return data;
			}
		}

		internal DownloadedHubData()
		{
		}

		internal DownloadedData GetData(DateTime timeStamp)
		{
			DownloadedData downloadedData = null;
			if (Data.ContainsKey(timeStamp))
			{
				downloadedData = Data[timeStamp];
			}
			if (downloadedData == null)
			{
				downloadedData = new DownloadedData();
				Data[timeStamp] = downloadedData;
			}
			return downloadedData;
		}
	}

	private enum SiteStatus
	{
		None,
		ShouldProcess,
		ShouldIgnore
	}

	private class DownloadedData
	{
		private DateTime newTimeStamp;

		private string folderLocation;

		private List<PackageInfo> packages;

		internal DateTime NewTimeStamp
		{
			get
			{
				return newTimeStamp;
			}
			set
			{
				newTimeStamp = value;
			}
		}

		internal string FolderLocation
		{
			get
			{
				if (folderLocation == null)
				{
					folderLocation = Path.Combine(Path.GetTempPath(), "Hub" + Guid.NewGuid().ToString("N"));
					DirectoryInfo directoryInfo = new DirectoryInfo(folderLocation);
					if (directoryInfo.Exists)
					{
						directoryInfo.Delete(recursive: true);
					}
					else
					{
						directoryInfo.Create();
					}
				}
				return folderLocation;
			}
		}

		internal List<PackageInfo> Packages
		{
			get
			{
				return packages;
			}
			set
			{
				packages = value;
			}
		}

		internal DownloadedData()
		{
		}
	}

	private class ProxyDataManager
	{
		private Dictionary<string, Uri> hubUrlMap;

		private Dictionary<string, Guid> hubIdMap;

		private Dictionary<string, bool> errorReportMap;

		internal ProxyDataManager()
		{
			hubIdMap = new Dictionary<string, Guid>();
			hubUrlMap = new Dictionary<string, Uri>();
			errorReportMap = new Dictionary<string, bool>();
		}

		internal void GetHub(MetadataWebServiceApplicationProxy proxy, Guid rawPartitionId, out Uri hubUrl, out Guid hubId)
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Expected O, but got Unknown
			hubId = Guid.Empty;
			hubUrl = null;
			string key = CreateKey(((SPPersistedObject)proxy).Id, rawPartitionId);
			if (hubUrlMap.ContainsKey(key))
			{
				hubId = hubIdMap[key];
				hubUrl = hubUrlMap[key];
				return;
			}
			bool flag = false;
			try
			{
				flag = proxy.IsContentTypeSyndicationEnabled(rawPartitionId, out hubUrl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1735209269u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to get content type syndication hub for proxy {0}. {1}", ((SPPersistedObject)proxy).Name, ex.Message);
				flag = false;
			}
			if (!flag)
			{
				hubUrl = null;
			}
			if (hubUrl != null)
			{
				try
				{
					SPSite val = new SPSite(hubUrl.ToString());
					try
					{
						hubId = val.ID;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception)
				{
					hubId = Guid.Empty;
				}
			}
			hubIdMap[key] = hubId;
			hubUrlMap[key] = hubUrl;
		}

		internal bool GetIsSyndicationErrorReportEnabled(MetadataWebServiceApplicationProxy proxy, Guid rawPartitionId)
		{
			string key = CreateKey(((SPPersistedObject)proxy).Id, rawPartitionId);
			bool flag = false;
			if (errorReportMap.ContainsKey(key))
			{
				flag = errorReportMap[key];
			}
			else
			{
				flag = proxy.GetIsSyndicationErrorReportEnabled(rawPartitionId);
				errorReportMap[key] = flag;
			}
			return flag;
		}

		private static string CreateKey(Guid proxyId, Guid rawPartitionId)
		{
			return proxyId.ToString("N") + rawPartitionId.ToString("N");
		}
	}

	private const string SiteHasExpirationPolicyKey = "dlc_siteHasExpirationPolicy";

	private const string SiteHasPolicyKey = "dlc_siteHasPolicy";

	private const string PointSitesTemplate = "POINTPUBLISHING";

	private const string GroupSitesTemplate = "GROUP";

	private const string MySitesTemplate = "SPSPERS";

	private const string TimeStampPropertyName = "MetadataTimeStamp";

	private Dictionary<Uri, DownloadedHubData> downloadedHubDataList;

	private ProxyDataManager proxyDataManager;

	private bool localLogModified;

	internal Subscriber()
	{
		downloadedHubDataList = new Dictionary<Uri, DownloadedHubData>();
		proxyDataManager = new ProxyDataManager();
	}

	public void Dispose()
	{
		CleanUpTemporaryFiles();
	}

	internal void CleanUpTemporaryFiles()
	{
		ULS.SendTraceTag(1698259576u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronizeCleanup starts");
		if (downloadedHubDataList == null || downloadedHubDataList.Count == 0)
		{
			return;
		}
		foreach (DownloadedHubData value in downloadedHubDataList.Values)
		{
			foreach (DownloadedData value2 in value.Data.Values)
			{
				if (value2.FolderLocation != null)
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(value2.FolderLocation);
					if (directoryInfo.Exists)
					{
						directoryInfo.Delete(recursive: true);
					}
				}
			}
		}
		ULS.SendTraceTag(1698259577u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronizeCleanup ends");
	}

	internal void ProcessSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		try
		{
			localLogModified = false;
			ProcessSiteInternal(site);
			if (localLogModified)
			{
				TrimLog(site);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714775138u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Content type subscriber timer job failed to process site {0}: {1}. {2}", site.Url, ex.Message, ex.StackTrace);
		}
	}

	internal static void RemoveAllTimeStamps(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		SPWeb rootWeb = site.RootWeb;
		if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("MetadataTimeStamp"))
		{
			((StringDictionary)(object)rootWeb.Properties)["MetadataTimeStamp"] = string.Empty;
			rootWeb.Properties.Update();
		}
	}

	private static SiteStatus CheckSite(SPSite site)
	{
		bool flag = false;
		string url = site.Url;
		try
		{
			if (site.ReadOnly)
			{
				ULS.SendTraceTag(1698259578u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Subscriber timer job skipped the readonly site {0}", url);
				flag = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718446392u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to access site {0}. {1}", url, ex.ToString());
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(1698259760u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize starts for site {0}", url);
			if (site.Features[FeatureIds.Taxonomy] == null)
			{
				flag = true;
				ULS.SendTraceTag(1698259761u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skip site {0} because it does not have taxonomy feature enabled", url);
			}
		}
		if (!flag)
		{
			flag = SkipSiteBasedOnWebTemplate(site);
		}
		else
		{
			ULS.SendTraceTag(8950657u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipped calling ContentTypeSyndication:SkipSiteBasedOnWebTemplate for {0}", url);
		}
		return (!flag) ? SiteStatus.ShouldProcess : SiteStatus.ShouldIgnore;
	}

	private static bool SkipSiteBasedOnWebTemplate(SPSite site)
	{
		ULS.SendTraceTag(8950658u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "ContentTypeSyndication:SkipSiteBasedOnWebTemplate started for {0}", site.Url);
		List<string> list = new List<string>();
		bool result = false;
		list.Add("POINTPUBLISHING");
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SkipContentTypeSyndicationForMySites))
		{
			list.Add("SPSPERS");
		}
		if (list.Count > 0)
		{
			string webTemplate = site.RootWeb.WebTemplate;
			ULS.SendTraceTag(8950659u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "ContentTypeSyndication:SkipSiteBasedOnWebTemplate looking for web template match: {0} in [{1}]", webTemplate, string.Join(",", list));
			string value = list.FirstOrDefault((string template) => webTemplate.StartsWith(template, StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrWhiteSpace(value))
			{
				result = true;
				ULS.SendTraceTag(8913443u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipped content type syndication on site {0} because its web template is {1}", site.Url, webTemplate);
			}
		}
		ULS.SendTraceTag(8950660u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "ContentTypeSyndication:SkipSiteBasedOnWebTemplate ended for {0}", site.Url);
		return result;
	}

	private void ProcessSiteInternal(SPSite site)
	{
		TaxonomySession taxonomySession = new TaxonomySession(site);
		string url = site.Url;
		SiteStatus siteStatus = SiteStatus.None;
		foreach (TermStore termStore in taxonomySession.TermStores)
		{
			MetadataWebServiceApplicationProxy sharedServiceProxy = termStore.SharedServiceProxy;
			ULS.SendTraceTag(1698259765u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize starts for proxy {0} for site {1}", ((SPPersistedObject)sharedServiceProxy).Name, url);
			Guid partitionId = termStore.PartitionId;
			SyndicationResult syndicationResult = new SyndicationResult();
			try
			{
				proxyDataManager.GetHub(sharedServiceProxy, partitionId, out var hubUrl, out var hubId);
				if (hubUrl == null)
				{
					ULS.SendTraceTag(1698259766u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skipped content type syndication on site {0} for proxy {1}", url, ((SPPersistedObject)sharedServiceProxy).Id.ToString());
					continue;
				}
				if (hubId == site.ID)
				{
					ULS.SendTraceTag(1698259767u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipped content type syndication on hub site itself {0} {1}", url, hubUrl.ToString());
					continue;
				}
				DownloadedHubData downloadedHubData = null;
				if (downloadedHubDataList.ContainsKey(hubUrl))
				{
					downloadedHubData = downloadedHubDataList[hubUrl];
				}
				if (downloadedHubData == null)
				{
					downloadedHubData = new DownloadedHubData();
					downloadedHubDataList[hubUrl] = downloadedHubData;
				}
				SynchronizeSite(taxonomySession, termStore, sharedServiceProxy, site, partitionId, downloadedHubData, syndicationResult, ref siteStatus);
				if (siteStatus == SiteStatus.ShouldIgnore)
				{
					break;
				}
			}
			catch (Exception ex)
			{
				if (siteStatus != SiteStatus.ShouldIgnore)
				{
					ULS.SendTraceTag(1698259768u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "ContentTypeSynchronize status is {0}. The exception is: {1}", syndicationResult.Status.ToString(), ex.ToString());
					syndicationResult.AddMessage(SyndicationMessageType.Error, ex.Message);
				}
			}
			finally
			{
				if (siteStatus != SiteStatus.ShouldIgnore)
				{
					try
					{
						HandleStatus(site, partitionId, sharedServiceProxy, syndicationResult, ref siteStatus);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1714775139u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to report the syndication results for site {0}: {1}. {2}", url, ex2.Message, ex2.StackTrace);
					}
					if (site != null)
					{
						ULS.SendTraceTag(1698259769u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize finally for proxy {0} for site {1}.", ((SPPersistedObject)sharedServiceProxy).Name, url);
					}
				}
			}
		}
	}

	private void TrimLog(SPSite site)
	{
		SPList logList = SyndicationUtility.GetLogList(site.RootWeb, isApplicationLog: false);
		if (logList == null)
		{
			ULS.SendTraceTag(1698259809u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The content type syndication error log list is missing on site {0}", site.Url);
			return;
		}
		try
		{
			SyndicationUtility.TrimLogList(logList);
		}
		catch (Exception ex)
		{
			LogLocalMessage(site.RootWeb, string.Empty, null, SyndicationStatus.LogTrimming, ex.Message);
		}
	}

	private static void SynchronizeSite(TaxonomySession session, TermStore termStore, MetadataWebServiceApplicationProxy proxy, SPSite site, Guid rawPartitionId, DownloadedHubData downloadedHubData, SyndicationResult result, ref SiteStatus siteStatus)
	{
		ULS.SendTraceTag(1698259810u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "ContentTypeSynchronizeSite starts for: {0}", site.Url);
		result.Status = SyndicationStatus.TimeStampRetrieving;
		DateTime timeStamp = GetTimeStamp(site, termStore.Id);
		if (timeStamp == DateTime.MinValue && siteStatus == SiteStatus.None)
		{
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb.WebTemplateId == 1 && rootWeb.Configuration == 1)
			{
				siteStatus = CheckSite(site);
			}
		}
		if (siteStatus != SiteStatus.ShouldIgnore)
		{
			result.Status = SyndicationStatus.PackageRetrieving;
			DownloadedData data = downloadedHubData.GetData(timeStamp);
			List<PackageInfo> packages = GetPackages(proxy, rawPartitionId, timeStamp, data, result);
			if (packages != null && packages.Count > 0)
			{
				if (siteStatus == SiteStatus.None)
				{
					siteStatus = CheckSite(site);
				}
				if (siteStatus == SiteStatus.ShouldProcess)
				{
					Dictionary<Guid, Dictionary<SPContentTypeId, bool>> sharedContentTypeIds = GetSharedContentTypeIds(site, session.TermStores);
					ULS.SendTraceTag(1698259813u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got information about shared content types for site {0}", site.Url);
					result.Status = SyndicationStatus.Importing;
					ULS.SendTraceTag(1698259814u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronizeSite import starts");
					bool needToMarkSiteHavingExpirationPolicy = false;
					using (SubscriberImport subscriberImport = new SubscriberImport(site, session, termStore, proxy.IsContentTypePushdownEnabled, sharedContentTypeIds, result))
					{
						foreach (PackageInfo item in packages)
						{
							result.PackageId = item.PackageId;
							try
							{
								if (item.IsPublished)
								{
									if (!string.IsNullOrEmpty(item.LocalFilePath))
									{
										ULS.SendTraceTag(1698259815u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Importing package {0}", item.LocalFilePath);
										subscriberImport.Import(item, ref needToMarkSiteHavingExpirationPolicy);
										Audit(site, proxy, item.PackageId, isPublishing: true);
									}
								}
								else if (item.PackageType == HubConstants.TypeIdContentType)
								{
									ULS.SendTraceTag(1698259816u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Unsharing content type {0}", item.PackageId);
									subscriberImport.UnshareContentType(item.PackageId);
									Audit(site, proxy, item.PackageId, isPublishing: false);
								}
							}
							catch (Exception ex)
							{
								Guid guid = ((((session != null) & (session.Context != null)) && session.Context.ServiceContext != (SPServiceContext)null && session.Context.ServiceContext.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null) ? session.Context.ServiceContext.SiteSubscriptionId.Id : Guid.Empty);
								ULS.SendExceptionTag(1698259817u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "For Site {0} and SiteSubscriptionId {1} and Package content type {2}, content type failed to be syndicated", site.Url, guid, item.PackageId);
								if (result.LastMessage == null || !result.LastMessage.ErrorMessage.StartsWith(ex.Message, StringComparison.OrdinalIgnoreCase))
								{
									result.AddMessage(SyndicationMessageType.Error, ex.Message + " CorrelationId:" + ULS.CorrelationGetVisibleID());
								}
							}
						}
					}
					result.Status = SyndicationStatus.TimeStampUpdating;
					ULS.SendTraceTag(1698259818u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronizeSite updating timestamp starts");
					if (needToMarkSiteHavingExpirationPolicy)
					{
						MarkSiteAsHavingExpirationPolicy(site);
					}
					UpdateTimeStamp(site, termStore.Id, data.NewTimeStamp);
				}
			}
			else
			{
				ULS.SendTraceTag(1698259819u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronizeSite skips timestamp updating because of no updates");
			}
		}
		result.Status = SyndicationStatus.Succeeded;
		ULS.SendTraceTag(1698259820u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "ContentTypeSynchronizeSite ends for: {0}", site.Url);
	}

	private void HandleStatus(SPSite site, Guid rawPartitionId, MetadataWebServiceApplicationProxy proxy, SyndicationResult result, ref SiteStatus siteStatus)
	{
		if (result.MessageList.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(1698259822u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Content type syndication status handling starts.");
		if (siteStatus == SiteStatus.None)
		{
			siteStatus = CheckSite(site);
		}
		if (siteStatus != SiteStatus.ShouldIgnore)
		{
			foreach (SyndicationMessage message in result.MessageList)
			{
				HandleMessage(site, rawPartitionId, proxy, message);
			}
		}
		ULS.SendTraceTag(1698259823u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Content type syndication status handling ends");
	}

	private void HandleMessage(SPSite site, Guid rawPartitionId, MetadataWebServiceApplicationProxy proxy, SyndicationMessage message)
	{
		string text = message.ObjectName;
		if (string.IsNullOrEmpty(text))
		{
			text = message.PackageId;
		}
		SyndicationStatus status = message.Status;
		if (status != SyndicationStatus.Succeeded)
		{
			LogLocalMessage(site.RootWeb, proxy, text, status, message.ErrorMessage);
			try
			{
				if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null && proxyDataManager.GetIsSyndicationErrorReportEnabled(proxy, rawPartitionId))
				{
					proxy.UploadStatus(rawPartitionId, site.Url, text, status, message.ErrorMessage);
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1698259826u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to access the service application. {0}", ex.ToString());
				return;
			}
		}
		ULS.SendTraceTag(1698259827u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skip status reporting because synchronization succeeded");
	}

	private void LogLocalMessage(SPWeb rootWeb, MetadataWebServiceApplicationProxy proxy, string objectName, SyndicationStatus status, string message)
	{
		LogLocalMessage(rootWeb, ((SPPersistedObject)(object)proxy == (SPPersistedObject)null) ? null : ((SPPersistedObject)proxy).Name, objectName, status, message);
	}

	private void LogLocalMessage(SPWeb rootWeb, string proxyName, string objectName, SyndicationStatus status, string message)
	{
		ULS.SendTraceTag(1698259828u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Adding an error message to the local log on the subscriber site: {0}, {1}, {2}", rootWeb.Url, objectName, status.ToString());
		SPList localLogList = GetLocalLogList(rootWeb);
		SPListItem val = localLogList.AddItem();
		if (!string.IsNullOrEmpty(proxyName))
		{
			val[SPBuiltInFieldId.Title] = Resources.GetFormattedString("ErrorForProxy", proxyName);
		}
		val[SyndicationUtility.FieldIdPublishedObjectName] = objectName;
		val[SyndicationUtility.FieldIdFailureStage] = SyndicationUtility.GetReadableStatus(status);
		SyndicationUtility.AssignValueToMessageField(val, message);
		val[SyndicationUtility.FieldIdFailureTime] = DateTime.Now;
		((SPItem)val).Update();
		if (!localLogModified)
		{
			localLogModified = true;
		}
		ULS.SendTraceTag(1698259829u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Added an error message to the local log on the subscriber site");
	}

	private static SPList GetLocalLogList(SPWeb rootWeb)
	{
		SPList logList = SubscriberUtility.GetLogList(rootWeb);
		if (logList == null)
		{
			ULS.SendTraceTag(1698259830u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Cannot find the content type publishing log list on site {0}. Create it.", rootWeb.Url);
			MetadataHubFeatureReceiver.EnsureLogList(rootWeb, isApplicationLog: false);
			logList = SyndicationUtility.GetLogList(rootWeb, isApplicationLog: false);
		}
		return logList;
	}

	private static DateTime GetTimeStamp(SPSite site, Guid termStoreId)
	{
		Dictionary<Guid, string> allTimeStamps = GetAllTimeStamps(site.RootWeb);
		DateTime result = DateTime.MinValue;
		if (allTimeStamps.ContainsKey(termStoreId))
		{
			result = XmlConvert.ToDateTime(allTimeStamps[termStoreId], XmlDateTimeSerializationMode.Utc);
		}
		return result;
	}

	private static void UpdateTimeStamp(SPSite site, Guid termStoreId, DateTime newTimeStamp)
	{
		Dictionary<Guid, string> allTimeStamps = GetAllTimeStamps(site.RootWeb);
		allTimeStamps[termStoreId] = XmlConvert.ToString(newTimeStamp, XmlDateTimeSerializationMode.Utc);
		UpdateAllTimestamp(site.RootWeb, allTimeStamps);
	}

	private static void MarkSiteAsHavingExpirationPolicy(SPSite site)
	{
		((StringDictionary)(object)site.RootWeb.Properties)["dlc_siteHasExpirationPolicy"] = bool.TrueString;
		((StringDictionary)(object)site.RootWeb.Properties)["dlc_siteHasPolicy"] = bool.TrueString;
	}

	internal static Dictionary<Guid, Dictionary<SPContentTypeId, bool>> GetSharedContentTypeIds(SPSite site, TermStoreCollection termStoreCollection)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		_ = site.RootWeb;
		Dictionary<Guid, Dictionary<SPContentTypeId, bool>> dictionary = new Dictionary<Guid, Dictionary<SPContentTypeId, bool>>();
		List<Guid> list = new List<Guid>();
		foreach (TermStore item in termStoreCollection)
		{
			if (!list.Contains(item.Id))
			{
				list.Add(item.Id);
			}
		}
		foreach (SPContentType item2 in (SPBaseCollection)site.RootWeb.ContentTypes)
		{
			SPContentType val = item2;
			SubscriberUtility.GetSharedInfo(val, out var termStoreId, out var previousValue);
			if (termStoreId != Guid.Empty && list.Contains(termStoreId))
			{
				Dictionary<SPContentTypeId, bool> dictionary2 = (dictionary.ContainsKey(termStoreId) ? dictionary[termStoreId] : (dictionary[termStoreId] = new Dictionary<SPContentTypeId, bool>()));
				dictionary2[val.Id] = previousValue;
			}
		}
		return dictionary;
	}

	private static List<PackageInfo> GetPackages(MetadataWebServiceApplicationProxy proxy, Guid rawPartitionId, DateTime oldTimeStamp, DownloadedData downloadedData, SyndicationResult result)
	{
		List<PackageInfo> list = new List<PackageInfo>();
		DateTime dateTime = oldTimeStamp;
		if (downloadedData.Packages != null)
		{
			list = downloadedData.Packages;
		}
		else
		{
			ULS.SendTraceTag(1698259833u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize getting package info");
			string text = null;
			text = null;
			try
			{
				text = proxy.GetUpdateInformation(rawPartitionId, oldTimeStamp, downloadedData.FolderLocation);
			}
			catch (Exception ex)
			{
				text = null;
				ULS.SendTraceTag(1698259834u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to get package information {0}", ex.ToString());
				result.AddMessage(SyndicationMessageType.Error, (ex.InnerException != null) ? ex.InnerException.Message : ex.Message);
			}
			ULS.SendTraceTag(1698260016u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize getting packages");
			if (!string.IsNullOrEmpty(text))
			{
				dateTime = ReadInfoFile(proxy, result, text, list);
				if (dateTime == DateTime.MinValue)
				{
					dateTime = oldTimeStamp;
				}
				ULS.ShipAssertTag(1698260017u, ULSCat.msoulscat_OSRV_Taxonomy, dateTime >= oldTimeStamp);
				foreach (PackageInfo item in list)
				{
					string localFilePath = proxy.DownloadPackage(rawPartitionId, downloadedData.FolderLocation, item.PackageId, item.PackageType);
					item.LocalFilePath = localFilePath;
				}
				ULS.SendTraceTag(1698260018u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize got {0} packages", list.Count);
			}
			else
			{
				ULS.SendTraceTag(1698260019u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "No package information. Skip getting packages.");
			}
			downloadedData.Packages = list;
			downloadedData.NewTimeStamp = dateTime;
			ULS.SendTraceTag(1698260020u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize packages new time stamp {0}", dateTime);
		}
		return list;
	}

	internal static DateTime ReadInfoFile(MetadataWebServiceApplicationProxy proxy, SyndicationResult result, string infoFilePath, List<PackageInfo> packageList)
	{
		DateTime result2 = DateTime.MinValue;
		XmlTextReader xmlTextReader = null;
		try
		{
			xmlTextReader = new XmlTextReader(infoFilePath);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.Element)
				{
					continue;
				}
				if (xmlTextReader.Name.Equals("P", StringComparison.OrdinalIgnoreCase))
				{
					string text = null;
					string text2 = null;
					string text3 = null;
					try
					{
						text = xmlTextReader.GetAttribute("PId");
						text2 = xmlTextReader.GetAttribute("PType");
						text3 = xmlTextReader.GetAttribute("PP");
						result.PackageId = text;
						Guid packageType = new Guid(text2);
						bool isPublished = XmlConvert.ToBoolean(text3);
						PackageInfo item = new PackageInfo(text, packageType, isPublished);
						packageList.Add(item);
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(1698260023u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Found invalid package information in the info file. Proxy:{0}. PackageId:{1}. Type:{2}. IsPublished:{3}.", ((SPPersistedObject)proxy).Id, text, text2, text3);
						result.AddMessage(SyndicationMessageType.Error, ex.Message);
					}
				}
				else if (xmlTextReader.Name.Equals("T", StringComparison.OrdinalIgnoreCase))
				{
					string text4 = xmlTextReader.ReadInnerXml();
					ULS.SendTraceTag(1698260024u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The new time stamp in the info file is {0}", text4);
					result2 = XmlConvert.ToDateTime(text4, XmlDateTimeSerializationMode.Utc);
				}
			}
			return result2;
		}
		finally
		{
			xmlTextReader?.Close();
		}
	}

	private static Dictionary<Guid, string> GetAllTimeStamps(SPWeb rootWeb)
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		string text = null;
		if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("MetadataTimeStamp"))
		{
			text = ((StringDictionary)(object)rootWeb.Properties)["MetadataTimeStamp"];
		}
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('&');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				string[] array3 = text2.Split('|');
				if (array3.Length == 2)
				{
					string g = array3[0];
					string value = array3[1];
					Guid key = new Guid(g);
					dictionary[key] = value;
				}
				else
				{
					ULS.SendTraceTag(1698260066u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid MetadataTimeStamp");
				}
			}
		}
		return dictionary;
	}

	private static void UpdateAllTimestamp(SPWeb rootWeb, Dictionary<Guid, string> newStamps)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<Guid, string> newStamp in newStamps)
		{
			if (!string.IsNullOrEmpty(newStamp.Value))
			{
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				stringBuilder.Append(newStamp.Key.ToString("N"));
				stringBuilder.Append('|');
				stringBuilder.Append(newStamp.Value);
				if (flag)
				{
					flag = false;
				}
			}
		}
		((StringDictionary)(object)rootWeb.Properties)["MetadataTimeStamp"] = stringBuilder.ToString();
		rootWeb.Properties.Update();
	}

	private static void Audit(SPSite site, MetadataWebServiceApplicationProxy proxy, string packageId, bool isPublishing)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Uri uri = new Uri(site.Url);
		stringBuilder.AppendFormat("<ContentTypeSubscriber Uri=\"{0}\">", uri.AbsoluteUri);
		stringBuilder.AppendFormat("<Proxy>{0}</Proxy>", ((SPPersistedObject)proxy).Name);
		stringBuilder.AppendFormat("<Package Id='{0}' Publishing='{1}' />", packageId, XmlConvert.ToString(isPublishing));
		stringBuilder.Append("</ContentTypeSubscriber>");
		string text = (isPublishing ? Resources.GetString("AuditEventNamePackageImported") : Resources.GetString("AuditEventNameUnpublishContentType"));
		site.Audit.WriteAuditEvent(text, Resources.GetString("AuditEventSourceSubscriber"), stringBuilder.ToString());
	}
}
