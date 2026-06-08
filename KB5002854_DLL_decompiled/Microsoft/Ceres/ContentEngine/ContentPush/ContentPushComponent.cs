using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.ContentEngine.ContentPush.MetaDataRequests;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.IdMapping;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Queue;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Status;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.ContentEngine.ContentPush;

public class ContentPushComponent : AbstractContainerConfigurable
{
	private class Mutex
	{
	}

	private const string ContentPushFlowName = "Microsoft.ContentPushFlow";

	private const int DefaultNumberOfFlows = 8;

	private const string AzureBrokerFlow = "Microsoft.ContentPushHybridFlow";

	private readonly Mutex injectionMutex = new Mutex();

	private readonly ILogFront logger;

	private readonly Guid contentPushComponentGuid = Guid.NewGuid();

	private static readonly string ComponentName = typeof(ContentPushComponent).FullName;

	private readonly ContentPushService pushService;

	private readonly ContentPushManager pushManager;

	private readonly IdMappingService idMappingService;

	private readonly ScsManagementService scsManagementService;

	private readonly List<IDocumentMetaDataFetcher> documentMetaDataFetchers = new List<IDocumentMetaDataFetcher>();

	private INodeLocal nodeLocal;

	private IContentIntegrationEngine cie;

	private IMappingStorage idStorage;

	private IStatusStorage<Status> statusStorage;

	private IQueueStorage<ProcessingDocument> queueStorage;

	private IAzureBackendApiConfiguration config;

	private AzureBrokerService azureBroker;

	private IAzureCredentialsService credentialsService;

	private MetaDataRequestHandler metaDataRequestHandler;

	public override Type ConfigurationType => typeof(IAzureBackendApiConfiguration);

	[Exposed(External = true)]
	public IIdMappingService IdMappingService => (IIdMappingService)(object)idMappingService;

	[Exposed(External = true)]
	public IContentPushService ContentPushService => (IContentPushService)(object)pushService;

	[Exposed(External = false)]
	public IContentPushManager ContentPushManager => (IContentPushManager)(object)pushManager;

	public ContentPushComponent()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		logger = new UlsLogFactory((IClock)null).CreateLogger((LogCategory)2, "Azure Broker");
		idMappingService = new IdMappingService();
		pushManager = new ContentPushManager();
		pushService = new ContentPushService
		{
			PushManager = (IContentPushManager)(object)pushManager
		};
		scsManagementService = new ScsManagementService();
	}

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		config = newConfiguration as IAzureBackendApiConfiguration;
		if (config == null || ((IAzureApiConfiguration)config).EndPointAddress == null)
		{
			ULS.SendTraceTag(6919259u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Config Endpoints is null");
		}
		else
		{
			ULS.SendTraceTag(6919260u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Config - EndPointAddress - {0}, ContentFarmId = {1}, FarmId = {2}, Flows = {3}, ProfileFlows = {4}, GetWorkThreads = {5}, SentUpdateThreads = {6}, TestId = {7}, Owner = {8}", new object[9]
			{
				((IAzureApiConfiguration)config).EndPointAddress,
				((IAzureApiConfiguration)config).ContentFarmId,
				((IAzureApiConfiguration)config).FarmId,
				config.NumberOfFlows,
				config.ProfileFlows,
				config.NumberOfGetWorkThreads,
				config.NumberOfSendUpdateThreads,
				((IAzureApiConfiguration)config).TestId ?? "(null)",
				((IAzureApiConfiguration)config).Owner ?? "(null)"
			});
			if (previousConfiguration is IAzureBackendApiConfiguration azureBackendApiConfiguration && string.Equals(((IAzureApiConfiguration)azureBackendApiConfiguration).EndPointAddress, ((IAzureApiConfiguration)config).EndPointAddress, StringComparison.Ordinal) && string.Equals(((IAzureApiConfiguration)azureBackendApiConfiguration).ContentFarmId, ((IAzureApiConfiguration)config).ContentFarmId, StringComparison.Ordinal) && string.Equals(((IAzureApiConfiguration)azureBackendApiConfiguration).FarmId, ((IAzureApiConfiguration)config).FarmId, StringComparison.Ordinal) && azureBackendApiConfiguration.NumberOfFlows == config.NumberOfFlows && azureBackendApiConfiguration.ProfileFlows == config.ProfileFlows && azureBackendApiConfiguration.NumberOfGetWorkThreads == config.NumberOfGetWorkThreads && azureBackendApiConfiguration.NumberOfSendUpdateThreads == config.NumberOfSendUpdateThreads && string.Equals(((IAzureApiConfiguration)azureBackendApiConfiguration).TestId, ((IAzureApiConfiguration)config).TestId, StringComparison.Ordinal) && azureBackendApiConfiguration.SsaPaused == config.SsaPaused && string.Equals(((IAzureApiConfiguration)azureBackendApiConfiguration).Owner, ((IAzureApiConfiguration)config).Owner, StringComparison.Ordinal) && string.Equals(((IAzureApiConfiguration)azureBackendApiConfiguration).ServiceTenant, ((IAzureApiConfiguration)config).ServiceTenant, StringComparison.Ordinal))
			{
				return;
			}
			scsManagementService.Configuration = (IAzureApiConfiguration)config;
		}
		if (credentialsService != null && nodeLocal != null && cie != null && statusStorage != null && idStorage != null && queueStorage != null)
		{
			InitializeAzureBroker();
		}
	}

	[Injected]
	public void SetNode(INodeLocal node)
	{
		nodeLocal = node;
	}

	[Injected(Internal = true)]
	public void SetAzureCredentialsService(IAzureCredentialsService service)
	{
		credentialsService = service;
		scsManagementService.CredentialsService = service;
	}

	[Injected(Internal = true)]
	public void SetContentIntegrationEngine(IContentIntegrationEngine contentIntegrationEngine)
	{
		cie = contentIntegrationEngine;
	}

	[Injected(Internal = true)]
	public void SetStatusStorage(IStatusStorage<Status> storage)
	{
		statusStorage = storage;
		pushManager.StatusStorage = storage;
	}

	[Injected(Internal = true)]
	public void SetIdStorage(IMappingStorage storage)
	{
		idStorage = storage;
		idMappingService.IdStorage = storage;
		pushManager.IdMappingService = (IIdMappingService)(object)idMappingService;
	}

	[Injected(Internal = true)]
	public void SetQueueStorage(IQueueStorage<ProcessingDocument> storage)
	{
		queueStorage = storage;
		pushManager.ProcessingQueue = storage;
	}

	[Injected(Internal = false, Multiple = true, Retracted = "RemoveMetaDataSource", Optional = true)]
	public void AddDocumentMetaDataSource(IDocumentMetaDataFetcher metaDataFetcher, IServiceProperties properties)
	{
		Guid indexControllerGuid = GetIndexControllerGuid(properties);
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637189u), "AddDocumentMetaDataSource", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\ContentPushComponent.cs", 240)).High("Injected metadata fetcher {0} {1}={2}", new object[3]
		{
			RuntimeHelpers.GetHashCode(metaDataFetcher),
			Constants.IndexControllerGuid,
			indexControllerGuid
		});
		lock (injectionMutex)
		{
			DocumentMetaDataSourceChanged(metaDataFetcher, retract: false);
		}
	}

	public void RemoveMetaDataSource(IDocumentMetaDataFetcher metaDataFetcher, IServiceProperties properties)
	{
		Guid indexControllerGuid = GetIndexControllerGuid(properties);
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(20803717u), "RemoveMetaDataSource", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\ContentPushComponent.cs", 260)).High("Retracted metadata fetcher {0} {1}={2}", new object[3]
		{
			RuntimeHelpers.GetHashCode(metaDataFetcher),
			Constants.IndexControllerGuid,
			indexControllerGuid
		});
		lock (injectionMutex)
		{
			DocumentMetaDataSourceChanged(metaDataFetcher, retract: true);
		}
	}

	private static Guid GetIndexControllerGuid(IServiceProperties properties)
	{
		Guid result = Guid.Empty;
		object value = null;
		if (((IDictionary<string, object>)properties).TryGetValue(Constants.IndexControllerGuid, out value))
		{
			result = (Guid)value;
		}
		return result;
	}

	[Exposed(External = true)]
	public IScsManagement ScsManagementService(IServiceProperties properties)
	{
		((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(24975583u), "ScsManagementService", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\ContentPushComponent.cs", 320)).Medium("Returning ScsManagementService from {0}: {1}", new object[2]
		{
			contentPushComponentGuid,
			RuntimeHelpers.GetHashCode(scsManagementService)
		});
		((IDictionary<string, object>)properties)?.Add(ScsManagementConstants.ContentPushControllerGuid, (object)contentPushComponentGuid);
		return (IScsManagement)(object)scsManagementService;
	}

	public override void Readying()
	{
		InitializeAzureBroker();
	}

	public override void Activating()
	{
		string text = string.Empty;
		bool flag = true;
		if (nodeLocal != null)
		{
			text = (string)nodeLocal.NodeProperties["Managed.SystemManager.ConstellationName"];
			if (!string.IsNullOrEmpty(text) && text.StartsWith("i", StringComparison.InvariantCultureIgnoreCase))
			{
				flag = false;
			}
		}
		else
		{
			ULS.SendTraceTag(19145442u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Unable to retrieve constellation name");
		}
		if (flag)
		{
			try
			{
				cie.RegisterPersistentFlow("Microsoft.ContentPushFlow", 2);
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
				ULS.SendExceptionTag(6050115u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, ex3, "{0} : Hit exception while activating component. Could not register persistent flows with local ContentIntegrationEngine.", new object[1] { ComponentName });
			}
			ULS.SendTraceTag(19145443u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Registered ContentPushFlows on constellation, name = {0}", new object[1] { text });
		}
		else
		{
			ULS.SendTraceTag(19145472u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Skipping registering of ContentPushFlows on constellation, name = {0}", new object[1] { text });
		}
	}

	public override void ShuttingDown()
	{
		ULS.SendTraceTag(4745099u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, ComponentName + " : Shutting down!");
		if (metaDataRequestHandler != null)
		{
			metaDataRequestHandler.Stop();
			metaDataRequestHandler = null;
		}
		if (azureBroker != null)
		{
			azureBroker.Stop();
			azureBroker.WaitIsDone();
			azureBroker = null;
		}
		((AbstractContainerManaged)this).ShuttingDown();
	}

	private void InitializeAzureBroker()
	{
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		//IL_0216: Expected O, but got Unknown
		if (metaDataRequestHandler != null)
		{
			metaDataRequestHandler.Stop();
			metaDataRequestHandler = null;
		}
		if (azureBroker != null)
		{
			azureBroker.Stop();
			azureBroker.WaitIsDone();
			azureBroker = null;
		}
		if (config == null || string.IsNullOrEmpty(((IAzureApiConfiguration)config).EndPointAddress))
		{
			ULS.SendTraceTag(6157889u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker backend configuration is not set, hence the broker will not be enabled");
			return;
		}
		if (config.SsaPaused)
		{
			ULS.SendTraceTag(7340821u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "SSA is paused, not starting Azure Broker.");
			return;
		}
		if (Flighting.IsFeatureEnabled("OfficeGraphDisableAzureBrokerWithConfig") && !config.ShouldRunContentPush)
		{
			ULS.SendTraceTag(24381538u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure broker is disabled in config. Not starting it.");
			return;
		}
		ULS.SendTraceTag(4745098u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker is enabled. Endpoint address: {0}, ContentFarm id: {1}, Farm id: {2}, Flows: {3}, ProfileFlows: {4}, GetWorkThreads: {5}, SendUpdateThreads: {6}, TestId: {7}, Owner: {8}", new object[9]
		{
			((IAzureApiConfiguration)config).EndPointAddress,
			((IAzureApiConfiguration)config).ContentFarmId,
			((IAzureApiConfiguration)config).FarmId,
			config.NumberOfFlows,
			config.ProfileFlows,
			config.NumberOfGetWorkThreads,
			config.NumberOfSendUpdateThreads,
			((IAzureApiConfiguration)config).TestId ?? "(null)",
			((IAzureApiConfiguration)config).Owner ?? "(null)"
		});
		string text = nodeLocal.NodeProperties["Node.Name"].ToString();
		PerformanceCounter performanceCounter = PerformanceCounter.CreateInstance(text, (Category)7);
		string text2 = (string)nodeLocal.NodeProperties["Managed.SystemManager.ConstellationName"];
		AzurePushApiHttpClient client = AzurePushApiHttpClient.CreateAzureBrokerApiHttpClient(AbstractAzureApiHttpClient.CreateDefaultMessageHandler(credentialsService.GetCredentials(((IAzureApiConfiguration)config).ServiceTenant)), config, text, text2);
		metaDataRequestHandler = new MetaDataRequestHandler(client, (IClock)new SystemClock(), (ILogFactory)new UlsLogFactory((IClock)null), ((IAzureApiConfiguration)config).FarmId);
		lock (injectionMutex)
		{
			foreach (IDocumentMetaDataFetcher documentMetaDataFetcher in documentMetaDataFetchers)
			{
				metaDataRequestHandler.UpdateMetaDataFetcher(documentMetaDataFetcher, retract: false);
			}
		}
		IAzureBackendApi backendApi = new AzureBackendApi(metaDataRequestHandler, ((IAzureApiConfiguration)config).FarmId, (string)nodeLocal.NodeProperties["Managed.Node.SearchServiceApplicationName"], performanceCounter);
		int num = ((config.NumberOfFlows > 0) ? config.NumberOfFlows : 8);
		int numGetWorkThreads = ((config.NumberOfGetWorkThreads > 0) ? config.NumberOfGetWorkThreads : num);
		int numSendUpdateThreads = ((config.NumberOfSendUpdateThreads > 0) ? config.NumberOfSendUpdateThreads : num);
		string farmId = ((IAzureApiConfiguration)config).FarmId;
		string constellationId = text2;
		AzureBrokerConfiguration configuration = new AzureBrokerConfiguration(backendApi, ((IAzureApiConfiguration)config).ContentFarmId, farmId, constellationId, AzureBrokerConfiguration.CreateDefaultEvaluationConfig(), cie, "Microsoft.ContentPushHybridFlow", num, 1500, numGetWorkThreads, numSendUpdateThreads, 100, 300, startTimer: true, config.ProfileFlows);
		azureBroker = new AzureBrokerService((IThreadManager)(object)((AbstractContainerManaged)this).Manager, configuration, text);
		metaDataRequestHandler.Start(new TaskSchedulerImpl(azureBroker.GetTaskScheduler()));
	}

	private void DocumentMetaDataSourceChanged(IDocumentMetaDataFetcher fetcher, bool retract)
	{
		if (retract)
		{
			if (documentMetaDataFetchers.Remove(fetcher))
			{
				((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637190u), "DocumentMetaDataSourceChanged", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\ContentPushComponent.cs", 535)).High("Retracted metadata fetcher: {0}", new object[1] { RuntimeHelpers.GetHashCode(fetcher) });
			}
			else
			{
				((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(7637191u), "DocumentMetaDataSourceChanged", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\ContentPushComponent.cs", 541)).High("Retract called on already removed metadata fetcher: {0}", new object[1] { RuntimeHelpers.GetHashCode(fetcher) });
			}
		}
		else
		{
			((ILevelMessageLogger)logger.ManualTag(TaggingUtilities.ReserveTag(20803718u), "DocumentMetaDataSourceChanged", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\ContentEngine\\ContentPush\\ContentPushComponent.cs", 548)).High("Add metadata fetcher: {0}", new object[1] { RuntimeHelpers.GetHashCode(fetcher) });
			documentMetaDataFetchers.Add(fetcher);
		}
		MetaDataRequestHandler metaDataRequestHandler = this.metaDataRequestHandler;
		if (metaDataRequestHandler != null)
		{
			metaDataRequestHandler.UpdateMetaDataFetcher(fetcher, retract);
			return;
		}
		ULS.SendTraceTag(9303892u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "No handler present. Metadata fetcher saved: {0}", new object[1] { RuntimeHelpers.GetHashCode(fetcher) });
	}
}
