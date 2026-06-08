using System;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;
using Microsoft.Ceres.ContentEngine.ContentPush.MigrationBroker;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush;

public class MigrationBrokerComponent : AbstractContainerConfigurable
{
	private const string Migration_NumOfReadingThreadsProperty = "Migration_NumOfReadingThreads";

	private const string Migration_NumOfIndexingThreadsProperty = "Migration_NumOfIndexingThreads";

	private const string Migration_IndexingBatchSizeProperty = "Migration_IndexingBatchSize";

	private static readonly string ComponentName = typeof(MigrationBrokerComponent).FullName;

	private INodeLocal nodeLocal;

	private IAzureBackendApiConfiguration config;

	private MigrationBrokerService migrationBroker;

	private IAzureCredentialsService credentialsService;

	private IContentPushHelper contentPushHelper;

	public override Type ConfigurationType => typeof(IAzureBackendApiConfiguration);

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		config = newConfiguration as IAzureBackendApiConfiguration;
		if (config == null || ((IAzureApiConfiguration)config).EndPointAddress == null)
		{
			ULS.SendTraceTag(7979209u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker: Config Endpoints is null");
		}
		else
		{
			ULS.SendTraceTag(7979210u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker: Config - EndPointAddress - {0}, FarmId = {1}, Flows {2}, TestId={3}, Owner={4}, BackendServiceTenant={5}, FrontendServiceTenant={6}", new object[7]
			{
				((IAzureApiConfiguration)config).EndPointAddress,
				((IAzureApiConfiguration)config).FarmId,
				config.NumberOfFlows,
				((IAzureApiConfiguration)config).TestId,
				((IAzureApiConfiguration)config).Owner,
				((IAzureApiConfiguration)config).ServiceTenant,
				((IAzureApiConfiguration)config).FrontendServiceTenant
			});
			if (previousConfiguration is IAzureBackendApiConfiguration azureBackendApiConfiguration && ((IAzureApiConfiguration)azureBackendApiConfiguration).EndPointAddress.Equals(((IAzureApiConfiguration)config).EndPointAddress, StringComparison.Ordinal) && ((IAzureApiConfiguration)azureBackendApiConfiguration).FarmId.Equals(((IAzureApiConfiguration)config).FarmId, StringComparison.Ordinal) && azureBackendApiConfiguration.NumberOfFlows == config.NumberOfFlows && ((IAzureApiConfiguration)azureBackendApiConfiguration).TestId.Equals(((IAzureApiConfiguration)config).TestId, StringComparison.Ordinal) && azureBackendApiConfiguration.SsaPaused == config.SsaPaused && ((IAzureApiConfiguration)azureBackendApiConfiguration).Owner.Equals(((IAzureApiConfiguration)config).Owner, StringComparison.Ordinal) && ((IAzureApiConfiguration)azureBackendApiConfiguration).ContentFarmId.Equals(((IAzureApiConfiguration)config).ContentFarmId, StringComparison.Ordinal) && ((IAzureApiConfiguration)azureBackendApiConfiguration).ServiceTenant.Equals(((IAzureApiConfiguration)config).ServiceTenant, StringComparison.Ordinal) && ((IAzureApiConfiguration)azureBackendApiConfiguration).FrontendServiceTenant.Equals(((IAzureApiConfiguration)config).FrontendServiceTenant, StringComparison.Ordinal))
			{
				return;
			}
		}
		if (credentialsService != null && nodeLocal != null)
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
	}

	[Injected(Internal = true)]
	public void SetContentPushHelper(IContentPushHelper contentPushHelper)
	{
		this.contentPushHelper = contentPushHelper;
	}

	public override void Readying()
	{
		InitializeAzureBroker();
	}

	public override void Activating()
	{
	}

	public override void ShuttingDown()
	{
		ULS.SendTraceTag(7979211u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, ComponentName + " : Shutting down!");
		if (migrationBroker != null)
		{
			migrationBroker.Stop();
			migrationBroker.WaitIsDone();
			migrationBroker = null;
		}
		((AbstractContainerManaged)this).ShuttingDown();
	}

	private void InitializeAzureBroker()
	{
		if (migrationBroker != null)
		{
			migrationBroker.Stop();
			migrationBroker.WaitIsDone();
			migrationBroker = null;
		}
		if (config == null || string.IsNullOrEmpty(((IAzureApiConfiguration)config).EndPointAddress))
		{
			ULS.SendTraceTag(7979212u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Migration Broker backend configuration is not set, hence the broker will not be enabled");
			return;
		}
		if (!config.ShouldRunContentPush)
		{
			ULS.SendTraceTag(24381539u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure migration broker is disabled in config. Not starting it.");
			return;
		}
		if (config.SsaPaused)
		{
			ULS.SendTraceTag(7979213u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "SSA is paused, not starting Azure Migration Broker.");
			return;
		}
		int defaultValue = Math.Max(1, config.NumberOfFlows);
		int searchConfigurationIntProperty = contentPushHelper.GetSearchConfigurationIntProperty("Migration_NumOfReadingThreads", defaultValue);
		int searchConfigurationIntProperty2 = contentPushHelper.GetSearchConfigurationIntProperty("Migration_NumOfIndexingThreads", searchConfigurationIntProperty * 2);
		int searchConfigurationIntProperty3 = contentPushHelper.GetSearchConfigurationIntProperty("Migration_IndexingBatchSize", 80);
		ULS.SendTraceTag(7979214u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker is enabled. Endpoint address: {0}, Farm id: {1}, Reading threads: {2}, Indexing threads: {3}, TestId: {4}, IndexingBatchSize: {5}", new object[6]
		{
			((IAzureApiConfiguration)config).EndPointAddress,
			((IAzureApiConfiguration)config).FarmId,
			searchConfigurationIntProperty,
			searchConfigurationIntProperty2,
			((IAzureApiConfiguration)config).TestId ?? "(null)",
			searchConfigurationIntProperty3
		});
		string text = nodeLocal.NodeProperties["Node.Name"].ToString();
		if (!string.IsNullOrEmpty(text))
		{
			text += "_Migration";
		}
		PerformanceCounter performanceCounter = PerformanceCounter.CreateInstance(text, (Category)7);
		AzurePushApiHttpClient client = AzurePushApiHttpClient.CreateMigrationBrokerApiHttpClient(AbstractAzureApiHttpClient.CreateDefaultMessageHandler(credentialsService.GetCredentials(((IAzureApiConfiguration)config).ServiceTenant)), config, text, searchConfigurationIntProperty);
		IAzureBackendApi backendApi = new AzureBackendApi(client, ((IAzureApiConfiguration)config).FarmId, (string)nodeLocal.NodeProperties["Managed.Node.SearchServiceApplicationName"], performanceCounter);
		TargetContentFarmInfoApiHttpClient targetContentFarmInfoApi = new TargetContentFarmInfoApiHttpClient(AbstractAzureApiHttpClient.CreateDefaultMessageHandler(credentialsService.GetCredentials(((IAzureApiConfiguration)config).ServiceTenant)), config, text);
		ContentFarmCertManager.Initialize(targetContentFarmInfoApi);
		MigrationIndexingApiHttpClient migrationIndexingApi = new MigrationIndexingApiHttpClient(AbstractAzureApiHttpClient.CreateDefaultMessageHandler(credentialsService.GetCredentials(((IAzureApiConfiguration)config).FrontendServiceTenant)), config, text, searchConfigurationIntProperty2);
		IMigrationIndexingApi indexingApi = new MigrationIndexingApi(migrationIndexingApi);
		MigrationBrokerConfiguration configuration = new MigrationBrokerConfiguration(backendApi, indexingApi, ((IAzureApiConfiguration)config).FarmId, searchConfigurationIntProperty, searchConfigurationIntProperty2, 300, 300, searchConfigurationIntProperty3);
		migrationBroker = new MigrationBrokerService((IThreadManager)(object)((AbstractContainerManaged)this).Manager, configuration, contentPushHelper, text);
	}
}
