using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

[Guid("D7C885BB-6145-4484-88F1-B6268D00F437")]
internal class HubTimerJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const string LastHubUri = "LastContentTypeHubUri";

	private const int NumberOfProgressUpdates = 20;

	public override bool EnableBackup => true;

	public override string DisplayName => Resources.GetString("HubTimerJobTitle");

	public override string Description => Resources.GetString("DescriptionHubTimerJob");

	public HubTimerJobDefinition()
	{
	}

	internal HubTimerJobDefinition(string name, SPService service)
		: base(name, service)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HubTimerJobDefinition.Execute", TaggingUtilities.ReserveTag(7693020u), TaggingUtilities.ReserveTag(7693021u), TaggingUtilities.ReserveTag(7693022u), (SPLogType)0);
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		ULS.SendTraceTag(947482933u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Metadata Hub timer job starts.");
		Dictionary<Uri, List<MetadataWebServiceApplicationProxy>> dictionary = new Dictionary<Uri, List<MetadataWebServiceApplicationProxy>>();
		foreach (MetadataWebServiceApplicationProxy proxy in MetadataWebServiceApplicationProxy.GetProxies())
		{
			if ((int)((SPPersistedObject)proxy).Status != 0)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7693023u), string.Format(CultureInfo.InvariantCulture, "Skipped proxy {0} because it is not online", new object[1] { ((SPPersistedObject)proxy).Id.ToString() }));
				continue;
			}
			try
			{
				if (!proxy.GetIsServiceApplicationPartitioned())
				{
					PopulateMap(proxy, null, dictionary);
					continue;
				}
				foreach (SPSiteSubscription item in (SPBaseCollection)SPFarm.Local.SiteSubscriptions)
				{
					SPSiteSubscription siteSubscription = item;
					PopulateMap(proxy, siteSubscription, dictionary);
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7693024u), string.Format(CultureInfo.InvariantCulture, "Proxy {0} throws an exception: {1}", new object[2]
				{
					((SPPersistedObject)proxy).Name,
					ex.ToString()
				}));
			}
		}
		string text = jobState["LastContentTypeHubUri"] as string;
		SortedList<string, Uri> sortedList = new SortedList<string, Uri>();
		foreach (Uri key in dictionary.Keys)
		{
			sortedList.Add(key.ToString(), key);
		}
		int num = dictionary.Keys.Count / 20;
		if (num == 0)
		{
			num = 1;
		}
		bool flag = !string.IsNullOrEmpty(text);
		int num2 = 0;
		foreach (KeyValuePair<string, Uri> item2 in sortedList)
		{
			if (jobState.ShouldStop)
			{
				return;
			}
			if (!flag || sortedList.Comparer.Compare(item2.Key, text) > 0)
			{
				ProcessHubSite(item2.Value, dictionary[item2.Value]);
				jobState["LastContentTypeHubUri"] = item2.Key;
			}
			num2 = checked(num2 + 1);
			if (num2 % num == 0)
			{
				float num3 = (float)num2 / (float)dictionary.Keys.Count * 100f;
				((SPJobDefinition)this).UpdateProgress(checked((int)num3));
			}
		}
		if (num2 % num != 0)
		{
			((SPJobDefinition)this).UpdateProgress(100);
		}
		ULS.SendTraceTag(947482934u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Metadata Hub timer job ends.");
		sPReliabilityMonitor.Success();
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		CommonUtilities.ConfirmNotNull(info, "info");
		MetadataWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<MetadataWebService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)3, Resources.GetString("ErrorMetadataServiceNotInstalled"));
		}
		else
		{
			SPJobDefinition val = null;
			foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)value).JobDefinitions)
			{
				if (((SPPersistedObject)item).Name.Equals(((SPPersistedObject)this).Name))
				{
					val = item;
					break;
				}
			}
			try
			{
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, Resources.GetString("RestoreJobDefinitionUpdatingLiveObject"));
					val.Schedule = ((SPJobDefinition)this).Schedule;
					val.IsDisabled = ((SPJobDefinition)this).IsDisabled;
					val.Retry = ((SPJobDefinition)this).Retry;
					((SPPersistedObject)val).Update();
				}
				else
				{
					((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, Resources.GetString("RestoreJobDefinitionUpdatingRestoredObject"));
					info.ChangePersistedObjectParentId(((SPPersistedObject)value).Id);
					((SPPersistedObject)this).Update(true);
				}
			}
			catch (Exception ex)
			{
				((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)3, ex.Message);
				ULS.SendTraceTag(1701262441u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hub timer job restore failed: {0}", ex.StackTrace);
			}
		}
		((SPBackupRestoreInformation)info).CurrentProgress = 100;
		return true;
	}

	private static void PopulateMap(MetadataWebServiceApplicationProxy proxy, SPSiteSubscription siteSubscription, Dictionary<Uri, List<MetadataWebServiceApplicationProxy>> map)
	{
		Uri uri = null;
		Guid rawPartitionId = proxy.GetRawPartitionId(siteSubscription);
		uri = proxy.GetContentTypeSyndicationHub(rawPartitionId);
		if (uri != null)
		{
			List<MetadataWebServiceApplicationProxy> list = null;
			list = (map.ContainsKey(uri) ? map[uri] : (map[uri] = new List<MetadataWebServiceApplicationProxy>()));
			if (!list.Contains(proxy))
			{
				list.Add(proxy);
			}
		}
	}

	private static void ProcessHubSite(Uri hubSiteUrl, List<MetadataWebServiceApplicationProxy> proxyList)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0038: Expected O, but got Unknown
		SPSite val = null;
		string text = hubSiteUrl.ToString();
		ULS.SendTraceTag(1630562104u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Processing hub site {0}", text);
		try
		{
			SPSite val2 = new SPSite(text);
			val = val2;
			SPSite val3 = val2;
			try
			{
				if (val.Features[FeatureIds.MetadataHub] == null)
				{
					ULS.SendTraceTag(947482936u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The site {0} does not have hub feature enabled. Skip it.", text);
				}
				else
				{
					TaxonomySession session = new TaxonomySession(val);
					SPWeb rootWeb = val.RootWeb;
					SPChangeToken previousChangeToken = GetPreviousChangeToken(rootWeb);
					SPChangeToken currentChangeToken = rootWeb.CurrentChangeToken;
					if (previousChangeToken != currentChangeToken && currentChangeToken != (SPChangeToken)null)
					{
						ProcessChanges(rootWeb, previousChangeToken, currentChangeToken);
						((StringDictionary)(object)rootWeb.Properties)["MetadataHubPreviousToken"] = ((object)currentChangeToken).ToString();
						rootWeb.Properties.Update();
					}
					else if (previousChangeToken == currentChangeToken)
					{
						ULS.SendTraceTag(1127454u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Skip processing changes on the hub site {0} because of same token.", text);
					}
					else if (currentChangeToken == (SPChangeToken)null)
					{
						ULS.SendTraceTag(1127455u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Skip processing changes on the hub site {0} because of CurrentChangeToken is null.", text);
					}
					SynchronizeLog(session, rootWeb, proxyList);
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UpgradeContentTypeHubs))
				{
					UpgradeHubIfOnly14ModeSite(val);
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947482981u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to process hub site {0}: {1}", text, ex.Message);
		}
		ULS.SendTraceTag(1630562105u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Processed hub site {0}", text);
	}

	private static SPChangeToken GetPreviousChangeToken(SPWeb rootWeb)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		string text = null;
		SPChangeToken result = null;
		string url = rootWeb.Url;
		if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("MetadataHubPreviousToken"))
		{
			text = ((StringDictionary)(object)rootWeb.Properties)["MetadataHubPreviousToken"];
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					result = new SPChangeToken(text);
				}
			}
			catch (ArgumentException)
			{
				result = null;
				ULS.SendTraceTag(947482937u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The previous change token {0} on the hub site '{1}' is invalid. No changes will be processed", text, url);
			}
			catch (FormatException)
			{
				result = null;
				ULS.SendTraceTag(947482977u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The previous change token {0} on the hub site '{1}' is invalid. No changes will be processed", text, url);
			}
			catch (OverflowException)
			{
				result = null;
				ULS.SendTraceTag(947482978u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The previous change token {0} on the hub site '{1}' is invalid. No changes will be processed", text, url);
			}
			catch (InvalidOperationException)
			{
				result = null;
				ULS.SendTraceTag(947482979u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "The previous change token {0} on the hub site '{1}' is invalid. No changes will be processed", text, url);
			}
		}
		return result;
	}

	private static int ProcessChanges(SPWeb rootWeb, SPChangeToken previousToken, SPChangeToken currentToken)
	{
		if (previousToken == (SPChangeToken)null)
		{
			ULS.SendTraceTag(947482980u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Change token is missing");
		}
		SPChangeCollection changes = GetChanges(rootWeb, previousToken, currentToken);
		if (changes == null)
		{
			changes = GetChanges(rootWeb, null, currentToken);
		}
		int num = 0;
		if (changes != null)
		{
			num = ((SPBaseCollection)changes).Count;
			if (num > 0)
			{
				ProcessChangeCollection(rootWeb, changes);
			}
		}
		else
		{
			ULS.SendTraceTag(1127457u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Cannot get changes from the hub site {0}", rootWeb.Url);
		}
		return num;
	}

	private static SPChangeCollection GetChanges(SPWeb rootWeb, SPChangeToken startToken, SPChangeToken endToken)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0031: Expected O, but got Unknown
		SPChangeCollection val = null;
		SPChangeQuery val2 = new SPChangeQuery(false, false);
		val2.ChangeTokenStart = startToken;
		val2.ChangeTokenEnd = endToken;
		val2.Delete = true;
		val2.ContentType = true;
		try
		{
			return rootWeb.GetChanges(val2);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1127458u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, ((Exception)(object)ex2).Message);
			return null;
		}
	}

	private static void ProcessChangeCollection(SPWeb rootWeb, SPChangeCollection changes)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (changes == null || ((SPBaseCollection)changes).Count == 0)
		{
			return;
		}
		HubSharedContentTypeManager hubSharedContentTypeManager = new HubSharedContentTypeManager(rootWeb);
		foreach (SPChange item in (SPBaseCollection)changes)
		{
			SPChange val = item;
			SPChangeContentType val2 = (SPChangeContentType)(object)((val is SPChangeContentType) ? val : null);
			if (val2 != null)
			{
				hubSharedContentTypeManager.ProcessContentTypeChange(val2);
			}
		}
	}

	private static void SynchronizeLog(TaxonomySession session, SPWeb rootWeb, List<MetadataWebServiceApplicationProxy> proxyList)
	{
		List<Guid> list = new List<Guid>();
		DateTime dateTime = DateTime.MinValue;
		foreach (MetadataWebServiceApplicationProxy proxy in proxyList)
		{
			TermStore termStore = session.GetTermStore(proxy);
			if (termStore == null)
			{
				ULS.SendTraceTag(1647406962u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Metadata web service application proxy {0} is not in a working state. Skip it.", ((SPPersistedObject)proxy).Name);
				AddLogItem(rootWeb, ((SPPersistedObject)proxy).Name, Guid.Empty, string.Empty, string.Empty, string.Empty, null, SyndicationUtility.GetReadableStatus(SyndicationStatus.LogSynchronizing), Resources.GetString("ErrorTermStoreNotFound"), DateTime.Now.ToLocalTime());
				continue;
			}
			Guid id = termStore.Id;
			string serviceApplicationName = id.ToString();
			if (list.Contains(id))
			{
				continue;
			}
			try
			{
				if (!rootWeb.Site.WebApplication.ServiceApplicationProxyGroup.Contains((SPServiceApplicationProxy)(object)proxy))
				{
					ULS.SendTraceTag(1630562147u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skip log synchronization from proxy {0} for web {1} because they are not associated", ((SPPersistedObject)proxy).Id.ToString(), rootWeb.Url);
					continue;
				}
				list.Add(id);
				serviceApplicationName = proxy.ServiceApplicationName;
				Guid rawPartitionId = proxy.GetRawPartitionId(rootWeb.Site);
				using (Stream input = proxy.GetApplicationLog(rawPartitionId))
				{
					XmlTextReader xmlTextReader = new XmlTextReader(input);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					using XmlDataReader reader = new XmlDataReader(xmlTextReader);
					dateTime = ProcessLog(rootWeb, reader, proxy, id, serviceApplicationName);
				}
				if (dateTime > DateTime.MinValue)
				{
					proxy.ClearApplicationLog(rawPartitionId, dateTime);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667773817u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hub log synchronization failed for proxy {0}. {1}", ((SPPersistedObject)proxy).Name, ex.ToString());
				AddLogItem(rootWeb, ((SPPersistedObject)proxy).Name, id, serviceApplicationName, string.Empty, string.Empty, null, SyndicationUtility.GetReadableStatus(SyndicationStatus.LogSynchronizing), ex.Message, DateTime.Now.ToLocalTime());
			}
		}
		TrimLog(rootWeb);
	}

	private static DateTime ProcessLog(SPWeb rootWeb, XmlDataReader reader, MetadataWebServiceApplicationProxy proxy, Guid storeId, string serviceApplicationName)
	{
		DateTime dateTime = DateTime.MinValue;
		while (reader.Read())
		{
			if (reader.LocalName.Equals("AL", StringComparison.OrdinalIgnoreCase))
			{
				string objectName = null;
				string siteUrl = reader.GetString("a63");
				if (!reader.IsNull("a64"))
				{
					objectName = reader.GetString("a64");
				}
				string stage = reader.GetString("a65");
				string message = reader.GetString("a66");
				DateTime dateTime2 = reader.GetDateTime("a7");
				if (dateTime2 > dateTime)
				{
					dateTime = dateTime2;
				}
				AddLogItem(rootWeb, ((SPPersistedObject)proxy).Name, storeId, serviceApplicationName, siteUrl, objectName, stage, null, message, dateTime2.ToLocalTime());
			}
		}
		return dateTime;
	}

	internal static void AddLogItem(SPWeb rootWeb, string proxyName, Guid storeId, string serviceApplicationName, string siteUrl, string objectName, string stage, string stageMessage, string message, DateTime createdTime)
	{
		SPList logList = HubConstants.GetLogList(rootWeb);
		SPListItem val = logList.AddItem();
		if (!string.IsNullOrEmpty(proxyName))
		{
			val[SPBuiltInFieldId.Title] = Resources.GetFormattedString("ErrorForProxy", proxyName);
		}
		val[HubConstants.FieldIdStoreId] = storeId.ToString();
		val[HubConstants.FieldIdStoreName] = serviceApplicationName;
		val[HubConstants.FieldIdSubscriberSiteUrl] = siteUrl;
		val[SyndicationUtility.FieldIdPublishedObjectName] = objectName;
		if (stageMessage == null)
		{
			try
			{
				SyndicationStatus status = (SyndicationStatus)Enum.Parse(typeof(SyndicationStatus), stage, ignoreCase: true);
				stageMessage = SyndicationUtility.GetReadableStatus(status);
			}
			catch (ArgumentException)
			{
				stageMessage = stage;
			}
		}
		val[SyndicationUtility.FieldIdFailureStage] = stageMessage;
		SyndicationUtility.AssignValueToMessageField(val, message);
		val[SyndicationUtility.FieldIdFailureTime] = createdTime;
		((SPItem)val).Update();
	}

	private static void TrimLog(SPWeb rootWeb)
	{
		SPList logList = HubConstants.GetLogList(rootWeb);
		if (logList == null)
		{
			ULS.SendTraceTag(1630562148u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Application log list is missing from hub site {0}", rootWeb.Url);
		}
		else
		{
			SyndicationUtility.TrimLogList(logList);
		}
	}

	private static void UpgradeHubIfOnly14ModeSite(SPSite hubSite)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (hubSite.CompatibilityLevel != 14)
		{
			return;
		}
		SPSiteSubscription siteSubscription = hubSite.SiteSubscription;
		SPSiteSubscriptionSiteCollection sites = siteSubscription.Sites;
		int num = 0;
		foreach (SPSite item in (SPBaseCollection)sites)
		{
			SPSite val = item;
			if (val.CompatibilityLevel == 14)
			{
				num = checked(num + 1);
				ULS.SendTraceTag(6676820u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Found 14-mode site {0}", val.ID);
			}
			if (num > 1)
			{
				break;
			}
		}
		if (num == 1)
		{
			ULS.SendTraceTag(6676821u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Content Type Hub {0} is the only 14-mode site. Triggering upgrade", hubSite.Url);
			try
			{
				hubSite.QueueForNightlyVersionUpgrade(false);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6676822u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Error while upgrading content type hub");
			}
		}
	}
}
