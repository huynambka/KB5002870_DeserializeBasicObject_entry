using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.Services.Admin;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Utils.Azure.ConfigSystem;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.Feeding;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class ContentProcessingTopologyHandler : CeresTopologyHandler
{
	private static readonly object mutex = new object();

	private static DateTime? fmLastAttempt;

	private static DateTime? fmLastPopulateAttempt;

	private static int failedContentPushSettings = 0;

	public ContentProcessingTopologyHandler(SearchTopologyManager manager, SearchTopology topology)
		: base(manager, typeof(ContentProcessingComponent), topology)
	{
	}

	private static string GetContentDistributorProperty(SearchServiceApplication searchServiceApplication)
	{
		string result = null;
		try
		{
			result = searchServiceApplication.SearchApi.GetConnectorProperty("ContentDistributor");
		}
		catch (KeyNotFoundException)
		{
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(919579u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unknown exception {0} while trying to read connector property ContentDistributor.\n{1}", ex2, ex2.StackTrace);
		}
		return result;
	}

	public override void ActivateTopology(SearchTopology topology)
	{
		try
		{
			if (topology.ConstellationType == ConstellationTypes.Index)
			{
				ULS.SendTraceTag(18133254u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping ContentProcessing/ContentSubmissionServices/content setting for Index Constellation [{0}]", topology.ConstellationName);
				return;
			}
			string contentDistributorProperty = GetContentDistributorProperty(Manager.SearchApplication);
			IOrderedEnumerable<ContentProcessingComponent> orderedEnumerable = from x in topology.Components.OfType<ContentProcessingComponent>()
				orderby x.Name
				select x;
			string text = string.Empty;
			foreach (ContentProcessingComponent item in orderedEnumerable)
			{
				NodeInfo nodeInformation = GetNodeInformation(item, topology);
				string text2 = $"net.tcp://{nodeInformation.Host}/{Manager.SystemName}/{nodeInformation.Name}/ContentSubmissionServices/content";
				text = ((!string.IsNullOrEmpty(text)) ? (text + "," + text2) : text2);
			}
			if (!string.Equals(text, contentDistributorProperty, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(919580u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating ContentDistributor setting for application {0} from '{1}' to '{2}'. Constellation [{3}]", ((SPPersistedObject)Manager.SearchApplication).DisplayName, contentDistributorProperty, text, topology.ConstellationName);
				Manager.SearchApplication.SearchApi.SetConnectorProperty("ContentDistributor", text);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(919581u, ULSCat.msoulscat_SEARCH_Admin, ex, "failed to set default ContentDistributor for application {0}. Constellation [{1}]", ((SPPersistedObject)Manager.SearchApplication).DisplayName, topology.ConstellationName);
		}
	}

	public override void RedistributeData(SearchTopology previousTopology, SearchTopology newTopology)
	{
		lock (mutex)
		{
			PopulateFeedingStorageWithTenants(newTopology);
			DoFeedingManagerIteration();
		}
		IContentProcessingComponent contentPushSetting = GetContentPushSetting(Manager.SearchApplication);
		if (contentPushSetting != null)
		{
			SystemClient systemClient = newTopology.GetSystemClient();
			try
			{
				UpdateContentPushSetting((AbstractSystemClient)(object)systemClient, contentPushSetting, newTopology);
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
		}
	}

	private static IContentProcessingComponent GetContentPushSetting(SearchServiceApplication searchServiceApplication)
	{
		try
		{
			ContentPushSettings contentPushSettings = new ContentPushSettings();
			int num = searchServiceApplication.IsPaused();
			contentPushSettings.EndPointAddress = searchServiceApplication.ScsEndpoint;
			if (contentPushSettings.EndPointAddress == null)
			{
				return null;
			}
			contentPushSettings.ContentFarmId = searchServiceApplication.ScsContentFarmId;
			if (contentPushSettings.ContentFarmId == null)
			{
				return null;
			}
			contentPushSettings.FarmId = searchServiceApplication.ScsFarmId;
			if (contentPushSettings.FarmId == null)
			{
				return null;
			}
			int scsFlows = searchServiceApplication.ScsFlows;
			if (scsFlows <= 0)
			{
				return null;
			}
			contentPushSettings.NumberOfFlows = scsFlows.ToString(CultureInfo.InvariantCulture);
			contentPushSettings.ProfileFlows = true;
			string scsProfileFlows = searchServiceApplication.ScsProfileFlows;
			if (!string.IsNullOrEmpty(scsProfileFlows))
			{
				if (bool.TryParse(scsProfileFlows, out var result))
				{
					contentPushSettings.ProfileFlows = result;
				}
				else
				{
					ULS.SendTraceTag(18952576u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Value {0} is not valid a value for {1} property. Flow profiling will remain enabled.", scsProfileFlows, "SearchContentService_ProfileFlows");
				}
			}
			int scsGetWorkThreads = searchServiceApplication.ScsGetWorkThreads;
			if (scsGetWorkThreads > 0)
			{
				contentPushSettings.NumberOfGetWorkThreads = scsGetWorkThreads.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				contentPushSettings.NumberOfGetWorkThreads = contentPushSettings.NumberOfFlows;
			}
			int scsSendUpdateThreads = searchServiceApplication.ScsSendUpdateThreads;
			if (scsSendUpdateThreads > 0)
			{
				contentPushSettings.NumberOfSendUpdateThreads = scsSendUpdateThreads.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				contentPushSettings.NumberOfSendUpdateThreads = contentPushSettings.NumberOfGetWorkThreads;
			}
			contentPushSettings.ServiceTenant = searchServiceApplication.ScsServiceTenant;
			contentPushSettings.FrontendServiceTenant = searchServiceApplication.SPOServiceTenantID;
			contentPushSettings.TestId = searchServiceApplication.ScsTestId;
			contentPushSettings.SsaPaused = (num & 0x7C0) > 0;
			contentPushSettings.Owner = SearchContentServiceClientHelper.GetFarmOwnerIdentity();
			if (Flighting.IsFeatureEnabled("OfficeGraphDisableAzureBrokerWithConfig"))
			{
				int num2 = searchServiceApplication.ActiveTopology.GetComponents().Count((ISearchComponent node) => node.Name.Contains("ContentProcessingComponent"));
				IConfigSystemClient val = ConfigSystemClientFactory.CreateConfigSystemClient(SearchContentServiceClientHelper.GetCredentials(null, contentPushSettings.ServiceTenant), searchServiceApplication.GetAzureApiConfiguration(), "CeresAdmin", "ContentProcessingTopologyHandler");
				bool flag = Convert.ToBoolean(val.GetOrFallbackConfigSetting("spools.ContentPushOnOfficeGraphNodes", "false", 10));
				int num3 = Convert.ToInt32(val.GetOrFallbackConfigSetting("spools.MaxNumberOfNodes", "6", 10));
				if (flag)
				{
					contentPushSettings.NumberOfNodesWithContentPush = -1;
				}
				else
				{
					contentPushSettings.NumberOfNodesWithContentPush = Math.Max(0, num2 - num3);
				}
				contentPushSettings.MigrationBrokerInScs = Convert.ToBoolean(val.GetOrFallbackConfigSetting("config.MigrationBroker.Enabled", "false", 10));
				ULS.SendTraceTag(24381573u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetContentPushSetting: Number of nodes with content push is {0}. FCPs: {1}, maxSpoolsNodes: {2}, officeGraphOnContentPushNodes: {3}", contentPushSettings.NumberOfNodesWithContentPush, num2, num3, flag);
			}
			else
			{
				contentPushSettings.NumberOfNodesWithContentPush = -1;
				contentPushSettings.MigrationBrokerInScs = false;
			}
			return contentPushSettings;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21848897u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Exception raised when reading SCS properties: {0}. Will not apply any config updates of Azure Broker.", ex);
			return null;
		}
	}

	private void UpdateContentPushSetting(AbstractSystemClient systemManager, IContentProcessingComponent comp, ISearchTopology topology)
	{
		try
		{
			IContentEngineAdminAgent managementAgentClient = systemManager.GetManagementAgentClient<IContentEngineAdminAgent>(systemManager.NodeName, "ContentTransformation/ContentEngine");
			bool flag = failedContentPushSettings > 0 && !KillSwitch.IsActivated(new Guid("44c1b9b6-5782-4506-8109-4edbf9a34750"), "9/29/2017", "RetryContentPushSettingsOnFailure");
			if (managementAgentClient.UpdatePushServiceSettings(comp.EndPointAddress, comp.ServiceTenant, comp.FrontendServiceTenant, comp.ContentFarmId, comp.FarmId, comp.NumberOfFlows, comp.ProfileFlows, comp.NumberOfGetWorkThreads, comp.NumberOfSendUpdateThreads, comp.TestId, comp.SsaPaused, comp.Owner, comp.NumberOfNodesWithContentPush, comp.MigrationBrokerInScs) || flag)
			{
				ULS.SendTraceTag(6919299u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating service ContentPushSettings for {0}. EndPoint = {1}, constellation {2}", ((SPPersistedObject)Manager.SearchApplication).DisplayName, comp.EndPointAddress, topology.ConstellationName);
				((INodeOperationsManagementAgent)managementAgentClient).PushConfiguration();
				ActivateUpdates(topology);
				failedContentPushSettings = 0;
			}
		}
		catch (Exception ex)
		{
			failedContentPushSettings++;
			ULS.SendExceptionTag(6919300u, ULSCat.msoulscat_SEARCH_Admin, ex, "Failed to update ContentPush service settings for {0}. Attempt [{1}]", ((SPPersistedObject)Manager.SearchApplication).DisplayName, failedContentPushSettings);
			if (failedContentPushSettings > 60)
			{
				ULS.SendTraceTag(24986377u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Updating service ContentPushSettings for {0}. EndPoint = {1}, constellation {2} has retried more than 60 times: [{3}]", ((SPPersistedObject)Manager.SearchApplication).DisplayName, comp.EndPointAddress, topology.ConstellationName, failedContentPushSettings);
			}
		}
	}

	private void DoFeedingManagerIteration()
	{
		try
		{
			int value = 1000000;
			int value2 = 0;
			GetFeedingProperty("RecrawlTenantTimeInterval", ref value2);
			if (value2 == 0)
			{
				ULS.SendTraceTag(5252702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "[Feeding manager] Feature is turned off");
				return;
			}
			GetFeedingProperty("RecrawlTenantCapacity", ref value);
			DateTime utcNow = DateTime.UtcNow;
			if (fmLastAttempt.HasValue && (utcNow - fmLastAttempt.Value).TotalMinutes < (double)value2)
			{
				ULS.SendTraceTag(5022873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "[Feeding manager] Feeding manager already run within last {0} mins hence, won’t be run now. Last run attempt is at: {1}.", value2, fmLastAttempt);
				return;
			}
			FeedingManager feedingManager = new FeedingManager();
			SearchAdminFeedingStorage storage = new SearchAdminFeedingStorage(new FailoverSqlSession(Manager.SearchApplication.SearchAdminDatabase.SqlSession));
			SharePointRecrawlProvider spRecrawlProvider = new SharePointRecrawlProvider(Manager.SearchApplication);
			CrawlerFeedingProvider provider = new CrawlerFeedingProvider(spRecrawlProvider);
			feedingManager.FeedingManagerCapacity = value;
			feedingManager.SetStorage(storage);
			feedingManager.AddProvider(provider);
			feedingManager.DoIteration();
			fmLastAttempt = utcNow;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(5022874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[Feeding manager] Exception with the current iteration of the feeding manager. {0}. \n{1}", ex3, ex3.StackTrace);
		}
	}

	private void PopulateFeedingStorageWithTenants(SearchTopology topology)
	{
		int value = 0;
		GetFeedingProperty("PopulateTimeInterval", ref value);
		if (value == 0)
		{
			ULS.SendTraceTag(5252703u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "[Tenant data] Feature is turned off");
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (fmLastPopulateAttempt.HasValue && (utcNow - fmLastPopulateAttempt.Value).TotalHours < (double)value)
		{
			ULS.SendTraceTag(5022875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "[Tenant data] populate tenants already run within last {0} hours hence, won’t be run now. Last run attempt is at: {1}.", value, fmLastPopulateAttempt);
			return;
		}
		IndexControllerManagementAgentWrapper indexControllerManagementAgentWrapper = new IndexControllerManagementAgentWrapper(topology, Manager);
		try
		{
			IList<TenantSize> allTenantsSize = indexControllerManagementAgentWrapper.GetAllTenantsSize();
			ULS.SendTraceTag(5022876u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[Tenant data] Number of tenants found: {0}", allTenantsSize.Count);
			SearchAdminFeedingStorage searchAdminFeedingStorage = new SearchAdminFeedingStorage(new FailoverSqlSession(Manager.SearchApplication.SearchAdminDatabase.SqlSession));
			int num = 0;
			foreach (TenantSize item in allTenantsSize)
			{
				try
				{
					if (searchAdminFeedingStorage.Exist(item.TenantId))
					{
						searchAdminFeedingStorage.UpdateSize(item.TenantId, (int)item.Size);
					}
					else
					{
						searchAdminFeedingStorage.Save(item.TenantId, (int)item.Size);
					}
					ULS.SendTraceTag(5022877u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "[Tenant data] Tenant Id: {0}, size: {1} modified/added to the feeding storage", item.TenantId, item.Size);
					num++;
				}
				catch (ThreadAbortException)
				{
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(5022878u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[Tenant data] Tenant Id: {0}, size: {1} error adding to the storage. {2}, {3}", item.TenantId, item.Size, ex3.Message, ex3.StackTrace);
				}
			}
			ULS.SendTraceTag(5022879u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[Tenant data] Tenants saved or modified: {0}", num);
			searchAdminFeedingStorage.DeleteUnusedTenants(utcNow);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(5022880u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[Tenant data] Error: {0}. {1}", ex6.Message, ex6.StackTrace);
		}
		fmLastPopulateAttempt = utcNow;
	}

	private void GetFeedingProperty(string name, ref int value)
	{
		try
		{
			object property = Manager.SearchApplication.GetProperty(name);
			if (property != null)
			{
				value = (int)property;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5022881u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "[Feeding manager] Exception with the current iteration of the feeding manager. {0}. \n{1}", ex, ex.StackTrace);
		}
	}

	public static List<Uri> GetCtsAddresses(SearchServiceApplication searchApplication)
	{
		string contentDistributorProperty = GetContentDistributorProperty(searchApplication);
		if (string.IsNullOrEmpty(contentDistributorProperty))
		{
			return new List<Uri>();
		}
		string[] array = contentDistributorProperty.Split(',');
		List<Uri> list = new List<Uri>(array.Length);
		list.AddRange(array.Select((string ctsNode) => new Uri(ctsNode)));
		return list;
	}
}
