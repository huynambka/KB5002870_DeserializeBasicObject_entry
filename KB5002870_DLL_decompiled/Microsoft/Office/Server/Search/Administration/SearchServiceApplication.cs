using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Management;
using System.Management.Automation;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Xsl;
using BihConsumerInterop;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Common.WcfUtils;
using Microsoft.Ceres.ContentEngine.Services.Admin;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Clustering;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Tools.Management.SystemController;
using Microsoft.Ceres.CoreServices.Utils.Async;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Indexes.GraphServerIndex;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Compliance;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.Office.Server.Search.Administration.ContentPush;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;
using Microsoft.Office.Server.Search.Administration.DataConsistency;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Administration.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.DocumentPreview;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Diagnostics;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.Query.UrlMapping;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.Office.Server.Search.SearchSettings;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM;
using Microsoft.Office.Server.Search.SearchSettings.Utilities;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("1DD1DB1D-8A07-4E27-9249-B7D328818FA2")]
[SearchServiceApplicationBackupBehavior]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Upgradable]
public sealed class SearchServiceApplication : SPScaleOutDatabaseServiceApplicationBase, IInternalSearchServiceApplication, ISearchServiceApplication, ISearchQueryServiceApplication, ISearchSiteAdministrationServiceApplication, IQuerypipelineManager, IDiscoveryServiceApplication, IAnalyticsServiceApplication, IQueryRuleOperations, ISearchHealthMonitoringServiceApplication, IRankingTunerServiceApplication, ISchemaOperations, ISearchAdminServiceApplication, ISearchQueryConfigurationPortabilityHandler, IQueryClientTypeOperations, IPromotedResultsOperations, ISearchSubscriptionSettingsOperations, ISearchTaxonomyOperations, IBackupRestore, ISearchSettingsProvider, IServiceInstanceProvisioningApplication
{
	internal delegate void SearchServiceApplicationUpdateDelegate();

	internal enum BackupRestoreProperties
	{
		AlertsEnabled,
		AlertNotificationQuota,
		AlertNotificationFormat,
		AlertNotificationFormatVersion,
		AutomaticallyCreatedStartAddresses,
		DiacriticSensitive,
		DefaultSearchProvider,
		EnableHitHighlighting,
		FarmIdsForAlerts,
		Indexer,
		IndexLocation,
		MinutesBeforeAbandoningQueryComponent,
		MinimumReadyQueryComponentsPerPartition,
		NextDatabaseCleanup,
		PluggableSecurityTrimmerIds,
		PluggableSecurityTrimmerTypeNames,
		PluggableSecurityTrimmerProperties,
		PluggableSecurityTrimmerPrePhase,
		QueryAccessList,
		QuerySuggestionsEnabled,
		TripleDESKey,
		VerboseQueryMonitoring,
		VerboseSubFlowTiming,
		NameNormalizationEnabled,
		NameNormalizationPreferredNamePID,
		PersonalQuerySuggestionsEnabled,
		HeadQueryFrequencyThreshold,
		LatencyBasedQueryThrottling,
		CpuBasedQueryThrottling,
		LoadBasedQueryThrottling,
		LatencyBasedQueryThrottlingGoal,
		LatencyBasedQueryThrottlingMultipliers,
		CpuBasedQueryThrottlingThreshold,
		LoadBasedQueryThrottlingThreshold,
		UseSimpleSchemaUI,
		QscProperties,
		LingComponentsStatusProperties,
		ContentProcessingEnrichmentServiceEndpoint,
		ContentProcessingEnrichmentServiceInputFields,
		ContentProcessingEnrichmentServiceOutputFields,
		ContentProcessingEnrichmentServiceHiddenFields,
		ContentProcessingEnrichmentServiceReadOnlyFields,
		ContentProcessingEnrichmentServiceTimeout,
		ContentProcessingEnrichmentServiceMaxFieldSize,
		ContentProcessingEnrichmentServiceMaxRecordSize,
		ContentProcessingEnrichmentServiceTrigger,
		ContentProcessingEnrichmentServiceFailureMode,
		ContentProcessingEnrichmentServiceDebugMode,
		ContentProcessingEnrichmentServiceSendRawData,
		ContentProcessingEnrichmentServiceMaxRawDataSize,
		SearchCenterUrl,
		SharedSearchBoxSettings,
		DefaultQueryTimeout,
		MaxQueryTimeout,
		MinimumPartialQueryTimeout,
		MaxKeywordQueryTextLength,
		DiscoveryMaxKeywordQueryTextLength,
		SPHomeMaxQueryTextLength,
		MaxRankingModels,
		RecommendationsProperties,
		AesEncryptionKey,
		DiscoveryMaxRowLimit,
		MaxRowLimit,
		AllowPartialResults,
		AllowQueryDebugMode,
		UrlZoneOverrideMap,
		DisablePreviewMetadataSubmission,
		SearchContentServiceEndpoint,
		CloudIndex,
		SharedServiceMonitoringEnabled,
		SharedServiceMonitoringInterval,
		SharedServiceMonitoringSpecification,
		SharedServiceMonitoringTenant,
		OfficeGraphAzureBrokerEnabled,
		ClaimMappingTenantCacheLifetime,
		ClaimMappingTenantCacheSize,
		ClaimMappingClaimCacheLifetime,
		ClaimMappingClaimCacheMaxSize,
		ClaimMappingClaimCacheSizeRatio,
		IndexedSchemaQueryTimeout,
		HybridTenantMaxQuota,
		HybridTenantMinQuota,
		HybridTenantQuotaBufferPercent,
		ComplianceCustomSensitiveTypeDefinitionMaxSize,
		ComplianceClassificationCacheItemExpirationMinutes,
		ComplianceClassificationCacheMaxCachedItemNumber,
		ComplianceClassificationCacheRefeshIntervalSeconds,
		ComplianceDlpExpressLaneCertThumbprint,
		ComplianceDlpExpressLaneDiscoveryEndpoint,
		ComplianceDlpExpressLaneFrontEndEndpoint,
		ComplianceDlpExpressLaneProcessTimeSpan,
		ComplianceDlpExpressLaneWebRequestTimeout,
		ComplianceDlpExpressLaneFrontEndUriCacheTimeout,
		ComplianceDlpExpressLaneDocRecordsCacheTimeout,
		ComplianceDlpExpressLaneDocRecordsCacheSize,
		ComplianceSqlCommandTimeoutInSeconds,
		SearchSettingsDebugLogging,
		ResetSynonymWeightToOne,
		AadCredentialThumbprint,
		SearchClientId
	}

	private enum BackupRestoreStatus
	{
		None,
		BackupStart,
		BackupFirstPhase,
		BackupSecondPhase,
		BackupEnd,
		BackupNotRunningCleanup,
		RestoreStart,
		RestoreDataRestore,
		RestoreFixingTopology,
		RestoreUpgrading,
		RestorePostUpgrade,
		RestoreEnd
	}

	private enum BackupCleanupStatus
	{
		None,
		IndexControllerCrawlsResumeRequested,
		IndexControllerCrawlsResumed,
		IndexControllerMasterMergeResumeRequested,
		IndexControllerMasterMergeResumed,
		ManagementAgentsResumed,
		CrawlsAndFeedingResumeRequested,
		CrawlsAndFeedingResumed
	}

	internal class _ImsQueryInternalType : AbstractDisposePattern, IImsService
	{
		internal delegate T ImsBackedOperation<out T>(IImsService channel);

		private const int ChannelFactoryRetriesBeforeLogging = 10;

		private const string ImsEndpointConfigurationName = "ImsClientConfig";

		private ISearchQueryServiceApplication searchApp;

		private ChannelFactory<IImsService> channelFactory;

		private readonly object channelFactoryLock = new object();

		private int channelFactoryRetries;

		private bool shuttingDown;

		private int _LoadBalancerRetries = -1;

		private int _Timeouts;

		private ImsClientSettings clientSettings;

		private ImsLoadBalancer imsLoadBalancerPre;

		internal ImsClientSettings ClientSettings => clientSettings;

		internal ChannelFactory<IImsService> ChannelFactory
		{
			get
			{
				if (channelFactory != null)
				{
					ULS.SendTraceTag(4204062u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchServiceApplication : Channelfactory state = {0}", channelFactory.State);
				}
				if ((channelFactory == null || channelFactory.State != CommunicationState.Opened) && !shuttingDown)
				{
					lock (channelFactoryLock)
					{
						channelFactoryRetries++;
						if (channelFactoryRetries > 10)
						{
							ULS.SendTraceTag(4204063u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplicationP::GetChannel-- {0} consecutive unsuccessful attempts to (re)create channel factory", channelFactoryRetries);
							channelFactoryRetries = 0;
						}
						if ((channelFactory == null || channelFactory.State != CommunicationState.Opened) && !shuttingDown)
						{
							if (clientSettings.CreateChannelFactory != null)
							{
								channelFactory = clientSettings.CreateChannelFactory("ImsClientConfig");
							}
							else
							{
								channelFactory = new ChannelFactory<IImsService>("ImsClientConfig");
								SPChannelFactoryOperations.ConfigureCredentials<IImsService>(channelFactory, (SPServiceAuthenticationMode)0);
							}
							CorrelationEndPointBehavior.Attach((ChannelFactory)channelFactory);
						}
					}
				}
				return channelFactory;
			}
		}

		public _ImsQueryInternalType(ISearchQueryServiceApplication searchApp, ImsClientSettings clientSettings)
		{
			if (searchApp == null)
			{
				throw new ArgumentNullException("searchApp");
			}
			this.searchApp = searchApp;
			this.clientSettings = clientSettings;
			if (!clientSettings.UseStaticLoadBalancer)
			{
				imsLoadBalancerPre = ImsLoadBalancer.StartNew(searchApp, DoImsQueryExecute, clientSettings);
			}
		}

		internal void ImsCheckProperties(QueryProperties properties)
		{
			if (!(properties is KeywordQueryProperties))
			{
				throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.NotSupported, ""));
			}
			properties[QueryProperties.SearchApplicationIdKey] = clientSettings.Id;
			properties.ResultsProvider = Microsoft.Office.Server.Search.Query.SearchProvider.SharepointSearch;
			if (SPSearchUtility.IsVersionO14(properties.ContractVersion))
			{
				int timeout = properties.Timeout;
				properties.Timeout = timeout;
			}
		}

		public string GetSearchTerms(KeywordQueryProperties properties)
		{
			return GetSearchTerms(properties, null);
		}

		public string GetSearchTerms(KeywordQueryProperties properties, ConstellationLoadBalancer constellationLoadBalancer)
		{
			ImsCheckProperties(properties);
			return DoSpLoadBalancedImsOp((IImsService serviceApplication) => serviceApplication.GetSearchTerms(properties), properties, "GetSearchTerms", constellationLoadBalancer);
		}

		public ResultTableCollection Execute(QueryProperties properties, Guid ssaId)
		{
			return Execute(properties, ssaId, null);
		}

		public ResultTableCollection Execute(QueryProperties properties, Guid ssaId, ConstellationLoadBalancer constellationLoadBalancer)
		{
			ImsCheckProperties(properties);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			ResultTableCollection resultTableCollection = null;
			bool querySuccess = false;
			try
			{
				resultTableCollection = DoSpImsOp((IImsService serviceApplication) => serviceApplication.Execute(properties, clientSettings.Id), properties, "Execute", constellationLoadBalancer, properties.DirectImsEndpointUri);
				querySuccess = true;
			}
			finally
			{
				stopwatch.Stop();
				if (resultTableCollection != null)
				{
					resultTableCollection.IMSProxyTime = (int)stopwatch.ElapsedMilliseconds;
				}
				if (clientSettings.QueryPerformanceCounterManager != null)
				{
					clientSettings.QueryPerformanceCounterManager.QueryDone(querySuccess, _LoadBalancerRetries, _Timeouts);
				}
			}
			return resultTableCollection;
		}

		public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
		{
			return GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, null);
		}

		public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, ConstellationLoadBalancer constellationLoadBalancer)
		{
			if (properties == null)
			{
				return null;
			}
			ImsCheckProperties(properties);
			return DoSpLoadBalancedImsOp((IImsService serviceApplication) => serviceApplication.GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms), properties, "GetQuerySuggestionsWithResults", constellationLoadBalancer);
		}

		public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
		{
			return GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters, null);
		}

		public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters, ConstellationLoadBalancer constellationLoadBalancer)
		{
			if (properties == null)
			{
				return null;
			}
			ImsCheckProperties(properties);
			return DoSpLoadBalancedImsOp((IImsService serviceApplication) => serviceApplication.GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters), properties, "GetZeroTermsQuerySuggestionsWithResults", constellationLoadBalancer);
		}

		public IDictionary<string, string> GetServiceProperties()
		{
			return GetServiceProperties(null);
		}

		public IDictionary<string, string> GetServiceProperties(ConstellationLoadBalancer constellationLoadBalancer)
		{
			return DoSpLoadBalancedImsOp((IImsService serviceApplication) => serviceApplication.GetServiceProperties(), null, "GetServiceProperties", constellationLoadBalancer);
		}

		public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
		{
			return GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition, null);
		}

		public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition, ConstellationLoadBalancer constellationLoadBalancer)
		{
			if (properties == null)
			{
				return null;
			}
			ImsCheckProperties(properties);
			return DoSpLoadBalancedImsOp((IImsService serviceApplication) => serviceApplication.GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition), properties, "GetQueryCompletions", constellationLoadBalancer);
		}

		public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
		{
			return GetQueryParameterSpecification(filter, null);
		}

		public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter, ConstellationLoadBalancer constellationLoadBalancer)
		{
			return DoSpLoadBalancedImsOp((IImsService serviceApplication) => serviceApplication.GetQueryParameterSpecification(filter), null, "GetQueryParameterSpecification", constellationLoadBalancer);
		}

		private T DoImsOp<T>(ImsBackedOperation<T> imsCall, string endpointName, IImsService serviceApplication, string operationName)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			DateTime now = DateTime.Now;
			ULS.SendTraceTag(643594u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::EndPoint: {0}", endpointName);
			IChannel channel = (IChannel)serviceApplication;
			try
			{
				SPMonitoredScope val = new SPMonitoredScope(operationName);
				T result;
				try
				{
					result = imsCall(serviceApplication);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				double totalMilliseconds = DateTime.Now.Subtract(now).TotalMilliseconds;
				if (clientSettings.QueryMode == ImsClientSettings.Mode.Regular)
				{
					ULS.SendTraceTag(643595u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Id:{1} Elapsed Time: {2} App Name/ID: {3}, EndPoint: {4}", operationName, string.Empty, totalMilliseconds.ToString(CultureInfo.InvariantCulture), clientSettings.ApplicationName, endpointName);
					channel.Close();
				}
				else if (clientSettings.QueryMode == ImsClientSettings.Mode.Echoing)
				{
					ULS.SendTraceTag(17876552u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Ims::[Echoing]{0}--Id:{1} Elapsed Time: {2} App Name/ID: {3}, EndPoint: {4}", operationName, string.Empty, totalMilliseconds.ToString(CultureInfo.InvariantCulture), clientSettings.ApplicationName, endpointName);
				}
				else
				{
					ULS.SendTraceTag(17876553u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Ims::[Forwarding]{0}--Id:{1} Elapsed Time: {2} App Name/ID: {3}, EndPoint: {4}", operationName, string.Empty, totalMilliseconds.ToString(CultureInfo.InvariantCulture), clientSettings.ApplicationName, endpointName);
				}
				return result;
			}
			catch (FaultException<SearchServiceApplicationFault>)
			{
				channel.Close();
				throw;
			}
			catch (FaultException<QueryPipelineFault>)
			{
				channel.Close();
				throw;
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					try
					{
						channel.Abort();
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(23438289u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error during channel abort: {1}", operationName, Logs.ExceptionInfo(ex3));
					}
				}
			}
		}

		private void DoImsQueryExecute(QueryProperties queryProperties, LoadBalancedUriEndpoint endPoint)
		{
			try
			{
				Uri address = endPoint.Address;
				string text = ((address == null) ? string.Empty : address.ToString());
				IImsService channel = GetChannel(address, queryProperties);
				if (channel == null)
				{
					ULS.SendTraceTag(4321379u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Ims::Execute alive-query -- Client was shut down while probing endpoint {0}", endPoint.Address);
					return;
				}
				IContextChannel contextChannel = (IContextChannel)channel;
				int num = queryProperties.Timeout;
				if (num == 0)
				{
					num = clientSettings.DefaultQueryTimeout;
				}
				if (queryProperties.WcfTimeout > 0 && num > queryProperties.WcfTimeout)
				{
					num = queryProperties.Timeout;
				}
				contextChannel.OperationTimeout = TimeSpan.FromMilliseconds(num);
				DoImsOp((IImsService serviceApplication) => serviceApplication.Execute(queryProperties, clientSettings.Id), text, channel, "Execute");
				endPoint.Update(LoadBalancerStatus.Succeeded, LoadBalancedUriEndpoint.QueryProgress.Reset);
				ImsEvents.SendQueryProcessingComponentAvailableEvent(text);
				ULS.SendTraceTag(643597u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::Execute alive-query --Succeeded and the endpoint {0} will be reactivated.", text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668237u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::Execute alive-query --Error occured and the endpoint {0} will not be reactivated: {1}", endPoint.Address, ex.ToString());
			}
		}

		private void TimedOut(string caller, string operationName, int timeout)
		{
			ULS.SendTraceTag(3483015u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}::{1}--timed out after {2} ms", caller, operationName, timeout);
			throw new TimeoutException();
		}

		private void ThrowGenericQueryException(string operationName, string message)
		{
			if (!string.Equals(operationName, "Execute"))
			{
				return;
			}
			throw new InternalQueryErrorException(message);
		}

		private T DoSpImsOp<T>(ImsBackedOperation<T> imsCall, QueryProperties properties, string operationName, ConstellationLoadBalancer constellationLoadBalancer, Uri directImsUri = null)
		{
			return (directImsUri != null) ? DoSpDirectImsOp(imsCall, properties, operationName, directImsUri) : DoSpLoadBalancedImsOp(imsCall, properties, operationName, constellationLoadBalancer);
		}

		private T DoSpDirectImsOp<T>(ImsBackedOperation<T> imsCall, QueryProperties properties, string operationName, Uri imsEndpoint)
		{
			int num = clientSettings.DefaultQueryTimeout;
			int num2 = 120000;
			if (properties != null)
			{
				num = properties.Timeout;
				num2 = properties.WcfTimeout;
			}
			ULS.SendTraceTag(4204065u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::{0}--timeouts={1},{2} Direct call against IMS EndPoint:{3} ", operationName, num, num2, imsEndpoint.ToString());
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (num == 0)
			{
				num = clientSettings.DefaultQueryTimeout;
			}
			if (num < num2)
			{
				num = num2;
			}
			if (num2 == 0)
			{
				num2 = int.MaxValue;
			}
			try
			{
				IImsService channel = GetChannel(imsEndpoint, properties);
				if (channel == null)
				{
					ULS.SendTraceTag(4321408u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Ims::{0} -- Operation was aborted because client is shutting down", operationName);
					throw new CommunicationObjectAbortedException("Operation was aborted because client is shutting down");
				}
				IContextChannel contextChannel = (IContextChannel)channel;
				IChannel channel2 = (IChannel)channel;
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				long num3 = num - elapsedMilliseconds;
				if (num3 < 0)
				{
					TimedOut("SearchServiceAplication", "DoSPDirectImsOp - GetChannel", num);
				}
				else if (num3 > num2)
				{
					num3 = num2;
				}
				contextChannel.OperationTimeout = TimeSpan.FromMilliseconds(num3);
				try
				{
					channel2 = null;
					return DoImsOp(imsCall, imsEndpoint.ToString(), channel, operationName);
				}
				catch (TimeoutException ex)
				{
					ULS.SendTraceTag(643596u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex.ToString());
					_Timeouts++;
					ThrowGenericQueryException(operationName, "Operation sent to IMS endpoint timed out");
					throw;
				}
				catch (FaultException<SearchServiceApplicationFault> ex2)
				{
					ULS.SendTraceTag(643598u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex2.ToString());
					if (ex2.Detail.FaultType == SearchServiceApplicationFaultType.Timeout)
					{
						_Timeouts++;
					}
					ExceptionUtilities.ThrowImsServiceBackwardCompatibleException(ex2);
					throw;
				}
				catch (FaultException<QueryPipelineFault> ex3)
				{
					QueryPipelineErrorHandler.HandleQueryPipelineFaultInSsaProxy(ex3, operationName);
					throw;
				}
				catch (FaultException<ExceptionDetail> ex4)
				{
					ULS.SendTraceTag(4204066u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex4.ToString());
					throw;
				}
				catch (CommunicationException ex5)
				{
					ULS.SendTraceTag(4204067u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex5.ToString());
					ThrowGenericQueryException(operationName, "Operation sent to IMS endpoint failed: Resource saturation, try again later.");
					throw;
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(4204096u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex6.ToString());
					ThrowGenericQueryException(operationName, ex6.Message);
					throw;
				}
				finally
				{
					if (channel2 != null && channel2.State != CommunicationState.Closed)
					{
						try
						{
							channel2.Abort();
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(23438290u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error during channel abort: {1}", operationName, Logs.ExceptionInfo(ex7));
						}
					}
				}
			}
			catch (Exception ex8)
			{
				Guid guid = ULS.CorrelationGet();
				string text = ex8.ToString();
				if (text.Length > 1536)
				{
					text = text.Substring(0, 1536);
				}
				ULSEvent.eventQueryError.Send(clientSettings.Id.ToString(), guid.ToString(), operationName, text);
				throw;
			}
		}

		internal T DoSpLoadBalancedImsOp<T>(ImsBackedOperation<T> imsCall, QueryProperties properties, string operationName, ConstellationLoadBalancer constellationLoadBalancer)
		{
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Expected O, but got Unknown
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Stopwatch stopwatch2 = new Stopwatch();
			CallAndProbeState callAndProbeState = CallAndProbeState.NotYetRun;
			CallAndProbeState callAndProbeState2 = CallAndProbeState.NotYetRun;
			int num = clientSettings.DefaultQueryTimeout;
			int num2 = 120000;
			if (properties != null)
			{
				num = properties.Timeout;
				num2 = properties.WcfTimeout;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(3483016u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImsLoadBalancer::{0}--timeouts={1},{2}", operationName, num, num2);
			}
			bool flag = SPKillSwitch.IsActivated(SearchServiceApplicationProxy.DisableSearchFarmProbeKillSwitch, "9/23/2016", "DisableSearchFarmProbeKillSwitch");
			if (num == 0)
			{
				num = clientSettings.DefaultQueryTimeout;
			}
			int num3 = num;
			if (num < num2)
			{
				num = num2;
			}
			if (num2 == 0)
			{
				num2 = int.MaxValue;
			}
			if (num3 > num2)
			{
				num3 = num2;
			}
			Guid tenantId = SearchObjectOwner.DefaultTenantId;
			Guid result = Guid.Empty;
			if (properties != null)
			{
				tenantId = properties.PartitionId;
				if (properties.ContainsKey("PartitionKey") && properties["PartitionKey"] is string)
				{
					string input = (string)properties["PartitionKey"];
					if (!Guid.TryParse(input, out result))
					{
						result = Guid.Empty;
					}
				}
			}
			ImsLoadBalancer loadBalancer = GetLoadBalancer(tenantId, result, constellationLoadBalancer);
			RoundRobinLoadBalancerContext roundRobinLoadBalancerContext = loadBalancer.BeginOperation(clientSettings.QueryPerformanceCounterManager);
			bool flag2 = true;
			try
			{
				while (true)
				{
					string empty = string.Empty;
					IChannel channel = null;
					_LoadBalancerRetries++;
					try
					{
						Uri endpointAddress = roundRobinLoadBalancerContext.EndpointAddress;
						empty = ((endpointAddress == null) ? string.Empty : endpointAddress.ToString());
						IImsService channel2 = GetChannel(endpointAddress, properties);
						if (channel2 == null)
						{
							ULS.SendTraceTag(4321409u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Ims::{0} -- Operation was aborted because client is shutting down", operationName);
							break;
						}
						channel = (IChannel)channel2;
						IContextChannel contextChannel = (IContextChannel)channel2;
						long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
						long num4 = num - elapsedMilliseconds;
						long num5 = num3 - elapsedMilliseconds;
						bool flag3 = false;
						if (num4 < 0)
						{
							TimedOut("ImsLoadBalancer", operationName, num);
						}
						else if (num4 > num2)
						{
							num4 = num2;
						}
						if (flag && callAndProbeState2 == CallAndProbeState.NotYetRun && loadBalancer.HasMultipleEndpoints && clientSettings.ProbeTimeout < (double)num4 && roundRobinLoadBalancerContext.IsProbeExpired())
						{
							callAndProbeState2 = CallAndProbeState.Running;
							if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
							{
								ULS.SendTraceTag(3483017u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImsLoadBalancer::{0}--Probing endpoint: More than {1} ms since last invocation of endpoint {2}", operationName, clientSettings.ProbeInterval.ToString(CultureInfo.InvariantCulture), empty);
							}
							string value = "<probing not complete>";
							SPMonitoredScope val = new SPMonitoredScope("imsProbe");
							try
							{
								TimeSpan timeout = (contextChannel.OperationTimeout = TimeSpan.FromMilliseconds(clientSettings.ProbeTimeout));
								try
								{
									stopwatch2.Start();
									IAsyncResult asyncResult = contextChannel.BeginOpen(timeout, null, null);
									if (!asyncResult.AsyncWaitHandle.WaitOne(timeout))
									{
										throw new TimeoutException("Failed to open IMS channel within timeout period");
									}
									contextChannel.EndOpen(asyncResult);
									asyncResult.AsyncWaitHandle.Close();
									IDictionary<string, string> serviceProperties = channel2.GetServiceProperties();
									if (!serviceProperties.TryGetValue("ServiceName", out value))
									{
										value = "<property undefined>";
									}
									roundRobinLoadBalancerContext.RecordServiceProperties(serviceProperties);
									stopwatch2.Stop();
									flag3 = true;
								}
								catch (ActionNotSupportedException)
								{
									roundRobinLoadBalancerContext.RecordServiceProperties(null);
									value = "<old service does not support service properties>";
								}
								catch (Exception ex2)
								{
									if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
									{
										ULS.SendTraceTag(17129682u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImsLoadBalancer::{0}--Failed endpoint probe of {1} (Latency= {2} ms), service name= {3}, with exception: {4}", operationName, empty, stopwatch.ElapsedMilliseconds - elapsedMilliseconds, value, Logs.ExceptionInfo(ex2));
									}
									throw;
								}
								finally
								{
									callAndProbeState2 = CallAndProbeState.Failed;
								}
							}
							finally
							{
								((IDisposable)val)?.Dispose();
							}
							if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
							{
								ULS.SendTraceTag(3483018u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImsLoadBalancer::{0}--Successful endpoint probe of {1} ({2} ms), service name= {3}", operationName, empty, stopwatch.ElapsedMilliseconds - elapsedMilliseconds, value);
							}
							callAndProbeState2 = CallAndProbeState.Suceeded;
							roundRobinLoadBalancerContext.RecordSuccessfulInvocation();
						}
						callAndProbeState = CallAndProbeState.Running;
						contextChannel.OperationTimeout = TimeSpan.FromMilliseconds(num4);
						if (!flag3 && !flag)
						{
							long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
							try
							{
								TimeSpan timeout2 = TimeSpan.FromMilliseconds(flag2 ? Math.Min(clientSettings.ProbeTimeout, num5) : Math.Max(clientSettings.ProbeTimeout, num5));
								IAsyncResult asyncResult2 = contextChannel.BeginOpen(timeout2, null, null);
								if (!asyncResult2.AsyncWaitHandle.WaitOne(timeout2))
								{
									flag2 = false;
									throw new TimeoutException("Timed out while opening channel towards IMS");
								}
								contextChannel.EndOpen(asyncResult2);
								asyncResult2.AsyncWaitHandle.Close();
							}
							finally
							{
								long elapsedMilliseconds3 = stopwatch.ElapsedMilliseconds;
								ULS.SendTraceTag(20064080u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Ims::{0} - Open Elapsed Time: {1} Endpoint: {2}", operationName, (elapsedMilliseconds3 - elapsedMilliseconds2).ToString(CultureInfo.InvariantCulture), empty);
							}
						}
						channel = null;
						T result2;
						try
						{
							result2 = DoImsOp(imsCall, empty, channel2, operationName);
						}
						finally
						{
							callAndProbeState = CallAndProbeState.Failed;
						}
						callAndProbeState = CallAndProbeState.Suceeded;
						return result2;
					}
					catch (TimeoutException ex3)
					{
						ULS.SendTraceTag(4204097u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex3.ToString());
						_Timeouts++;
						FailureCategory failureCategory = FailureCategory.ServerFailure;
						if (callAndProbeState == CallAndProbeState.NotYetRun)
						{
							if ((double)stopwatch2.ElapsedMilliseconds > 4.0 * clientSettings.ProbeTimeout)
							{
								callAndProbeState2 = CallAndProbeState.LongTimeout;
								failureCategory = FailureCategory.ClientFailure;
							}
							else
							{
								callAndProbeState2 = CallAndProbeState.Timeout;
							}
						}
						else
						{
							callAndProbeState = CallAndProbeState.Timeout;
						}
						FailEndpoint(roundRobinLoadBalancerContext, failureCategory, operationName, "Operation sent to IMS timed out");
						continue;
					}
					catch (FaultException<SearchServiceApplicationFault> ex4)
					{
						ULS.SendTraceTag(4204098u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, Logs.ExceptionInfo((Exception)ex4));
						if (ex4.Detail.FaultType == SearchServiceApplicationFaultType.Timeout)
						{
							_Timeouts++;
						}
						roundRobinLoadBalancerContext.ProbeBeforeNextInvocation();
						if (ExceptionUtilities.IsExceptionTriggerImsEndpointFailure(ex4))
						{
							FailEndpoint(roundRobinLoadBalancerContext, FailureCategory.ServerFailure, operationName, ex4.Detail.Message);
						}
						ExceptionUtilities.ThrowImsServiceBackwardCompatibleException(ex4);
						throw;
					}
					catch (FaultException<QueryPipelineFault> ex5)
					{
						roundRobinLoadBalancerContext.ProbeBeforeNextInvocation();
						QueryPipelineErrorHandler.HandleQueryPipelineFaultInSsaProxy(ex5, operationName);
						throw;
					}
					catch (FaultException<ExceptionDetail> ex6)
					{
						ULS.SendTraceTag(2230483u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, Logs.ExceptionInfo((Exception)ex6));
						roundRobinLoadBalancerContext.ProbeBeforeNextInvocation();
						throw;
					}
					catch (CommunicationException ex7)
					{
						ULS.SendTraceTag(1668238u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, ex7.ToString());
						FailEndpoint(roundRobinLoadBalancerContext, FailureCategory.ServerFailure, operationName, "Operation sent to IMS failed: Resource saturation, try again later.");
						continue;
					}
					catch (Exception ex8)
					{
						ULS.SendTraceTag(643599u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error occured: {1}", operationName, Logs.ExceptionInfo(ex8));
						FailEndpoint(roundRobinLoadBalancerContext, FailureCategory.ServerFailure, operationName, ex8.Message);
						continue;
					}
					finally
					{
						if (channel != null)
						{
							try
							{
								channel.Abort();
							}
							catch (Exception ex9)
							{
								ULS.SendTraceTag(23438291u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::{0}--Error during channel abort: {1}", operationName, Logs.ExceptionInfo(ex9));
							}
						}
					}
				}
			}
			finally
			{
				roundRobinLoadBalancerContext?.EndOperation();
				if (clientSettings.QueryPerformanceCounterManager != null)
				{
					clientSettings.QueryPerformanceCounterManager.QueryDirectProbeAndExecuteDone(callAndProbeState2, callAndProbeState);
				}
			}
			throw new CommunicationObjectAbortedException("Operation was aborted because client is shutting down");
		}

		private ImsLoadBalancer GetLoadBalancer(Guid tenantId, Guid siteCollectionId, ConstellationLoadBalancer constellationLoadBalancer)
		{
			ImsLoadBalancer imsLoadBalancer = ((constellationLoadBalancer == null) ? imsLoadBalancerPre : constellationLoadBalancer.GetLoadBalancer(tenantId, siteCollectionId, DoImsQueryExecute, clientSettings));
			if (imsLoadBalancer == null)
			{
				imsLoadBalancer = ImsLoadBalancer.Instance(searchApp, DoImsQueryExecute, clientSettings);
			}
			return imsLoadBalancer;
		}

		private void FailEndpoint(RoundRobinLoadBalancerContext loadBalancerContext, FailureCategory failureCategory, string operationName, string failMessage)
		{
			if (loadBalancerContext != null)
			{
				loadBalancerContext.ProbeBeforeNextInvocation();
				loadBalancerContext.Status = LoadBalancerStatus.Failed;
				ImsEvents.SendQueryProcessingComponentFailedEvent((loadBalancerContext.EndpointAddress == null) ? string.Empty : loadBalancerContext.EndpointAddress.AbsoluteUri);
				loadBalancerContext.NextEndpoint(operationName, failMessage, failureCategory);
			}
		}

		protected virtual IImsService GetChannel(Uri endPoint, QueryProperties queryProperties)
		{
			EndpointAddress endpointAddress = new EndpointAddress(endPoint);
			bool flag = false;
			if (queryProperties != null)
			{
				object value = false;
				if (queryProperties.TryGetValue("SearchAllTenantContent", out value))
				{
					if (value is bool)
					{
						flag = (bool)value;
					}
					else
					{
						queryProperties["SearchAllTenantContent"] = false;
					}
				}
			}
			DateTime now = DateTime.Now;
			IImsService result;
			try
			{
				ChannelFactory<IImsService> channelFactory = ChannelFactory;
				if (channelFactory == null)
				{
					return null;
				}
				result = ((!flag) ? SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<IImsService>(channelFactory, endpointAddress) : SPChannelFactoryOperations.CreateChannelAsProcess<IImsService>(channelFactory, endpointAddress));
				channelFactoryRetries = 0;
			}
			catch (Exception)
			{
				lock (channelFactoryLock)
				{
					this.channelFactory = null;
				}
				throw;
			}
			DateTime now2 = DateTime.Now;
			double totalMilliseconds = (now2 - now).TotalMilliseconds;
			ULS.SendTraceTag(1112153u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ims::GetChannel--Channel Creation time: {0}", totalMilliseconds.ToString());
			if (clientSettings.QueryPerformanceCounterManager != null && totalMilliseconds > 450.0)
			{
				clientSettings.QueryPerformanceCounterManager.RecordFailure(FailureCategory.ChannelFailure, consecutiveEndpointFailure: false);
			}
			return result;
		}

		protected override void ReleaseManagedResources()
		{
			ChannelFactory<IImsService> channelFactory;
			lock (channelFactoryLock)
			{
				shuttingDown = true;
				channelFactory = this.channelFactory;
				this.channelFactory = null;
			}
			if (channelFactory != null)
			{
				try
				{
					channelFactory.Abort();
				}
				catch (CommunicationException)
				{
				}
			}
		}
	}

	internal const string FarmLabelPropertyName = "FarmLabel";

	private const string RelativeInstallPath = "WebServices\\SearchService";

	private const string ResetCounterParameterName = "ResetCounter";

	private const int CrawlStoreResetPartitionAction = 92;

	private const string TimeStampColumnName = "TimeStamp";

	private const string FullScheduleInfoColumnName = "FullScheduleInfo";

	private const string IncrementalScheduleInfoColumnName = "IncrementalScheduleInfo";

	private const string ContinuousCrawlIntervalColumnName = "ContinuousCrawlInterval";

	private const string ContentSourceIdColumnName = "ContentSourceID";

	private const string ContinuousCrawlStatusColumnName = "ContinuousCrawlStatus";

	private const int MinimumMinimumPartialQueryTimeout = 500;

	private const int SlowChannelCreation = 450;

	private const int allowedMaxQueryLength = 20480;

	private const int allowedMaxRowLimit = 10000;

	private const int allowedMaxRowLimitSp14 = 10000;

	private const string MonitoringObjectKey = "Monitoring_7F19A5D194F942e6A9856FCFD6EE6F63";

	private const string EnsureSearchObjectOwnerScript = "\r\nDECLARE @OwnerId uniqueidentifier\r\nDECLARE @OwnersRestored int\r\n\r\nSET @OwnersRestored = 0\r\n\r\nEXEC dbo.proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT\r\nIF @OwnerId is not null\r\nBEGIN\r\n    DELETE dbo.MSSOwnersToDelete WHERE Id = @OwnerId\r\n    SET @OwnersRestored = @@ROWCOUNT\r\nEND\r\n\r\nSELECT @OwnerId,@OwnersRestored\r\n";

	private static BihConsumerInterop.BihConsumerRetail bihConsumer = new BihConsumerInterop.BihConsumerRetail(string.Empty, "SearchServiceApplication");

	private static readonly Guid ResolveSystemTenantOnSearchFarmKillSwitch = new Guid("1D877D31-3CA5-4AAB-9F16-B17699FC64AC");

	private static readonly Guid ExecuteFunctionWithRetryKillSwitch = new Guid("88042A54-C425-44ED-A7C9-24B38F51E94E");

	private static readonly Guid VerifyPauseStateOfIndexComponentsWaitForComponentsKillSwitch = new Guid("5ACF7F3E-F733-4F4A-BA23-330599323134");

	private static readonly Guid VerifyPauseStateOfIndexComponentsCheckAllKillSwitch = new Guid("B140F529-9016-4517-ABD1-68506C11710F");

	[Persisted]
	private bool queryGraph = true;

	[Persisted]
	private bool cloudIndex;

	[Persisted]
	private bool needsReset;

	[Persisted]
	private bool needsResume;

	[Persisted]
	private bool needsStoreInAdminDB;

	[Persisted]
	private Guid searchAdminDatabaseId;

	[Persisted]
	private Guid searchSettingsDatabaseId;

	[Persisted]
	private bool failedToDecryptDefaultContentAccessPassword;

	[Persisted]
	private bool failedToDecryptCrawlRulePassword;

	[Persisted]
	private string applicationName;

	[Persisted]
	private Guid upgradedCrawlStoreDatabaseId;

	[Persisted]
	private Guid upgradedAnalyticsReportingStoreDatabaseId;

	[Persisted]
	private Guid upgradedLinksStoreDatabaseId;

	[Persisted]
	private BackupRestoreStatus brStatus;

	[Persisted]
	private SPEncryptedString crawlAccountMasterKey;

	[Persisted]
	private bool shouldSetupOOBPeopleCrawl;

	[Persisted]
	private bool alertsEnabled = true;

	[Persisted]
	private string alertNotificationFormat;

	[Persisted]
	private int alertNotificationQuota = 10;

	[Persisted]
	private int backupComponentsCount;

	[Persisted]
	private int backupTopologyComponentsCount;

	[Persisted]
	private int alertNotificationFormatVersion;

	[Obsolete("Only used to track the value left over from previous versions.")]
	[Persisted]
	private string indexLocation;

	[Persisted]
	private List<string> automaticallyCreatedStartAddresses;

	[Persisted]
	private List<string> queryAccessList;

	[Persisted]
	private string nextDatabaseCleanup;

	[Persisted]
	private bool diacriticSensitive;

	[Persisted]
	private bool hitHighLightingEnabled = true;

	[Persisted]
	private bool verboseQueryMonitoring;

	[Persisted]
	private bool verboseSubFlowTiming;

	[Persisted]
	private List<int> qp_PluggableSecurityTrimmerIds;

	[Persisted]
	private List<string> qp_PluggableSecurityTrimmerTypeNames;

	[Persisted]
	private List<string> qp_PluggableSecurityTrimmerProperties;

	[Persisted]
	private List<bool> qp_PluggableSecurityTrimmerIsPrePhase;

	[Persisted]
	private byte[] tripleDESKey;

	[Persisted]
	private SPEncryptedString aesEncryptionKey;

	[Persisted]
	private bool querySuggestionsEnabled = true;

	[Persisted]
	private bool personalQuerySuggestionsEnabled = true;

	[Persisted]
	private string searchCenterUrl;

	[Persisted]
	private string sharedSearchBoxSettings;

	[Persisted]
	private int headQueryFrequencyThreshold = 3;

	[Persisted]
	private int minutesBeforeAbortingUpgradeSiteSettings = 10;

	[Persisted]
	private int minutesBeforeAbandoningQueryComponent = 60;

	[Persisted]
	private int minimumReadyQueryComponentsPerPartition = 2;

	[Persisted]
	private Microsoft.Office.Server.Search.Query.SearchProvider defaultSearchProvider = Microsoft.Office.Server.Search.Query.SearchProvider.SharepointSearch;

	[Persisted]
	private List<Guid> farmIdsForAlerts;

	[Persisted]
	private uint crawlLogCleanupIntervalInDays = 90u;

	[Persisted]
	private bool nameNormalizationEnabled;

	[Persisted]
	private int nameNormalizationPreferredNamePID = 19;

	[Persisted]
	private DateTime lastQLogCleanupTime = DateTime.MinValue;

	[Persisted]
	private DateTime lastPatchBasePageImpressionsTime = DateTime.MinValue;

	[Persisted]
	private int defaultQueryTimeout = 15000;

	[Persisted]
	private int maxQueryTimeout = 60000;

	[Persisted]
	private int minimumPartialQueryTimeout = 1200;

	[Persisted]
	private int maxKeywordQueryTextLength = 4096;

	[Persisted]
	private int discoveryMaxKeywordQueryTextLength = 16384;

	[Persisted]
	private int spHomeMaxQueryTextLength = 16384;

	[Persisted]
	private int discoveryMaxRowLimit = 10000;

	[Persisted]
	private int maxRowLimit = 500;

	[Persisted]
	private int maxRankingModels = 1000;

	[Persisted]
	private int probeTimeout;

	[Persisted]
	private int probeInterval;

	[Persisted]
	private int dynamicGroupsLimit;

	[Persisted]
	private int dynamicGroupsCacheSize;

	[Persisted]
	private int dynamicGroupsCacheTime;

	[Persisted]
	private int claimMappingTenantCacheLifetime;

	[Persisted]
	private int claimMappingTenantCacheSize;

	[Persisted]
	private int claimMappingClaimCacheLifetime;

	[Persisted]
	private int claimMappingClaimCacheMaxSize;

	[Persisted]
	private int claimMappingClaimCacheSizeRatio;

	[Persisted]
	private int indexedSchemaQueryTimeout;

	[Persisted]
	private BackupCleanupStatus backupCleanupStatus;

	[Persisted]
	private bool allowQueryDebugMode;

	[Persisted]
	private bool allowPartialResults;

	[Persisted]
	private bool disablePreviewMetadataSubmission;

	[Persisted]
	private string searchContentServiceEndpoint;

	[Persisted]
	private bool resetSynonymWeightToOne;

	[Persisted]
	private Dictionary<SPUrlZone, Dictionary<string, string>> urlZoneOverrideMap = new Dictionary<SPUrlZone, Dictionary<string, string>>();

	[Persisted]
	private bool sharedServiceMonitoringEnabled;

	[Persisted]
	private int sharedServiceMonitoringInterval = 3600;

	[Persisted]
	private string sharedServiceMonitoringSpecification = "sec;site;csom,csom";

	[Persisted]
	private Guid sharedServiceMonitoringTenant = Guid.Empty;

	[Persisted]
	private bool officeGraphAzureBrokerEnabled = true;

	[Persisted]
	private int hybridTenantMaxQuota = 20000000;

	[Persisted]
	private int hybridTenantMinQuota = 1000000;

	[Persisted]
	private int hybridTenantQuotaBufferPercent = 10;

	[Persisted]
	private string cp_ContentProcessingEnrichmentServiceEndpoint;

	[Persisted]
	private List<string> cp_ContentProcessingEnrichmentServiceInputFields;

	[Persisted]
	private List<string> cp_ContentProcessingEnrichmentServiceOutputFields;

	[Persisted]
	private List<string> cp_ContentProcessingEnrichmentServiceHiddenFields;

	[Persisted]
	private List<string> cp_ContentProcessingEnrichmentServiceReadOnlyFields;

	[Persisted]
	private int cp_ContentProcessingEnrichmentServiceTimeout;

	[Persisted]
	private int cp_ContentProcessingEnrichmentServiceMaxFieldSize;

	[Persisted]
	private int cp_ContentProcessingEnrichmentServiceMaxRecordSize;

	[Persisted]
	private string cp_ContentProcessingEnrichmentServiceTrigger;

	[Persisted]
	private FailureMode cp_ContentProcessingEnrichmentServiceFailureMode;

	[Persisted]
	private bool cp_ContentProcessingEnrichmentServiceDebugMode;

	[Persisted]
	private bool cp_ContentProcessingEnrichmentServiceSendRawData;

	[Persisted]
	private int cp_ContentProcessingEnrichmentServiceMaxRawDataSize;

	[Persisted]
	private SearchUnifiedComplianceSettings complianceSettings = new SearchUnifiedComplianceSettings();

	[Persisted]
	private bool searchSettingsDebugLogging;

	[Persisted]
	private FullConstellationState fullConstellationScaleoutState;

	[Persisted]
	private bool runsOnPrimaryFarm;

	[Persisted]
	private string primaryFarmLocation;

	[Persisted]
	private string aadCredentialThumbprint;

	[Persisted]
	private string searchClientId;

	private Scopes scopes;

	private SearchApi searchApi;

	private SearchApi settingsSearchApi;

	private ConsumerCollection consumers;

	private bool isSupportedTopologyInitialized;

	private bool isSupportedTopology = true;

	private object lockObject;

	private bool configOnlyRestore;

	private HashSet<BackupRestoreProperties> dirtyConfigProperties = new HashSet<BackupRestoreProperties>();

	private List<string> shadow_AutomaticallyCreatedStartAddresses;

	private List<string> shadow_QueryAccessList;

	private List<int> shadow_qp_PluggableSecurityTrimmerIds;

	private List<string> shadow_qp_PluggableSecurityTrimmerTypeNames;

	private List<string> shadow_qp_PluggableSecurityTrimmerProperties;

	private List<bool> shadow_qp_PluggableSecurityTrimmerIsPrePhase;

	private List<Guid> shadow_FarmIdsForAlerts;

	private UrlZoneOverride urlZoneOverride;

	private List<SearchSetting> searchSettings;

	private QueryLogSettings queryLogSettings;

	private IdNameMapping clientTypeMap;

	private SearchAnalyticsSettings saSettings;

	private TenantClassificationAccessor tenantClassificationAccessor;

	private QueryPerformanceCounterManager m_queryPerformanceCounterManager;

	internal StringSearchSetting ImsQueryInternalUri;

	private object systemManagerLocationsLock = new object();

	private Lease systemManagerLease;

	private List<Uri> systemManagerLocations;

	internal AdminComponent adminComponent;

	[Persisted]
	private string searchQueryEndpointUri;

	[Persisted]
	private int appState;

	private CrawlStoreCollection crawlStores;

	private LinksStoreCollection linksStores;

	private CrawlComponentCollection crawlComponents;

	private AnalyticsReportingStoreCollection analyticsReportingStores;

	private _ImsQueryInternalType imsQueryInternal;

	private IImsService imsHttpClient;

	[Persisted]
	private bool _EnableIMS = true;

	private ScopesDatabase scopesDatabase;

	private ISchemaOperations schemaOperations;

	private AnalyticsServiceApplication analyticsServiceApplicationImpl;

	[Persisted(/*Could not decode attribute arguments.*/)]
	private List<SearchAnalyticsReportingDatabase> analyticsReportingDatabases = new List<SearchAnalyticsReportingDatabase>();

	private Dictionary<string, QueryAggregatorFilterType> categoryToFilterTypeMap = new Dictionary<string, QueryAggregatorFilterType>
	{
		{
			"TenantId",
			QueryAggregatorFilterType.TenantId
		},
		{
			"ApplicationType",
			QueryAggregatorFilterType.ApplicationType
		},
		{
			"ResultPageUrl",
			QueryAggregatorFilterType.ResultPageUrl
		},
		{
			"ImsFlow",
			QueryAggregatorFilterType.ImsFlow
		},
		{
			"QueryTags",
			QueryAggregatorFilterType.CustomTags
		},
		{
			"Constellation",
			QueryAggregatorFilterType.Constellation
		}
	};

	private DiscoveryManager discoveryManager;

	[Persisted]
	private bool useSimpleSchemaUI;

	[Persisted]
	private bool latencyBasedQueryThrottling;

	[Persisted]
	private bool cpuBasedQueryThrottling;

	[Persisted]
	private bool loadBasedQueryThrottling;

	private ExportImportManager _packageManager;

	private static readonly Lazy<PushTenantHandler> pushTenantHandler = new Lazy<PushTenantHandler>(() => new PushTenantHandler(50000, 1800000));

	private EmailDigestHandler emailDigestHandler;

	[Persisted]
	private string _ScsEndpoint;

	[Persisted]
	private string _ScsMigrationEndpoint;

	[Persisted]
	private string _ScsContentFarmId;

	[Persisted]
	private string _ScsFarmId;

	[Persisted]
	private string _ScsEchoFarmId;

	[Persisted]
	private string _ScsServiceTenant;

	[Persisted]
	private string _SPOServiceTenantID;

	[Persisted]
	private string _ScsTestId;

	[Persisted]
	private string _ScsProfileFlows;

	[Persisted]
	private int _ScsFlows = int.MinValue;

	[Persisted]
	private int _ScsGetWorkThreads = int.MinValue;

	[Persisted]
	private int _ScsSendUpdateThreads = int.MinValue;

	[Persisted]
	private string _ScsAnalyticsEndpoint;

	[Persisted]
	private string _ScsAuthRealm;

	[Persisted]
	private string _ScsPushServiceLocation;

	private static readonly int DefaultEncryptionCertificateMaxAgeInDays = 365;

	private static readonly string DefaultEncryptionCertificateMaxAgePropertyName = "SearchContentService_CertificateMaxAge";

	private ViralNotificationHandler viralNotificationHandler;

	public Microsoft.Office.Server.Search.Administration.DataConsistency.DataConsistency DataConsistency => new Microsoft.Office.Server.Search.Administration.DataConsistency.DataConsistency(this);

	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchServiceApplication_TypeName_Text);

	public Microsoft.Office.Server.Search.Query.SearchProvider DefaultSearchProvider
	{
		get
		{
			return defaultSearchProvider;
		}
		set
		{
			if (!Enum.IsDefined(typeof(Microsoft.Office.Server.Search.Query.SearchProvider), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(Microsoft.Office.Server.Search.Query.SearchProvider));
			}
			defaultSearchProvider = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.DefaultSearchProvider);
		}
	}

	public LocationConfigurationCollection LocationConfigurations
	{
		get
		{
			SearchAdminUtils.ThrowIfConnectorSearchApplication(this);
			return GetLocationConfigurationsInternal(refreshCache: false);
		}
	}

	public string AlertNotificationFormat
	{
		get
		{
			return alertNotificationFormat;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			string text = value;
			text = ((text != null) ? text.Trim() : string.Empty);
			if (text.Equals(AlertNotificationFormat, StringComparison.InvariantCultureIgnoreCase))
			{
				return;
			}
			if (text.Length > 0)
			{
				XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
				try
				{
					using XmlReader stylesheet = XmlReader.Create(new StringReader(text));
					xslCompiledTransform.Load(stylesheet, new XsltSettings(), null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1684747364u, ULSCat.msoulscat_SEARCH_Admin, ex, StringResourceManager.GetString(LocStringId.SearchAlert_CustomAlertsXslLoadFailed_Error));
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.SearchAlert_CustomAlertsXslLoadFailed_Error), ex);
				}
			}
			alertNotificationFormat = text;
			dirtyConfigProperties.Add(BackupRestoreProperties.AlertNotificationFormat);
			alertNotificationFormatVersion = alertNotificationFormatVersion % int.MaxValue + 1;
			dirtyConfigProperties.Add(BackupRestoreProperties.AlertNotificationFormatVersion);
		}
	}

	[Obsolete("QueryLoggingEnabled is obsolete. Use QueryLogSettings instead")]
	public bool QueryLoggingEnabled
	{
		get
		{
			return QueryLogSettings.QLogEnabled;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			QueryLogSettings.QLogEnabled = value;
		}
	}

	public bool CloudIndex
	{
		get
		{
			return cloudIndex;
		}
		private set
		{
			cloudIndex = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.CloudIndex);
		}
	}

	public bool QuerySuggestionsEnabled
	{
		get
		{
			return querySuggestionsEnabled;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			querySuggestionsEnabled = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.QuerySuggestionsEnabled);
		}
	}

	public bool PersonalQuerySuggestionsEnabled
	{
		get
		{
			return personalQuerySuggestionsEnabled;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			personalQuerySuggestionsEnabled = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.PersonalQuerySuggestionsEnabled);
		}
	}

	public string SearchCenterUrl
	{
		get
		{
			return searchCenterUrl;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			ULS.SendTraceTag(1922384u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Setting SearchCenterUrl property to '{0}' on application '{1}'...", value, ((SPPersistedObject)this).DisplayName);
			searchCenterUrl = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SearchCenterUrl);
		}
	}

	public string SharedSearchBoxSettings
	{
		get
		{
			return sharedSearchBoxSettings;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			ULS.SendTraceTag(1922385u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Setting SharedSearchBoxSettings property to '{0}' on application '{1}'...", value, ((SPPersistedObject)this).DisplayName);
			sharedSearchBoxSettings = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SharedSearchBoxSettings);
		}
	}

	public UrlZoneOverride UrlZoneOverride
	{
		get
		{
			if (urlZoneOverride == null)
			{
				if (urlZoneOverrideMap == null)
				{
					urlZoneOverrideMap = new Dictionary<SPUrlZone, Dictionary<string, string>>();
				}
				urlZoneOverride = new UrlZoneOverride(urlZoneOverrideMap, NotifyUrlZoneMapUpdate);
			}
			return urlZoneOverride;
		}
		private set
		{
			urlZoneOverride = value;
		}
	}

	public int HeadQueryFrequencyThreshold
	{
		get
		{
			return headQueryFrequencyThreshold;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			headQueryFrequencyThreshold = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.HeadQueryFrequencyThreshold);
		}
	}

	public bool NameNormalizationEnabled
	{
		get
		{
			return nameNormalizationEnabled;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			nameNormalizationEnabled = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.NameNormalizationEnabled);
		}
	}

	public int NameNormalizationPreferredNamePID
	{
		get
		{
			return nameNormalizationPreferredNamePID;
		}
		set
		{
			nameNormalizationPreferredNamePID = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.NameNormalizationPreferredNamePID);
		}
	}

	public string SearchContentServiceEndpoint
	{
		get
		{
			return searchContentServiceEndpoint;
		}
		set
		{
			searchContentServiceEndpoint = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SearchContentServiceEndpoint);
		}
	}

	public bool SharedServiceMonitoringEnabled
	{
		get
		{
			return sharedServiceMonitoringEnabled;
		}
		set
		{
			sharedServiceMonitoringEnabled = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SharedServiceMonitoringEnabled);
		}
	}

	public int SharedServiceMonitoringInterval
	{
		get
		{
			return sharedServiceMonitoringInterval;
		}
		set
		{
			sharedServiceMonitoringInterval = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SharedServiceMonitoringInterval);
		}
	}

	public string SharedServiceMonitoringSpecification
	{
		get
		{
			return sharedServiceMonitoringSpecification;
		}
		set
		{
			sharedServiceMonitoringSpecification = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SharedServiceMonitoringSpecification);
		}
	}

	public Guid SharedServiceMonitoringTenant
	{
		get
		{
			return sharedServiceMonitoringTenant;
		}
		set
		{
			sharedServiceMonitoringTenant = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SharedServiceMonitoringTenant);
		}
	}

	public QueryLogSettings QueryLogSettings
	{
		get
		{
			if (queryLogSettings == null)
			{
				lock (LockObject)
				{
					if (queryLogSettings == null)
					{
						queryLogSettings = new QueryLogSettings(this);
					}
				}
			}
			return queryLogSettings;
		}
	}

	internal QueryLogSettings QueryLogSettingsValue
	{
		get
		{
			return queryLogSettings;
		}
		set
		{
			queryLogSettings = value;
		}
	}

	internal SearchAnalyticsSettings SearchAnalyticsSettings
	{
		get
		{
			if (saSettings == null)
			{
				lock (LockObject)
				{
					if (saSettings == null)
					{
						saSettings = new SearchAnalyticsSettings(this);
					}
				}
			}
			return saSettings;
		}
	}

	internal SearchAnalyticsSettings SearchAnalyticsSettingsValue
	{
		get
		{
			return saSettings;
		}
		set
		{
			saSettings = value;
		}
	}

	public bool DiacriticSensitive
	{
		get
		{
			return diacriticSensitive;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			if (value != diacriticSensitive)
			{
				ULS.SendTraceTag(1684747365u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing the DiacriticSensitive property to '{0}' on application '{1}'...", value.ToString(), ((SPPersistedObject)this).DisplayName);
				diacriticSensitive = value;
				dirtyConfigProperties.Add(BackupRestoreProperties.DiacriticSensitive);
			}
		}
	}

	public bool VerboseQueryMonitoring
	{
		get
		{
			return verboseQueryMonitoring;
		}
		set
		{
			if (value != verboseQueryMonitoring)
			{
				ULS.SendTraceTag(1684747366u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing value of VerboseQueryMonitoring from '{0}' to '{1}'", verboseQueryMonitoring.ToString(), value.ToString());
				verboseQueryMonitoring = value;
				dirtyConfigProperties.Add(BackupRestoreProperties.VerboseQueryMonitoring);
			}
		}
	}

	public bool VerboseSubFlowTiming
	{
		get
		{
			return verboseSubFlowTiming;
		}
		set
		{
			if (value != verboseSubFlowTiming)
			{
				ULS.SendTraceTag(2101665u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing value of VerboseSubFlowTiming from '{0}' to '{1}'", verboseSubFlowTiming.ToString(), value.ToString());
				verboseSubFlowTiming = value;
				dirtyConfigProperties.Add(BackupRestoreProperties.VerboseSubFlowTiming);
			}
		}
	}

	public string ApplicationName => applicationName;

	public SearchAdminDatabase SearchAdminDatabase
	{
		get
		{
			if (searchAdminDatabaseId == Guid.Empty)
			{
				return null;
			}
			return ((SPPersistedObject)this).Farm.GetObject(searchAdminDatabaseId) as SearchAdminDatabase;
		}
		set
		{
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("value");
			}
			SearchAdminDatabase searchAdminDatabase = SearchAdminDatabase;
			if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
			{
				SearchAdminUtils.ValidateDatabaseMove(this, searchAdminDatabase, value);
			}
			ULS.SendTraceTag(1684747367u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}': Changing the Search Admin database from '{1}' ('{2}') to '{3}' ('{4}').", ((SPPersistedObject)this).Name, (!((SPPersistedObject)(object)searchAdminDatabase == (SPPersistedObject)null)) ? ((SPPersistedObject)searchAdminDatabase).Name : ((searchAdminDatabaseId == Guid.Empty) ? "none" : "no match for this id"), (searchAdminDatabaseId == Guid.Empty) ? "none" : searchAdminDatabaseId.ToString(), ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Id.ToString());
			searchApi = null;
			settingsSearchApi = null;
			UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Update : Updates searchAdminDatabaseId.", delegate
			{
				searchAdminDatabaseId = ((SPPersistedObject)value).Id;
				((SPPersistedObject)this).Update();
			}, delegate
			{
				SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
				searchServiceApplication.searchAdminDatabaseId = ((SPPersistedObject)value).Id;
				((SPPersistedObject)searchServiceApplication).Update();
			}, 3);
		}
	}

	internal SqlSession SearchSettingsStoreSqlSession
	{
		get
		{
			if (SearchAdminUtils.IsSpo() && (SPPersistedObject)(object)SearchSettingsDatabase != (SPPersistedObject)null)
			{
				return SearchSettingsDatabase.SqlSession;
			}
			if (!((SPPersistedObject)(object)SearchAdminDatabase == (SPPersistedObject)null))
			{
				return SearchAdminDatabase.SqlSession;
			}
			return null;
		}
	}

	public SearchSettingsDatabase SearchSettingsDatabase
	{
		get
		{
			if (searchSettingsDatabaseId == Guid.Empty)
			{
				return null;
			}
			return ((SPPersistedObject)this).Farm.GetObject(searchSettingsDatabaseId) as SearchSettingsDatabase;
		}
		set
		{
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("value");
			}
			SearchSettingsDatabase searchSettingsDatabase = SearchSettingsDatabase;
			if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null)
			{
				SearchAdminUtils.ValidateDatabaseMove(this, searchSettingsDatabase, value);
			}
			ULS.SendTraceTag(5793503u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}': Changing the Search Settings database from '{1}' ('{2}') to '{3}' ('{4}').", ((SPPersistedObject)this).Name, (!((SPPersistedObject)(object)searchSettingsDatabase == (SPPersistedObject)null)) ? ((SPPersistedObject)searchSettingsDatabase).Name : ((searchSettingsDatabaseId == Guid.Empty) ? "none" : "no match for this id"), (searchSettingsDatabaseId == Guid.Empty) ? "none" : searchSettingsDatabaseId.ToString(), ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Id.ToString());
			UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Update : Updates searchSettingsDatabaseId.", delegate
			{
				searchSettingsDatabaseId = ((SPPersistedObject)value).Id;
				((SPPersistedObject)this).Update();
			}, delegate
			{
				SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
				searchServiceApplication.searchSettingsDatabaseId = ((SPPersistedObject)value).Id;
				((SPPersistedObject)searchServiceApplication).Update();
			}, 3);
		}
	}

	public uint CrawlLogCleanupIntervalInDays
	{
		get
		{
			return crawlLogCleanupIntervalInDays;
		}
		set
		{
			if (value < 1)
			{
				crawlLogCleanupIntervalInDays = 1u;
			}
			else
			{
				crawlLogCleanupIntervalInDays = value;
			}
		}
	}

	public int DefaultQueryTimeout
	{
		get
		{
			return defaultQueryTimeout;
		}
		set
		{
			if (value <= 0 || value > MaxQueryTimeout)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(1978442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing DefaultQueryTimeout from {0} to {1}", new object[2] { defaultQueryTimeout, value }));
			defaultQueryTimeout = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.DefaultQueryTimeout);
		}
	}

	public int MaxQueryTimeout
	{
		get
		{
			return maxQueryTimeout;
		}
		set
		{
			if (value < DefaultQueryTimeout)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(1978443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing MaxQueryTimeout from {0} to {1}", new object[2] { maxQueryTimeout, value }));
			maxQueryTimeout = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.MaxQueryTimeout);
		}
	}

	public int MinimumPartialQueryTimeout
	{
		get
		{
			return minimumPartialQueryTimeout;
		}
		set
		{
			if (value != minimumPartialQueryTimeout)
			{
				if (value >= DefaultQueryTimeout)
				{
					throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, "MinimumPartialQueryTimeout set to value higher than the DefaultTimeout ({0}).", new object[1] { DefaultQueryTimeout }));
				}
				if (value >= 0 && value < 500)
				{
					throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, "The lowest allowed value for MinimumPartialQueryTimeout is {0}.", new object[1] { 500 }));
				}
				ULS.SendTraceTag(4208022u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing MinimumPartialQueryTimeout from {0} to {1}.", new object[2] { minimumPartialQueryTimeout, value }));
				minimumPartialQueryTimeout = value;
				dirtyConfigProperties.Add(BackupRestoreProperties.MinimumPartialQueryTimeout);
			}
			else
			{
				ULS.SendTraceTag(4208023u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"Ignoring redundant request to set MinimumPartialQueryTimeout to {value}.");
			}
		}
	}

	public int MaxKeywordQueryTextLength
	{
		get
		{
			return maxKeywordQueryTextLength;
		}
		set
		{
			if (value <= 0 || value > 20480)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(1978444u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing MaxKeywordQueryTextLength from {0} to {1}", new object[2] { maxKeywordQueryTextLength, value }));
			maxKeywordQueryTextLength = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.MaxKeywordQueryTextLength);
		}
	}

	public int DiscoveryMaxKeywordQueryTextLength
	{
		get
		{
			return discoveryMaxKeywordQueryTextLength;
		}
		set
		{
			if (value <= 0 || value > 20480)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(2229141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing DiscoveryMaxKeywordQueryTextLength from {0} to {1}", new object[2] { discoveryMaxKeywordQueryTextLength, value }));
			discoveryMaxKeywordQueryTextLength = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.DiscoveryMaxKeywordQueryTextLength);
		}
	}

	public int DiscoveryMaxRowLimit
	{
		get
		{
			return discoveryMaxRowLimit;
		}
		set
		{
			if (value <= 0 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(2471692u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing DiscoveryMaxRowLimit from {0} to {1}", new object[2] { discoveryMaxRowLimit, value }));
			discoveryMaxRowLimit = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.DiscoveryMaxRowLimit);
		}
	}

	public int SPHomeMaxKeywordQueryTextLength
	{
		get
		{
			return spHomeMaxQueryTextLength;
		}
		set
		{
			if (value <= 0 || value > 20480)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(23998869u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing SPHomeMaxKeywordQueryTextLength from {0} to {1}", new object[2] { spHomeMaxQueryTextLength, value }));
			spHomeMaxQueryTextLength = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SPHomeMaxQueryTextLength);
		}
	}

	public int MaxRowLimit
	{
		get
		{
			return maxRowLimit;
		}
		set
		{
			if (value <= 0 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(2495005u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing MaxRowLimit from {0} to {1}", new object[2] { maxRowLimit, value }));
			maxRowLimit = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.MaxRowLimit);
		}
	}

	public int MaxRankingModels
	{
		get
		{
			return maxRankingModels;
		}
		set
		{
			if (value <= 0 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ULS.SendTraceTag(2209414u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing MaxRankingModels from {0} to {1}", new object[2] { maxRankingModels, value }));
			maxRankingModels = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.MaxRankingModels);
		}
	}

	public bool AllowQueryDebugMode
	{
		get
		{
			return allowQueryDebugMode;
		}
		set
		{
			ULS.SendTraceTag(2488349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing AllowQueryDebugMode from {0} to {1}", new object[2] { allowQueryDebugMode, value }));
			allowQueryDebugMode = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.AllowQueryDebugMode);
		}
	}

	public bool AllowPartialResults
	{
		get
		{
			return allowPartialResults;
		}
		set
		{
			ULS.SendTraceTag(9188550u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing AllowPartialResults from {0} to {1}", new object[2] { allowPartialResults, value }));
			allowPartialResults = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.AllowPartialResults);
		}
	}

	public FullConstellationState FullConstellationScaleoutState
	{
		get
		{
			return fullConstellationScaleoutState;
		}
		set
		{
			if (SearchAdminUtils.IsSpo())
			{
				ULS.SendTraceTag(24261064u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing FullConstellationScaleoutState from {0} to {1}", new object[2] { fullConstellationScaleoutState, value }));
				if (fullConstellationScaleoutState != FullConstellationState.Transitioned)
				{
					fullConstellationScaleoutState = value;
				}
				else
				{
					ULS.SendTraceTag(25277654u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Not permitted to change FullConstellationScaleoutState from Transitioned to anything else");
				}
			}
		}
	}

	public bool RunsOnPrimaryFarm
	{
		get
		{
			if (!string.IsNullOrEmpty(primaryFarmLocation))
			{
				return runsOnPrimaryFarm;
			}
			ULS.SendTraceTag(34927808u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Primaryfarmlocation is not set on SSA, returning true.");
			return true;
		}
		set
		{
			runsOnPrimaryFarm = value;
			ULS.SendTraceTag(34927809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Updated primary farm state on SSA to {0}, primaryfarmlocation {1}", runsOnPrimaryFarm, primaryFarmLocation);
		}
	}

	public string PrimaryFarmLocation
	{
		get
		{
			if (string.IsNullOrEmpty(primaryFarmLocation))
			{
				ULS.SendTraceTag(34927810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Primaryfarmlocation is not set on SSA.");
			}
			return primaryFarmLocation;
		}
		set
		{
			primaryFarmLocation = value;
			ULS.SendTraceTag(34927811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Updated primaryfarmlocation on SSA to {0}, runsonprimaryfarm is {1}", primaryFarmLocation, runsOnPrimaryFarm);
		}
	}

	public bool SearchSettingsDebugLogging
	{
		get
		{
			return searchSettingsDebugLogging;
		}
		set
		{
			ULS.SendTraceTag(19792390u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing SearchSettingsDebugLogging from {0} to {1}", new object[2] { searchSettingsDebugLogging, value }));
			searchSettingsDebugLogging = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SearchSettingsDebugLogging);
		}
	}

	public bool DisablePreviewMetadataSubmission
	{
		get
		{
			return disablePreviewMetadataSubmission;
		}
		set
		{
			ULS.SendTraceTag(5285840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing DisablePreviewMetadataSubmission from {0} to {1}", new object[2] { disablePreviewMetadataSubmission, value }));
			disablePreviewMetadataSubmission = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.DisablePreviewMetadataSubmission);
		}
	}

	public bool ResetSynonymWeightToOne
	{
		get
		{
			return resetSynonymWeightToOne;
		}
		set
		{
			ULS.SendTraceTag(20525721u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing ResetSynonymWeightToOne from {0} to {1}", new object[2] { resetSynonymWeightToOne, value }));
			resetSynonymWeightToOne = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ResetSynonymWeightToOne);
		}
	}

	public string AadCredentialThumbprint
	{
		get
		{
			return aadCredentialThumbprint;
		}
		set
		{
			ULS.SendTraceTag(36512197u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing AadCredentialThumbprint from {0} to {1}", new object[2] { aadCredentialThumbprint, value }));
			aadCredentialThumbprint = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.AadCredentialThumbprint);
		}
	}

	public string SearchClientId
	{
		get
		{
			return searchClientId;
		}
		set
		{
			ULS.SendTraceTag(36512198u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Changing SearchClientId from {0} to {1}", new object[2] { searchClientId, value }));
			searchClientId = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.SearchClientId);
		}
	}

	public int AllowedMaxRowLimitSp14 => 10000;

	public int ProbeTimeout
	{
		get
		{
			if (probeTimeout == 0)
			{
				probeTimeout = 500;
			}
			return probeTimeout;
		}
		set
		{
			probeTimeout = value;
		}
	}

	public int ProbeInterval
	{
		get
		{
			if (probeInterval == 0)
			{
				probeInterval = 15000;
			}
			return probeInterval;
		}
		set
		{
			probeInterval = value;
		}
	}

	public int DynamicGroupsLimit
	{
		get
		{
			if (dynamicGroupsLimit == 0)
			{
				dynamicGroupsLimit = 1000;
			}
			return dynamicGroupsLimit;
		}
		set
		{
			dynamicGroupsLimit = value;
		}
	}

	public int DynamicGroupsCacheSize
	{
		get
		{
			if (dynamicGroupsCacheSize == 0)
			{
				dynamicGroupsCacheSize = 9000;
			}
			return dynamicGroupsCacheSize;
		}
		set
		{
			dynamicGroupsCacheSize = value;
		}
	}

	public int DynamicGroupsCacheTime
	{
		get
		{
			if (dynamicGroupsCacheTime == 0)
			{
				dynamicGroupsCacheTime = 900;
			}
			return dynamicGroupsCacheTime;
		}
		set
		{
			dynamicGroupsCacheTime = value;
		}
	}

	public int ClaimMappingTenantCacheLifetime
	{
		get
		{
			if (claimMappingTenantCacheLifetime == 0)
			{
				claimMappingTenantCacheLifetime = 480;
			}
			return claimMappingTenantCacheLifetime;
		}
		set
		{
			claimMappingTenantCacheLifetime = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ClaimMappingTenantCacheLifetime);
		}
	}

	public int ClaimMappingTenantCacheSize
	{
		get
		{
			if (claimMappingTenantCacheSize == 0)
			{
				claimMappingTenantCacheSize = 10000;
			}
			return claimMappingTenantCacheSize;
		}
		set
		{
			claimMappingTenantCacheSize = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ClaimMappingTenantCacheSize);
		}
	}

	public int ClaimMappingClaimCacheLifetime
	{
		get
		{
			if (claimMappingClaimCacheLifetime == 0)
			{
				claimMappingClaimCacheLifetime = int.MaxValue;
			}
			return claimMappingClaimCacheLifetime;
		}
		set
		{
			claimMappingClaimCacheLifetime = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ClaimMappingClaimCacheLifetime);
		}
	}

	public int ClaimMappingClaimCacheMaxSize
	{
		get
		{
			if (claimMappingClaimCacheMaxSize == 0)
			{
				claimMappingClaimCacheMaxSize = 10000;
			}
			return claimMappingClaimCacheMaxSize;
		}
		set
		{
			claimMappingClaimCacheMaxSize = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ClaimMappingClaimCacheMaxSize);
		}
	}

	public int ClaimMappingClaimCacheSizeRatio
	{
		get
		{
			if (claimMappingClaimCacheSizeRatio == 0)
			{
				claimMappingClaimCacheSizeRatio = 10;
			}
			return claimMappingClaimCacheSizeRatio;
		}
		set
		{
			claimMappingClaimCacheSizeRatio = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ClaimMappingClaimCacheSizeRatio);
		}
	}

	public int IndexedSchemaQueryTimeout
	{
		get
		{
			if (indexedSchemaQueryTimeout == 0)
			{
				indexedSchemaQueryTimeout = 15000;
			}
			return indexedSchemaQueryTimeout;
		}
		set
		{
			indexedSchemaQueryTimeout = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.IndexedSchemaQueryTimeout);
		}
	}

	public TenantClassificationAccessor TenantClassificationAccessor
	{
		get
		{
			if (tenantClassificationAccessor == null)
			{
				lock (LockObject)
				{
					if (tenantClassificationAccessor == null)
					{
						tenantClassificationAccessor = new TenantClassificationAccessor(this);
					}
				}
			}
			return tenantClassificationAccessor;
		}
	}

	internal SearchService SearchService => SearchService.GetService(((SPPersistedObject)this).Farm);

	internal static ReadOnlyCollection<SearchServiceApplication> LocalSearchServiceApplications
	{
		get
		{
			List<SearchServiceApplication> list = new List<SearchServiceApplication>();
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
				if (!((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null))
				{
					list.Add(searchServiceApplication);
				}
			}
			return new ReadOnlyCollection<SearchServiceApplication>(list);
		}
	}

	internal int BackupTopologyComponentsCount => backupTopologyComponentsCount;

	internal List<int> PluggableSecurityTrimmerIds
	{
		get
		{
			if (qp_PluggableSecurityTrimmerIds == null)
			{
				lock (LockObject)
				{
					if (qp_PluggableSecurityTrimmerIds == null)
					{
						qp_PluggableSecurityTrimmerIds = new List<int>();
					}
				}
			}
			if (shadow_qp_PluggableSecurityTrimmerIds == null)
			{
				CopyList(qp_PluggableSecurityTrimmerIds, ref shadow_qp_PluggableSecurityTrimmerIds);
			}
			return qp_PluggableSecurityTrimmerIds;
		}
		set
		{
			qp_PluggableSecurityTrimmerIds = value;
		}
	}

	internal List<string> PluggableSecurityTrimmerTypeNames
	{
		get
		{
			if (qp_PluggableSecurityTrimmerTypeNames == null)
			{
				lock (LockObject)
				{
					if (qp_PluggableSecurityTrimmerTypeNames == null)
					{
						qp_PluggableSecurityTrimmerTypeNames = new List<string>();
					}
				}
			}
			if (shadow_qp_PluggableSecurityTrimmerTypeNames == null)
			{
				CopyList(qp_PluggableSecurityTrimmerTypeNames, ref shadow_qp_PluggableSecurityTrimmerTypeNames);
			}
			return qp_PluggableSecurityTrimmerTypeNames;
		}
		set
		{
			qp_PluggableSecurityTrimmerTypeNames = value;
		}
	}

	internal List<string> PluggableSecurityTrimmerProperties
	{
		get
		{
			if (qp_PluggableSecurityTrimmerProperties == null)
			{
				lock (LockObject)
				{
					if (qp_PluggableSecurityTrimmerProperties == null)
					{
						qp_PluggableSecurityTrimmerProperties = new List<string>();
					}
				}
			}
			if (shadow_qp_PluggableSecurityTrimmerProperties == null)
			{
				CopyList(qp_PluggableSecurityTrimmerProperties, ref shadow_qp_PluggableSecurityTrimmerProperties);
			}
			return qp_PluggableSecurityTrimmerProperties;
		}
		set
		{
			qp_PluggableSecurityTrimmerProperties = value;
		}
	}

	internal List<bool> PluggableSecurityTrimmerIsPrePhase
	{
		get
		{
			if (qp_PluggableSecurityTrimmerIsPrePhase == null)
			{
				lock (LockObject)
				{
					if (qp_PluggableSecurityTrimmerIsPrePhase == null)
					{
						qp_PluggableSecurityTrimmerIsPrePhase = new List<bool>();
					}
				}
			}
			if (shadow_qp_PluggableSecurityTrimmerIsPrePhase == null)
			{
				CopyList(qp_PluggableSecurityTrimmerIsPrePhase, ref shadow_qp_PluggableSecurityTrimmerIsPrePhase);
			}
			if (EnumerableHelper.Count((IEnumerable)qp_PluggableSecurityTrimmerIsPrePhase) != EnumerableHelper.Count((IEnumerable)qp_PluggableSecurityTrimmerTypeNames))
			{
				for (int i = 0; i < EnumerableHelper.Count((IEnumerable)qp_PluggableSecurityTrimmerTypeNames); i++)
				{
					qp_PluggableSecurityTrimmerIsPrePhase.Add(item: false);
				}
			}
			return qp_PluggableSecurityTrimmerIsPrePhase;
		}
		set
		{
			qp_PluggableSecurityTrimmerIsPrePhase = value;
		}
	}

	internal string ContentProcessingEnrichmentServiceEndpoint
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceEndpoint;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceEndpoint = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceEndpoint);
		}
	}

	internal string ContentProcessingEnrichmentServiceTrigger
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceTrigger;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceTrigger = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceTrigger);
		}
	}

	internal int ContentProcessingEnrichmentServiceTimeout
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceTimeout;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceTimeout = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceTimeout);
		}
	}

	internal List<string> ContentProcessingEnrichmentServiceInputFields
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceInputFields;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceInputFields = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceInputFields);
		}
	}

	internal List<string> ContentProcessingEnrichmentServiceOutputFields
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceOutputFields;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceOutputFields = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceOutputFields);
		}
	}

	internal List<string> ContentProcessingEnrichmentServiceHiddenFields
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceHiddenFields;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceHiddenFields = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceHiddenFields);
		}
	}

	internal List<string> ContentProcessingEnrichmentServiceReadOnlyFields
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceReadOnlyFields;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceReadOnlyFields = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceReadOnlyFields);
		}
	}

	internal int ContentProcessingEnrichmentServiceMaxFieldSize
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceMaxFieldSize;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceMaxFieldSize = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxFieldSize);
		}
	}

	internal int ContentProcessingEnrichmentServiceMaxRecordSize
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceMaxRecordSize;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceMaxRecordSize = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxRecordSize);
		}
	}

	internal FailureMode ContentProcessingEnrichmentServiceFailureMode
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceFailureMode;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceFailureMode = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceFailureMode);
		}
	}

	internal bool ContentProcessingEnrichmentServiceDebugMode
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceDebugMode;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceDebugMode = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceDebugMode);
		}
	}

	internal bool ContentProcessingEnrichmentServiceSendRawData
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceSendRawData;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceSendRawData = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceSendRawData);
		}
	}

	internal int ContentProcessingEnrichmentServiceMaxRawDataSize
	{
		get
		{
			return cp_ContentProcessingEnrichmentServiceMaxRawDataSize;
		}
		set
		{
			cp_ContentProcessingEnrichmentServiceMaxRawDataSize = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxRawDataSize);
		}
	}

	internal bool OfficeGraphAzureBrokerEnabled
	{
		get
		{
			return officeGraphAzureBrokerEnabled;
		}
		set
		{
			ULS.SendTraceTag(17129681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OfficeGraphAzureBroker : OfficeGraphAzureBrokerEnabled SSA property set to {0}.", value.ToString());
			officeGraphAzureBrokerEnabled = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.OfficeGraphAzureBrokerEnabled);
		}
	}

	public long HybridTenantMaxQuota
	{
		get
		{
			return hybridTenantMaxQuota;
		}
		set
		{
			hybridTenantMaxQuota = (int)value;
			dirtyConfigProperties.Add(BackupRestoreProperties.HybridTenantMaxQuota);
		}
	}

	public long HybridTenantMinQuota
	{
		get
		{
			return hybridTenantMinQuota;
		}
		set
		{
			hybridTenantMinQuota = (int)value;
			dirtyConfigProperties.Add(BackupRestoreProperties.HybridTenantMinQuota);
		}
	}

	public long HybridTenantQuotaBufferPercent
	{
		get
		{
			return hybridTenantQuotaBufferPercent;
		}
		set
		{
			hybridTenantQuotaBufferPercent = (int)value;
			dirtyConfigProperties.Add(BackupRestoreProperties.HybridTenantQuotaBufferPercent);
		}
	}

	internal bool IsConfigurationOnline
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			ULS.SendTraceTag(1684747368u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "IsConfigurationOnline: SearchServiceApplication '{0}' status is '{1}'. Search admin database status is '{2}'.", ((SPPersistedObject)this).Name, ((object)((SPPersistedObject)this).Status).ToString(), ((SPPersistedObject)(object)SearchAdminDatabase == (SPPersistedObject)null) ? "none" : ((object)((SPPersistedObject)SearchAdminDatabase).Status).ToString());
			if ((int)((SPPersistedObject)this).Status == 0 && (SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null && (int)((SPPersistedObject)SearchAdminDatabase).Status == 0)
			{
				return true;
			}
			return false;
		}
	}

	internal bool IsAdminDBOnline
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			bool flag = false;
			if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null && (int)((SPPersistedObject)SearchAdminDatabase).Status == 0)
			{
				flag = true;
			}
			ULS.SendTraceTag(1718640946u, ULSCat.msoulscat_SEARCH_Admin, flag ? ULSTraceLevel.VerboseEx : ULSTraceLevel.Verbose, "IsAdminDBOnline: the status of search admin database on SearchServiceApplication '{0}' is '{1}'.", ((SPPersistedObject)this).Name, ((SPPersistedObject)(object)SearchAdminDatabase == (SPPersistedObject)null) ? "none" : ((object)((SPPersistedObject)SearchAdminDatabase).Status).ToString());
			return flag;
		}
	}

	[Obsolete("Only used to track the value left over from previous versions.")]
	internal string IndexLocation
	{
		get
		{
			if (indexLocation == null || indexLocation.Trim().Length == 0)
			{
				return null;
			}
			return indexLocation.Trim().TrimEnd('\\');
		}
	}

	public bool AlertsEnabled
	{
		get
		{
			return alertsEnabled;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			if (value != alertsEnabled)
			{
				ULS.SendTraceTag(1684747369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing value of AlertsEnabled from '{0}' to '{1}'", alertsEnabled.ToString(), value.ToString());
				alertsEnabled = value;
				dirtyConfigProperties.Add(BackupRestoreProperties.AlertsEnabled);
			}
		}
	}

	public List<Guid> FarmIdsForAlerts
	{
		get
		{
			lock (LockObject)
			{
				if (farmIdsForAlerts == null)
				{
					return null;
				}
				if (shadow_FarmIdsForAlerts == null)
				{
					CopyList(farmIdsForAlerts, ref shadow_FarmIdsForAlerts);
				}
				return new List<Guid>(farmIdsForAlerts);
			}
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			if (value == null || value.Count == 0)
			{
				ULS.SendTraceTag(1718640947u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SetFarmIdsForAlerts: Clearing the FarmIdsForAlerts by setting it to Null.");
				lock (LockObject)
				{
					farmIdsForAlerts = null;
					return;
				}
			}
			List<Guid> list = new List<Guid>();
			foreach (Guid item in value)
			{
				if (!(item == Guid.Empty))
				{
					ULS.SendTraceTag(1718640948u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SetFarmIdsForAlerts: Adding the farm id {0} to the list of FarmIdsForAlerts.", new object[1] { item.ToString() }));
					list.Add(item);
				}
			}
			lock (LockObject)
			{
				farmIdsForAlerts = list;
			}
		}
	}

	public int AlertNotificationQuota
	{
		get
		{
			return alertNotificationQuota;
		}
		set
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
			DataVerification.ThrowIfOutOfRange(value, "AlertNotificationQuota", 1, 1000);
			alertNotificationQuota = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.AlertNotificationQuota);
		}
	}

	internal bool EnableHitHighlighting
	{
		get
		{
			return hitHighLightingEnabled;
		}
		set
		{
			hitHighLightingEnabled = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.EnableHitHighlighting);
		}
	}

	internal DateTime NextDatabaseCleanup
	{
		get
		{
			if (long.TryParse(nextDatabaseCleanup, out var result))
			{
				return new DateTime(result);
			}
			return DateTime.Today;
		}
		set
		{
			nextDatabaseCleanup = value.Ticks.ToString(CultureInfo.InvariantCulture);
			dirtyConfigProperties.Add(BackupRestoreProperties.NextDatabaseCleanup);
		}
	}

	[Obsolete("This method is obsolete and should not be used anywhere.", true)]
	public bool ResetAndEnableAlerts { get; set; }

	internal List<string> AutomaticallyCreatedStartAddresses
	{
		get
		{
			if (automaticallyCreatedStartAddresses == null)
			{
				lock (LockObject)
				{
					if (automaticallyCreatedStartAddresses == null)
					{
						automaticallyCreatedStartAddresses = new List<string>();
					}
				}
			}
			if (shadow_AutomaticallyCreatedStartAddresses == null)
			{
				CopyList(automaticallyCreatedStartAddresses, ref shadow_AutomaticallyCreatedStartAddresses);
			}
			return automaticallyCreatedStartAddresses;
		}
	}

	internal SearchApi SearchApi
	{
		get
		{
			if (searchApi == null)
			{
				lock (LockObject)
				{
					if (searchApi == null)
					{
						searchApi = SearchApiFactory.CreateSearchApi(this);
					}
				}
			}
			return searchApi;
		}
	}

	internal SearchApi SettingsSearchApi
	{
		get
		{
			if (settingsSearchApi == null)
			{
				lock (LockObject)
				{
					if (settingsSearchApi == null)
					{
						settingsSearchApi = SearchApiFactory.CreateSearchApi(ApplicationName, SearchAdminDatabaseConnectionString);
					}
				}
			}
			return settingsSearchApi;
		}
	}

	public bool QueryGraph
	{
		get
		{
			if (SearchAdminUtils.IsSpo())
			{
				return queryGraph;
			}
			if (queryGraph)
			{
				queryGraph = false;
			}
			return false;
		}
		set
		{
			if (SearchAdminUtils.IsSpo())
			{
				queryGraph = value;
				((SPPersistedObject)this).Update();
				return;
			}
			queryGraph = false;
			((SPPersistedObject)this).Update();
			throw new UnsupportedFeatureException("QueryGraph configuration is not supported in on-premise configurations.");
		}
	}

	internal bool NeedsReset
	{
		get
		{
			return needsReset;
		}
		set
		{
			if (value != needsReset)
			{
				ULS.SendTraceTag(1684747371u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing the NeedsReset property to '{0}' on application '{1}'{2}", value.ToString(), ((SPPersistedObject)this).DisplayName, value ? " (the reset operation will also unpause the catalog)" : string.Empty);
				needsReset = value;
			}
		}
	}

	internal bool NeedsResume
	{
		get
		{
			return needsResume;
		}
		set
		{
			if (value != needsResume)
			{
				ULS.SendTraceTag(1684747372u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing the NeedsResume property to '{0}' on application '{1}'", value.ToString(), ((SPPersistedObject)this).DisplayName);
				needsResume = value;
			}
		}
	}

	internal bool NeedsStoreInAdminDB
	{
		get
		{
			return needsStoreInAdminDB;
		}
		set
		{
			if (value != needsStoreInAdminDB)
			{
				ULS.SendTraceTag(1731343482u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing the NeedsStoreInAdminDB property to '{0}' on application '{1}'", value.ToString(), ((SPPersistedObject)this).DisplayName);
				needsStoreInAdminDB = value;
			}
		}
	}

	internal bool BackupIsRunning => (appState & 1) != 0;

	internal bool RestoreIsRunning => (appState & 2) != 0;

	internal bool ActiveRestoreIsRunning
	{
		get
		{
			if (RestoreIsRunning)
			{
				return brStatus != BackupRestoreStatus.RestorePostUpgrade;
			}
			return false;
		}
	}

	internal string SearchAdminDatabaseConnectionString
	{
		get
		{
			if ((SPPersistedObject)(object)SearchAdminDatabase == (SPPersistedObject)null)
			{
				return null;
			}
			return SearchAdminDatabase.SearchDatabaseConnectionString;
		}
	}

	public string SearchSettingsDatabaseConnectionString
	{
		get
		{
			if (SearchAdminUtils.IsSpo() && (SPPersistedObject)(object)SearchSettingsDatabase != (SPPersistedObject)null)
			{
				return ((SPDatabase)SearchSettingsDatabase).DatabaseConnectionString;
			}
			return SearchAdminDatabaseConnectionString;
		}
	}

	internal SearchGathererDatabase UpgradedCrawlStoreDatabase
	{
		get
		{
			if (upgradedCrawlStoreDatabaseId == Guid.Empty)
			{
				return null;
			}
			return ((SPPersistedObject)this).Farm.GetObject(upgradedCrawlStoreDatabaseId) as SearchGathererDatabase;
		}
		set
		{
			ULS.SendTraceTag(1684747375u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}': Changing UpgradedCrawlStoreDatabase database to '{1}' ('{2}').", ((SPPersistedObject)this).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Id.ToString());
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				upgradedCrawlStoreDatabaseId = Guid.Empty;
			}
			else
			{
				upgradedCrawlStoreDatabaseId = ((SPPersistedObject)value).Id;
			}
		}
	}

	internal SearchLinksDatabase UpgradedLinksStoreDatabase
	{
		get
		{
			if (upgradedLinksStoreDatabaseId == Guid.Empty)
			{
				return null;
			}
			return ((SPPersistedObject)this).Farm.GetObject(upgradedLinksStoreDatabaseId) as SearchLinksDatabase;
		}
		set
		{
			ULS.SendTraceTag(1835693621u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}': Changing UpgradedLinksStoreDatabase database to '{1}' ('{2}').", ((SPPersistedObject)this).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Id.ToString());
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				upgradedLinksStoreDatabaseId = Guid.Empty;
			}
			else
			{
				upgradedLinksStoreDatabaseId = ((SPPersistedObject)value).Id;
			}
		}
	}

	internal SearchAnalyticsReportingDatabase UpgradedAnalyticsReportingStoreDatabase
	{
		get
		{
			if (upgradedAnalyticsReportingStoreDatabaseId == Guid.Empty)
			{
				return null;
			}
			return ((SPPersistedObject)this).Farm.GetObject(upgradedAnalyticsReportingStoreDatabaseId) as SearchAnalyticsReportingDatabase;
		}
		set
		{
			ULS.SendTraceTag(1835693622u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}': Changing UpgradedAnalyticsReportingStoreDatabase database to '{1}' ('{2}').", ((SPPersistedObject)this).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Name, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)value).Id.ToString());
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				upgradedAnalyticsReportingStoreDatabaseId = Guid.Empty;
			}
			else
			{
				upgradedAnalyticsReportingStoreDatabaseId = ((SPPersistedObject)value).Id;
			}
		}
	}

	internal List<string> QueryAccessList
	{
		get
		{
			if (queryAccessList == null)
			{
				lock (LockObject)
				{
					if (queryAccessList == null)
					{
						queryAccessList = new List<string>();
					}
				}
			}
			if (shadow_QueryAccessList == null)
			{
				CopyList(queryAccessList, ref shadow_QueryAccessList);
			}
			return queryAccessList;
		}
	}

	internal bool FailedToDecryptDefaultContentAccessPassword
	{
		get
		{
			return failedToDecryptDefaultContentAccessPassword;
		}
		set
		{
			failedToDecryptDefaultContentAccessPassword = value;
		}
	}

	internal bool FailedToDecryptCrawlRulePassword
	{
		get
		{
			return failedToDecryptCrawlRulePassword;
		}
		set
		{
			failedToDecryptCrawlRulePassword = value;
		}
	}

	internal ConsumerCollection Consumers
	{
		get
		{
			if (consumers == null)
			{
				lock (LockObject)
				{
					if (consumers == null)
					{
						consumers = new ConsumerCollection(Scopes);
					}
				}
			}
			return consumers;
		}
	}

	internal byte[] TripleDESKey => tripleDESKey;

	internal bool IsSupportedTopology
	{
		get
		{
			if (isSupportedTopologyInitialized)
			{
				return isSupportedTopology;
			}
			if (!SearchHelper.IsSearchSKU)
			{
				return InitializeIsSupportedTopology(isTopologySupported: true);
			}
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				return InitializeIsSupportedTopology(isTopologySupported: false);
			}
			if (SearchAdminUtils.IsMSSSKU())
			{
				return InitializeIsSupportedTopology(isTopologySupported: true);
			}
			AdminComponent adminComponent = AdminComponent;
			if (adminComponent == null)
			{
				return true;
			}
			string serverName = adminComponent.ServerName;
			if (serverName == null || serverName.Trim().Length == 0)
			{
				return true;
			}
			bool isTopologySupported = true;
			foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)CrawlComponents)
			{
				if (string.Compare(serverName, item.ServerName, StringComparison.OrdinalIgnoreCase) != 0)
				{
					isTopologySupported = false;
					break;
				}
			}
			return InitializeIsSupportedTopology(isTopologySupported);
		}
	}

	internal List<SearchSetting> SearchSettings
	{
		get
		{
			if (searchSettings == null)
			{
				lock (LockObject)
				{
					if (searchSettings == null)
					{
						List<SearchSetting> list = new List<SearchSetting>();
						SearchSetting.Initialize(this, list);
						searchSettings = list;
					}
				}
			}
			return searchSettings;
		}
	}

	internal bool ShouldSetupOOBPeopleCrawl
	{
		get
		{
			return shouldSetupOOBPeopleCrawl;
		}
		set
		{
			shouldSetupOOBPeopleCrawl = value;
		}
	}

	internal QueryPerformanceCounterManager QueryPerformanceCounterManager
	{
		get
		{
			if (m_queryPerformanceCounterManager == null)
			{
				m_queryPerformanceCounterManager = new QueryPerformanceCounterManager(GetSearchApplicationName());
			}
			return m_queryPerformanceCounterManager;
		}
	}

	public IList<Uri> SystemManagerLocations
	{
		get
		{
			Lease currentLease = null;
			lock (systemManagerLocationsLock)
			{
				if (systemManagerLease != null && !Lease.LeaseHasExpired(systemManagerLease))
				{
					return systemManagerLocations;
				}
				currentLease = systemManagerLease;
			}
			return GetSystemManagerLocationFromDb(currentLease);
		}
	}

	internal SearchTopologyManager SearchTopologyManager => new SearchTopologyManager(this);

	public ISearchTopology ActiveTopology => SearchTopologyManager.ActiveTopology;

	public IEnumerable<ISearchTopology> ActiveTopologies => SearchTopologyManager.ActiveTopologies;

	public ISearchTopology AnalyticsTopology
	{
		get
		{
			foreach (ISearchTopology activeTopology in ActiveTopologies)
			{
				if (IsAnalyticsTopology(activeTopology.ConstellationType))
				{
					return activeTopology;
				}
			}
			ULS.SendTraceTag(16852619u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "No Analytics topology found. Using the default topology: {0}", ActiveTopology.ConstellationName);
			return ActiveTopology;
		}
	}

	public IEnumerable<ISearchTopology> Topologies
	{
		get
		{
			foreach (SearchTopology topology in SearchTopologyManager.Topologies)
			{
				yield return topology;
			}
		}
	}

	public AdminComponent AdminComponent
	{
		get
		{
			if (adminComponent == null)
			{
				lock (LockObject)
				{
					if (adminComponent == null)
					{
						adminComponent = new AdminComponent(this);
					}
				}
			}
			return adminComponent;
		}
	}

	public string SearchQueryEndpointUri
	{
		get
		{
			return searchQueryEndpointUri;
		}
		set
		{
			searchQueryEndpointUri = value;
		}
	}

	internal int ApplicationState => appState;

	public CrawlStoreCollection CrawlStores
	{
		get
		{
			if (crawlStores == null)
			{
				lock (LockObject)
				{
					if (crawlStores == null)
					{
						crawlStores = new CrawlStoreCollection(this);
					}
				}
			}
			return crawlStores;
		}
	}

	public LinksStoreCollection LinksStores
	{
		get
		{
			if (linksStores == null)
			{
				lock (LockObject)
				{
					if (linksStores == null)
					{
						linksStores = new LinksStoreCollection(this);
					}
				}
			}
			return linksStores;
		}
	}

	public CrawlComponentCollection CrawlComponents
	{
		get
		{
			if (crawlComponents == null)
			{
				lock (LockObject)
				{
					crawlComponents = new CrawlComponentCollection(this);
				}
			}
			return crawlComponents;
		}
	}

	public AnalyticsReportingStoreCollection AnalyticsReportingStores
	{
		get
		{
			if (analyticsReportingStores == null)
			{
				lock (LockObject)
				{
					if (analyticsReportingStores == null)
					{
						analyticsReportingStores = new AnalyticsReportingStoreCollection(this);
					}
				}
			}
			return analyticsReportingStores;
		}
	}

	internal SearchServiceApplicationMonitoring Monitoring
	{
		get
		{
			SearchServiceApplicationMonitoring searchServiceApplicationMonitoring = ((SPPersistedObject)this).GetChild<SearchServiceApplicationMonitoring>("Monitoring_7F19A5D194F942e6A9856FCFD6EE6F63");
			if ((SPPersistedObject)(object)searchServiceApplicationMonitoring == (SPPersistedObject)null)
			{
				lock (LockObject)
				{
					if ((SPPersistedObject)(object)searchServiceApplicationMonitoring == (SPPersistedObject)null)
					{
						searchServiceApplicationMonitoring = new SearchServiceApplicationMonitoring("Monitoring_7F19A5D194F942e6A9856FCFD6EE6F63", this);
						((SPPersistedObject)searchServiceApplicationMonitoring).Update();
					}
				}
			}
			return searchServiceApplicationMonitoring;
		}
	}

	internal byte[] AESEncryptionKey => GetAESEncryptionKeyByteArray(aesEncryptionKey);

	protected override SPNamedCentralAdministrationRights[] AdministrationAccessRights => (SPNamedCentralAdministrationRights[])(object)new SPNamedCentralAdministrationRights[2]
	{
		SPNamedCentralAdministrationRights.FullControl,
		new SPNamedCentralAdministrationRights(StringResourceManager.GetString(LocStringId.SearchAdmin_ReadOnlyAccessRight_Label), (SPCentralAdministrationRights)72057594037927936L)
	};

	protected override string InstallPath
	{
		get
		{
			string text = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0").GetValue("InstallPath").ToString();
			if (!text.EndsWith("\\"))
			{
				text += "\\";
			}
			return text + "WebServices\\SearchService";
		}
	}

	public override Guid ApplicationClassId => new Guid("CB8C8742-2CDB-4b06-A6FB-A6775307CC37");

	protected override string VirtualPath => "SearchService.svc";

	public override SPAdministrationLink ManageLink => new SPAdministrationLink("/searchadministration.aspx?appid=" + ((SPPersistedObject)this).Id);

	public override SPAdministrationLink PropertiesLink => new SPAdministrationLink("/_admin/search/TopologyAppSettings.aspx?appid=" + ((SPPersistedObject)this).Id);

	protected override string DefaultEndpointName => "http";

	public int MinimumReadyQueryComponentsPerPartition
	{
		get
		{
			return minimumReadyQueryComponentsPerPartition;
		}
		set
		{
			minimumReadyQueryComponentsPerPartition = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.MinimumReadyQueryComponentsPerPartition);
		}
	}

	public TimeSpan TimeBeforeAbandoningQueryComponent
	{
		get
		{
			return new TimeSpan(0, minutesBeforeAbandoningQueryComponent, 0);
		}
		set
		{
			minutesBeforeAbandoningQueryComponent = (int)value.TotalMinutes;
			dirtyConfigProperties.Add(BackupRestoreProperties.MinutesBeforeAbandoningQueryComponent);
		}
	}

	internal string CrawlAccountMasterKey
	{
		get
		{
			if ((SPPersistedObject)(object)crawlAccountMasterKey == (SPPersistedObject)null)
			{
				return null;
			}
			return SPSecureString.ToString(crawlAccountMasterKey.SecureStringValue);
		}
		set
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Expected O, but got Unknown
			if (value == null)
			{
				string text = "CrawlAccountMasterKey";
				if ((SPPersistedObject)(object)crawlAccountMasterKey == (SPPersistedObject)null)
				{
					ref SPEncryptedString reference = ref crawlAccountMasterKey;
					SPPersistedObject obj = ((SPPersistedObject)this).Farm.GetObject(text, ((SPPersistedObject)this).Id, typeof(SPEncryptedString));
					reference = (SPEncryptedString)(object)((obj is SPEncryptedString) ? obj : null);
				}
				if ((SPPersistedObject)(object)crawlAccountMasterKey != (SPPersistedObject)null)
				{
					SPEncryptedString val = crawlAccountMasterKey;
					crawlAccountMasterKey = null;
					((SPPersistedObject)this).Update();
					((SPPersistedObject)val).Delete();
				}
				return;
			}
			if ((SPPersistedObject)(object)crawlAccountMasterKey == (SPPersistedObject)null)
			{
				string text2 = "CrawlAccountMasterKey";
				ref SPEncryptedString reference2 = ref crawlAccountMasterKey;
				SPPersistedObject obj2 = ((SPPersistedObject)this).Farm.GetObject(text2, ((SPPersistedObject)this).Id, typeof(SPEncryptedString));
				reference2 = (SPEncryptedString)(object)((obj2 is SPEncryptedString) ? obj2 : null);
				if ((SPPersistedObject)(object)crawlAccountMasterKey == (SPPersistedObject)null)
				{
					crawlAccountMasterKey = new SPEncryptedString(text2, (SPPersistedObject)(object)this, false);
				}
			}
			if (!((SPPersistedObject)this).WasCreated)
			{
				((SPPersistedObject)this).Update();
			}
			crawlAccountMasterKey.UpdateSecureStringValue(SPSecureString.FromString(value));
			((SPPersistedObject)this).Update();
		}
	}

	internal Scopes Scopes
	{
		get
		{
			if (scopes == null)
			{
				lock (LockObject)
				{
					if (scopes == null)
					{
						scopes = new Scopes(this);
					}
				}
			}
			return scopes;
		}
	}

	internal static Collection<SPVssComponentDefinition> VssComponentList
	{
		get
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Expected O, but got Unknown
			ULS.SendTraceTag(1684747826u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "VssComponentList being called");
			Collection<SPVssComponentDefinition> collection = new Collection<SPVssComponentDefinition>();
			Guid guid = new Guid("0FF1CE16-0201-0000-0000-000000000000");
			foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item2 as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null || (int)((SPPersistedObject)searchServiceApplication).Status != 0)
				{
					continue;
				}
				SearchAdminDatabase searchAdminDatabase = searchServiceApplication.SearchAdminDatabase;
				string logicalPath = searchServiceApplication.ApplicationName + "\\" + ((SPPersistedObject)searchAdminDatabase).Id;
				SPVssComponentDefinition item = CreateVSSComponentForDB(logicalPath, "OSearch Administration Database", (SPDatabase)(object)searchAdminDatabase);
				collection.Add(item);
				if (SearchAdminUtils.IsSpo())
				{
					SearchSettingsDatabase searchSettingsDatabase = searchServiceApplication.SearchSettingsDatabase;
					logicalPath = searchServiceApplication.ApplicationName + "\\" + ((SPPersistedObject)searchSettingsDatabase).Id;
					item = CreateVSSComponentForDB(logicalPath, "OSearch Settings Database", (SPDatabase)(object)searchSettingsDatabase);
					collection.Add(item);
				}
				foreach (CrawlStore item3 in (IEnumerable<CrawlStore>)searchServiceApplication.CrawlStores)
				{
					logicalPath = searchServiceApplication.ApplicationName + "\\" + item3.Id;
					item = CreateVSSComponentForDB(logicalPath, "OSearch Crawl Database", (SPDatabase)(object)item3.Database);
					collection.Add(item);
				}
				foreach (AnalyticsReportingStore item4 in (IEnumerable<AnalyticsReportingStore>)searchServiceApplication.AnalyticsReportingStores)
				{
					logicalPath = searchServiceApplication.ApplicationName + "\\" + item4.Id;
					item = CreateVSSComponentForDB(logicalPath, "OSearch Analytics Reporting Database", (SPDatabase)(object)item4.Database);
					collection.Add(item);
				}
				foreach (LinksStore item5 in (IEnumerable<LinksStore>)searchServiceApplication.LinksStores)
				{
					logicalPath = searchServiceApplication.ApplicationName + "\\" + item5.Id;
					item = CreateVSSComponentForDB(logicalPath, "OSearch Links Database", (SPDatabase)(object)item5.Database);
					collection.Add(item);
				}
				ISearchTopology activeTopology = searchServiceApplication.ActiveTopology;
				IOrderedEnumerable<IndexComponent> orderedEnumerable = from indexComponent in activeTopology.GetComponents().OfType<IndexComponent>()
					orderby indexComponent.ServerName
					select indexComponent;
				string text = null;
				foreach (IndexComponent item6 in orderedEnumerable)
				{
					if (!(text == item6.ServerName))
					{
						text = item6.ServerName;
						logicalPath = searchServiceApplication.ApplicationName + "\\" + item6.ComponentId;
						string serverName = item6.ServerName;
						string text2 = "IndexComponentGroup_" + searchServiceApplication.ApplicationName;
						item = new SPVssComponentDefinition(guid, serverName, logicalPath, text2, "OSearch15 Content Index Catalog_" + searchServiceApplication.ApplicationName);
						collection.Add(item);
					}
				}
			}
			return collection;
		}
	}

	private IEnumerable<SearchDatabase> AllSearchDatabases
	{
		get
		{
			List<SearchDatabase> list = new List<SearchDatabase>();
			if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null)
			{
				list.Add(SearchAdminDatabase);
			}
			if ((SPPersistedObject)(object)SearchSettingsDatabase != (SPPersistedObject)null)
			{
				list.Add(SearchSettingsDatabase);
			}
			list.AddRange(from cs in CrawlStores
				select cs.Database into db
				where (SPPersistedObject)(object)db != (SPPersistedObject)null
				select db);
			list.AddRange(from analyticsStore in AnalyticsReportingStores
				select analyticsStore.Database into db
				where (SPPersistedObject)(object)db != (SPPersistedObject)null
				select db);
			list.AddRange(from linksStore in LinksStores
				select linksStore.Database into db
				where (SPPersistedObject)(object)db != (SPPersistedObject)null
				select db);
			return list;
		}
	}

	private object LockObject
	{
		get
		{
			if (lockObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockObject, value, null);
			}
			return lockObject;
		}
	}

	internal DateTime LastQLogCleanupTime
	{
		get
		{
			return lastQLogCleanupTime;
		}
		set
		{
			lastQLogCleanupTime = value;
		}
	}

	internal DateTime LastPatchBasePageImpressionsTime
	{
		get
		{
			return lastPatchBasePageImpressionsTime;
		}
		set
		{
			lastPatchBasePageImpressionsTime = value;
		}
	}

	private IdNameMapping ClientTypeMap
	{
		get
		{
			if (clientTypeMap == null)
			{
				clientTypeMap = new IdNameMapping(this, "MSSQLogClientType");
			}
			return clientTypeMap;
		}
	}

	public bool EnableIMS
	{
		get
		{
			return _EnableIMS;
		}
		set
		{
			_EnableIMS = value;
		}
	}

	private ScopesDatabase ScopesAdministrationDatabase
	{
		get
		{
			if (scopesDatabase == null)
			{
				lock (LockObject)
				{
					if (scopesDatabase == null)
					{
						scopesDatabase = new ScopesDatabase(this);
					}
				}
			}
			return scopesDatabase;
		}
	}

	private SpecialTermDatabase SpecialTermDatabase => new SpecialTermDatabase(this);

	private FederationDatabase FederationDatabase => new FederationDatabase(this);

	private QueryPipelineDatabase QueryPipelineDatabase => new QueryPipelineDatabase(this);

	private ResultItemTypeDatabase ResultItemTypeDatabase => new ResultItemTypeDatabase(this);

	private QueryRuleDatabaseManager QueryRuleDatabaseManager => new QueryRuleDatabaseManager(this);

	internal ISchemaOperations SchemaOperations
	{
		get
		{
			if (schemaOperations == null)
			{
				lock (LockObject)
				{
					if (schemaOperations == null)
					{
						schemaOperations = new SchemaOperations(CreateSchemaDatabase, this);
					}
				}
			}
			return schemaOperations;
		}
	}

	Guid IServiceInstanceProvisioningApplication.Id => ((SPPersistedObject)this).Id;

	string IServiceInstanceProvisioningApplication.Name => ((SPPersistedObject)this).Name;

	SPService IServiceInstanceProvisioningApplication.Service => ((SPServiceApplication)this).Service;

	public FASTAdminProxy FASTAdminProxy
	{
		get
		{
			if (!IsFASTAdminEnabled)
			{
				return null;
			}
			return FASTAdminProxy.GetInstance(this);
		}
	}

	internal ISearchGateway FASTSearchGateway => FASTSearchGatewayFactory.GetGatewayInstance(this);

	internal UserContextManagement FASTUserContextManagement => UserContextManagement.GetInstance(this);

	internal bool IsFASTAdminEnabled => !string.IsNullOrEmpty((string)FASTUserContextManagement.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAdminServiceLocation));

	internal AnalyticsServiceApplication AnalyticsServiceApplicationImpl
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected O, but got Unknown
			if (analyticsServiceApplicationImpl == null)
			{
				lock (LockObject)
				{
					if (analyticsServiceApplicationImpl == null)
					{
						SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
						analyticsServiceApplicationImpl = new AnalyticsServiceApplication(searchServiceApplication);
					}
				}
			}
			return analyticsServiceApplicationImpl;
		}
	}

	private AnalyticsServiceAdministration AnalyticsServiceAdministrationImpl => new AnalyticsServiceAdministration(this);

	public IEnumerable<SearchAnalyticsReportingDatabase> AnalyticsReportingDatabases => AnalyticsReportingDatabaseList;

	private List<SearchAnalyticsReportingDatabase> AnalyticsReportingDatabaseList
	{
		get
		{
			List<SearchAnalyticsReportingDatabase> list = analyticsReportingDatabases;
			if (list == null)
			{
				list = (analyticsReportingDatabases = new List<SearchAnalyticsReportingDatabase>());
			}
			return list;
		}
	}

	private DiscoveryManager DiscoveryManager
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			if (discoveryManager == null)
			{
				lock (LockObject)
				{
					if (discoveryManager == null)
					{
						discoveryManager = new DiscoveryManager(this);
					}
				}
			}
			return discoveryManager;
		}
	}

	public bool UseSimpleSchemaUI
	{
		get
		{
			return useSimpleSchemaUI;
		}
		set
		{
			useSimpleSchemaUI = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.UseSimpleSchemaUI);
		}
	}

	private QueryClientTypeDatabaseManager QueryClientTypeDatabaseManager => new QueryClientTypeDatabaseManager(this);

	private IQueryThrottlingOperations QueryThrottlingSettingsManager
	{
		get
		{
			if (FlightHelper.IsAccessorEnabled<QueryThrottlingSettings>())
			{
				return SearchSettingsAccessor.GetSearchSettingsConfiguration<QueryThrottlingSettings>(new SearchServiceApplicationAccessor(this));
			}
			return new QueryThrottlingDatabaseManager(this);
		}
	}

	public bool LatencyBasedQueryThrottling
	{
		get
		{
			return latencyBasedQueryThrottling;
		}
		set
		{
			ThrowIfSPFSKU();
			ThrowIfNotSearchAdmin();
			ULS.SendTraceTag(1439241u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing value of LatencyBasedQueryThrottling from '{0}' to '{1}'", latencyBasedQueryThrottling.ToString(), value.ToString());
			latencyBasedQueryThrottling = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.LatencyBasedQueryThrottling);
		}
	}

	public bool CpuBasedQueryThrottling
	{
		get
		{
			return cpuBasedQueryThrottling;
		}
		set
		{
			ThrowIfSPFSKU();
			ThrowIfNotSearchAdmin();
			ULS.SendTraceTag(1439242u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing value of CpuBasedQueryThrottling from '{0}' to '{1}'", cpuBasedQueryThrottling.ToString(), value.ToString());
			cpuBasedQueryThrottling = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.CpuBasedQueryThrottling);
		}
	}

	public bool LoadBasedQueryThrottling
	{
		get
		{
			return loadBasedQueryThrottling;
		}
		set
		{
			ThrowIfSPFSKU();
			ThrowIfNotSearchAdmin();
			ULS.SendTraceTag(1439243u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing value of LoadBasedQueryThrottling from '{0}' to '{1}'", loadBasedQueryThrottling.ToString(), value.ToString());
			loadBasedQueryThrottling = value;
			dirtyConfigProperties.Add(BackupRestoreProperties.LoadBasedQueryThrottling);
		}
	}

	private ExportImportManager PackageManager
	{
		get
		{
			lock (LockObject)
			{
				if (_packageManager == null)
				{
					_packageManager = new ExportImportManager(this);
				}
			}
			return _packageManager;
		}
	}

	internal static PushTenantHandler PushTenantHandler => pushTenantHandler.Value;

	internal EmailDigestHandler EmailDigestHandler
	{
		get
		{
			if (emailDigestHandler == null)
			{
				emailDigestHandler = new EmailDigestHandler(this);
			}
			return emailDigestHandler;
		}
	}

	public string ScsEndpoint
	{
		get
		{
			return _ScsEndpoint ?? ScsGetAndMigrateString("SearchContentService_Endpoint", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsEndpoint = value;
			}, null);
		}
		set
		{
			_ScsEndpoint = value;
		}
	}

	public string ScsMigrationEndpoint
	{
		get
		{
			return _ScsMigrationEndpoint ?? ScsGetAndMigrateString("SearchContentService_MigrationEndpoint", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsMigrationEndpoint = value;
			}, null);
		}
		set
		{
			_ScsMigrationEndpoint = value;
		}
	}

	public string ScsContentFarmId
	{
		get
		{
			return _ScsContentFarmId ?? ScsGetAndMigrateString("SearchContentService_ContentFarmId", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsContentFarmId = value;
			}, null);
		}
		set
		{
			_ScsContentFarmId = value;
		}
	}

	public string ScsFarmId
	{
		get
		{
			return _ScsFarmId ?? ScsGetAndMigrateString("SearchContentService_FarmId", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsFarmId = value;
			}, null);
		}
		set
		{
			_ScsFarmId = value;
		}
	}

	public string ScsEchoFarmId
	{
		get
		{
			string text = _ScsEchoFarmId ?? ScsGetAndMigrateString("SearchContentService_EchoFarmId", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsEchoFarmId = value;
			}, string.Empty);
			if (!(text == string.Empty))
			{
				return text;
			}
			return null;
		}
		set
		{
			_ScsEchoFarmId = value;
		}
	}

	public string ScsServiceTenant
	{
		get
		{
			return _ScsServiceTenant ?? ScsGetAndMigrateString("SearchContentService_ServiceTenant", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsServiceTenant = value;
			}, null);
		}
		set
		{
			_ScsServiceTenant = value;
		}
	}

	public string SPOServiceTenantID
	{
		get
		{
			return _SPOServiceTenantID ?? ScsGetAndMigrateString("SPOServiceTenantID", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._SPOServiceTenantID = value;
			}, null);
		}
		set
		{
			_SPOServiceTenantID = value;
		}
	}

	public string ScsTestId
	{
		get
		{
			string text = _ScsTestId ?? ScsGetAndMigrateString("SearchContentService_TestId", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsTestId = value;
			}, string.Empty);
			if (!(text == string.Empty))
			{
				return text;
			}
			return null;
		}
		set
		{
			_ScsTestId = value;
		}
	}

	public string ScsProfileFlows
	{
		get
		{
			string text = _ScsProfileFlows ?? ScsGetAndMigrateString("SearchContentService_ProfileFlows", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsProfileFlows = value;
			}, string.Empty);
			if (!(text == string.Empty))
			{
				return text;
			}
			return null;
		}
		set
		{
			_ScsProfileFlows = value;
		}
	}

	public int ScsFlows
	{
		get
		{
			if (_ScsFlows == int.MinValue)
			{
				return ScsGetAndMigrateInt("SearchContentService_Flows", delegate(SearchServiceApplication ssa, int value)
				{
					ssa._ScsFlows = value;
				}, 8);
			}
			return _ScsFlows;
		}
		set
		{
			_ScsFlows = value;
		}
	}

	public int ScsGetWorkThreads
	{
		get
		{
			if (_ScsGetWorkThreads == int.MinValue)
			{
				return ScsGetAndMigrateInt("SearchContentService_GetWorkThreads", delegate(SearchServiceApplication ssa, int value)
				{
					ssa._ScsGetWorkThreads = value;
				}, 0);
			}
			return _ScsGetWorkThreads;
		}
		set
		{
			_ScsGetWorkThreads = value;
		}
	}

	public int ScsSendUpdateThreads
	{
		get
		{
			if (_ScsSendUpdateThreads == int.MinValue)
			{
				return ScsGetAndMigrateInt("SearchContentService_SendUpdateThreads", delegate(SearchServiceApplication ssa, int value)
				{
					ssa._ScsSendUpdateThreads = value;
				}, 0);
			}
			return _ScsSendUpdateThreads;
		}
		set
		{
			_ScsSendUpdateThreads = value;
		}
	}

	public string ScsAnalyticsEndpoint
	{
		get
		{
			return _ScsAnalyticsEndpoint;
		}
		set
		{
			_ScsAnalyticsEndpoint = value;
		}
	}

	public string ScsAuthRealm
	{
		get
		{
			return _ScsAuthRealm ?? ScsGetAndMigrateString("AuthRealm", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsAuthRealm = value;
			}, null);
		}
		set
		{
			_ScsAuthRealm = value;
		}
	}

	public string ScsPushServiceLocation
	{
		get
		{
			return _ScsPushServiceLocation ?? ScsGetAndMigrateString("PushServiceLocation", delegate(SearchServiceApplication ssa, string value)
			{
				ssa._ScsPushServiceLocation = value;
			}, null);
		}
		set
		{
			_ScsPushServiceLocation = value;
		}
	}

	internal ViralNotificationHandler ViralNotificationHandler
	{
		get
		{
			if (viralNotificationHandler == null)
			{
				viralNotificationHandler = new ViralNotificationHandler(this);
			}
			return viralNotificationHandler;
		}
	}

	internal SearchUnifiedComplianceSettings ComplianceSettings => EnsureComplianceSettings();

	internal static SearchServiceApplication GetApplicationByName(string applicationName)
	{
		return GetApplicationByName(applicationName, cached: false);
	}

	internal static SearchServiceApplication GetApplicationByName(string applicationName, bool cached)
	{
		SearchService local = SearchService.Local;
		SearchServiceApplication searchServiceApplication = null;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			searchServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)local.SearchApplications).GetValue<SearchServiceApplication>(applicationName);
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)local.SearchApplications)
				{
					SearchServiceApplication searchServiceApplication2 = item as SearchServiceApplication;
					if ((SPPersistedObject)(object)searchServiceApplication2 != (SPPersistedObject)null && searchServiceApplication2.ApplicationName == applicationName)
					{
						searchServiceApplication = searchServiceApplication2;
						break;
					}
				}
			}
		}
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && !cached)
		{
			searchServiceApplication = ((SPPersistedObject)searchServiceApplication).Clone() as SearchServiceApplication;
		}
		return searchServiceApplication;
	}

	internal static SearchServiceApplication GetApplication(Guid id)
	{
		return SPFarm.Local.GetObject(id) as SearchServiceApplication;
	}

	public SearchServiceApplication()
	{
		InitInternalSettingsPlacedInAdminDb();
	}

	internal SearchServiceApplication(string name, SearchQueryAndSiteSettingsService service, SPIisWebServiceApplicationPool applicationPool, SearchAdminDatabase adminDatabase, SearchSettingsDatabase searchSettingsDatabase, SPPartitionOptions partitionOptions, bool cloudIndex = false)
		: base(name, (SPIisWebService)(object)service, applicationPool)
	{
		Init(adminDatabase, searchSettingsDatabase, partitionOptions);
		CloudIndex = cloudIndex;
	}

	private void Init(SearchAdminDatabase adminDatabase, SearchSettingsDatabase searchSettingsDatabase, SPPartitionOptions partitionOptions)
	{
		applicationName = Guid.NewGuid().ToString();
		if ((SPPersistedObject)(object)adminDatabase != (SPPersistedObject)null)
		{
			searchAdminDatabaseId = ((SPPersistedObject)adminDatabase).Id;
		}
		if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null)
		{
			searchSettingsDatabaseId = ((SPPersistedObject)searchSettingsDatabase).Id;
		}
		NextDatabaseCleanup = SearchAdminUtils.GetNextDatabaseCleanupTime(14);
		((SPPersistedObject)this).Status = (SPObjectStatus)2;
		SPServiceApplicationUtilities.SetPartitionOptions((SPServiceApplication)(object)this, partitionOptions);
		InitInternalSettingsPlacedInAdminDb();
		QueryPerformanceCounterManager.Initialize();
	}

	internal static SearchServiceApplication Create(string name, SearchQueryAndSiteSettingsService service, SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPool adminApplicationPool, ISearchDatabaseParameters adminDBParameters, ISearchDatabaseParameters searchSettingsDBParameters, IEnumerable<ISearchDatabaseParameters> crawlStoreDBsParameters, IEnumerable<ISearchDatabaseParameters> analyticsStoreDBsParameters, IEnumerable<ISearchDatabaseParameters> linksStoreDBsParameters, SPPartitionOptions partitionOptions, bool cloudIndex = false)
	{
		ULS.SendTraceTag(8761693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating new search application.");
		SearchServiceApplication searchApp = null;
		SearchAdminDatabase searchAdminDatabase = null;
		SearchSettingsDatabase searchSettingsDatabase = null;
		List<SearchGathererDatabase> list = new List<SearchGathererDatabase>();
		List<SearchAnalyticsReportingDatabase> list2 = new List<SearchAnalyticsReportingDatabase>();
		List<SearchLinksDatabase> list3 = new List<SearchLinksDatabase>();
		try
		{
			searchAdminDatabase = SearchDatabase.CreateCleanDatabase<SearchAdminDatabase>(name, adminDBParameters);
			if (searchSettingsDBParameters != null)
			{
				searchSettingsDatabase = SearchDatabase.CreateCleanDatabase<SearchSettingsDatabase>(name, searchSettingsDBParameters);
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady) || !SearchAdminUtils.IsSpo())
			{
				list.AddRange(crawlStoreDBsParameters.Select((ISearchDatabaseParameters databaseParameters) => SearchDatabase.CreateCleanDatabase<SearchGathererDatabase>(name, databaseParameters)));
			}
			list2.AddRange(analyticsStoreDBsParameters.Select((ISearchDatabaseParameters databaseParameters) => SearchDatabase.CreateCleanDatabase<SearchAnalyticsReportingDatabase>(name, databaseParameters)));
			list3.AddRange(linksStoreDBsParameters.Select((ISearchDatabaseParameters databaseParameters) => SearchDatabase.CreateCleanDatabase<SearchLinksDatabase>(name, databaseParameters)));
			searchApp = new SearchServiceApplication(name, service, applicationPool, searchAdminDatabase, searchSettingsDatabase, partitionOptions, cloudIndex);
			ULS.SendTraceTag(1684747315u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}' created", name);
			list.ForEach(delegate(SearchGathererDatabase crawlStoreDatabase)
			{
				searchApp.CrawlStores.Register(crawlStoreDatabase);
			});
			list3.ForEach(delegate(SearchLinksDatabase linksStoreDatabase)
			{
				searchApp.LinksStores.Register(linksStoreDatabase);
			});
			ULS.SendTraceTag(594821u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Creating empty search topology", name);
			SearchTopology searchTopology = (SearchTopology)searchApp.SearchTopologyManager.Create(ConstellationTypes.Full);
			ULS.SendTraceTag(594822u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Setting empty search topology state to Active", name);
			searchTopology.State = SearchTopologyState.Active;
			searchApp.SearchTopologyManager.Storage.StoreTopology(searchTopology);
			foreach (SearchAnalyticsReportingDatabase item in list2)
			{
				searchApp.AnalyticsReportingStores.Register(item);
				searchApp.AnalyticsReportingDatabaseList.Add(item);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747316u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application creation failed: {0}", ex.ToString());
			if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
			{
				searchAdminDatabase.CleanupDatabase();
			}
			if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null)
			{
				searchSettingsDatabase.CleanupDatabase();
			}
			list.ForEach(delegate(SearchGathererDatabase database)
			{
				database.CleanupDatabase();
			});
			list3.ForEach(delegate(SearchLinksDatabase database)
			{
				database.CleanupDatabase();
			});
			list2.ForEach(delegate(SearchAnalyticsReportingDatabase database)
			{
				database.CleanupDatabase();
			});
			if ((SPPersistedObject)(object)searchApp != (SPPersistedObject)null)
			{
				try
				{
					((SPPersistedObject)searchApp).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			throw Extensions.PreserveStackTrace(ex);
		}
		((SPPersistedObject)searchApp).Update();
		searchApp.CreateLinkListForApplication();
		((SPIisWebServiceApplication)searchApp).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
		((SPIisWebServiceApplication)searchApp).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, "");
		SearchAdminWebService.EnsureApplication(searchApp, adminApplicationPool);
		searchApp.InitPageImpressionPartitionInfo();
		searchApp.ProvisionClientTypeMappings();
		if (!SearchAdminUtils.IsSPFSKU())
		{
			searchApp.ProvisionThrottlingSettings();
		}
		searchApp.InitSearchAnalyticsPartitionInfo();
		ULS.SendTraceTag(8761694u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search application '{0}' has been created.", name);
		return searchApp;
	}

	internal static SearchServiceApplication Restore(string name, SearchQueryAndSiteSettingsService service, SPIisWebServiceApplicationPool applicationPool, SearchTopologySettings topologySettings, SPPartitionOptions partitionOptions, bool keepId)
	{
		return Restore(name, service, applicationPool, topologySettings, partitionOptions, keepId, deferUpgradeActions: false);
	}

	internal static SearchServiceApplication Restore(string name, SearchQueryAndSiteSettingsService service, SPIisWebServiceApplicationPool applicationPool, SearchTopologySettings topologySettings, SPPartitionOptions partitionOptions, bool keepId, bool deferUpgradeActions)
	{
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1684747317u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Restoring search service application '{0}': keepId = {1}, deferUpgradeActions={2}.", name, keepId, deferUpgradeActions);
		ULS.SendMappedEventTag(3457168u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreStarted, new object[3]
		{
			"new(full)",
			name,
			string.Empty
		});
		List<string> searchComponentsServerList = topologySettings.SearchComponentsServerList;
		List<SearchServiceInstance> serviceInstancesOnServers = SearchAdminUtils.GetServiceInstancesOnServers<SearchServiceInstance>((IEnumerable<string>)searchComponentsServerList, StringResourceManager.GetString(LocStringId.NoSearchServiceInstanceOnServer));
		ULS.SendTraceTag(2151873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Provisioning search service instances for search service application '{0}'.", name);
		SearchAdminUtils.StartServiceInstanceProvisioning<SearchServiceInstance>((IEnumerable<SearchServiceInstance>)serviceInstancesOnServers);
		SearchAdminUtils.CompleteSearchServiceInstanceProvisioning(serviceInstancesOnServers, delegate
		{
		});
		ULS.SendMappedEventTag(3020886u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreProvisionedSearchOnServers, new object[2]
		{
			name,
			string.Empty
		});
		SearchServiceApplication searchServiceApplication = null;
		List<SearchDatabase> list = new List<SearchDatabase>();
		SearchTopology searchTopology = null;
		try
		{
			SqlConnection.ClearAllPools();
			SearchDatabaseTopologySettings searchDatabaseTopologySettings = new SearchDatabaseTopologySettings();
			SearchTopologyXmlTransformer.ReadDatabasesFromXml(topologySettings.TopologyXmlDocument, searchDatabaseTopologySettings);
			DatabaseSettings adminSearchDatabaseSettings = searchDatabaseTopologySettings.AdminSearchDatabaseSettings;
			DatabaseSettings searchSettingsDatabaseSettings = searchDatabaseTopologySettings.SearchSettingsDatabaseSettings;
			if (adminSearchDatabaseSettings == null)
			{
				ULS.SendMappedEventTag(3020887u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
				{
					name,
					keepId ? topologySettings.SearchServiceApplicationObjectId.ToString() : string.Empty,
					StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_AdminDBSettingsError_Text, CultureInfo.CurrentCulture)
				});
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_AdminDBSettingsError_Text, CultureInfo.CurrentCulture));
			}
			ULS.SendTraceTag(1684747318u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Attaching search admin database for search service application '{0}'.", name);
			SearchAdminDatabase searchAdminDatabase = SearchAdminDatabase.CreateInstance(((SPPersistedObject)service).Farm, adminSearchDatabaseSettings.ToDatabaseParameters(), (SPDatabaseValidation)2);
			if (keepId)
			{
				((SPPersistedObject)searchAdminDatabase).Id = adminSearchDatabaseSettings.DatabaseId;
			}
			((SPPersistedUpgradableObject)searchAdminDatabase).Invalidate();
			((SPPersistedObject)searchAdminDatabase).Update();
			list.Add(searchAdminDatabase);
			SearchSettingsDatabase searchSettingsDatabase = null;
			if (searchSettingsDatabaseSettings != null && SearchAdminUtils.IsSpo())
			{
				ULS.SendTraceTag(5903711u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Attaching search settings database for search service application '{0}'.", name);
				searchSettingsDatabase = SearchSettingsDatabase.CreateInstance(((SPPersistedObject)service).Farm, searchSettingsDatabaseSettings.ToDatabaseParameters(), (SPDatabaseValidation)2);
				if (keepId)
				{
					((SPPersistedObject)searchSettingsDatabase).Id = searchSettingsDatabaseSettings.DatabaseId;
				}
				((SPPersistedUpgradableObject)searchSettingsDatabase).Invalidate();
				((SPPersistedObject)searchSettingsDatabase).Update();
				list.Add(searchSettingsDatabase);
			}
			searchServiceApplication = new SearchServiceApplication(name, service, applicationPool, searchAdminDatabase, searchSettingsDatabase, partitionOptions);
			ULS.SendTraceTag(1684747319u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search service application '{0}' created.", name);
			if (keepId)
			{
				((SPPersistedObject)searchServiceApplication).Id = topologySettings.SearchServiceApplicationObjectId;
				searchServiceApplication.applicationName = topologySettings.SearchServiceApplicationName;
				((SPPersistedObject)searchServiceApplication).Update();
			}
			ULS.SendMappedEventTag(3020888u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCreatedSSA, new object[2]
			{
				((SPPersistedObject)searchServiceApplication).Name,
				((SPPersistedObject)searchServiceApplication).Id.ToString()
			});
			searchServiceApplication.brStatus = BackupRestoreStatus.RestoreFixingTopology;
			searchServiceApplication.appState = 2;
			searchServiceApplication.SettingsSearchApi.UpdateConfigurationAfterRestore(searchServiceApplication.ApplicationName);
			if (SearchAdminUtils.IsSPFSKU() || SearchAdminUtils.IsMOSSSKUStandalone())
			{
				searchTopology = (SearchTopology)searchServiceApplication.SearchTopologyManager.CreateDefaultTopology(searchComponentsServerList.FirstOrDefault());
			}
			else
			{
				searchTopology = (SearchTopology)searchServiceApplication.CreateTopology();
				SearchTopologyXmlTransformer.ReadTopologyComponentsFromXml(topologySettings.TopologyXmlDocument, searchTopology);
			}
			try
			{
				SearchTopologyUtils.ValidateHostControllerStatusOnSearchHosts(searchTopology.Components);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(2397787u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Hostcontroller status validation failed. Terminating the restore operation. \n {0}", ex);
				throw;
			}
			Microsoft.Office.Server.Search.Administration.Topology.Component component = (Microsoft.Office.Server.Search.Administration.Topology.Component)searchTopology.GetComponents().FirstOrDefault((ISearchComponent comp) => comp.GetType().Equals(typeof(Microsoft.Office.Server.Search.Administration.Topology.AdminComponent)));
			if (component == null)
			{
				ULS.SendMappedEventTag(3020889u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
				{
					((SPPersistedObject)searchServiceApplication).Name,
					((SPPersistedObject)searchServiceApplication).Id.ToString(),
					StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_NoAdminComponentError_Text, CultureInfo.CurrentCulture)
				});
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_NoAdminComponentError_Text, CultureInfo.CurrentCulture));
			}
			string serverName = component.ServerName;
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)service).Farm.Servers).GetValue<SPServer>(serverName);
			SearchServiceInstance searchServiceInstance = (((SPPersistedObject)(object)value == (SPPersistedObject)null) ? null : ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>());
			if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("There is no SearchServiceInstance in " + serverName + ". Failed to restore SearchServiceApplication.");
			}
			string defaultIndexLocation = searchServiceInstance.DefaultIndexLocation;
			searchServiceApplication.SettingsSearchApi.UpdateAdminComponentAfterRestore(serverName, defaultIndexLocation);
			ULS.SendTraceTag(2151874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updated admin component settings (Name : '{0}' , Server : '{1}') for search service application '{2}'.", component.Name, serverName, name);
			ULS.SendTraceTag(2151875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Attaching search crawl store databases for search service application '{0}'.", name);
			foreach (DatabaseSettings crawlDatabaseSettings in searchDatabaseTopologySettings.CrawlDatabaseSettingsList)
			{
				SearchGathererDatabase searchGathererDatabase = SearchGathererDatabase.CreateInstance(((SPPersistedObject)service).Farm, crawlDatabaseSettings.ToDatabaseParameters(), (SPDatabaseValidation)2);
				if (keepId)
				{
					((SPPersistedObject)searchGathererDatabase).Id = crawlDatabaseSettings.DatabaseId;
				}
				((SPPersistedUpgradableObject)searchGathererDatabase).Invalidate();
				((SPPersistedObject)searchGathererDatabase).Update();
				list.Add(searchGathererDatabase);
				searchServiceApplication.SettingsSearchApi.UpdateCrawlStoreId(crawlDatabaseSettings.DatabaseId, ((SPPersistedObject)searchGathererDatabase).Id, ((SPPersistedObject)searchGathererDatabase).Name);
			}
			List<ISearchComponent> list2 = (from comp in searchTopology.GetComponents()
				where comp.GetType() == typeof(Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent)
				select comp).ToList();
			CrawlComponentCollection crawlComponentCollection = searchServiceApplication.CrawlComponents;
			if (EnumerableHelper.Count((IEnumerable)list2) != EnumerableHelper.Count((IEnumerable)crawlComponentCollection))
			{
				ULS.SendMappedEventTag(3020890u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
				{
					((SPPersistedObject)searchServiceApplication).Name,
					((SPPersistedObject)searchServiceApplication).Id.ToString(),
					string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.BackupRestore_Invalid_CrawlComponentCount_Error_Log), new object[3]
					{
						EnumerableHelper.Count((IEnumerable)list2),
						EnumerableHelper.Count((IEnumerable)crawlComponentCollection),
						name
					})
				});
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.BackupRestore_Invalid_CrawlComponentCount_Error_Log), new object[3]
				{
					EnumerableHelper.Count((IEnumerable)list2),
					EnumerableHelper.Count((IEnumerable)crawlComponentCollection),
					name
				}));
			}
			int num = 0;
			foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)crawlComponentCollection)
			{
				searchServiceApplication.SettingsSearchApi.UpdateCrawlComponentAfterRestore(item.Id, list2[num++].ServerName, defaultIndexLocation);
			}
			ULS.SendTraceTag(2151876u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Attaching search link store databases for search service application '{0}'.", name);
			foreach (DatabaseSettings linkDatabaseSettings in searchDatabaseTopologySettings.LinkDatabaseSettingsList)
			{
				SearchLinksDatabase searchLinksDatabase = SearchLinksDatabase.CreateInstance(((SPPersistedObject)service).Farm, linkDatabaseSettings.ToDatabaseParameters(), (SPDatabaseValidation)2);
				if (keepId)
				{
					((SPPersistedObject)searchLinksDatabase).Id = linkDatabaseSettings.DatabaseId;
				}
				((SPPersistedUpgradableObject)searchLinksDatabase).Invalidate();
				((SPPersistedObject)searchLinksDatabase).Update();
				list.Add(searchLinksDatabase);
				searchServiceApplication.SettingsSearchApi.UpdateLinksStoreId(linkDatabaseSettings.DatabaseId, ((SPPersistedObject)searchLinksDatabase).Id, ((SPPersistedObject)searchLinksDatabase).Name);
			}
			ULS.SendTraceTag(2151877u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Attaching analytics reporting store databases for search service application '{0}'.", name);
			foreach (DatabaseSettings analyticsReportingDatabaseSettings in searchDatabaseTopologySettings.AnalyticsReportingDatabaseSettingsList)
			{
				SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = SearchAnalyticsReportingDatabase.CreateInstance(((SPPersistedObject)service).Farm, analyticsReportingDatabaseSettings.ToDatabaseParameters(), (SPDatabaseValidation)2);
				if (keepId)
				{
					((SPPersistedObject)searchAnalyticsReportingDatabase).Id = analyticsReportingDatabaseSettings.DatabaseId;
				}
				((SPPersistedUpgradableObject)searchAnalyticsReportingDatabase).Invalidate();
				((SPPersistedObject)searchAnalyticsReportingDatabase).Update();
				list.Add(searchAnalyticsReportingDatabase);
				searchServiceApplication.AnalyticsReportingDatabaseList.Add(searchAnalyticsReportingDatabase);
				searchServiceApplication.SettingsSearchApi.UpdateAnalyticsReportingStoreId(analyticsReportingDatabaseSettings.DatabaseId, ((SPPersistedObject)searchAnalyticsReportingDatabase).Id, ((SPPersistedObject)searchAnalyticsReportingDatabase).Name);
			}
			searchServiceApplication.brStatus = BackupRestoreStatus.RestoreUpgrading;
			((SPPersistedObject)searchServiceApplication).Update();
			searchServiceApplication.CreateLinkListForApplication();
			((SPIisWebServiceApplication)searchServiceApplication).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
			((SPIisWebServiceApplication)searchServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, "");
			bool flag = true;
			foreach (SearchDatabase item2 in list)
			{
				if ((int)((SPPersistedUpgradableObject)item2).IsBackwardsCompatible != 1)
				{
					ULS.SendTraceTag(3547409u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Database {0} is not backwards compatible", item2.FullName);
					flag = false;
				}
			}
			if (deferUpgradeActions && !flag)
			{
				ULS.SendTraceTag(3547410u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error: Search Application cannot be restored without running upgrade actions");
				throw new InvalidOperationException("Cannot restore service application without running upgrade actions");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684747320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Restoring search service application '{0}' failed: {1}", name, ex2.ToString());
			string text = (((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null) ? ((SPPersistedObject)searchServiceApplication).Id.ToString() : string.Empty);
			ULS.SendMappedEventTag(3020891u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
			{
				name,
				text,
				ex2.ToString()
			});
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
			{
				try
				{
					((SPPersistedObject)searchServiceApplication).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			foreach (SearchDatabase item3 in list)
			{
				if ((SPPersistedObject)(object)item3 != (SPPersistedObject)null)
				{
					try
					{
						((SPPersistedObject)item3).Delete();
					}
					catch (ArgumentException)
					{
					}
				}
			}
			throw;
		}
		searchServiceApplication.RunPostRestore(null, deferUpgradeActions);
		searchServiceApplication.ResetSystemManagerLocations();
		searchServiceApplication.InitPageImpressionPartitionInfo();
		searchServiceApplication.InitSearchAnalyticsPartitionInfo();
		searchServiceApplication.QueryLogSettings.Refresh();
		searchServiceApplication.SearchAnalyticsSettings.Refresh();
		try
		{
			if (SearchAdminUtils.IsSpo())
			{
				searchServiceApplication.QueryGraph = topologySettings.QueryGraph;
				ULS.SendTraceTag(4031004u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryGraph flag set to {0} for the Active Topology in Search service application '{1}'.", topologySettings.QueryGraph, name);
			}
			else
			{
				ULS.SendTraceTag(8230816u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryGraph is not supported in on-premise configuration. Topology settings value : {0}", topologySettings.QueryGraph);
			}
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(4031005u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unable to set the QueryGraph flag, during Restore: {0}", ex5);
			throw;
		}
		searchServiceApplication.ActivateSearchTopologyInThirdPartyRestore(searchTopology);
		ULS.SendTraceTag(2151878u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Completed restoring search service application '{0}'.", name);
		ULS.SendMappedEventTag(3020892u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCompleted, new object[2]
		{
			((SPPersistedObject)searchServiceApplication).Name,
			((SPPersistedObject)searchServiceApplication).Id.ToString()
		});
		return searchServiceApplication;
	}

	private void ActivateSearchTopologyInThirdPartyRestore(SearchTopology searchTopology)
	{
		ULS.SendTraceTag(2151879u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activating search topology '{0}' for search service application '{1}'.", searchTopology.TopologyId.ToString(), ((SPPersistedObject)this).DisplayName);
		searchTopology.State = SearchTopologyState.Active;
		if (ActiveTopology is SearchTopology searchTopology2)
		{
			searchTopology2.State = SearchTopologyState.Inactive;
			SearchTopologyManager.Storage.StoreTopology(searchTopology2);
		}
		ULS.SendMappedEventTag(3020893u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCreatedSearchTopology, new object[3]
		{
			searchTopology.TopologyId.ToString(),
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
		SearchTopologyManager.Storage.StoreTopology(searchTopology);
		searchTopology.Synchronize();
		ULS.SendTraceTag(2151880u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activated search topology '{0}' for search service application '{1}'.", searchTopology.TopologyId.ToString(), ((SPPersistedObject)this).DisplayName);
		ULS.SendMappedEventTag(3020894u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreActivatedSearchTopology, new object[3]
		{
			searchTopology.TopologyId.ToString(),
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
	}

	internal static SearchServiceApplication Restore(string name, SearchQueryAndSiteSettingsService service, SPIisWebServiceApplicationPool applicationPool, SPDatabaseParameters adminDBParameters, SearchServiceInstance adminComponentInstance)
	{
		ULS.SendTraceTag(1684747321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Restoring (config-only) search service application '{0}'.", name);
		ULS.SendMappedEventTag(3020895u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreStarted, new object[3]
		{
			"new(config-only)",
			name,
			string.Empty
		});
		SearchServiceInstance[] instances = new SearchServiceInstance[1] { adminComponentInstance };
		SearchAdminUtils.StartServiceInstanceProvisioning<SearchServiceInstance>((IEnumerable<SearchServiceInstance>)instances);
		SearchAdminUtils.CompleteSearchServiceInstanceProvisioning(instances, delegate
		{
		});
		ULS.SendMappedEventTag(3020896u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreProvisionedSearchOnServers, new object[2]
		{
			name,
			string.Empty
		});
		try
		{
			SearchTopologyUtils.ValidateHostControllerStatusForConfigOnlyRestore(((SPPersistedObject)((SPServiceInstance)adminComponentInstance).Server).Name);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(2397788u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Hostcontroller status validation failed. Terminating the restore operation.\n {0}", ex);
			throw;
		}
		SearchServiceApplication searchServiceApplication = null;
		SearchAdminDatabase searchAdminDatabase = null;
		SearchGathererDatabase searchGathererDatabase = null;
		SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = null;
		SearchLinksDatabase searchLinksDatabase = null;
		SearchSettingsDatabase searchSettingsDatabase = null;
		bool flag = false;
		try
		{
			SqlConnection.ClearAllPools();
			ULS.SendTraceTag(1684747361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Attaching search admin database for search service application '{0}'.", name);
			searchAdminDatabase = SearchAdminDatabase.CreateInstance(((SPPersistedObject)service).Farm, adminDBParameters, (SPDatabaseValidation)2);
			((SPPersistedUpgradableObject)searchAdminDatabase).Invalidate();
			((SPPersistedObject)searchAdminDatabase).Update();
			if (SearchAdminUtils.IsSpo())
			{
				ULS.SendTraceTag(7124243u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating the SearchSettings database for search service application '{0}'.", name);
				SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters(name + "_SearchSettingsDB", adminDBParameters.Server, adminDBParameters.Username, adminDBParameters.Password, (string)null, (SPDatabaseParameterOptions)2);
				searchSettingsDatabase = SearchSettingsDatabase.CreateNew(SPFarm.Local, databaseParameters);
			}
			searchServiceApplication = new SearchServiceApplication(name, service, applicationPool, searchAdminDatabase, searchSettingsDatabase, SPPartitionOptions.UnPartitioned);
			ULS.SendTraceTag(1684747362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search service application '{0}' created.", name);
			ULS.SendMappedEventTag(3020897u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCreatedSSA, new object[2]
			{
				((SPPersistedObject)searchServiceApplication).Name,
				((SPPersistedObject)searchServiceApplication).Id.ToString()
			});
			searchServiceApplication.brStatus = BackupRestoreStatus.RestoreFixingTopology;
			searchServiceApplication.appState = 2;
			searchServiceApplication.configOnlyRestore = true;
			searchServiceApplication.SettingsSearchApi.UpdateConfigurationAfterRestore(searchServiceApplication.ApplicationName);
			adminComponentInstance = ((SPPersistedObject)adminComponentInstance).Clone() as SearchServiceInstance;
			searchServiceApplication.SettingsSearchApi.UpdateAdminComponentAfterRestore(((SPPersistedObject)((SPServiceInstance)adminComponentInstance).Server).Name, adminComponentInstance.DefaultIndexLocation);
			ULS.SendTraceTag(2151881u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updated admin component settings (Server : '{0}') for search service application '{1}'.", ((SPPersistedObject)((SPServiceInstance)adminComponentInstance).Server).Name, name);
			ULS.SendTraceTag(2151882u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating the crawl store database for search service application '{0}'.", name);
			SPDatabaseParameters databaseParameters2 = SPDatabaseParameters.CreateParameters(name + "_CrawlDB", adminDBParameters.Server, adminDBParameters.Username, adminDBParameters.Password, (string)null, (SPDatabaseParameterOptions)2);
			searchGathererDatabase = SearchGathererDatabase.CreateNew(SPFarm.Local, databaseParameters2);
			ULS.SendTraceTag(2151883u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating the analytics reporting store database for search service application '{0}'.", name);
			SPDatabaseParameters databaseParameters3 = SPDatabaseParameters.CreateParameters(name + "_AnalyticsReportingDB", adminDBParameters.Server, adminDBParameters.Username, adminDBParameters.Password, (string)null, (SPDatabaseParameterOptions)2);
			searchAnalyticsReportingDatabase = SearchAnalyticsReportingDatabase.CreateNew(SPFarm.Local, databaseParameters3);
			searchServiceApplication.AnalyticsReportingDatabaseList.Add(searchAnalyticsReportingDatabase);
			ULS.SendTraceTag(2151884u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating the link store database for search service application '{0}'.", name);
			SPDatabaseParameters databaseParameters4 = SPDatabaseParameters.CreateParameters(name + "_LinksDB", adminDBParameters.Server, adminDBParameters.Username, adminDBParameters.Password, (string)null, (SPDatabaseParameterOptions)2);
			searchLinksDatabase = SearchLinksDatabase.CreateNew(SPFarm.Local, databaseParameters4);
			flag = searchAdminDatabase.IsMajorVersion15OrAbove();
			searchServiceApplication.SettingsSearchApi.UpdateAfterConfigRestore(((SPPersistedObject)searchGathererDatabase).Id, ((SPPersistedObject)searchGathererDatabase).Name, ((SPPersistedObject)searchAnalyticsReportingDatabase).Id, ((SPPersistedObject)searchAnalyticsReportingDatabase).Name, ((SPPersistedObject)searchLinksDatabase).Id, ((SPPersistedObject)searchLinksDatabase).Name, flag, out var _);
			searchServiceApplication.brStatus = BackupRestoreStatus.RestoreUpgrading;
			((SPPersistedObject)searchServiceApplication).Update();
			searchServiceApplication.CreateLinkListForApplication();
			((SPIisWebServiceApplication)searchServiceApplication).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
			((SPIisWebServiceApplication)searchServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, "");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684747363u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Restoring (config-only) search service application '{0}' failed: {1}", name, ex2.ToString());
			string text = (((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null) ? ((SPPersistedObject)searchServiceApplication).Id.ToString() : string.Empty);
			ULS.SendMappedEventTag(3020898u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
			{
				name,
				text,
				ex2.ToString()
			});
			if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
			{
				try
				{
					((SPPersistedObject)searchAdminDatabase).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			if ((SPPersistedObject)(object)searchGathererDatabase != (SPPersistedObject)null)
			{
				((SPPersistedObject)searchGathererDatabase).Unprovision();
				try
				{
					((SPPersistedObject)searchGathererDatabase).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			if ((SPPersistedObject)(object)searchAnalyticsReportingDatabase != (SPPersistedObject)null)
			{
				((SPPersistedObject)searchAnalyticsReportingDatabase).Unprovision();
				try
				{
					((SPPersistedObject)searchAnalyticsReportingDatabase).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			if ((SPPersistedObject)(object)searchLinksDatabase != (SPPersistedObject)null)
			{
				((SPPersistedObject)searchLinksDatabase).Unprovision();
				try
				{
					((SPPersistedObject)searchLinksDatabase).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
			{
				try
				{
					((SPPersistedObject)searchServiceApplication).Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			throw;
		}
		searchServiceApplication.RunPostRestore(null);
		searchServiceApplication.ResetSystemManagerLocations();
		searchServiceApplication.ActivateDefaultSearchTopology(((SPPersistedObject)((SPServiceInstance)adminComponentInstance).Server).Name);
		if (!flag)
		{
			searchServiceApplication.LinksStores.Register(searchLinksDatabase);
			searchServiceApplication.AnalyticsReportingStores.Register(searchAnalyticsReportingDatabase);
		}
		searchServiceApplication.InitPageImpressionPartitionInfo();
		searchServiceApplication.InitSearchAnalyticsPartitionInfo();
		ULS.SendTraceTag(2151885u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Completed restoring (config-only) search service application '{0}'.", name);
		ULS.SendMappedEventTag(3020899u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCompleted, new object[2]
		{
			((SPPersistedObject)searchServiceApplication).Name,
			((SPPersistedObject)searchServiceApplication).Id.ToString()
		});
		return searchServiceApplication;
	}

	public override void Update()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (dirtyConfigProperties.Count > 0 || !SequentiallyCompareList(AutomaticallyCreatedStartAddresses, shadow_AutomaticallyCreatedStartAddresses) || !SequentiallyCompareList(QueryAccessList, shadow_QueryAccessList) || !SequentiallyCompareList(qp_PluggableSecurityTrimmerIds, shadow_qp_PluggableSecurityTrimmerIds) || !SequentiallyCompareList(qp_PluggableSecurityTrimmerTypeNames, shadow_qp_PluggableSecurityTrimmerTypeNames) || !SequentiallyCompareList(qp_PluggableSecurityTrimmerProperties, shadow_qp_PluggableSecurityTrimmerProperties) || !SequentiallyCompareList(qp_PluggableSecurityTrimmerIsPrePhase, shadow_qp_PluggableSecurityTrimmerIsPrePhase))
		{
			NeedsStoreInAdminDB = true;
		}
		((SPIisWebServiceApplication)this).Update();
		if (NeedsStoreInAdminDB && (int)((SPPersistedObject)this).Status == 0)
		{
			StoreConfigurationSettingsInAdminDB(checkPerPropertyFlag: true);
		}
	}

	internal GenericScsResponse InvokeGenericScsRequest(GenericScsRequest request, ScsRequestType requestType = (ScsRequestType)0)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		GenericScsResponse val = null;
		try
		{
			IScsManagementAgent managementAgentClient = SearchTopologyManager.SystemManager.GetManagementAgentClient<IScsManagementAgent>(SearchTopologyManager.SystemManager.NodeName, "ContentTransformation/ScsManagement");
			return managementAgentClient.InvokeGenericRequest(request, requestType);
		}
		catch (FaultException<ArgumentException> ex)
		{
			ULS.SendTraceTag(34927812u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search Application {0}: Argument exception when communicating with FSA {1}. {2}", ((SPPersistedObject)this).Name, SearchTopologyManager.SystemManager.NodeName, ex.ToString());
			GenericScsResponse val2 = new GenericScsResponse();
			val2.StatusCode = 0;
			val2.Content = ex.ToString();
			return val2;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18097745u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search Application {0}: Failed to communicate with FSA {1}. {2}", ((SPPersistedObject)this).Name, SearchTopologyManager.SystemManager.NodeName, ex2.ToString());
			GenericScsResponse val3 = new GenericScsResponse();
			val3.StatusCode = 0;
			val3.Content = ex2.ToString();
			return val3;
		}
	}

	internal SearchActivity SetSearchActivity(string id, string type, DateTime startTime, DateTime expireTime, string description, bool maintenace, bool scheduled)
	{
		SearchActivity val = null;
		List<Exception> list = new List<Exception>();
		IEnumerable<ISearchComponent> enumerable = from c in ActiveTopology.GetComponents()
			where c is Microsoft.Office.Server.Search.Administration.Topology.AdminComponent
			select c;
		foreach (ISearchComponent item in enumerable)
		{
			try
			{
				IAdminServiceManagementAgent managementAgentClient = SearchTopologyManager.SystemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(item.Name, "AdminService");
				val = managementAgentClient.SetSearchActivity(id, type, startTime, expireTime, description, maintenace, scheduled);
			}
			catch (Exception ex)
			{
				list.Add(ex);
				ULS.SendTraceTag(7624664u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search Application {0}: Failed to communicate with FSA {1}. {2}", ((SPPersistedObject)this).Name, item.Name, ex);
			}
		}
		if (val == null && list.Count > 0)
		{
			throw new AggregateException(list);
		}
		return val;
	}

	internal void ClearSearchActivity(string id)
	{
		List<Exception> list = new List<Exception>();
		bool flag = false;
		IEnumerable<ISearchComponent> enumerable = from c in ActiveTopology.GetComponents()
			where c is Microsoft.Office.Server.Search.Administration.Topology.AdminComponent
			select c;
		foreach (ISearchComponent item in enumerable)
		{
			try
			{
				IAdminServiceManagementAgent managementAgentClient = SearchTopologyManager.SystemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(item.Name, "AdminService");
				managementAgentClient.ClearSearchActivity(id);
				flag = true;
			}
			catch (Exception ex)
			{
				list.Add(ex);
				ULS.SendTraceTag(7624665u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search Application {0}: Failed to communicate with FSA {1}. {2}", ((SPPersistedObject)this).Name, item.Name, ex);
			}
		}
		if (!flag)
		{
			throw new AggregateException(list);
		}
	}

	internal IEnumerable<SearchActivity> GetSearchActivity(string id, string type, bool includeFinished, bool onlyMaintenance, bool onlyScheduled)
	{
		IAdminServiceManagementAgent managementAgentClient = SearchTopologyManager.SystemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(SearchTopologyManager.SystemManager.NodeName, "AdminService");
		return managementAgentClient.GetSearchActivity(id, type, includeFinished, onlyMaintenance, onlyScheduled);
	}

	internal void EnsureAdminWriteAccess()
	{
		((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
	}

	internal void SetQscPropertiesNeedUpdate()
	{
		dirtyConfigProperties.Add(BackupRestoreProperties.QscProperties);
	}

	internal void SetLingComponentsStatusPropertiesNeedUpdate()
	{
		dirtyConfigProperties.Add(BackupRestoreProperties.LingComponentsStatusProperties);
	}

	internal void SetRecommendationsPropertiesNeedUpdate()
	{
		dirtyConfigProperties.Add(BackupRestoreProperties.RecommendationsProperties);
	}

	private void InitInternalSettingsPlacedInAdminDb()
	{
		ImsQueryInternalUri = new StringSearchSetting(this, SearchSetting.SearchSettingDatabaseType.Config, "ImsQueryInternalUri", "");
	}

	public IList<Uri> GetSystemManagerLocationFromDb(Lease currentLease)
	{
		ULS.SendTraceTag(2220378u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Getting systemmanagerlocation from db");
		Lease val = ((!SPKillSwitch.IsActivated(LeasePersistenceLayser.LeaseOutageKillSwitch, "2016-09-01", "FASTSFX_LeaseOutage")) ? LeasePersistenceLayser.GetCurrentLeaseFailoverSession(SearchAdminDatabase.FailoverSqlSession, "SystemManager", SearchTopologyManager.SystemName) : LeasePersistenceLayser.GetCurrentLease(SearchAdminDatabase.SqlSession, "SystemManager", SearchTopologyManager.SystemName));
		lock (systemManagerLocationsLock)
		{
			if (val == null)
			{
				ULS.SendTraceTag(2220379u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unable to get systemmanagerlocation from db");
			}
			else if (IsLeaseUnchanged(currentLease, val))
			{
				ULS.SendTraceTag(2220380u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Lease not changed in db " + systemManagerLocations.First());
			}
			else
			{
				string uriString = val.MemberName.Replace("Services/InvokerService", "Management");
				systemManagerLocations = new List<Uri>
				{
					new Uri(uriString)
				};
				systemManagerLease = val;
				ULS.SendTraceTag(2220381u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Got new systemmanagerlocation from db " + systemManagerLocations.First());
			}
			return systemManagerLocations;
		}
	}

	private bool IsLeaseUnchanged(Lease currentLease, Lease newLease)
	{
		if (currentLease != null && currentLease.MemberName.Equals(newLease.MemberName))
		{
			return currentLease.TimeStamp.Equals(newLease.TimeStamp);
		}
		return false;
	}

	internal void ResetSystemManagerLocations()
	{
		lock (systemManagerLocationsLock)
		{
			ULS.SendTraceTag(2360780u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Resetting system manager locations");
			SqlCommand sqlCommand = new SqlCommand("TRUNCATE TABLE dbo.MSSSearchLease");
			sqlCommand.CommandType = CommandType.Text;
			SqlCommand command = sqlCommand;
			try
			{
				using (SearchAdminDatabase.SqlSession.ExecuteReader(command))
				{
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(2360781u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unable to clean lease table: {0}", ex);
				throw;
			}
			systemManagerLocations = null;
			systemManagerLease = null;
		}
	}

	public static bool IsAnalyticsTopology(ConstellationTypes constellationType)
	{
		return constellationType == ConstellationTypes.Full;
	}

	public ISearchTopology GetTopology(Guid topologyid)
	{
		return SearchTopologyManager.GetTopology(topologyid);
	}

	public ISearchTopology GetActiveTopology(string constellationName)
	{
		return SearchTopologyManager.GetActiveTopology(constellationName);
	}

	public ISearchTopology CreateTopology()
	{
		return CreateTopology(ConstellationTypes.Full);
	}

	public ISearchTopology CreateTopology(ConstellationTypes constellationType)
	{
		return SearchTopologyManager.Create(constellationType, activate: false);
	}

	public ISearchTopology CreateTopology(ConstellationTypes constellationType, bool activate)
	{
		return SearchTopologyManager.Create(constellationType, activate);
	}

	public ISearchTopology CreateTopology(ISearchTopology existingTopology)
	{
		return SearchTopologyManager.Create(existingTopology);
	}

	private void UpdateConfiguration(ISearchTopologyManager manager)
	{
		ULS.SendTraceTag(5625097u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating configurations.");
		TimeSpan timeSpan = TimeSpan.FromMinutes(10.0);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			IAdminServiceManagementAgent managementAgentClient = manager.SystemManager.GetManagementAgentClient<IAdminServiceManagementAgent>(manager.SystemManager.NodeName, "AdminService");
			while (managementAgentClient.IsPendingReconfiguration)
			{
				if ((double)stopwatch.ElapsedMilliseconds > timeSpan.TotalMilliseconds)
				{
					ULS.SendTraceTag(5625098u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Polling for BasicAdmin busy has timed out.");
					throw new CommunicationException("Timed out waiting for IsPendingReconfiguration to become false");
				}
				ULS.SendTraceTag(5625099u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "BasicAdmin is busy. IsPendingReconfiguration returned true. Will re-try again.");
				Thread.Sleep(TimeSpan.FromSeconds(20.0));
			}
			AsyncHandle val = managementAgentClient.StartUpdateConfiguration();
			bool flag = default(bool);
			while (!managementAgentClient.PollUpdateConfiguration(val, ref flag))
			{
				ULS.SendTraceTag(5625100u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Waiting for system manager to start applying constellation.");
				Thread.Sleep(TimeSpan.FromSeconds(20.0));
			}
			while (managementAgentClient.IsPendingReconfiguration)
			{
				ULS.SendTraceTag(5625101u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Waiting until pending configurations to finish.");
				Thread.Sleep(TimeSpan.FromSeconds(10.0));
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(5625102u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to Update configuration. {0}", ex);
			throw Extensions.PreserveStackTrace((Exception)ex);
		}
		ULS.SendTraceTag(5625103u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Configurations updated.");
	}

	public bool ForceJunoConfigUpdate()
	{
		List<string> list = new List<string>();
		list.Add("ContentTransformation/ContentEngine");
		list.Add("InteractionEngine");
		list.Add("AnalysisEngine");
		list.Add("IndexController");
		List<string> list2 = list;
		TimeSpan retryTimeout = TimeSpan.FromMinutes(15.0);
		TimeSpan timeSpan = TimeSpan.FromMinutes(5.0);
		foreach (string item in list2)
		{
			ULS.SendTraceTag(5625104u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Pushing configuration for management agent {0}", item);
			try
			{
				int handle = RetryNodeOperationWhileNoEndPoint((INodeOperationsManagementAgent agent) => agent.PushConfiguration(), item, retryTimeout, 15000, 180000);
				DateTime dateTime = DateTime.UtcNow.Add(timeSpan);
				while (!RetryNodeOperationWhileNoEndPoint((INodeOperationsManagementAgent agent) => agent.NodeOperationFinished(handle), item, timeSpan, 15000, 15000) && DateTime.UtcNow < dateTime)
				{
					ULS.SendTraceTag(5625105u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Configuration push not finished yet. Sleeping {0} ms before retry.", 15000);
					Thread.Sleep(15000);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5625106u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to push config for management agent {0}: {1}", item, ex);
				return false;
			}
			ULS.SendTraceTag(5625107u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Pushed config for management agent {0}", item);
		}
		try
		{
			UpdateConfiguration(SearchTopologyManager);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5625108u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to update configuration, {0}", ex2);
			return false;
		}
		ULS.SendTraceTag(5625109u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Forced config updated completed.");
		return true;
	}

	private T RetryNodeOperationWhileNoEndPoint<T>(Func<INodeOperationsManagementAgent, T> func, string agentName, TimeSpan retryTimeout, int constSleepTimeMs, int constMaxSleepTimeMs, int operationTimeoutMs = 60000)
	{
		//IL_004d: Expected O, but got Unknown
		Exception ex = null;
		DateTime utcNow = DateTime.UtcNow;
		SystemClient val = null;
		int num = 1;
		while (DateTime.UtcNow - utcNow < retryTimeout)
		{
			try
			{
				val = GetSystemClient();
				INodeOperationsManagementAgent managementAgentClient = ((AbstractSystemClient)val).GetManagementAgentClient<INodeOperationsManagementAgent>(((AbstractSystemClient)val).NodeName, agentName);
				((IContextChannel)managementAgentClient).OperationTimeout = TimeSpan.FromMilliseconds(operationTimeoutMs);
				return func(managementAgentClient);
			}
			catch (ControllerException ex2)
			{
				ControllerException ex3 = ex2;
				ex = (Exception)(object)ex3;
			}
			catch (EndpointNotFoundException ex4)
			{
				ex = ex4;
			}
			catch (ServerTooBusyException ex5)
			{
				ex = ex5;
			}
			catch (InvalidOperationException ex6)
			{
				ex = ex6;
			}
			catch (TimeoutException ex7)
			{
				ex = ex7;
			}
			catch (FaultException ex8)
			{
				throw Extensions.PreserveStackTrace((Exception)ex8);
			}
			catch (CommunicationException ex9)
			{
				ex = ex9;
			}
			finally
			{
				if (val != null)
				{
					((AbstractSystemClient)val).Disconnect();
				}
			}
			int val2 = num * constSleepTimeMs;
			val2 = Math.Min(val2, constMaxSleepTimeMs);
			ULS.SendTraceTag(2151942u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connection problems with the management agent '{0}'. Sleeping {1} ms before next retry.", agentName, val2);
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2151943u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Exception from WCF connection/call: {0}.", ex.GetType());
			}
			Thread.Sleep(val2);
			num++;
		}
		throw Extensions.PreserveStackTrace(ex);
	}

	internal SystemClient GetSystemClient(IList<Uri> systemManagerLocations = null)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		if (systemManagerLocations == null)
		{
			systemManagerLocations = SystemManagerLocations;
		}
		if (systemManagerLocations == null || systemManagerLocations.Count == 0)
		{
			throw new InvalidOperationException("No system manager locations set, search application might not be ready yet.");
		}
		SearchRuntimeService service = SearchRuntimeService.GetService(((SPPersistedObject)this).Farm);
		EndpointIdentity endpointIdentity = (((SPPersistedObject)(object)service != (SPPersistedObject)null && (SPPersistedObject)(object)((SPWindowsService)service).ProcessIdentity != (SPPersistedObject)null && ((SPWindowsService)service).ProcessIdentity.Username != null) ? EndpointIdentity.CreateUpnIdentity(((SPWindowsService)service).ProcessIdentity.Username) : null);
		if (endpointIdentity == null)
		{
			ULS.SendTraceTag(1705360u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Endpoint identity could not be created and is null");
		}
		Binding binding = ClientFactory.CreateBinding(systemManagerLocations[0], true, true);
		SharePointServiceConfigurator sharePointServiceConfigurator = new SharePointServiceConfigurator();
		SystemClient val = new SystemClient(binding, endpointIdentity, (WcfServiceConfigurator)(object)sharePointServiceConfigurator);
		((AbstractSystemClient)val).SystemManagerLocations = systemManagerLocations;
		SystemClient val2 = val;
		if (!((AbstractSystemClient)val2).Connect())
		{
			throw new InvalidOperationException("Failed to connect to system manager. SystemManagerLocations: " + string.Join(", ", systemManagerLocations), ((AbstractSystemClient)val2).ConnectionException);
		}
		return val2;
	}

	public bool ForceNodeRunnerLargeObjectHeapCompaction(string nodeName)
	{
		return InvokeNodeControllerManagementAgent(nodeName, (INodeControllerManagementAgent agent) => agent.CompactLargeObjectHeap());
	}

	public bool ForceNodeRunnerGarbageCollection(string nodeName)
	{
		return InvokeNodeControllerManagementAgent(nodeName, (INodeControllerManagementAgent agent) => agent.ForceGarbageCollection());
	}

	internal bool InvokeNodeControllerManagementAgent(string nodeName, Func<INodeControllerManagementAgent, bool> operation)
	{
		Exception ex = null;
		_ = DateTime.UtcNow;
		for (int i = 1; i <= 3; i++)
		{
			SystemClient val = null;
			try
			{
				val = GetSystemClient();
				INodeControllerManagementAgent managementAgentClient = ((AbstractSystemClient)val).GetManagementAgentClient<INodeControllerManagementAgent>(nodeName, "NodeController");
				return operation(managementAgentClient);
			}
			catch (EndpointNotFoundException ex2)
			{
				ex = ex2;
			}
			catch (ServerTooBusyException ex3)
			{
				ex = ex3;
			}
			catch (InvalidOperationException ex4)
			{
				ex = ex4;
			}
			catch (TimeoutException ex5)
			{
				ex = ex5;
			}
			catch (FaultException ex6)
			{
				throw Extensions.PreserveStackTrace((Exception)ex6);
			}
			catch (CommunicationException ex7)
			{
				ex = ex7;
			}
			finally
			{
				if (val != null)
				{
					((AbstractSystemClient)val).Disconnect();
				}
			}
			Thread.Sleep(TimeSpan.FromSeconds(i));
		}
		throw Extensions.PreserveStackTrace(ex);
	}

	internal void ValidateNewState(SearchApplicationState newState)
	{
		bool flag = appState == 0;
		if (newState == SearchApplicationState.MovePartitions && appState == 32)
		{
			flag = true;
		}
		if (!flag)
		{
			string text = BuildStateString(appState);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Administration_InvalidApplicationState), new object[2]
			{
				newState.ToString(),
				text
			}));
		}
	}

	internal void SetApplicationState(SearchApplicationState state)
	{
		SetBackupRestoreStates(BackupRestoreStatus.None, state, ignoreBackupRestoreStatusFlag: true, ignoreSearchApplicationStateFlag: false);
	}

	internal void ResetApplicationState(SearchApplicationState state)
	{
		ULS.SendTraceTag(1848714u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ResetApplicationState: Application '{0}', resetting state {1} ({2}), current state {3}", ((object)this).ToString(), (int)state, state.ToString(), appState);
		SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
		searchServiceApplication.appState &= (int)(~state);
		((SPPersistedObject)searchServiceApplication).Update();
	}

	internal static string BuildStateString(int state)
	{
		string text = string.Empty;
		string format = StringResourceManager.GetString(LocStringId.Administration_ApplicationStateFormatString);
		foreach (SearchApplicationState value in Enum.GetValues(typeof(SearchApplicationState)))
		{
			if (((uint)state & (uint)value) != 0)
			{
				text = ((!string.IsNullOrEmpty(text)) ? string.Format(format, text, value.ToString()) : value.ToString());
			}
		}
		return text;
	}

	public void RefreshComponents()
	{
		AdminComponent.Initialized = false;
		foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)CrawlComponents)
		{
			item.SetState(CrawlComponentState.Uninitialized);
		}
	}

	protected override void ProvisionInstances()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)SPServer.LocalServerRole == 4)
		{
			((SPServiceApplication)this).ProvisionInstances();
			return;
		}
		ULS.SendTraceTag(16807893u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "Scheduling SSA (name '{0}' and type '{1}') provisioning instances jobs.", ((SPPersistedObject)this).DisplayName, ((object)this).GetType().FullName);
		List<ServiceApplicationInstanceProvisioningJobDefinition> list = new List<ServiceApplicationInstanceProvisioningJobDefinition>(((SPServiceApplication)this).ServiceInstances.Count);
		foreach (SPServiceInstance item in ((IEnumerable<SPServiceInstance>)((SPServiceApplication)this).ServiceInstances).Where((SPServiceInstance serviceInstance) => (int)((SPPersistedObject)serviceInstance).Status == 0))
		{
			ServiceApplicationInstanceProvisioningJobDefinition serviceApplicationInstanceProvisioningJobDefinition = new ServiceApplicationInstanceProvisioningJobDefinition(this, item.Server, ((SPPersistedObject)item).Id);
			list.Add(serviceApplicationInstanceProvisioningJobDefinition);
			((SPJobDefinition)serviceApplicationInstanceProvisioningJobDefinition).RunNow();
		}
		((IEnumerable<SPJobDefinition>)list).WaitForAllSharepointJobs(((SPPersistedObject)this).Id.ToString(), TimeSpan.FromMinutes(60.0));
	}

	private SPIisWebServiceEndpoint GetEndpointByName(string endpointName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (endpointName == null)
		{
			return null;
		}
		SPIisWebServiceEndpoint result = null;
		foreach (SPIisWebServiceEndpoint endpoint in ((SPIisWebServiceApplication)this).Endpoints)
		{
			SPIisWebServiceEndpoint val = endpoint;
			if (string.Equals(endpointName, ((SPPersistedObject)val).Name, StringComparison.Ordinal))
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private bool UpgradeEndpoints()
	{
		bool result = false;
		SPIisWebServiceEndpoint endpointByName = GetEndpointByName(string.Empty);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName)
		{
			try
			{
				ULS.SendTraceTag(1731342455u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Removing the net.tcp endpoint from application '{0}", ((object)this).ToString());
				SPIisWebServiceEndpoint defaultEndpoint = ((SPIisWebServiceApplication)this).DefaultEndpoint;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultEndpoint && string.Equals(((SPPersistedObject)endpointByName).Name, ((SPPersistedObject)defaultEndpoint).Name, StringComparison.Ordinal))
				{
					SPIisWebServiceEndpoint endpointByName2 = GetEndpointByName("http");
					SPIisWebServiceEndpoint endpointByName3 = GetEndpointByName("https");
					if ((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName2)
					{
						((SPIisWebServiceApplication)this).DefaultEndpoint = endpointByName2;
						((SPPersistedObject)this).Update();
					}
					else
					{
						if (!((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName3))
						{
							ULS.SendTraceTag(1731342456u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "An error occurred while deleting the net.tcp endpoint from application '{0}'.  The net.tcp endpoint cannot be deleted because an alternative default endpoint cannot be found.", ((object)this).ToString());
							return result;
						}
						((SPIisWebServiceApplication)this).DefaultEndpoint = endpointByName3;
						((SPPersistedObject)this).Update();
					}
				}
				((SPPersistedObject)endpointByName).Unprovision();
				((SPPersistedObject)endpointByName).Delete();
				((SPPersistedObject)this).Update();
				result = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731342457u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "An error occurred while deleting the net.tcp endpoint from application '{0}'.  Exception details: {1}", ((object)this).ToString(), ex.ToString());
			}
		}
		return result;
	}

	public override void Provision()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)this).Status == 0)
		{
			if (UpgradeEndpoints())
			{
				((SPIisWebServiceApplication)this).Provision();
			}
			ULS.SendTraceTag(1684747380u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search service application  '{0}' is Online.", ((SPPersistedObject)this).Name);
			return;
		}
		ULS.SendTraceTag(1684747381u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provisioning search service application '{0}'.", ((SPPersistedObject)this).Name);
		if ((int)((SPPersistedObject)((SPServiceApplication)this).Service).Status != 0)
		{
			ULS.SendMappedEventTag(3020928u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_ProvisionFailed, new object[3]
			{
				((SPPersistedObject)this).Id.ToString(),
				((SPPersistedObject)this).Name,
				StringResourceManager.GetString(LocStringId.Administration_ServiceIsOffline)
			});
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_ServiceIsOffline));
		}
		SynchronizeDatabases();
		try
		{
			LocationFactory.CreateOOBLocations(this);
			ResultItemTypeDatabase.ProvisionOOBResultTypes();
			bool enabled = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this) != SPPartitionOptions.UnPartitioned;
			UpdatePartitionIdManagedProperty(enabled);
		}
		catch (SearchObjectReadOnlyDatabaseException ex)
		{
			ULS.SendTraceTag(6697935u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Warning: Search Application {0}: Failed to update read-only SQL database: {1}", ((SPPersistedObject)this).Name, ex.Message);
		}
		catch (SqlException sqlException)
		{
			ProcessSqlExceptionDuringRestore(sqlException);
		}
		catch (DatabaseException dbException)
		{
			ProcessDatabaseExceptionDuringRestore(dbException);
		}
		GenerateTripleDESKey();
		GenerateAESEncryptionKey();
		CrawlReportCleanupJobDefinition.EnsureJob(this);
		TopologyCleanupJobDefinition.EnsureJob(this);
		if (SearchAdminUtils.IsSPFSKU())
		{
			ULS.SendTraceTag(2168325u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Custom Dictionary Deployment timer job will not provisioned for this SKU. Installed Product Id: {0}", SetupLicensing.DominantInstalledProduct);
		}
		else
		{
			CustomDictionaryDeploymentJobDefinition.EnsureJob(this);
		}
		SpellingDictionaryUpdateJobDefinition.EnsureJob(this);
		QuerySuggestionsJobDefinition.EnsureJob(this);
		SpellingCustomizationsUpgradeJobDefinition.EnsureJob(this);
		CrawlStoreRebalancerJobDefinition.EnsureJob(this);
		AnalyticsJobDefinition.RegisterJob(this);
		UsageAnalyticsJobDefinition.RegisterJob(this);
		if (SearchAdminUtils.IsSpo())
		{
			SearchTopologyStatisticsJobDefinition.EnsureJob(this);
		}
		if (SearchAdminUtils.IsSPFSKU())
		{
			ULS.SendTraceTag(2228829u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Query Classification Dictionary Update timer job will not provisioned for this SKU. Installed Product Id: {0}", SetupLicensing.DominantInstalledProduct);
		}
		else
		{
			QueryClassificationDictionaryJobDefinition.EnsureJob(this);
			QueryClassificationDictionaryUpdateTimerJobDefinition.EnsureJob(this);
		}
		ULS.SendTraceTag(1684747382u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Provisioning TraceDiagnosticsProvider.");
		TraceDiagnosticsProvider.ProvisionJob(SearchService);
		UpgradeEndpoints();
		AnalyticsServiceAdministrationImpl.Provision();
		((SPIisWebServiceApplication)this).Provision();
		ULS.SendTraceTag(2151886u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search service application '{0}' is Online.", ((SPPersistedObject)this).Name);
		if (brStatus == BackupRestoreStatus.RestorePostUpgrade)
		{
			CompleteRestore();
		}
		ULS.SendMappedEventTag(3020929u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_ProvisionCompleted, new object[2]
		{
			((SPPersistedObject)this).Id.ToString(),
			((SPPersistedObject)this).Name
		});
		ULS.SendTraceTag(1684747568u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provisioned search service application '{0}'.", ((SPPersistedObject)this).Name);
	}

	private void DeleteAnalyticsFiles()
	{
		ULS.SendTraceTag(2159499u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting deletion of analytics data");
		string text = null;
		for (int num = 0; num < 3; num++)
		{
			try
			{
				SystemClient systemClient = GetSystemClient();
				try
				{
					ULS.SendTraceTag(4036034u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[DeleteAnalyticsFiles] - SSA - SystemManagerLocation - {0}", SystemManagerLocations.First().ToString());
					ULS.SendTraceTag(4036035u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[DeleteAnalyticsFiles] - Getting System Client Info : NodeName - {0}, SystemName - {1}, SystemManagerLocation - {2}", ((AbstractSystemClient)systemClient).NodeName, ((AbstractSystemClient)systemClient).SystemName, ((AbstractSystemClient)systemClient).SystemManagerLocations.First().ToString());
					IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
					((IContextChannel)managementAgentClient).OperationTimeout = TimeSpan.FromMinutes(5.0);
					managementAgentClient.DeleteData();
				}
				finally
				{
					((IDisposable)systemClient)?.Dispose();
				}
				text = null;
			}
			catch (Exception ex)
			{
				text = ex.Message;
				ULS.SendTraceTag(2159500u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deletion attempt {0} of {1} for analytics data failed: {2}", num + 1, 3, ex);
				goto IL_012c;
			}
			break;
			IL_012c:
			if (num + 1 < 3)
			{
				Thread.Sleep(TimeSpan.FromSeconds(60.0));
			}
		}
		if (text == null)
		{
			ULS.SendTraceTag(2159501u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deletion of analytics data completed");
			return;
		}
		ULS.SendTraceTag(2159502u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Skipped deletion of analytics data: {0}", text);
	}

	public override void Unprovision(bool deleteData)
	{
		AnalyticsJobDefinition.UnregisterJob(this);
		UsageAnalyticsJobDefinition.UnregisterJob(this);
		SearchTopologyStatisticsJobDefinition job = SearchTopologyStatisticsJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			((SPPersistedObject)job).Delete();
		}
		CrawlReportCleanupJobDefinition job2 = CrawlReportCleanupJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job2 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job2).Delete();
		}
		TopologyCleanupJobDefinition job3 = TopologyCleanupJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job3 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job3).Delete();
		}
		QueryClassificationDictionaryUpdateTimerJobDefinition job4 = QueryClassificationDictionaryUpdateTimerJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job4 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job4).Delete();
		}
		QueryClassificationDictionaryJobDefinition job5 = QueryClassificationDictionaryJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job5 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job5).Delete();
		}
		CustomDictionaryDeploymentJobDefinition job6 = CustomDictionaryDeploymentJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job6 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job6).Delete();
		}
		SpellingDictionaryUpdateJobDefinition job7 = SpellingDictionaryUpdateJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job7 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job7).Delete();
		}
		QuerySuggestionsJobDefinition job8 = QuerySuggestionsJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job8 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job8).Delete();
		}
		SpellingCustomizationsUpgradeJobDefinition job9 = SpellingCustomizationsUpgradeJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job9 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job9).Delete();
		}
		CrawlStoreRebalancerJobDefinition job10 = CrawlStoreRebalancerJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job10 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job10).Delete();
		}
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null && deleteData)
		{
			DeleteAnalyticsFiles();
		}
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			foreach (SearchTopology item in from t in Topologies
				group t by t.ConstellationName into g
				select g.First())
			{
				SearchTopologyManager.KillSearchTopologyMainJob(this, item.ConstellationName);
			}
		}
		else
		{
			SearchTopologyManager.KillActivationJob(SearchTopologyActivationJobDefinition.GetJobName(this));
		}
		ULS.SendTraceTag(2446033u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trying to remove all search components in {0}", ((SPPersistedObject)this).DisplayName);
		SearchTopologyUtils.DeleteAllActiveNodes(this);
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null && ActiveTopology is SearchTopology topology)
		{
			SearchTopologyManager.DeactivateTopology(topology);
		}
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			string constellationName = SearchTopologyUtils.GenerateSystemName(ApplicationName);
			SearchTopologyManager.KillSearchTopologyMainJob(this, constellationName);
			SearchTopologyManager.DeleteTopologyQueue(this, constellationName);
			SearchTopologyManager.DeleteAllMainJobDataObjects(this, constellationName);
		}
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null)
		{
			DeleteCrawlComponents();
			foreach (CrawlStore item2 in (IEnumerable<CrawlStore>)CrawlStores)
			{
				ULS.SendTraceTag(1684747573u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting Crawl Store '{0}'.", item2.Name);
				item2.Delete(deleteData);
				ULS.SendTraceTag(1684747574u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Crawl Store '{0}' has been deleted.", item2.Name);
			}
			foreach (AnalyticsReportingStore item3 in (IEnumerable<AnalyticsReportingStore>)AnalyticsReportingStores)
			{
				ULS.SendTraceTag(1835693623u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting Analytics Reporting Store '{0}'.", item3.Name);
				item3.Delete(deleteData);
				ULS.SendTraceTag(1835693624u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Analytics Reporting Store '{0}' has been deleted.", item3.Name);
			}
			foreach (LinksStore item4 in (IEnumerable<LinksStore>)LinksStores)
			{
				ULS.SendTraceTag(1835693625u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting Links Store '{0}'.", item4.Name);
				item4.Delete(deleteData, validateEmpty: false);
				ULS.SendTraceTag(1835693872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Links Store '{0}' has been deleted.", item4.Name);
			}
			string name = ((SPPersistedObject)SearchAdminDatabase).Name;
			ULS.SendTraceTag(1684747575u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Deleting SearchAdminDatabase '{0}'.", name);
			if (deleteData)
			{
				((SPPersistedObject)SearchAdminDatabase).Unprovision();
			}
			((SPPersistedObject)SearchAdminDatabase).Delete();
			ULS.SendTraceTag(1684747576u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchAdminDatabase '{0}' has been deleted.", name);
		}
		if ((SPPersistedObject)(object)SearchSettingsDatabase != (SPPersistedObject)null)
		{
			string name2 = ((SPPersistedObject)SearchSettingsDatabase).Name;
			ULS.SendTraceTag(5903712u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Deleting SearchSettingsDatabase '{0}'.", name2);
			if (deleteData)
			{
				((SPPersistedObject)SearchSettingsDatabase).Unprovision();
			}
			((SPPersistedObject)SearchSettingsDatabase).Delete();
			ULS.SendTraceTag(5903713u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchSettingsDatabase '{0}' has been deleted.", name2);
		}
		try
		{
			CrawlAccountMasterKey = null;
		}
		catch (SPUpdatedConcurrencyException)
		{
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
			int num = 3;
			for (int num2 = 0; num2 < num; num2++)
			{
				try
				{
					searchServiceApplication.CrawlAccountMasterKey = null;
					break;
				}
				catch (SPUpdatedConcurrencyException)
				{
					searchServiceApplication = ((SPPersistedObject)searchServiceApplication).Clone() as SearchServiceApplication;
				}
			}
		}
		((SPIisWebServiceApplication)this).Unprovision(deleteData);
		ULS.SendMappedEventTag(3020930u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_UnprovisionCompleted, new object[2]
		{
			((SPPersistedObject)this).Id.ToString(),
			((SPPersistedObject)this).Name
		});
	}

	public void DeleteSearchTopology(string constellationName)
	{
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null && !ActiveTopologies.Any((ISearchTopology t) => t.ConstellationName.Equals(constellationName)))
		{
			ULS.SendTraceTag(20739085u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "There is no ActiveTopology with constellationName {0}, nothing to delete.", constellationName);
			return;
		}
		SearchTopologyManager.KillActivationJob(SearchTopologyActivationJobDefinition.GetJobName(this));
		ULS.SendTraceTag(17319514u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trying to remove all Juno components in constellation {0}", constellationName);
		bool flag = SearchTopologyUtils.DeleteAllActiveNodes(this, constellationName);
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null)
		{
			SearchTopology topology = GetActiveTopology(constellationName) as SearchTopology;
			SearchTopologyManager.DeactivateTopology(topology);
		}
		else
		{
			ULS.SendTraceTag(17319513u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search admin database was null, unable to set topology to Inactive state");
		}
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null)
		{
			if (SPKillSwitch.IsActivated(LeasePersistenceLayser.LeaseOutageKillSwitch, "2016-09-01", "FASTSFX_LeaseOutage"))
			{
				LeasePersistenceLayser.CleanupLease(SearchAdminDatabase.SqlSession, constellationName);
			}
			else
			{
				LeasePersistenceLayser.CleanupLeaseFailoverSession(SearchAdminDatabase.FailoverSqlSession, constellationName);
			}
			SharePointConfigurationPersistenceLayer sharePointConfigurationPersistenceLayer = new SharePointConfigurationPersistenceLayer(ApplicationName, constellationName);
			sharePointConfigurationPersistenceLayer.CleanTables();
		}
		else
		{
			ULS.SendTraceTag(17610904u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search admin database was null, unable to clean up admin db constellation and lease tables");
		}
		SearchSynchronizationProxy.GetInstance(this, constellationName).DeleteSyncObject();
		((SPPersistedObject)(object)SearchTopologyActivationExceptionData.GetInstance(this, constellationName)).DeleteExistingObject();
		if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
		{
			SearchTopologyManager.KillSearchTopologyMainJob(this, constellationName);
			SearchTopologyManager.DeleteTopologyQueue(this, constellationName);
			SearchTopologyManager.DeleteAllMainJobDataObjects(this, constellationName);
		}
		if (!((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null) || !flag)
		{
			return;
		}
		foreach (ISearchTopology item in Topologies.Where((ISearchTopology t) => t.ConstellationName.Equals(constellationName)))
		{
			if (item.State != SearchTopologyState.Inactive)
			{
				SearchTopologyManager.DeactivateTopology(item as SearchTopology);
			}
			item.Delete();
		}
	}

	private void DeleteCrawlComponents()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)this).Status != 0 || ActiveRestoreIsRunning || !AdminComponent.Initialized)
		{
			ULS.SendTraceTag(2230421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Skipping DeleteCrawlComponents for search application : '{0}' because SSA or admin component is not online or an active restore operation is running .", ((SPPersistedObject)this).Name);
			return;
		}
		foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)CrawlComponents)
		{
			item.SetDesiredState(CrawlComponentState.Uninitialized);
		}
		DateTime dateTime = DateTime.UtcNow.AddMinutes(5.0);
		bool flag = false;
		while (DateTime.UtcNow < dateTime)
		{
			flag = CrawlComponents.All((CrawlComponent comp) => comp.State == CrawlComponentState.Uninitialized);
			if (flag)
			{
				break;
			}
			Thread.Sleep(2000);
		}
		if (!flag)
		{
			foreach (CrawlComponent item2 in (IEnumerable<CrawlComponent>)CrawlComponents)
			{
				if (item2.State != CrawlComponentState.Uninitialized)
				{
					ULS.SendTraceTag(2396230u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DeleteCrawlComponents: Ignoring failure to delete crawl component {0}, status is {1} after 5 minutes, ServerId: {2}.", item2.Name, item2.State, item2.ServerId);
				}
			}
		}
		SettingsSearchApi.UpdateAdminComponent(null, Guid.Empty, null, null);
		if (!SettingsSearchApi.WaitForAdminComponentChange(Guid.Empty, string.Empty, TimeSpan.FromMinutes(5.0)))
		{
			ULS.SendTraceTag(2396231u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DeleteCrawlComponents: Ignoring failure to delete admin component {0} on server {1}", AdminComponent.Name, AdminComponent.ServerId);
		}
	}

	public override void Delete()
	{
		SearchAdminWebService.DeleteApplication(this);
		SearchConfigWizardContext.DeleteInstance(((SPPersistedObject)this).Id);
		((SPIisWebServiceApplication)this).Delete();
		ULS.SendMappedEventTag(3020931u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_Deleted, new object[2]
		{
			((SPPersistedObject)this).Id.ToString(),
			((SPPersistedObject)this).Name
		});
	}

	private void GenerateTripleDESKey()
	{
		if (tripleDESKey != null)
		{
			return;
		}
		try
		{
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
			tripleDESCryptoServiceProvider.KeySize = 192;
			tripleDESCryptoServiceProvider.GenerateKey();
			tripleDESKey = tripleDESCryptoServiceProvider.Key;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747577u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to generate ramdom encryption key. Exception: {0}", ex);
			throw;
		}
	}

	private byte[] GetAESEncryptionKeyByteArray(SPEncryptedString secureKey)
	{
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			SecureString secureStringValue = secureKey.SecureStringValue;
			string text = SearchAdminUtils.SecureStringToString(secureStringValue);
			return SearchAdminUtils.StringToBytes(text);
		}
	}

	private void GenerateAESEncryptionKey()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if ((SPPersistedObject)(object)aesEncryptionKey != (SPPersistedObject)null)
		{
			return;
		}
		try
		{
			using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			aesCryptoServiceProvider.KeySize = 128;
			aesCryptoServiceProvider.GenerateKey();
			aesEncryptionKey = new SPEncryptedString((string)null, (SPPersistedObject)(object)this);
			aesEncryptionKey.UpdateSecureStringValue(SPSecureString.FromString(SearchAdminUtils.BytesToString(aesCryptoServiceProvider.Key)));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1339913u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to generate random encryption key. Exception: {0}", ex);
			throw;
		}
	}

	internal void ProvisionLocal(SearchQueryAndSiteSettingsServiceInstance serviceInstance)
	{
		((SPServiceApplication)this).ProvisionLocal((SPServiceInstance)(object)serviceInstance);
	}

	internal void UnprovisionLocal(SearchQueryAndSiteSettingsServiceInstance serviceInstance)
	{
		((SPServiceApplication)this).UnprovisionLocal((SPServiceInstance)(object)serviceInstance);
	}

	public override void SetAdministrationAccessControl(SPCentralAdministrationSecurity security)
	{
		((SPServiceApplication)this).SetAdministrationAccessControl(security);
		SynchronizeDatabases();
	}

	public bool CheckAdministrationAccess(SPCentralAdministrationRights rights)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((SPServiceApplication)this).CheckAdministrationAccess(rights);
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		((SPIisWebServiceApplication)this).OnProcessIdentityChanged(processSecurityIdentifier);
		SynchronizeDatabases();
	}

	private void SetBackupRestoreStatus(BackupRestoreStatus br)
	{
		SetBackupRestoreStates(br, SearchApplicationState.Backup, ignoreBackupRestoreStatusFlag: false, ignoreSearchApplicationStateFlag: true);
	}

	private void SetBackupRestoreStates(BackupRestoreStatus backupRestoreStatus, SearchApplicationState searchApplicationState, bool ignoreBackupRestoreStatusFlag, bool ignoreSearchApplicationStateFlag)
	{
		if (!ignoreBackupRestoreStatusFlag)
		{
			brStatus = backupRestoreStatus;
		}
		if (!ignoreSearchApplicationStateFlag)
		{
			ULS.SendTraceTag(2199695u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SetApplicationState: Application '{0}', setting state {1} ({2}), current state {3}", ((object)this).ToString(), (int)searchApplicationState, searchApplicationState.ToString(), appState);
			ValidateNewState(searchApplicationState);
			appState |= (int)searchApplicationState;
		}
		((SPPersistedObject)this).Update();
	}

	internal bool OnPrepareBackup(SPBackupInformation args)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		((SPBackupRestoreInformation)args).SetParameter("Id", (object)((SPPersistedObject)this).Id);
		if (((SPBackupRestoreInformation)args).Self.CanBackup)
		{
			ULS.SendTraceTag(1684747617u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Entering OnPrepareBackup for search service application '{0}' ('{1}')", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).DisplayName);
			ULS.SendMappedEventTag(3020932u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupStarted, new object[3]
			{
				((object)((SPBackupRestoreInformation)args).BackupMethod).ToString().ToLower(),
				((SPPersistedObject)this).Name,
				((SPPersistedObject)this).Id.ToString()
			});
			try
			{
				ValidateNewState(SearchApplicationState.Backup);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(2151887u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup failed for search service application '{0}'. A search service application in state '{1}' can't start a backup. {2}", ((SPPersistedObject)this).Name, BuildStateString(appState), ex.ToString());
				ULS.SendMappedEventTag(3020933u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
				{
					((SPPersistedObject)this).Name,
					((SPPersistedObject)this).Id.ToString(),
					ex.ToString()
				});
				throw;
			}
			if (SearchTopologyManager.IsAnyTopologyActivationInProgress || ActiveTopology.State != SearchTopologyState.Active)
			{
				ULS.SendTraceTag(2151888u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup failed for search service application '{0}'. A topology change is in progress.", ((SPPersistedObject)this).Name);
				ULS.SendMappedEventTag(3020934u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
				{
					((SPPersistedObject)this).Name,
					((SPPersistedObject)this).Id.ToString(),
					StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_TopologyChangeInProgress, CultureInfo.CurrentCulture)
				});
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_TopologyChangeInProgress, CultureInfo.CurrentCulture));
			}
			try
			{
				StoreConfigurationSettingsInAdminDB(checkPerPropertyFlag: false);
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(1731343664u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Backup failed for search service application '{0}'. Writing backup & restore properties to admin database failed due to exception: {1}.", ((SPPersistedObject)this).Name, ex2.ToString());
				ULS.SendMappedEventTag(3020935u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
				{
					((SPPersistedObject)this).Name,
					((SPPersistedObject)this).Id.ToString(),
					ex2.ToString()
				});
				throw;
			}
			ULS.SendTraceTag(1684747618u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OnPrepareBackup completed for search service application '{0}'.", ((SPPersistedObject)this).Name);
		}
		return true;
	}

	internal bool OnBackup(SPBackupInformation args)
	{
		//IL_0414: Expected O, but got Unknown
		//IL_0893: Expected O, but got Unknown
		((SPBackupRestoreInformation)args).CurrentProgress = 0;
		ULS.SendTraceTag(1684747619u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Entering OnBackup for search service application '{0}' ('{1}')", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).DisplayName);
		if (HasFailures((SPBackupRestoreInformation)(object)args))
		{
			ULS.SendTraceTag(1684747620u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup failed for search service application '{0}' since there are failures in one or more items of the backup tree.", ((SPPersistedObject)this).Name);
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			ULS.SendMappedEventTag(3020936u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
			{
				((SPPersistedObject)this).Name,
				((SPPersistedObject)this).Id.ToString(),
				((SPBackupRestoreInformation)args).FailureMessage
			});
			return false;
		}
		SearchBackupStatusMonitor searchBackupStatusMonitor = SearchBackupStatusMonitor.Create(this);
		try
		{
			try
			{
				searchBackupStatusMonitor.StartBackup();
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
				((SPBackupRestoreInformation)args).FailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.BackupRestore_FailedToStartBackup_Error), new object[2]
				{
					((SPPersistedObject)this).DisplayName,
					ex3.StackTrace
				});
				return false;
			}
			bool flag = true;
			bool flag2 = true;
			try
			{
				UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Update : Updates brStatus & appState.", delegate
				{
					SetBackupRestoreStates(BackupRestoreStatus.BackupFirstPhase, SearchApplicationState.Backup, ignoreBackupRestoreStatusFlag: false, ignoreSearchApplicationStateFlag: false);
				}, delegate
				{
					SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
					searchServiceApplication.SetBackupRestoreStates(BackupRestoreStatus.BackupFirstPhase, SearchApplicationState.Backup, ignoreBackupRestoreStatusFlag: false, ignoreSearchApplicationStateFlag: false);
				}, 3);
				try
				{
					((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Backup_PausingMasterMerge));
					DateTime utcNow = DateTime.UtcNow;
					if (!Pause(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE, SearchAdminUtils.SearchApplicationPauseReason.SAPR_BACKUP_RESTORE))
					{
						ULS.SendTraceTag(2151889u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup failed for search service application '{0}'. Pausing master merge failed.", ((SPPersistedObject)this).Name);
						ULS.SendMappedEventTag(3020937u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
						{
							((SPPersistedObject)this).Name,
							((SPPersistedObject)this).Id.ToString(),
							StringResourceManager.GetStringWithCultureInfo(LocStringId.ApplicationPauseFailedExceptionMessage, CultureInfo.CurrentCulture)
						});
						throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ApplicationPauseFailedExceptionMessage, CultureInfo.CurrentCulture));
					}
					double totalMinutes = DateTime.UtcNow.Subtract(utcNow).TotalMinutes;
					((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Backup_PausingMasterMergeTiming), new object[1] { totalMinutes }));
					ULS.SendMappedEventTag(3020938u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupPausedMasterMerge, new object[3]
					{
						totalMinutes.ToString(),
						((SPPersistedObject)this).Name,
						((SPPersistedObject)this).Id.ToString()
					});
					try
					{
						utcNow = DateTime.UtcNow;
						try
						{
							TwoPhaseBackupHelper.StartFirstPhaseBackupChildren(args);
							((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Backup_FirstPhaseStarted_Log));
							ULS.SendMappedEventTag(3020939u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFirstPhaseStarted, new object[2]
							{
								((SPPersistedObject)this).Name,
								((SPPersistedObject)this).Id.ToString()
							});
							TwoPhaseBackupHelper.WaitFirstPhaseBackupCompleteChildren(args);
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(1718051639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Aborting first phase backup for all nodes due to exception: {0}", ex4.ToString());
							TwoPhaseBackupHelper.AbortBackupChildren(args);
							ULS.SendMappedEventTag(3020940u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
							{
								((SPPersistedObject)this).Name,
								((SPPersistedObject)this).Id.ToString(),
								ex4.ToString()
							});
							throw;
						}
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Backup_FirstPhaseCompleted_Log), new object[1] { DateTime.UtcNow.Subtract(utcNow).TotalMinutes }));
						ULS.SendMappedEventTag(3020941u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFirstPhaseCompleted, new object[2]
						{
							((SPPersistedObject)this).Name,
							((SPPersistedObject)this).Id.ToString()
						});
						try
						{
							SetBackupRestoreStatus(BackupRestoreStatus.BackupSecondPhase);
						}
						catch (SPUpdatedConcurrencyException ex5)
						{
							SPUpdatedConcurrencyException ex6 = ex5;
							ULS.SendTraceTag(1702262832u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ignoring exception in SetBackupRestoreStatus: {0}", ((object)ex6).ToString());
						}
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Backup_PausingCrawlsAndFeeding));
						utcNow = DateTime.UtcNow;
						bihConsumer.Behave("SearchServiceApplication::BackupAfterFirstPhase");
						if (!Pause(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, SearchAdminUtils.SearchApplicationPauseReason.SAPR_BACKUP_RESTORE))
						{
							ULS.SendTraceTag(2151890u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup failed for search service application '{0}'. Pausing crawls and feeding failed.", ((SPPersistedObject)this).Name);
							ULS.SendMappedEventTag(3020942u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
							{
								((SPPersistedObject)this).Name,
								((SPPersistedObject)this).Id.ToString(),
								StringResourceManager.GetStringWithCultureInfo(LocStringId.ApplicationPauseFailedExceptionMessage, CultureInfo.CurrentCulture)
							});
							throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ApplicationPauseFailedExceptionMessage, CultureInfo.CurrentCulture));
						}
						totalMinutes = DateTime.UtcNow.Subtract(utcNow).TotalMinutes;
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Backup_PausingCrawlsAndFeedingTiming), new object[1] { totalMinutes }));
						ULS.SendMappedEventTag(3020943u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupPausedCrawlsAndFeeding, new object[3]
						{
							totalMinutes.ToString(),
							((SPPersistedObject)this).Name,
							((SPPersistedObject)this).Id.ToString()
						});
						utcNow = DateTime.UtcNow;
						try
						{
							TwoPhaseBackupHelper.StartSecondPhaseBackupChildren(args);
							((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Backup_SecondPhaseStarted_Log));
							ULS.SendMappedEventTag(3020944u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupSecondPhaseStarted, new object[2]
							{
								((SPPersistedObject)this).Name,
								((SPPersistedObject)this).Id.ToString()
							});
							TwoPhaseBackupHelper.WaitSecondPhaseBackupCompleteChildren(args);
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(1718051640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Aborting second phase backup for all nodes due to exception: {0}", ex7.ToString());
							TwoPhaseBackupHelper.AbortBackupChildren(args);
							ULS.SendMappedEventTag(3020945u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupFailed, new object[3]
							{
								((SPPersistedObject)this).Name,
								((SPPersistedObject)this).Id.ToString(),
								ex7.ToString()
							});
							throw;
						}
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Backup_SecondPhaseCompleted_Log), new object[1] { DateTime.UtcNow.Subtract(utcNow).TotalMinutes }));
						ULS.SendMappedEventTag(3020946u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupSecondPhaseCompleted, new object[2]
						{
							((SPPersistedObject)this).Name,
							((SPPersistedObject)this).Id.ToString()
						});
					}
					finally
					{
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Backup_ResumingCrawlsAndFeeding));
						utcNow = DateTime.UtcNow;
						if (!Resume(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, SearchAdminUtils.SearchApplicationPauseReason.SAPR_BACKUP_RESTORE, waitForCompletion: false, TimeSpan.Zero))
						{
							flag = false;
							((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.BackupRestore_ResumeCrawlsAndFeedingFailed));
							ULS.SendMappedEventTag(3020947u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupResumeCrawlsAndFeedingFailed, new object[2]
							{
								((SPPersistedObject)this).Name,
								((SPPersistedObject)this).Id.ToString()
							});
						}
						else
						{
							((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Backup_ResumingCrawlsAndFeedingTiming), new object[1] { DateTime.UtcNow.Subtract(utcNow).TotalMinutes }));
						}
					}
				}
				finally
				{
					((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Backup_ResumingMasterMerge));
					DateTime utcNow2 = DateTime.UtcNow;
					if (!Resume(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE, SearchAdminUtils.SearchApplicationPauseReason.SAPR_BACKUP_RESTORE))
					{
						flag2 = false;
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.BackupRestore_ResumeMasterMergeFailed));
						ULS.SendMappedEventTag(3020948u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupResumeMasterMergeFailed, new object[2]
						{
							((SPPersistedObject)this).Name,
							((SPPersistedObject)this).Id.ToString()
						});
					}
					else
					{
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Backup_ResumingMasterMergeTiming), new object[1] { DateTime.UtcNow.Subtract(utcNow2).TotalMinutes }));
					}
				}
			}
			finally
			{
				try
				{
					if (flag && flag2)
					{
						ResetBackupRestoreStates(BackupRestoreStatus.None, SearchApplicationState.Backup);
					}
				}
				catch (SPUpdatedConcurrencyException ex8)
				{
					SPUpdatedConcurrencyException ex9 = ex8;
					ULS.SendTraceTag(1702262835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ignoring exception in ResetBackupRestoreStates: {0}", ((object)ex9).ToString());
				}
			}
		}
		finally
		{
			searchBackupStatusMonitor.EndBackup();
		}
		ULS.SendTraceTag(1684747621u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OnBackup completed for search service application '{0}'.", ((SPPersistedObject)this).Name);
		return true;
	}

	internal bool OnBackupComplete(SPBackupInformation args)
	{
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		ULS.SendTraceTag(1684747622u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OnBackupComplete completed for search service application '{0}'.", ((SPPersistedObject)this).Name);
		ULS.SendMappedEventTag(3020949u, (ULSEventBase)(object)ULSEvent.eventSearch_SSABackupCompleted, new object[2]
		{
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
		return true;
	}

	public void EnsureTopologyInConfigDB()
	{
		SearchAdminDatabase searchAdminDatabase = SearchAdminDatabase;
		if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
		{
			searchAdminDatabase.EnsureTopologyInConfigDB(AdminComponent);
		}
		foreach (AnalyticsReportingStore item in (IEnumerable<AnalyticsReportingStore>)AnalyticsReportingStores)
		{
			SearchAnalyticsReportingDatabase database = item.Database;
			database.EnsureTopologyInConfigDB(item);
		}
		foreach (LinksStore item2 in (IEnumerable<LinksStore>)LinksStores)
		{
			SearchLinksDatabase database2 = item2.Database;
			database2.EnsureTopologyInConfigDB(item2);
		}
		ULS.SendTraceTag(1074075u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Ensure topology in config DB started in search service application '{0}'.", ((SPPersistedObject)this).Name);
		List<ISearchComponent> list = (from c in ActiveTopology.GetComponents()
			where c.GetType() != typeof(Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent)
			orderby c.Name
			select c).ToList();
		int num = EnumerableHelper.Count((IEnumerable)list);
		if (backupTopologyComponentsCount != num)
		{
			for (int num2 = 0; num2 < backupTopologyComponentsCount; num2++)
			{
				BRTopologyComponent child = ((SPPersistedObject)this).GetChild<BRTopologyComponent>(Convert.ToString(num2));
				if ((SPPersistedObject)null != (SPPersistedObject)(object)child)
				{
					((SPPersistedObject)child).Delete();
				}
			}
			backupTopologyComponentsCount = num;
			((SPPersistedObject)this).Update();
		}
		bool flag = false;
		for (int num3 = 0; num3 < backupTopologyComponentsCount; num3++)
		{
			BRTopologyComponent bRTopologyComponent = ((SPPersistedObject)this).GetChild<BRTopologyComponent>(Convert.ToString(num3));
			if ((SPPersistedObject)(object)bRTopologyComponent == (SPPersistedObject)null)
			{
				bRTopologyComponent = new BRTopologyComponent(Convert.ToString(num3), (SPPersistedObject)(object)this, (Microsoft.Office.Server.Search.Administration.Topology.Component)list[num3]);
				((SPPersistedObject)bRTopologyComponent).Provision();
				((SPPersistedObject)bRTopologyComponent).Update();
			}
			bRTopologyComponent.EnsureTopologyInConfigDB((Microsoft.Office.Server.Search.Administration.Topology.Component)list[num3]);
			if (((Microsoft.Office.Server.Search.Administration.Topology.Component)list[num3]).GetType().Name.Equals("IndexComponent"))
			{
				flag = true;
			}
		}
		if (flag)
		{
			BRIndexComponent child2 = ((SPPersistedObject)this).GetChild<BRIndexComponent>("IndexController");
			if ((SPPersistedObject)(object)child2 == (SPPersistedObject)null)
			{
				BRIndexComponent bRIndexComponent = new BRIndexComponent("IndexController", this);
				((SPPersistedObject)bRIndexComponent).Provision();
				((SPPersistedObject)bRIndexComponent).Update();
			}
		}
		ULS.SendTraceTag(1074076u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Ensure topology in config DB completed in search application '{0}' and number of topology components'{1}'.", ((SPPersistedObject)this).Name, backupTopologyComponentsCount);
		if (backupComponentsCount != CrawlComponents.Count)
		{
			for (int num4 = 0; num4 < backupComponentsCount; num4++)
			{
				BRCrawlComponent child3 = ((SPPersistedObject)this).GetChild<BRCrawlComponent>(num4.ToString());
				if ((SPPersistedObject)(object)child3 != (SPPersistedObject)null)
				{
					((SPPersistedObject)child3).Delete();
				}
			}
			backupComponentsCount = CrawlComponents.Count;
			((SPPersistedObject)this).Update();
		}
		List<CrawlComponent> list2 = new List<CrawlComponent>();
		foreach (CrawlComponent item3 in (IEnumerable<CrawlComponent>)CrawlComponents)
		{
			list2.Add(item3);
		}
		for (int num5 = 0; num5 < backupComponentsCount; num5++)
		{
			BRCrawlComponent bRCrawlComponent = ((SPPersistedObject)this).GetChild<BRCrawlComponent>(num5.ToString());
			if ((SPPersistedObject)(object)bRCrawlComponent == (SPPersistedObject)null)
			{
				bRCrawlComponent = new BRCrawlComponent(num5.ToString(), this, list2[num5]);
				((SPPersistedObject)bRCrawlComponent).Provision();
				((SPPersistedObject)bRCrawlComponent).Update();
			}
			bRCrawlComponent.EnsureTopologyInConfigDB(list2[num5]);
		}
	}

	private static List<Microsoft.Office.Server.Search.Administration.Topology.Component> ConvertRestoreInfoToSearchComponentList(SPRestoreInformation args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		List<Microsoft.Office.Server.Search.Administration.Topology.Component> list = new List<Microsoft.Office.Server.Search.Administration.Topology.Component>();
		string text = (((int)args.RestoreMethod == 2) ? "SPNewServer" : "SPServer");
		string text2 = typeof(Microsoft.Office.Server.Search.Administration.Topology.Component).Namespace;
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			BRTopologyComponent bRTopologyComponent = val.IBackupRestore as BRTopologyComponent;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)bRTopologyComponent)
			{
				string typeName = text2 + "." + bRTopologyComponent.CompType;
				Type type = Type.GetType(typeName);
				Microsoft.Office.Server.Search.Administration.Topology.Component component = (Microsoft.Office.Server.Search.Administration.Topology.Component)Activator.CreateInstance(type);
				component.Name = bRTopologyComponent.CompName;
				component.Properties = bRTopologyComponent.ComponentProperties;
				component.ServerName = val.Information.GetParameter(text);
				list.Add(component);
			}
		}
		return list;
	}

	internal bool OnPreRestore(SPRestoreInformation args)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Invalid comparison between Unknown and I4
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Invalid comparison between Unknown and I4
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Invalid comparison between Unknown and I4
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Invalid comparison between Unknown and I4
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1684747625u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Entering OnPreRestore for search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		ULS.SendMappedEventTag(3020950u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreStarted, new object[3]
		{
			((object)args.RestoreMethod).ToString().ToLower(),
			((SPBackupRestoreInformation)args).GetParameter("SPName"),
			((SPPersistedObject)this).Id.ToString()
		});
		SearchAdminUtils.ValidateRestoreTypeForSPFSKU(args.RestoreMethod);
		if (HasFailures((SPBackupRestoreInformation)(object)args))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			ULS.SendMappedEventTag(3020951u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
			{
				((SPBackupRestoreInformation)args).GetParameter("SPName"),
				((SPPersistedObject)this).Id.ToString(),
				((SPBackupRestoreInformation)args).FailureMessage
			});
			return false;
		}
		((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Restore_StartingSearchServiceInstances_Log));
		List<string> searchServerList = GetSearchServerList(args);
		List<SearchServiceInstance> serviceInstancesOnServers = SearchAdminUtils.GetServiceInstancesOnServers<SearchServiceInstance>((IEnumerable<string>)searchServerList, StringResourceManager.GetString(LocStringId.NoSearchServiceInstanceOnServer));
		SearchAdminUtils.StartServiceInstanceProvisioning<SearchServiceInstance>((IEnumerable<SearchServiceInstance>)serviceInstancesOnServers);
		SearchAdminUtils.CompleteSearchServiceInstanceProvisioning(serviceInstancesOnServers, delegate
		{
		});
		try
		{
			if ((int)((SPBackupRestoreInformation)args).Self.CurrentPhase != -2)
			{
				List<Microsoft.Office.Server.Search.Administration.Topology.Component> components = ConvertRestoreInfoToSearchComponentList(args);
				SearchTopologyUtils.ValidateHostControllerStatusOnSearchHosts(components);
			}
			else
			{
				SearchTopologyUtils.ValidateHostControllerStatusForConfigOnlyRestore(searchServerList.FirstOrDefault());
			}
		}
		catch (InvalidOperationException arg)
		{
			((SPBackupRestoreInformation)args).FailureMessage = $"Hostcontrollers status validation failed. Terminating the restore operation.\n {arg}";
			return false;
		}
		ULS.SendMappedEventTag(3020952u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreProvisionedSearchOnServers, new object[2]
		{
			((SPBackupRestoreInformation)args).GetParameter("SPName"),
			((SPPersistedObject)this).Id.ToString()
		});
		appState = 2;
		brStatus = BackupRestoreStatus.RestoreStart;
		if ((int)args.RestoreMethod == 1)
		{
			ULS.SendTraceTag(2151891u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Removing all old active search components of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
			if (!SearchTopologyUtils.DeleteAllActiveNodes(this))
			{
				((SPBackupRestoreInformation)args).FailureMessage = string.Format(StringResourceManager.GetString(LocStringId.BackupRestore_FailedToCleanSSAComponents), ((SPBackupRestoreInformation)args).GetParameter("SPName"));
				return false;
			}
			ULS.SendMappedEventTag(3020953u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreRemovedOldSearchComponents, new object[2]
			{
				((SPBackupRestoreInformation)args).GetParameter("SPName"),
				((SPPersistedObject)this).Id.ToString()
			});
		}
		else if ((int)args.RestoreMethod == 2)
		{
			applicationName = Guid.NewGuid().ToString();
		}
		AnalyticsJobDefinition.UnregisterJob(this);
		UsageAnalyticsJobDefinition.UnregisterJob(this);
		ULS.SendTraceTag(2151892u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Unregistered old 'Analytics' & 'UsageAnalytics' jobs of service service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		SearchTopologyStatisticsJobDefinition job = SearchTopologyStatisticsJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6673372u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'ToplogyStatistics' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
			((SPPersistedObject)job).Delete();
		}
		CrawlReportCleanupJobDefinition job2 = CrawlReportCleanupJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job2 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job2).Delete();
			ULS.SendTraceTag(2151893u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'CrawlReportCleanup' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		TopologyCleanupJobDefinition job3 = TopologyCleanupJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job3 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job3).Delete();
			ULS.SendTraceTag(21501696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'TopologyCleanup' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		QueryClassificationDictionaryUpdateTimerJobDefinition job4 = QueryClassificationDictionaryUpdateTimerJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job4 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job4).Delete();
			ULS.SendTraceTag(2151894u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'QueryClassificationDictionaryUpdateTimer' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		QueryClassificationDictionaryJobDefinition job5 = QueryClassificationDictionaryJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job5 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job5).Delete();
			ULS.SendTraceTag(23377345u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'QueryClassificationDictionaryUpdateTimer' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		CustomDictionaryDeploymentJobDefinition job6 = CustomDictionaryDeploymentJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job6 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job6).Delete();
			ULS.SendTraceTag(2409304u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'CustomDictionaryDeploymentJobDefinition' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		SpellingDictionaryUpdateJobDefinition job7 = SpellingDictionaryUpdateJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job7 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job7).Delete();
			ULS.SendTraceTag(2409305u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'SpellingDictionaryUpdateJobDefinition' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		QuerySuggestionsJobDefinition job8 = QuerySuggestionsJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job8 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job8).Delete();
			ULS.SendTraceTag(3678426u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'QuerySuggestionsJobDefinition' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		SpellingCustomizationsUpgradeJobDefinition job9 = SpellingCustomizationsUpgradeJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job9 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job9).Delete();
			ULS.SendTraceTag(2409306u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'SpellingCustomizationsUpgradeJobDefinition' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		CrawlStoreRebalancerJobDefinition job10 = CrawlStoreRebalancerJobDefinition.GetJob(this);
		if ((SPPersistedObject)(object)job10 != (SPPersistedObject)null)
		{
			((SPPersistedObject)job10).Delete();
			ULS.SendTraceTag(2151895u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleted old 'CrawlStoreRebalancer' job of search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		}
		ULS.SendMappedEventTag(3020954u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreRemovedOldJobDefinitions, new object[2]
		{
			((SPBackupRestoreInformation)args).GetParameter("SPName"),
			((SPPersistedObject)this).Id.ToString()
		});
		((SPPersistedObject)this).Status = (SPObjectStatus)2;
		ULS.SendTraceTag(2199696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Set 'offline' status to the search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		ULS.SendMappedEventTag(3020955u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreSetSSAOffline, new object[2]
		{
			((SPBackupRestoreInformation)args).GetParameter("SPName"),
			((SPPersistedObject)this).Id.ToString()
		});
		searchAdminDatabaseId = Guid.Empty;
		searchSettingsDatabaseId = Guid.Empty;
		brStatus = BackupRestoreStatus.RestoreDataRestore;
		if ((int)args.RestoreMethod == 1)
		{
			args.ChangePersistedObjectParentId(((SPPersistedObject)SearchService.WebService).Id);
			UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Update : Updates Status, searchAdminDatabaseId & brStatus", (SearchServiceApplicationUpdateDelegate)((SPPersistedObject)this).Update, (SearchServiceApplicationUpdateDelegate)delegate
			{
				SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
				((SPPersistedObject)searchServiceApplication).Status = (SPObjectStatus)2;
				searchServiceApplication.searchAdminDatabaseId = Guid.Empty;
				searchServiceApplication.searchSettingsDatabaseId = Guid.Empty;
				searchServiceApplication.brStatus = BackupRestoreStatus.RestoreDataRestore;
				((SPPersistedObject)searchServiceApplication).Update();
			}, 10);
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Restore_UnprovisioningComponents_Log));
			List<string> list = new List<string>();
			List<SearchBackupRestoreTimerJob> list2 = new List<SearchBackupRestoreTimerJob>();
			foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SearchService.Service).Instances)
			{
				SearchServiceInstance searchServiceInstance = item as SearchServiceInstance;
				if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null && (int)((SPPersistedObject)searchServiceInstance).Status == 0 && !list.Contains(((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Server).Name))
				{
					SearchBackupRestoreTimerJob searchBackupRestoreTimerJob = new SearchBackupRestoreTimerJob(((SPServiceInstance)searchServiceInstance).Server, applicationName, null, null, BackupRestoreOperation.UnprovisionComponents);
					SearchBaseBackupRestoreTimerJob.CreateBackupTimerJob(searchBackupRestoreTimerJob);
					list2.Add(searchBackupRestoreTimerJob);
					list.Add(((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Server).Name);
				}
			}
			foreach (SearchBackupRestoreTimerJob item2 in list2)
			{
				try
				{
					SearchBaseBackupRestoreTimerJob.WaitTillTimerJobCompletes(item2, null, 0);
				}
				catch (TimeoutException arg2)
				{
					((SPBackupRestoreInformation)args).FailureMessage = string.Format(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_ComponentUnprovision_Timeout_Error, CultureInfo.CurrentCulture), ((SPPersistedObject)((SPJobDefinition)item2).Server).Name, arg2);
					return false;
				}
			}
		}
		ULS.SendTraceTag(2151896u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OnPreRestore completed for search service application '{0}'", ((SPPersistedObject)this).DisplayName);
		return true;
	}

	private static List<string> GetSearchServerList(SPRestoreInformation args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		string text = (((int)args.RestoreMethod == 2) ? "SPNewServer" : "SPServer");
		string text2 = (((int)args.RestoreMethod == 2) ? "SPNewLocation" : "SPLocation");
		List<string> list = new List<string>();
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			if (val.IBackupRestore is SearchAdminDatabase)
			{
				SPBackupRestoreInformation information = val.Children[0].Information;
				string parameter = information.GetParameter(text);
				if (!list.Contains(parameter))
				{
					list.Add(information.GetParameter(text));
				}
			}
			else
			{
				if ((int)((SPBackupRestoreInformation)args).Self.CurrentPhase == -2)
				{
					continue;
				}
				if (val.IBackupRestore is BRTopologyComponent)
				{
					SPBackupRestoreInformation information2 = val.Information;
					string parameter2 = information2.GetParameter(text);
					if (!string.IsNullOrEmpty(parameter2) && !list.Contains(parameter2))
					{
						list.Add(parameter2);
					}
				}
				else if (val.IBackupRestore is BRCrawlComponent)
				{
					SPBackupRestoreInformation information3 = val.Information;
					string parameter3 = information3.GetParameter(text);
					string parameter4 = information3.GetParameter(text2);
					if (!string.IsNullOrEmpty(parameter3) && !string.IsNullOrEmpty(parameter4) && !list.Contains(parameter3))
					{
						list.Add(parameter3);
					}
				}
			}
		}
		return list;
	}

	internal bool OnPostRestore(SPRestoreInformation args)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Invalid comparison between Unknown and I4
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Invalid comparison between Unknown and I4
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected O, but got Unknown
		ULS.SendTraceTag(1684747627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Entering OnPostRestore for search service application '{0}'.", ((SPBackupRestoreInformation)args).GetParameter("SPName"));
		if (HasFailures((SPBackupRestoreInformation)(object)args))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			ULS.SendMappedEventTag(3020956u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
			{
				((SPBackupRestoreInformation)args).GetParameter("SPName"),
				((SPPersistedObject)this).Id.ToString(),
				((SPBackupRestoreInformation)args).FailureMessage
			});
			return false;
		}
		string text = null;
		UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Update : Updates brStatus.", delegate
		{
			SetBackupRestoreStatus(BackupRestoreStatus.RestoreFixingTopology);
		}, delegate
		{
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
			searchServiceApplication.SetBackupRestoreStatus(BackupRestoreStatus.RestoreFixingTopology);
		}, 10);
		((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Restore_UpdatingTopology_Log));
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			SearchAdminDatabase adminDB = val.IBackupRestore as SearchAdminDatabase;
			if ((SPPersistedObject)(object)adminDB != (SPPersistedObject)null)
			{
				UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.SearchAdminDatabase : Updates SearchAdminDatabase.", delegate
				{
					SearchAdminDatabase = adminDB;
				}, delegate
				{
					SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
					searchServiceApplication.SearchAdminDatabase = adminDB;
				}, 3);
				SettingsSearchApi.UpdateConfigurationAfterRestore(applicationName);
				BRAdminComponent bRAdminComponent = val.Children[0].IBackupRestore as BRAdminComponent;
				text = bRAdminComponent.ServerName;
				SettingsSearchApi.UpdateAdminComponentAfterRestore(bRAdminComponent.ServerName, bRAdminComponent.IndexLocation);
				ULS.SendTraceTag(2151897u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updated admin component (Name : '{0}' , Server : '{1}') for search service application '{2}'.", ((SPPersistedObject)bRAdminComponent).Name, bRAdminComponent.ServerName, ((SPPersistedObject)this).Name);
				break;
			}
		}
		configOnlyRestore = false;
		BRIndexComponent bRIndexComponent = null;
		if ((int)((SPBackupRestoreInformation)args).Self.CurrentPhase != -2)
		{
			AnalyticsReportingDatabaseList.Clear();
			ULS.SendTraceTag(2376905u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsReportingDatabaseList Clear for searchApp {0}", ((SPPersistedObject)this).Name);
			foreach (SPBackupRestoreObject child2 in ((SPBackupRestoreInformation)args).Children)
			{
				SPBackupRestoreObject val2 = child2;
				SearchGathererDatabase searchGathererDatabase = val2.IBackupRestore as SearchGathererDatabase;
				if ((SPPersistedObject)(object)searchGathererDatabase != (SPPersistedObject)null && searchGathererDatabase.OldGuid != ((SPPersistedObject)searchGathererDatabase).Id)
				{
					SettingsSearchApi.UpdateCrawlStoreId(searchGathererDatabase.OldGuid, ((SPPersistedObject)searchGathererDatabase).Id, ((SPPersistedObject)searchGathererDatabase).Name);
				}
				BRCrawlComponent bRCrawlComponent = val2.IBackupRestore as BRCrawlComponent;
				if ((SPPersistedObject)(object)bRCrawlComponent != (SPPersistedObject)null)
				{
					SettingsSearchApi.UpdateCrawlComponentAfterRestore(bRCrawlComponent.ComponentGuid, bRCrawlComponent.ServerName, bRCrawlComponent.IndexLocation);
				}
				SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = val2.IBackupRestore as SearchAnalyticsReportingDatabase;
				if ((SPPersistedObject)(object)searchAnalyticsReportingDatabase != (SPPersistedObject)null)
				{
					if (searchAnalyticsReportingDatabase.OldGuid != ((SPPersistedObject)searchAnalyticsReportingDatabase).Id)
					{
						SettingsSearchApi.UpdateAnalyticsReportingStoreId(searchAnalyticsReportingDatabase.OldGuid, ((SPPersistedObject)searchAnalyticsReportingDatabase).Id, ((SPPersistedObject)searchAnalyticsReportingDatabase).Name);
						ULS.SendTraceTag(2376906u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Updated AnalyticsReportingStoreId {0} (was {1}), for {2}", ((SPPersistedObject)searchAnalyticsReportingDatabase).Id, searchAnalyticsReportingDatabase.OldGuid, ((SPPersistedObject)searchAnalyticsReportingDatabase).Name);
					}
					AnalyticsReportingDatabaseList.Add(searchAnalyticsReportingDatabase);
					ULS.SendTraceTag(2376907u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsReportingDatabaseList add DB {0}", ((SPPersistedObject)searchAnalyticsReportingDatabase).Name);
				}
				SearchLinksDatabase searchLinksDatabase = val2.IBackupRestore as SearchLinksDatabase;
				if ((SPPersistedObject)(object)searchLinksDatabase != (SPPersistedObject)null && searchLinksDatabase.OldGuid != ((SPPersistedObject)searchLinksDatabase).Id)
				{
					SettingsSearchApi.UpdateLinksStoreId(searchLinksDatabase.OldGuid, ((SPPersistedObject)searchLinksDatabase).Id, ((SPPersistedObject)searchLinksDatabase).Name);
				}
				SearchSettingsDatabase searchSettingsDatabase = val2.IBackupRestore as SearchSettingsDatabase;
				if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(5793504u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "SearchSettingsDatabase set {0}", ((SPPersistedObject)searchSettingsDatabase).Name);
					SearchSettingsDatabase = searchSettingsDatabase;
				}
				if ((SPPersistedObject)(object)bRIndexComponent == (SPPersistedObject)null)
				{
					bRIndexComponent = val2.IBackupRestore as BRIndexComponent;
					if ((SPPersistedObject)(object)bRIndexComponent != (SPPersistedObject)null)
					{
						((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.BackupRestore_IndexComponent_FoundInSsaChildren)));
					}
				}
			}
		}
		else
		{
			configOnlyRestore = true;
			ULS.SendTraceTag(2151898u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating and provisioning search crawl store database for search service application '{0}'.", ((SPPersistedObject)this).Name);
			SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters(((SPPersistedObject)this).Name + "_CrawlStoreDB", ((SPDatabase)SearchAdminDatabase).NormalizedDataSource, ((SPDatabase)SearchAdminDatabase).Username, ((SPDatabase)SearchAdminDatabase).Password, (string)null, (SPDatabaseParameterOptions)2);
			SearchGathererDatabase searchGathererDatabase2 = SearchGathererDatabase.CreateInstance(SPFarm.Local, databaseParameters);
			((SPPersistedObject)searchGathererDatabase2).Provision();
			((SPPersistedObject)searchGathererDatabase2).Update();
			AnalyticsReportingDatabaseList.Clear();
			ULS.SendTraceTag(2151899u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating and provisioning search analytics reporting store database for search service application '{0}'.", ((SPPersistedObject)this).Name);
			SPDatabaseParameters databaseParameters2 = SPDatabaseParameters.CreateParameters(((SPPersistedObject)this).Name + "_AnalyticsReportingStoreDB", ((SPDatabase)SearchAdminDatabase).NormalizedDataSource, ((SPDatabase)SearchAdminDatabase).Username, ((SPDatabase)SearchAdminDatabase).Password, (string)null, (SPDatabaseParameterOptions)2);
			SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase2 = SearchAnalyticsReportingDatabase.CreateNew(SPFarm.Local, databaseParameters2);
			((SPPersistedObject)searchAnalyticsReportingDatabase2).Update();
			AnalyticsReportingDatabaseList.Add(searchAnalyticsReportingDatabase2);
			ULS.SendTraceTag(2151900u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating and provisioning search link store database for search service application '{0}'.", ((SPPersistedObject)this).Name);
			SPDatabaseParameters databaseParameters3 = SPDatabaseParameters.CreateParameters(((SPPersistedObject)this).Name + "_LinksStoreDB", ((SPDatabase)SearchAdminDatabase).NormalizedDataSource, ((SPDatabase)SearchAdminDatabase).Username, ((SPDatabase)SearchAdminDatabase).Password, (string)null, (SPDatabaseParameterOptions)2);
			SearchLinksDatabase searchLinksDatabase2 = SearchLinksDatabase.CreateInstance(SPFarm.Local, databaseParameters3);
			((SPPersistedObject)searchLinksDatabase2).Provision();
			((SPPersistedObject)searchLinksDatabase2).Update();
			bool flag = SearchAdminDatabase.IsMajorVersion15OrAbove();
			SettingsSearchApi.UpdateAfterConfigRestore(((SPPersistedObject)searchGathererDatabase2).Id, ((SPPersistedObject)searchGathererDatabase2).Name, ((SPPersistedObject)searchAnalyticsReportingDatabase2).Id, ((SPPersistedObject)searchAnalyticsReportingDatabase2).Name, ((SPPersistedObject)searchLinksDatabase2).Id, ((SPPersistedObject)searchLinksDatabase2).Name, flag, out var _);
			if (flag)
			{
				InitPageImpressionPartitionInfo();
				InitSearchAnalyticsPartitionInfo();
			}
		}
		((SPPersistedUpgradableObject)this).Invalidate();
		UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Update : Updates brStatus.", delegate
		{
			SetBackupRestoreStatus(BackupRestoreStatus.RestoreUpgrading);
		}, delegate
		{
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
			((SPPersistedUpgradableObject)searchServiceApplication).Invalidate();
			searchServiceApplication.SetBackupRestoreStatus(BackupRestoreStatus.RestoreUpgrading);
		}, 10);
		RunPostRestore(args);
		ResetSystemManagerLocations();
		QueryLogSettings.Refresh();
		SearchAnalyticsSettings.Refresh();
		if ((int)((SPBackupRestoreInformation)args).Self.CurrentPhase != -2)
		{
			RestoredSearchTopology(args);
		}
		else if (text != null)
		{
			ActivateDefaultSearchTopology(text);
		}
		else
		{
			ULS.SendTraceTag(1357064u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Config-only restore failed to activate default search Topology in '{0}'.", ((SPPersistedObject)this).DisplayName);
		}
		if (!configOnlyRestore)
		{
			if ((SPPersistedObject)(object)bRIndexComponent != (SPPersistedObject)null)
			{
				bRIndexComponent.DoActualRestore((SPBackupRestoreInformation)(object)args, ((SPPersistedObject)this).Id);
			}
			else
			{
				((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)3, StringResourceManager.GetString(LocStringId.BackupRestore_IndexComponent_NoIndexComponent));
				ULS.SendMappedEventTag(3020957u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreNoIndexComponent, new object[2]
				{
					((SPPersistedObject)this).Name,
					((SPPersistedObject)this).Id.ToString()
				});
			}
		}
		ULS.SendTraceTag(1684747628u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OnPostRestore completed for search service application '{0}'.", ((SPPersistedObject)this).DisplayName);
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		ULS.SendMappedEventTag(3020958u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCompleted, new object[2]
		{
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
		return true;
	}

	private void ActivateDefaultSearchTopology(string serverName)
	{
		ULS.SendTraceTag(1357065u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Service Application '{0}': Creating default search topology.", ((SPPersistedObject)this).Name);
		SearchTopology activeDefaultTopology = SearchTopologyManager.ActiveDefaultTopology;
		SearchTopology searchTopology = (SearchTopology)SearchTopologyManager.CreateDefaultTopology(serverName);
		ULS.SendMappedEventTag(3020959u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCreatedSearchTopology, new object[3]
		{
			searchTopology.TopologyId.ToString(),
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
		ULS.SendTraceTag(1357066u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Service Application '{0}': Activating default search topology: {1}", ((SPPersistedObject)this).Name, searchTopology);
		searchTopology.State = SearchTopologyState.Active;
		SearchTopologyManager.Storage.StoreTopology(searchTopology);
		ULS.SendTraceTag(1357067u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Service Application '{0}': Default search topology is active.", ((SPPersistedObject)this).Name);
		if (activeDefaultTopology != null)
		{
			activeDefaultTopology.State = SearchTopologyState.Inactive;
			activeDefaultTopology.DeleteWithoutSkuValidation();
			ULS.SendTraceTag(1357068u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Service Application '{0}': Deleted existing search topology.", ((SPPersistedObject)this).Name);
		}
	}

	private void RestoredSearchTopology(SPRestoreInformation args)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		ULS.SendTraceTag(1074077u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "OnPostRestore started activation of topology for search service application '{0}'.", ((SPPersistedObject)this).DisplayName);
		string text = (((int)args.RestoreMethod == 2) ? "SPNewServer" : "SPServer");
		ULS.SendTraceTag(2151901u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating search topology for search service application '{0}'.", ((SPPersistedObject)this).DisplayName);
		SearchTopology searchTopology = (SearchTopology)CreateTopology();
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Children)
		{
			SPBackupRestoreObject val = child;
			BRTopologyComponent bRTopologyComponent = val.IBackupRestore as BRTopologyComponent;
			if ((SPPersistedObject)(object)bRTopologyComponent != (SPPersistedObject)null)
			{
				string text2 = typeof(Microsoft.Office.Server.Search.Administration.Topology.Component).Namespace;
				string typeName = text2 + "." + bRTopologyComponent.CompType;
				Type type = Type.GetType(typeName);
				Microsoft.Office.Server.Search.Administration.Topology.Component component = (Microsoft.Office.Server.Search.Administration.Topology.Component)Activator.CreateInstance(type);
				component.Name = bRTopologyComponent.CompName;
				component.Properties = bRTopologyComponent.ComponentProperties;
				component.ServerName = val.Information.GetParameter(text);
				ULS.SendTraceTag(2151902u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "'{0}' : Adding search component '{1}' in the server '{2}' to the topology.", ((SPPersistedObject)this).DisplayName, component.Name, component.ServerName);
				searchTopology.AddComponentWithoutSkuValidation(component);
			}
			BRCrawlComponent bRCrawlComponent = val.IBackupRestore as BRCrawlComponent;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)bRCrawlComponent)
			{
				Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent component2 = new Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent(bRCrawlComponent.ServerName);
				ULS.SendTraceTag(2151903u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "'{0}' : Adding search component '{1}' in the server '{2}' to the topology.", ((SPPersistedObject)this).DisplayName, ((SPPersistedObject)bRCrawlComponent).Name, bRCrawlComponent.ServerName);
				searchTopology.AddComponentWithoutSkuValidation(component2);
			}
		}
		ULS.SendMappedEventTag(3020960u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreCreatedSearchTopology, new object[3]
		{
			searchTopology.TopologyId.ToString(),
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
		searchTopology.State = SearchTopologyState.Active;
		SearchTopology searchTopology2 = ActiveTopology as SearchTopology;
		SearchTopologyManager.Storage.StoreTopology(searchTopology);
		if (searchTopology2 != null)
		{
			searchTopology2.State = SearchTopologyState.Inactive;
			SearchTopologyManager.Storage.StoreTopology(searchTopology2);
			ULS.SendTraceTag(2151904u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "'{0}' : Saved 'Inactive' state to the old active topology in Admin DB.", ((SPPersistedObject)this).DisplayName);
		}
		ULS.SendTraceTag(2151905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activating search topology '{0}' for search service application '{1}'.", searchTopology.TopologyId.ToString(), ((SPPersistedObject)this).DisplayName);
		searchTopology.Synchronize();
		ULS.SendTraceTag(2151906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activated search topology '{0}' for search service application '{1}'.", searchTopology.TopologyId.ToString(), ((SPPersistedObject)this).DisplayName);
		ULS.SendTraceTag(1074078u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "OnPostRestore completed activation of topology for search service application '{0}'.", ((SPPersistedObject)this).DisplayName);
		ULS.SendMappedEventTag(3020961u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreActivatedSearchTopology, new object[3]
		{
			searchTopology.TopologyId.ToString(),
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
	}

	public void ReRunPostRestore()
	{
		if (brStatus != BackupRestoreStatus.RestoreUpgrading && brStatus != BackupRestoreStatus.RestorePostUpgrade)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ApplicationNotInRestoringStateExceptionMessage));
		}
		RunPostRestore(null);
		((SPPersistedObject)this).Provision();
		if (brStatus != BackupRestoreStatus.None)
		{
			CompleteRestore();
		}
	}

	private void RunPostRestore(SPRestoreInformation args)
	{
		RunPostRestore(args, deferUpgradeActions: false);
	}

	private void RunPostRestore(SPRestoreInformation args, bool deferUpgradeActions)
	{
		ULS.SendMappedEventTag(3020962u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreUpgradeStarted, new object[2]
		{
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
		if (args != null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Restore_Upgrading_Log));
		}
		else
		{
			ULS.SendTraceTag(2151907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Upgrading search service application '{0}': deferUpgradeActions={1}.", ((SPPersistedObject)this).Name, deferUpgradeActions);
		}
		if (!deferUpgradeActions)
		{
			SPManager instance = SPManager.Instance;
			instance.RunUpgradeSession((IUpgradable)(object)this, true);
		}
		brStatus = BackupRestoreStatus.RestorePostUpgrade;
		new AnalysisEngineConfigurationApi(this).PostRestore();
		try
		{
			LoadConfigSettingsFromAdminDB();
			LoadPartitionOptionsFromAdminDB();
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1731343665u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Loading backup/restore properties from admin DB failed due to exception: {0}", ex.ToString());
			ULS.SendMappedEventTag(3020963u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreFailed, new object[3]
			{
				((SPPersistedObject)this).Name,
				((SPPersistedObject)this).Id.ToString(),
				ex.ToString()
			});
			throw;
		}
		if (args != null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString(LocStringId.Restore_Provisioning_Log));
		}
		else
		{
			ULS.SendTraceTag(2151936u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Completed upgrading search service application '{0}'.", ((SPPersistedObject)this).Name);
		}
		ULS.SendMappedEventTag(3020992u, (ULSEventBase)(object)ULSEvent.eventSearch_SSARestoreUpgradeCompleted, new object[2]
		{
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
	}

	private void ResetBackupRestoreStates(BackupRestoreStatus br, SearchApplicationState state)
	{
		ULS.SendTraceTag(2101666u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Reset backup and restore status : Application '{0}', resetting state {1}, current state {2}", ((object)this).ToString(), br, brStatus);
		SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
		brStatus = br;
		searchServiceApplication.brStatus = br;
		ULS.SendTraceTag(2101667u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Reset backup and restore application state : Application '{0}', resetting state {1} ({2}), current state {3}", ((object)this).ToString(), state, state.ToString(), appState);
		searchServiceApplication.appState &= (int)(~state);
		((SPPersistedObject)searchServiceApplication).Update();
	}

	private void CompleteRestore()
	{
		//IL_01bb: Expected O, but got Unknown
		ULS.SendTraceTag(2151937u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Completing pending operations for search service application '{0}' after restore.", ((SPPersistedObject)this).DisplayName);
		SearchAdminWebService.EnsureApplication(this, ((SPIisWebServiceApplication)this).ApplicationPool);
		SearchApi.AdminComponentInfo adminComponentInfo = SettingsSearchApi.GetAdminComponent();
		Guid guid = adminComponentInfo.desiredServerId;
		if (guid == Guid.Empty)
		{
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)this).Farm.Servers).GetValue<SPServer>(adminComponentInfo.desiredServerName);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new ArgumentException("ServerName");
			}
			guid = ((SPPersistedObject)value).Id;
		}
		SettingsSearchApi.WaitForAdminComponentChange(guid, adminComponentInfo.desiredLocalStoragePath);
		int num = 10;
		while (true)
		{
			try
			{
				List<SearchAdminWebServiceInstance> serviceInstancesOnServers = SearchAdminUtils.GetServiceInstancesOnServers<SearchAdminWebServiceInstance>((IEnumerable<string>)new string[1] { adminComponentInfo.desiredServerName }, StringResourceManager.GetString(LocStringId.SearchAdminWebServiceInstanceDoesNotExist));
				SearchAdminUtils.StartServiceInstanceProvisioning<SearchAdminWebServiceInstance>((IEnumerable<SearchAdminWebServiceInstance>)serviceInstancesOnServers);
			}
			catch (SPUpdatedConcurrencyException)
			{
				num--;
				if (num == 0)
				{
					throw;
				}
				ULS.SendTraceTag(3991168u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Handling concurrency exception for search service application '{0}' while provisioning SearchAdminWebService.", ((SPPersistedObject)this).DisplayName);
				Thread.Sleep(100);
				continue;
			}
			break;
		}
		if (!configOnlyRestore)
		{
			RestoreQscProperties();
			RestoreLingComponentsStatusProperties();
			RestoreRecommendationsProperties();
			SpellingDictionaryUpdateJobDefinition job = SpellingDictionaryUpdateJobDefinition.GetJob(this);
			if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1393037u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Scheduling spelling dictionary update job");
				try
				{
					((SPJobDefinition)job).RunNow();
					ULS.SendTraceTag(2380737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Successfully scheduled spelling dictionary update job");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1393038u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to schedule Spelling Dictionary Update timer job: {0}, continuing anyway.", ex2);
				}
			}
			else
			{
				ULS.SendTraceTag(1393039u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to acquire spelling dictionary update job!");
			}
		}
		num = 0;
		while (true)
		{
			try
			{
				ResetBackupRestoreStates(BackupRestoreStatus.None, SearchApplicationState.Restore);
			}
			catch (SPUpdatedConcurrencyException ex3)
			{
				SPUpdatedConcurrencyException ex4 = ex3;
				num++;
				ULS.SendTraceTag(2101696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0} occurred.\nRetrying'(Iteration-{2})' to store persisted object '{1}'", ((Exception)(object)ex4).GetType(), ((object)this).ToString(), num);
				if (num > 10)
				{
					ULS.SendTraceTag(2101697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exceeded the maximum retry count, throwing the SPUpdatedConcurrencyException");
					throw;
				}
				continue;
			}
			break;
		}
		ULS.SendTraceTag(2151938u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search service application '{0}' is ready to function after restore.", ((SPPersistedObject)this).DisplayName);
		ULS.SendMappedEventTag(3020993u, (ULSEventBase)(object)ULSEvent.eventSearch_SSAPostRestoreSSAReadyToFunction, new object[2]
		{
			((SPPersistedObject)this).Name,
			((SPPersistedObject)this).Id.ToString()
		});
	}

	internal bool SaveQscProperties(QuerySpellingCorrectionProperties qscProperties = null)
	{
		if (qscProperties == null)
		{
			qscProperties = new QuerySpellingCorrectionProperties(this);
			if (qscProperties.FailedToRetrieve)
			{
				return false;
			}
		}
		SearchAdminUtils.SetBoolProperty(this, "QscContentAlignmentEnabled", qscProperties.ContentAlignmentEnabled);
		SearchAdminUtils.SetIntegerProperty(this, "QscMaxDictionarySize", qscProperties.MaxDictionarySize);
		SearchAdminUtils.SetStringProperty(this, "QscMaxProcessingTime", qscProperties.MaxProcessingTime.ToString());
		SearchAdminUtils.SetBoolProperty(this, "QscDiacriticsInSuggestionsEnabled", qscProperties.DiacriticsInSuggestionsEnabled);
		SearchAdminUtils.SetIntegerProperty(this, "QscTermFrequencyThreshold", qscProperties.TermFrequencyThreshold);
		SearchAdminUtils.SetBoolProperty(this, "QscSecurityTrimmingEnabled", qscProperties.SecurityTrimmingEnabled);
		SearchAdminUtils.SetStringProperty(this, "QscSpellingDictionary", qscProperties.SpellingDictionary.ToString());
		return true;
	}

	private void RestoreQscProperties()
	{
		if (!IsAdminDBOnline)
		{
			ULS.SendTraceTag(1861534u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to restore query spelling correction properties!");
			return;
		}
		bool boolVal = false;
		int intVal = 0;
		string strVal = string.Empty;
		bool boolVal2 = false;
		int intVal2 = 0;
		bool boolVal3 = false;
		string strVal2 = string.Empty;
		QuerySpellingCorrectionProperties querySpellingCorrectionProperties = new QuerySpellingCorrectionProperties(this);
		if (SearchAdminUtils.TryGetBoolProperty(this, "QscContentAlignmentEnabled", ref boolVal) && SearchAdminUtils.TryGetIntegerProperty(this, "QscMaxDictionarySize", ref intVal) && SearchAdminUtils.TryGetStringProperty(this, "QscMaxProcessingTime", ref strVal) && SearchAdminUtils.TryGetBoolProperty(this, "QscDiacriticsInSuggestionsEnabled", ref boolVal2) && SearchAdminUtils.TryGetIntegerProperty(this, "QscTermFrequencyThreshold", ref intVal2) && SearchAdminUtils.TryGetBoolProperty(this, "QscSecurityTrimmingEnabled", ref boolVal3) && SearchAdminUtils.TryGetStringProperty(this, "QscSpellingDictionary", ref strVal2))
		{
			querySpellingCorrectionProperties.ContentAlignmentEnabled = boolVal;
			querySpellingCorrectionProperties.MaxDictionarySize = intVal;
			querySpellingCorrectionProperties.MaxProcessingTime = TimeSpan.Parse(strVal, CultureInfo.InvariantCulture);
			querySpellingCorrectionProperties.DiacriticsInSuggestionsEnabled = boolVal2;
			querySpellingCorrectionProperties.TermFrequencyThreshold = intVal2;
			querySpellingCorrectionProperties.SecurityTrimmingEnabled = boolVal3;
			querySpellingCorrectionProperties.SpellingDictionary = (SpellingDictionaryType)Enum.Parse(typeof(SpellingDictionaryType), strVal2, ignoreCase: true);
			try
			{
				querySpellingCorrectionProperties.UpdateProperties();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1861535u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not persist restored spelling correction properties: {0}", ex.Message);
			}
			ULS.SendTraceTag(1861536u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Restored query spelling correction properties: {0}", querySpellingCorrectionProperties);
		}
		else
		{
			ULS.SendTraceTag(1861537u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not retrieve all query spelling correction properties!");
		}
	}

	internal bool SaveLingComponentsStatusProperties(LinguisticComponentsStatusProperties lingComponentsStatusProperties = null)
	{
		if (lingComponentsStatusProperties == null)
		{
			lingComponentsStatusProperties = new LinguisticComponentsStatusProperties(this);
			if (lingComponentsStatusProperties.FailedToRetrieve)
			{
				return false;
			}
		}
		SearchAdminUtils.SetBoolProperty(this, "LingComponentsThesaurusEnabled", lingComponentsStatusProperties.ThesaurusEnabled);
		SearchAdminUtils.SetBoolProperty(this, "LingComponentsStemmingEnabled", lingComponentsStatusProperties.StemmingEnabled);
		SearchAdminUtils.SetBoolProperty(this, "LingComponentsQuerySpellingEnabled", lingComponentsStatusProperties.QuerySpellingEnabled);
		SearchAdminUtils.SetBoolProperty(this, "LingComponentsEntityExtractionEnabled", lingComponentsStatusProperties.EntityExtractionEnabled);
		return true;
	}

	private void RestoreLingComponentsStatusProperties()
	{
		if (!IsAdminDBOnline)
		{
			ULS.SendTraceTag(2101699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to restore linguistic components status properties!");
			return;
		}
		bool boolVal = false;
		bool boolVal2 = false;
		bool boolVal3 = false;
		bool boolVal4 = false;
		LinguisticComponentsStatusProperties linguisticComponentsStatusProperties = new LinguisticComponentsStatusProperties(this);
		if (SearchAdminUtils.TryGetBoolProperty(this, "LingComponentsThesaurusEnabled", ref boolVal) && SearchAdminUtils.TryGetBoolProperty(this, "LingComponentsStemmingEnabled", ref boolVal2) && SearchAdminUtils.TryGetBoolProperty(this, "LingComponentsQuerySpellingEnabled", ref boolVal3) && SearchAdminUtils.TryGetBoolProperty(this, "LingComponentsEntityExtractionEnabled", ref boolVal4))
		{
			linguisticComponentsStatusProperties.ThesaurusEnabled = boolVal;
			linguisticComponentsStatusProperties.StemmingEnabled = boolVal2;
			linguisticComponentsStatusProperties.QuerySpellingEnabled = boolVal3;
			linguisticComponentsStatusProperties.EntityExtractionEnabled = boolVal4;
			try
			{
				linguisticComponentsStatusProperties.UpdateProperties();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2101700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not persist restored linguistic components status properties: {0}", ex.Message);
			}
			ULS.SendTraceTag(2101701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Restored linguistic components status properties: {0}", linguisticComponentsStatusProperties);
		}
		else
		{
			ULS.SendTraceTag(2101702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not retrieve all linguistic components status properties!");
		}
	}

	private bool SaveRecommendationsProperties()
	{
		RecommendationsProperties recommendationsProperties = new RecommendationsProperties(this);
		if (recommendationsProperties.FailedToRetrieve)
		{
			return false;
		}
		ULS.SendTraceTag(2214100u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GOT RecommendationsProperties: {0}", recommendationsProperties);
		SearchAdminUtils.SetBoolProperty(this, "RecsSecurityTrimmingEnabled", recommendationsProperties.SecurityTrimmingEnabled);
		return true;
	}

	private void RestoreRecommendationsProperties()
	{
		if (!IsAdminDBOnline)
		{
			ULS.SendTraceTag(2214101u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to restore recommendations properties!");
			return;
		}
		bool boolVal = false;
		RecommendationsProperties recommendationsProperties = new RecommendationsProperties(this);
		if (SearchAdminUtils.TryGetBoolProperty(this, "RecsSecurityTrimmingEnabled", ref boolVal))
		{
			recommendationsProperties.SecurityTrimmingEnabled = boolVal;
			try
			{
				recommendationsProperties.UpdateProperties();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2214102u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not persist restored recommendations properties: {0}", ex.Message);
			}
			ULS.SendTraceTag(2214103u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Restored recommendation properties: {0}", recommendationsProperties);
		}
		else
		{
			ULS.SendTraceTag(2214104u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Could not retrieve all recommendations properties!");
		}
	}

	public static bool HasFailures(SPBackupRestoreInformation info)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (info.IsFailure)
		{
			return true;
		}
		foreach (SPBackupRestoreObject child in info.Children)
		{
			SPBackupRestoreObject val = child;
			if (HasFailures(val.Information))
			{
				return true;
			}
		}
		return false;
	}

	internal void InitPageImpressionPartitionInfo()
	{
		QueryLogSettings.InitPartitions();
	}

	public bool IsQuerySuggestionEnabled(SearchObjectOwner owner)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetQuerySuggestionsSettings");
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = owner.SPWebId;
		sqlCommand.Parameters.Add("@Enabled", SqlDbType.Bit).Direction = ParameterDirection.Output;
		SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		return (bool)sqlCommand.Parameters["@Enabled"].Value;
	}

	public void SetQuerySuggestionEnabled(SearchObjectOwner owner, bool fEnabled)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetQuerySuggestionsSettings");
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteSubscriptionId;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = owner.SPSiteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = owner.SPWebId;
		sqlCommand.Parameters.Add("@Enabled", SqlDbType.Bit).Value = fEnabled;
		SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal void Synchronize()
	{
		//IL_028b: Expected O, but got Unknown
		ULS.SendTraceTag(1701209649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "search application {0}: synchronizing", ((SPPersistedObject)this).Name);
		if (!AdminComponent.Initialized)
		{
			ULS.SendMappedEventTag(3020994u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_SynchronizeSkipped, new object[2]
			{
				((SPPersistedObject)this).Id.ToString(),
				((SPPersistedObject)this).Name
			});
			ULS.SendTraceTag(1701209650u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "search application {0}: warning: synchronize called before the admin component was initialized", ((SPPersistedObject)this).Name);
			return;
		}
		if ((SPPersistedObject)(object)AdminComponent.Server != (SPPersistedObject)(object)SearchServiceInstance.Local)
		{
			ULS.SendMappedEventTag(3020995u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_SynchronizeSkipped, new object[2]
			{
				((SPPersistedObject)this).Id.ToString(),
				((SPPersistedObject)this).Name
			});
			ULS.SendTraceTag(1701209651u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "search application {0}: warning: synchronize called on a non-admin server (proper admin server is {1})", ((SPPersistedObject)this).Name, ((SPPersistedObject)AdminComponent.Server).Name);
			return;
		}
		Exception ex = null;
		if (SearchAdminUtils.IsSpo() && (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings)))
		{
			ULS.SendTraceTag(21844056u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Ensuring that local subscription settings service application is provisioned");
			try
			{
				LocalSubscriptionSettingsServiceApplication.Ensure();
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(21844057u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "search application {0}: synchronization of SPSubscriptionSettingsServiceApplicationProxy failed: {1}", ((SPPersistedObject)this).DisplayName, ex4);
				if (ex == null)
				{
					ex = ex4;
				}
			}
		}
		try
		{
			SynchronizeDefaultContentSources();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1719101753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "search application {0}: synchronization of default content sources failed: {1}", ((SPPersistedObject)this).DisplayName, ex7);
			if (ex == null)
			{
				ex = ex7;
			}
		}
		try
		{
			UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.Synchronize : EnsureTopologyInConfigDB", EnsureTopologyInConfigDB, delegate
			{
				SearchServiceApplication searchServiceApplication2 = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
				searchServiceApplication2.EnsureTopologyInConfigDB();
				((SPPersistedObject)searchServiceApplication2).Update();
			}, 3);
			if (BackupIsRunning)
			{
				SearchBackupStatusMonitor searchBackupStatusMonitor = SearchBackupStatusMonitor.Create(this);
				if (!searchBackupStatusMonitor.IsBackupRunning())
				{
					if (brStatus != BackupRestoreStatus.BackupNotRunningCleanup)
					{
						ULS.SendTraceTag(2209415u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "'{0}' : Resetting flags before start the backup cleanup task.", ((SPPersistedObject)this).Name);
						if (backupCleanupStatus != BackupCleanupStatus.None)
						{
							SetBackupCleanupStatus(BackupCleanupStatus.None);
						}
						try
						{
							SetBackupRestoreStatus(BackupRestoreStatus.BackupNotRunningCleanup);
						}
						catch (SPUpdatedConcurrencyException ex8)
						{
							SPUpdatedConcurrencyException ex9 = ex8;
							ULS.SendTraceTag(2209416u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "'{0}' : SPUpdatedConcurrencyException occurred while trying to call SetBackupRestoreStatus before start backup cleanup task. {1}", ((SPPersistedObject)this).Name, ((object)ex9).ToString());
							SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
							searchServiceApplication.SetBackupRestoreStatus(BackupRestoreStatus.BackupNotRunningCleanup);
						}
					}
					if (brStatus == BackupRestoreStatus.BackupNotRunningCleanup)
					{
						RunBackupCleanupTask();
					}
				}
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex12)
		{
			ULS.SendTraceTag(1719102001u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "search application {0}: synchronization of backup config failed: {1}", ((SPPersistedObject)this).DisplayName, ex12);
			if (ex == null)
			{
				ex = ex12;
			}
		}
		try
		{
			if (!SearchTopologyManager.IsTopologyActivationInProgress(ActiveTopology.ConstellationName) && ActiveTopology.State == SearchTopologyState.Deactivating)
			{
				ULS.SendTraceTag(2151939u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application {0}: Bad topology state after a SQL operation failure detected.", ((SPPersistedObject)this).Name);
				TryHealTopologyState(ActiveTopology.ConstellationName);
			}
		}
		catch (Exception ex13)
		{
			ULS.SendTraceTag(2151940u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Search application {0}: recovering from invalid topology state after SQL failure failed", ((SPPersistedObject)this).DisplayName);
			if (ex == null)
			{
				ex = ex13;
			}
		}
		if (ex != null)
		{
			ULS.SendMappedEventTag(3020996u, (ULSEventBase)(object)ULSEvent.eventSearch_SSA_SynchronizeFailed, new object[2]
			{
				((SPPersistedObject)this).Id.ToString(),
				((SPPersistedObject)this).Name
			});
			throw ex;
		}
		if (NeedsStoreInAdminDB)
		{
			ULS.SendTraceTag(1731343666u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "search application {0}: stored configuration properties for backup/restore in adminDB", ((SPPersistedObject)this).Name);
			StoreConfigurationSettingsInAdminDB(checkPerPropertyFlag: false);
			NeedsStoreInAdminDB = false;
			((SPIisWebServiceApplication)this).Update();
		}
	}

	private void TryHealTopologyState(string constellationName)
	{
		if (!Monitor.TryEnter(SearchTopology.StaticMutex))
		{
			return;
		}
		ULS.SendTraceTag(2151941u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search application {0}: Lock acquired and proceeding with fixing the invalid topology state after SQL operation failure", ((SPPersistedObject)this).DisplayName);
		try
		{
			SearchSynchronizationProxy instance = SearchSynchronizationProxy.GetInstance(this, constellationName);
			SearchTopology searchTopology = instance.PreviousTopology as SearchTopology;
			SearchTopology searchTopology2 = instance.ActivatingTopology as SearchTopology;
			if (searchTopology == null || searchTopology2 == null)
			{
				ULS.SendTraceTag(2472065u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to fix Invalid topology state after SQL operation failure. Will retry again");
			}
			else if (instance.ActivationFailurePoint >= SearchTopologyActivationMarkers.IndexRedistributeDataCommitReady)
			{
				SearchTopologyManager.SetTopologyState(searchTopology, searchTopology2, SearchTopologyStateActions.Success);
			}
			else
			{
				SearchTopologyManager.SetTopologyState(searchTopology, searchTopology2, SearchTopologyStateActions.Revert);
			}
		}
		finally
		{
			Monitor.Exit(SearchTopology.StaticMutex);
		}
	}

	internal void Reset(bool disableAlerts)
	{
		Reset(disableAlerts, ignoreUnreachableServer: false);
	}

	public void Reset(bool disableAlerts, bool ignoreUnreachableServer)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			try
			{
				try
				{
					SearchApi.ResetApp();
					SearchApi.PauseSearchApplication(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_INDEX_RESET);
					SearchApi.ResetCeres();
					ResetTopology();
					SearchApi.PostReset();
				}
				catch (WebException ex)
				{
					if (!ignoreUnreachableServer)
					{
						throw;
					}
					ULS.SendTraceTag(1684747636u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unable to reset Search application '{0}': unable to connect to the server; ignoring. {1}", ((SPPersistedObject)this).Name, ex.ToString());
				}
				if (AlertsEnabled && disableAlerts)
				{
					AlertsEnabled = false;
					try
					{
						((SPPersistedObject)this).Update();
						return;
					}
					catch (SPUpdatedConcurrencyException)
					{
						SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
						searchServiceApplication.AlertsEnabled = false;
						((SPPersistedObject)searchServiceApplication).Update();
						return;
					}
				}
			}
			finally
			{
				SearchApi.ResumeSearchApplication(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_INDEX_RESET, this);
				int integerProperty = SearchAdminUtils.GetIntegerProperty(this, "ResetCounter", 0);
				SearchAdminUtils.SetIntegerProperty(this, "ResetCounter", integerProperty + 1);
			}
		});
	}

	private void ResetTopology()
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(this);
		partitionChangeController.ClearStateForSearchApplicationReset();
		foreach (AnalyticsReportingStore item in (IEnumerable<AnalyticsReportingStore>)AnalyticsReportingStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_Reset_AnalyticsReportingDB");
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			item.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(1668246u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Preparing to truncate LinksStore databases in response to reset SSA");
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(this);
		foreach (SearchLinksDatabase databasePartition in searchAnalyticsApi.GetDatabasePartitions())
		{
			try
			{
				searchAnalyticsApi.TruncateDatabase(databasePartition);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to truncate link database {0}: {1}", ((SPPersistedObject)databasePartition).Name, ex.Message);
				throw;
			}
		}
		ULS.SendTraceTag(1668248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStore databases truncated in response to reset SSA");
	}

	internal bool SetRequestToPauseSearchApplication(int reason, bool bCanWait)
	{
		return SearchApi.SetRequestToPauseSearchApplication((SearchAdminUtils.SearchApplicationPauseReason)reason, bCanWait);
	}

	internal bool HasPotentiallyUnrespondingComponents()
	{
		DateTime dateTime = DateTime.UtcNow - TimeSpan.FromMinutes(10.0);
		foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)CrawlComponents)
		{
			if (item.State != CrawlComponentState.Disabled && item.State != CrawlComponentState.Uninitialized && item.ReportTime < dateTime)
			{
				ULS.SendTraceTag(1913925u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Crawl component {0} is not responding, last report time is {1}", item.Number, item.ReportTime);
				return true;
			}
		}
		return false;
	}

	private bool SetRequestToPauseIndexController(SearchAdminUtils.SearchApplicationPauseLevel level, SearchAdminUtils.SearchApplicationPauseReason reason)
	{
		return SearchApi.SetIndexStatusChangeRequest(haveResetRequest: false, havePauseRequest: true, haveResumeRequest: false, level, (int)reason);
	}

	private bool SetRequestToResumeIndexController(SearchAdminUtils.SearchApplicationPauseLevel level, int reasons)
	{
		return SearchApi.SetIndexStatusChangeRequest(haveResetRequest: false, havePauseRequest: false, haveResumeRequest: true, level, reasons);
	}

	private bool IsIndexControllerPaused(SearchAdminUtils.SearchApplicationPauseLevel level, int reasons)
	{
		return SearchApi.IsIndexPauseCompleted(level, reasons);
	}

	private bool IsIndexControllerResumed(SearchAdminUtils.SearchApplicationPauseLevel level, int reasons)
	{
		return SearchApi.IsIndexResumeCompleted(level, reasons);
	}

	public bool Pause()
	{
		return PauseInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST, allowLongerWait: false, pauseComponents: true, waitForComponents: true, checkAllComponents: false);
	}

	public bool PauseAdvanced(bool allowLongerWait, bool pauseComponents, bool waitForComponents, bool checkAllComponents)
	{
		return PauseInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST, allowLongerWait, pauseComponents, waitForComponents, checkAllComponents);
	}

	public bool PauseCrawler()
	{
		return PauseInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST, allowLongerWait: true, pauseComponents: false);
	}

	internal bool PauseForStandby()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (!PauseInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE, allowLongerWait: true, pauseComponents: false))
		{
			return false;
		}
		bool retval = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = PauseResumeManagementAgent("AnalysisEngineComponent", SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE, pause: true);
		});
		return retval;
	}

	private bool VerifyStateOfIndexComponentsInAllTopologiesInternal(bool paused, DateTime endWaitTimeUTC, bool waitForComponents, bool checkAllComponents)
	{
		if (SPKillSwitch.IsActivated(VerifyPauseStateOfIndexComponentsCheckAllKillSwitch, "2017-11-16", "VerifyPauseStateOfIndexComponentsCheckAll"))
		{
			checkAllComponents = true;
		}
		if (SPKillSwitch.IsActivated(VerifyPauseStateOfIndexComponentsWaitForComponentsKillSwitch, "2017-10-18", "VerifyPauseStateOfIndexComponentsWaitForComponents"))
		{
			waitForComponents = true;
		}
		bool result = VerifyStateOfIndexComponentsInAllTopologies(paused, endWaitTimeUTC, waitForComponents, checkAllComponents);
		if (!waitForComponents)
		{
			result = true;
		}
		return result;
	}

	public bool VerifyStateOfIndexComponentsInAllTopologies(bool paused, DateTime endWaitTimeUTC, bool waitForComponents, bool checkAllComponents)
	{
		Flighting.InitializeSharePointFlighting();
		ULS.SendTraceTag(33817218u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Checking pause state (expected paused state = " + paused + ") of index components in all constellations. Relaxed Flight is {0}. " + (waitForComponents ? "Waiting for components." : "") + (checkAllComponents ? "Checking all FIN's" : "Checking only primary FIN's"), Flighting.IsFeatureEnabled("TWSRelaxedSSAPauseResume") ? "On" : "Off");
		bool flag = true;
		bool flag2 = false;
		if (Flighting.IsFeatureEnabled("TWSRelaxedSSAPauseResume"))
		{
			Queue<ISearchTopology> queue = new Queue<ISearchTopology>(ActiveTopologies);
			Queue<ISearchTopology> queue2 = new Queue<ISearchTopology>();
			while (queue.Any())
			{
				ISearchTopology searchTopology = queue.Dequeue();
				if (searchTopology.VerifyStateOfIndexComponents(paused, checkAllComponents))
				{
					continue;
				}
				if (waitForComponents)
				{
					queue.Enqueue(searchTopology);
					flag2 = DateTime.UtcNow >= endWaitTimeUTC;
					if (flag2)
					{
						break;
					}
					ULS.SendTraceTag(33817219u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Retrying VerifyStateOfIndexComponents {0} more minutes", (endWaitTimeUTC - DateTime.UtcNow).Minutes);
					Thread.Sleep(TimeSpan.FromSeconds(10.0));
				}
				else
				{
					queue2.Enqueue(searchTopology);
				}
			}
			flag = !flag2 && !queue2.Any();
		}
		else
		{
			foreach (ISearchTopology activeTopology in ActiveTopologies)
			{
				flag &= activeTopology.VerifyPauseStateOfComponents(paused, endWaitTimeUTC);
			}
		}
		if (flag2)
		{
			ULS.SendTraceTag(33817220u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Timed out waiting for index component(s) to have expected state");
		}
		return flag;
	}

	private bool PauseInternal(SearchAdminUtils.SearchApplicationPauseReason reason, bool allowLongerWait, bool pauseComponents, bool waitForComponents = true, bool checkAllComponents = true)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		bihConsumer.Behave("SearchServiceApplication::ExternalPause");
		bool retval = false;
		DateTime endWaitTimeUTC;
		if (allowLongerWait)
		{
			endWaitTimeUTC = DateTime.UtcNow + TimeSpan.FromMinutes(90.0);
		}
		else
		{
			endWaitTimeUTC = DateTime.UtcNow + TimeSpan.FromMinutes(15.0);
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			if (!SearchApi.SetRequestToPauseSearchApplication(reason, canWait: true))
			{
				retval = false;
			}
			else
			{
				bool flag = false;
				while (!flag)
				{
					flag = SearchApi.IsSearchApplicationPaused();
					if (flag || (!allowLongerWait && HasPotentiallyUnrespondingComponents()) || DateTime.UtcNow > endWaitTimeUTC)
					{
						break;
					}
					Thread.Sleep(10000);
				}
				if (!flag)
				{
					if (allowLongerWait)
					{
						SearchApi.SetRequestToResumeSearchApplication((int)reason, canWait: true);
					}
					retval = false;
				}
				else if (reason != SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE && pauseComponents)
				{
					int pauseCrawlsReasons = SearchApi.GetPauseCrawlsReasons();
					retval = PauseComponents(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, reason, pauseCrawlsReasons);
				}
				else
				{
					retval = true;
				}
			}
		});
		if (pauseComponents)
		{
			retval &= VerifyStateOfIndexComponentsInAllTopologiesInternal(paused: true, endWaitTimeUTC, waitForComponents, checkAllComponents);
		}
		return retval;
	}

	public bool PauseForIndexRepartitioning()
	{
		DateTime endWaitTimeUTC = DateTime.UtcNow + TimeSpan.FromMinutes(90.0);
		ULS.SendTraceTag(2488151u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Pause for index repartitioning called.");
		ULS.SendTraceTag(2488153u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Calling Search Application pause for reason index repartitioning.");
		IEnumerable<ISearchTopology> activeTopologies = ActiveTopologies;
		if (EnumerableHelper.Count((IEnumerable)activeTopologies) > 1)
		{
			throw new InvalidOperationException("Repartitioning is not supported in farms with multiple constellations.");
		}
		bool flag = Pause(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_INDEX_REPARTITIONING);
		if (flag)
		{
			int num = 3;
			while (true)
			{
				try
				{
					SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
					searchServiceApplication.appState |= 128;
					((SPPersistedObject)searchServiceApplication).Update();
				}
				catch (SPUpdatedConcurrencyException)
				{
					num--;
					if (num == 0)
					{
						throw;
					}
					continue;
				}
				break;
			}
			if (flag)
			{
				flag = VerifyStateOfIndexComponentsInAllTopologiesInternal(paused: true, endWaitTimeUTC, waitForComponents: true, checkAllComponents: true);
			}
		}
		return flag;
	}

	public bool ResumeAfterIndexRepartitioning()
	{
		DateTime endWaitTimeUTC = DateTime.UtcNow + TimeSpan.FromMinutes(90.0);
		ULS.SendTraceTag(2488154u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Resume after index repartitioning called.");
		ULS.SendTraceTag(2488156u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Calling Search Application resume for reason index repartitioning.");
		bool flag = Resume(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_INDEX_REPARTITIONING);
		if (flag)
		{
			flag = VerifyStateOfIndexComponentsInAllTopologiesInternal(paused: false, endWaitTimeUTC, waitForComponents: true, checkAllComponents: true);
			if (flag)
			{
				ResetApplicationState(SearchApplicationState.RepartitioningIndex);
			}
		}
		return flag;
	}

	internal bool Pause(SearchAdminUtils.SearchApplicationPauseLevel level, SearchAdminUtils.SearchApplicationPauseReason reason)
	{
		bihConsumer.Behave("SearchServiceApplication::InternalPause");
		if (level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS)
		{
			SearchApi.PauseSearchApplication(reason);
		}
		int pauseCrawlsReasons = SearchApi.GetPauseCrawlsReasons();
		return PauseComponents(level, reason, pauseCrawlsReasons);
	}

	internal bool PauseComponents(SearchAdminUtils.SearchApplicationPauseLevel level, SearchAdminUtils.SearchApplicationPauseReason reason, int currentReasons)
	{
		if (level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS && currentReasons == (int)reason)
		{
			List<string> list = new List<string>();
			list.Add("AnalysisEngineComponent");
			list.Add("ContentTransformation/ContentEngine");
			list.Add("InteractionEngine");
			List<string> source = list;
			if (!source.Aggregate(seed: true, (bool result, string agentName) => result && PauseResumeManagementAgent(agentName, reason, pause: true)))
			{
				return false;
			}
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime endWaitTime = utcNow.AddHours(1.0);
		ULS.SendTraceTag(1598871u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Pause_IndexComponent_InitiatePause)));
		if (!SetRequestToPauseIndexController(level, reason))
		{
			return false;
		}
		if (!IndexPauseRemaining(endWaitTime, out var remainingTime, LocStringId.Pause_IndexComponent_PauseFailed))
		{
			return false;
		}
		bool flag = false;
		int num = 1;
		while (!flag)
		{
			flag = IsIndexControllerPaused(level, (int)reason);
			if (!flag)
			{
				int val = num * 15000;
				val = Math.Min(val, 60000);
				Thread.Sleep(val);
				if (!IndexPauseRemaining(endWaitTime, out remainingTime, LocStringId.Pause_IndexComponent_PauseFailed))
				{
					return false;
				}
			}
			num++;
		}
		ULS.SendTraceTag(2115779u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Pausing index with level {0} and reason {1} completed in {2} minutes.", level, reason, DateTime.UtcNow.Subtract(utcNow).TotalMinutes);
		return true;
	}

	private bool PauseResumeManagementAgent(string agentName, SearchAdminUtils.SearchApplicationPauseReason reason, bool pause)
	{
		TimeSpan retryTimeout = TimeSpan.FromMinutes(15.0);
		int operationTimeoutMs = 300000;
		bool catchAll = true;
		string text = (pause ? "Pause()" : "Resume()");
		Action<IPauseResumeManagementAgent> action = (pause ? ((Action<IPauseResumeManagementAgent>)delegate(IPauseResumeManagementAgent agent)
		{
			agent.Pause();
		}) : ((Action<IPauseResumeManagementAgent>)delegate(IPauseResumeManagementAgent agent)
		{
			agent.Resume();
		}));
		if (agentName == "AnalysisEngineComponent" && reason == SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE && pause)
		{
			action = delegate(IPauseResumeManagementAgent agent)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				((IAnalysisEngineAgent)agent).PauseStopAndClearAnalyses();
			};
			text = "PauseStopAndClearAnalyses()";
		}
		ULS.SendTraceTag(1365003u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Executing action {0} on management agent {1}", text, agentName);
		try
		{
			RetryWhileNoEndPoint(action, agentName, retryTimeout, 15000, 180000, operationTimeoutMs, catchAll);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1950113u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to execute action {0} on management agent {1}: {2}", text, agentName, ex);
			return false;
		}
		ULS.SendTraceTag(1950114u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully executed action {0} on management agent {1}", text, agentName);
		return true;
	}

	private bool IndexPauseRemaining(DateTime endWaitTime, out TimeSpan remainingTime, LocStringId pauseResumeStr)
	{
		remainingTime = endWaitTime - DateTime.UtcNow;
		if (remainingTime.TotalMilliseconds < 0.0)
		{
			ULS.SendTraceTag(1598872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(pauseResumeStr)));
			return false;
		}
		return true;
	}

	public bool Resume()
	{
		return ResumeInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST, resumeComponents: true, waitForComponents: true, checkAllComponents: false);
	}

	public bool ResumeAdvanced(bool resumeComponents, bool waitForComponents, bool checkAllComponents)
	{
		return ResumeInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST, resumeComponents, waitForComponents, checkAllComponents);
	}

	public bool ResumeCrawler()
	{
		return ResumeInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_FOR_EXTERNAL_REQUEST, resumeComponents: false);
	}

	internal bool ResumeForStandby()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool retval = true;
		int pauseCrawlsReasons = SearchApi.GetPauseCrawlsReasons();
		if (pauseCrawlsReasons == 2048)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					retval = PauseResumeManagementAgent("AnalysisEngineComponent", SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE, pause: false);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		if (retval)
		{
			return ResumeInternal(SearchAdminUtils.SearchApplicationPauseReason.SAPR_PAUSE_STANDBY_MODE, resumeComponents: false);
		}
		return false;
	}

	internal bool ResumeInternal(SearchAdminUtils.SearchApplicationPauseReason reason, bool resumeComponents, bool waitForComponents = true, bool checkAllComponents = true)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		bool retval = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = Resume(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, reason, resumeComponents, waitForComponents, checkAllComponents);
		});
		return retval;
	}

	internal bool Resume(SearchAdminUtils.SearchApplicationPauseLevel level, SearchAdminUtils.SearchApplicationPauseReason reason, bool resumeComponents = true, bool waitForComponents = true, bool checkAllComponents = true)
	{
		bool result = true;
		if (resumeComponents)
		{
			int pauseCrawlsReasons = SearchApi.GetPauseCrawlsReasons();
			if (!ResumeComponents(level, (int)reason, pauseCrawlsReasons, waitForComponents, checkAllComponents))
			{
				return false;
			}
		}
		if (level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS)
		{
			result = SearchApi.ResumeSearchApplication(reason, this);
		}
		return result;
	}

	internal bool Resume(SearchAdminUtils.SearchApplicationPauseLevel level, SearchAdminUtils.SearchApplicationPauseReason reason, bool waitForCompletion, TimeSpan waitTimeout)
	{
		int pauseCrawlsReasons = SearchApi.GetPauseCrawlsReasons();
		if (!ResumeComponents(level, (int)reason, pauseCrawlsReasons))
		{
			return false;
		}
		if (level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS)
		{
			if (!SearchApi.SetRequestToResumeSearchApplication((int)reason, canWait: true))
			{
				return false;
			}
			if (waitForCompletion)
			{
				CatalogPauseTimeout catalogPauseTimeout = new CatalogPauseTimeout(waitTimeout);
				catalogPauseTimeout.Start();
				while (!SearchApi.IsSearchApplicationResumed((int)reason))
				{
					catalogPauseTimeout.WaitAndThrowIfTimeout();
				}
			}
		}
		return true;
	}

	private bool ResumeIndex(SearchAdminUtils.SearchApplicationPauseLevel level, int reason, bool waitForComponents, bool checkAllComponents)
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow.AddHours(1.0);
		ULS.SendTraceTag(1598875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Pause_IndexComponent_InitiateResume)));
		if (!SetRequestToResumeIndexController(level, reason))
		{
			return false;
		}
		if (!IndexPauseRemaining(dateTime, out var remainingTime, LocStringId.Pause_IndexComponent_ResumeFailed))
		{
			return false;
		}
		bool flag = false;
		int num = 1;
		while (!flag)
		{
			flag = IsIndexControllerResumed(level, reason);
			if (!flag)
			{
				int val = num * 15000;
				val = Math.Min(val, 60000);
				Thread.Sleep(val);
				if (!IndexPauseRemaining(dateTime, out remainingTime, LocStringId.Pause_IndexComponent_ResumeFailed))
				{
					return false;
				}
			}
			num++;
		}
		ULS.SendTraceTag(2115780u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Resuming index with level {0} and reason {1} completed in {2} minutes.", level, reason, DateTime.UtcNow.Subtract(utcNow).TotalMinutes);
		return VerifyStateOfIndexComponentsInAllTopologiesInternal(paused: false, dateTime, waitForComponents, checkAllComponents);
	}

	private bool ResumeComponents(SearchAdminUtils.SearchApplicationPauseLevel level, int reason, int currentReasons, bool waitForComponents = true, bool checkAllComponents = true)
	{
		if (!ResumeIndex(level, reason, waitForComponents, checkAllComponents))
		{
			return false;
		}
		if (level != SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS || currentReasons != reason)
		{
			return true;
		}
		List<string> list = new List<string>();
		list.Add("AnalysisEngineComponent");
		list.Add("ContentTransformation/ContentEngine");
		list.Add("InteractionEngine");
		List<string> source = list;
		return source.Aggregate(seed: true, (bool result, string agentName) => result && PauseResumeManagementAgent(agentName, (SearchAdminUtils.SearchApplicationPauseReason)reason, pause: false));
	}

	private void RetryWhileNoEndPoint(Action<IPauseResumeManagementAgent> action, string agentName, TimeSpan retryTimeout, int constSleepTimeMs, int constMaxSleepTimeMs, int operationTimeoutMs = 60000, bool catchAll = false)
	{
		//IL_0067: Expected O, but got Unknown
		Exception ex = null;
		DateTime utcNow = DateTime.UtcNow;
		SystemClient val = null;
		int num = 1;
		while (DateTime.UtcNow - utcNow < retryTimeout)
		{
			try
			{
				val = GetSystemClient();
				IPauseResumeManagementAgent val2 = (IPauseResumeManagementAgent)((agentName == "AnalysisEngineComponent") ? ((object)((AbstractSystemClient)val).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)val).NodeName, agentName)) : ((object)((AbstractSystemClient)val).GetManagementAgentClient<IPauseResumeManagementAgent>(((AbstractSystemClient)val).NodeName, agentName)));
				((IContextChannel)val2).OperationTimeout = TimeSpan.FromMilliseconds(operationTimeoutMs);
				action(val2);
				return;
			}
			catch (ControllerException ex2)
			{
				ControllerException ex3 = ex2;
				ex = (Exception)(object)ex3;
			}
			catch (EndpointNotFoundException ex4)
			{
				ex = ex4;
			}
			catch (ServerTooBusyException ex5)
			{
				ex = ex5;
			}
			catch (InvalidOperationException ex6)
			{
				ex = ex6;
			}
			catch (TimeoutException ex7)
			{
				ex = ex7;
			}
			catch (FaultException ex8)
			{
				if (!catchAll)
				{
					throw Extensions.PreserveStackTrace((Exception)ex8);
				}
				ex = ex8;
			}
			catch (CommunicationException ex9)
			{
				ex = ex9;
			}
			catch (Exception ex10)
			{
				if (!catchAll)
				{
					throw;
				}
				ex = ex10;
			}
			finally
			{
				if (val != null)
				{
					((AbstractSystemClient)val).Disconnect();
				}
			}
			int val3 = num * constSleepTimeMs;
			val3 = Math.Min(val3, constMaxSleepTimeMs);
			ULS.SendTraceTag(5625110u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Connection problems with the management agent '{0}'. Sleeping {1} ms before next retry.", agentName, val3);
			ULS.SendTraceTag(5625111u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Exception from WCF connection/call: {0}.", ex.GetType());
			Thread.Sleep(val3);
			num++;
		}
		throw Extensions.PreserveStackTrace(ex);
	}

	public bool ForceResume(int reasons)
	{
		int pauseCrawlsReasons = SearchApi.GetPauseCrawlsReasons();
		if (!ResumeComponents(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, reasons, pauseCrawlsReasons))
		{
			return false;
		}
		if (!SearchApi.SetRequestToResumeSearchApplication(reasons, canWait: true))
		{
			return false;
		}
		bool flag = false;
		while (!flag)
		{
			Thread.Sleep(10000);
			flag = SearchApi.IsSearchApplicationResumed(reasons);
		}
		if (!ResumeComponents(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE, reasons, pauseCrawlsReasons))
		{
			return false;
		}
		return true;
	}

	public int IsPaused()
	{
		return SearchApi.GetPauseCrawlsReasons();
	}

	public void SetCrawlAccountMasterKey(string masterKey)
	{
		if (string.IsNullOrEmpty(masterKey))
		{
			ULS.SendTraceTag(1684747637u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SetCrawlAccountMasterKey : masterKey can not be empty string");
			throw new ArgumentException("masterKey");
		}
		if (masterKey.Length > 1048575)
		{
			ULS.SendTraceTag(6050137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SetCrawlAccountMasterKey : masterKey can not be longer than {0}", 1048575);
			throw new ArgumentException("masterKey");
		}
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (current == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AccessDenied));
		}
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
		if (windowsPrincipal == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AccessDenied));
		}
		if (!windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
		{
			IntPtr token = current.Token;
			ULS.SendTraceTag(1684747638u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "User {0} was denied access to SetCrawlAccountMasterKey.", token.ToString());
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AccessDenied));
		}
		CrawlAccountMasterKey = masterKey;
		((SPPersistedObject)this).Update();
	}

	public void SetProperty(string propertyName, object value)
	{
		if (!SsaUtil.SetPersistedProperty(this, propertyName, value) && !SearchApi.SetProperty(propertyName, value))
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_ServiceIsOffline));
		}
	}

	public object GetProperty(string propertyName)
	{
		bool isPersisted;
		object result = SsaUtil.GetPersistedProperty(this, propertyName, out isPersisted);
		if (!isPersisted)
		{
			result = GetPropertyInternal(propertyName);
		}
		return result;
	}

	internal object GetPropertyInternal(string propertyName)
	{
		return SearchApi.GetProperty(propertyName);
	}

	internal object TryGetProperty(string propertyName)
	{
		try
		{
			return GetProperty(propertyName);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(7620610u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Property {0} does not exist. Exception: '{1}'", propertyName, ex.ToString());
		}
		catch (FaultException<ExceptionDetail> ex2)
		{
			if (!ex2.Detail.Type.Contains(typeof(FileNotFoundException).Name))
			{
				throw;
			}
			ULS.SendTraceTag(7620611u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Property {0} does not exist. Exception: '{1}'", propertyName, ex2.ToString());
		}
		return null;
	}

	internal string GetPropertyAccessName(string propertyName)
	{
		return ApplicationName + "\\CatalogNames\\" + propertyName;
	}

	public void ReEncryptExistingPasswords(string oldMasterKey)
	{
		if (string.IsNullOrEmpty(oldMasterKey))
		{
			ULS.SendTraceTag(1684747639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReEncryptExistingPasswords : masterKey can not be empty string");
			throw new ArgumentException("masterKey");
		}
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (current == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AccessDenied));
		}
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
		if (windowsPrincipal == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AccessDenied));
		}
		if (!windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
		{
			IntPtr token = current.Token;
			ULS.SendTraceTag(1684747640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "User {0} was denied access to ReEncryptExistingPasswords.", token.ToString());
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AccessDenied));
		}
		SearchApi.ReEncryptExistingPasswords(oldMasterKey);
	}

	internal bool SetRequestToResumeSearchApplication(int reason, bool bCanWait)
	{
		return SearchApi.SetRequestToResumeSearchApplication(reason, bCanWait);
	}

	internal void SetRequestToResumeSearchApplication()
	{
		SearchApi.SetRequestToResumeSearchApplication();
	}

	internal bool SetRequestResetSearchApplication(bool bCanWait)
	{
		return SearchApi.SetRequestResetSearchApplication(bCanWait);
	}

	internal bool IsSearchApplicationPaused()
	{
		return SearchApi.IsSearchApplicationPaused();
	}

	internal bool IsSearchApplicationResumed()
	{
		return SearchApi.IsSearchApplicationResumed();
	}

	internal void SetPluggableSecurityTrimmers(List<int> pluggableSecurityTrimmerIds, List<string> pluggableSecurityTrimmerTypeNames, List<string> pluggableSecurityTrimmerProperties, List<bool> pluggableSecurityTrimmerIsPrePhase)
	{
		if (pluggableSecurityTrimmerIds == null)
		{
			throw new ArgumentNullException("pluggableSecurityTrimmerIds");
		}
		if (pluggableSecurityTrimmerTypeNames == null)
		{
			throw new ArgumentNullException("pluggableSecurityTrimmerTypeNames");
		}
		if (pluggableSecurityTrimmerProperties == null)
		{
			throw new ArgumentNullException("pluggableSecurityTrimmerProperties");
		}
		if (pluggableSecurityTrimmerIsPrePhase == null)
		{
			throw new ArgumentNullException("pluggableSecurityTrimmerIsPrePhase");
		}
		if (pluggableSecurityTrimmerIds.Count != pluggableSecurityTrimmerProperties.Count)
		{
			throw new ArgumentException("pluggableSecuritryTrimmerProperties");
		}
		if (pluggableSecurityTrimmerIds.Count != pluggableSecurityTrimmerTypeNames.Count)
		{
			throw new ArgumentException("pluggableSecuritryTrimmerTypeNames");
		}
		PluggableSecurityTrimmerIds = pluggableSecurityTrimmerIds;
		PluggableSecurityTrimmerTypeNames = pluggableSecurityTrimmerTypeNames;
		PluggableSecurityTrimmerProperties = pluggableSecurityTrimmerProperties;
		PluggableSecurityTrimmerIsPrePhase = pluggableSecurityTrimmerIsPrePhase;
	}

	internal LocationConfigurationCollection GetLocationConfigurationsInternal(bool refreshCache)
	{
		return LocationCacheManager.GetLocationCache(this, refreshCache).LocationConfigurations;
	}

	internal void RemoveSearchConfigurationForTenant(Guid tenantId)
	{
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		StringBuilder stringBuilder = new StringBuilder();
		if (tenantId == Guid.Empty)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TenantMove_SearchConfig_EmptyTenant));
		}
		if (tenantId == SearchObjectOwner.DefaultTenantId)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TenantMove_SearchConfig_DefaultTenant));
		}
		SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		stopwatch2.Start();
		stopwatch.Start();
		try
		{
			QueryPipelineDatabase.RemoveQueryPipelineConfigurationForTenant(tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2142790u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveQueryPipelineConfigurationForTenant--Exception: {0}", ex);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[QueryPipeline: {0}], ", stopwatch.Elapsed.TotalSeconds);
		stopwatch.Restart();
		try
		{
			SqlSession searchSettingsStoreSqlSession = SearchSettingsStoreSqlSession;
			UserPreferenceSerializeHelper.RemoveUserPreferencesForTenant(searchSettingsStoreSqlSession, tenantId);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2142791u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveUserPreferencesForTenant--Exception: {0}", ex2);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[UserPreferences: {0}], ", stopwatch.Elapsed.TotalSeconds);
		stopwatch.Restart();
		try
		{
			SearchObjectOwner owner = new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
			Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
			ranking.RemoveRelevanceSettingsForTenant(tenantId);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2209417u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveRankingSettingsForTenant--Exception: {0}", ex3);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[RankingSettings: {0}], ", stopwatch.Elapsed.TotalSeconds);
		stopwatch.Restart();
		try
		{
			SearchObjectOwner owner2 = new SearchObjectOwner(Guid.Empty, Guid.Empty, tenantId, SearchObjectOwner.LocalSPFarmId);
			Ranking ranking2 = new Ranking(this, RankingFilter.Administration, owner2);
			ranking2.RemoveAllLanguagePhrasesForTenant();
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(8266904u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveLanguagePhrasesForTenant--Exception: {0}", ex4);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[LanguagePhrases: {0}], ", stopwatch.Elapsed.TotalSeconds);
		stopwatch.Restart();
		try
		{
			Schema schema = new Schema(this, tenantId, Guid.Empty);
			schema.DeleteSchema();
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(2371586u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveSchemaSettingsForTenant--Exception: {0}", ex5);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[SchemaSettings: {0}], ", stopwatch.Elapsed.TotalSeconds);
		stopwatch.Restart();
		try
		{
			DeleteAnalyticsTenantSettings(tenantId);
			DeleteAllUsageDataForTenant(tenantId);
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(2404490u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "SearchServiceApplication::RemoveAnalyticsSettingsAndDataForTenant--Exception: {0}", ex6);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[AnalyticsSettings: {0}], ", stopwatch.Elapsed.TotalSeconds);
		stopwatch.Restart();
		try
		{
			SecurityRole securityRole = new SecurityRole(this, tenantId, SecurityRole.CrawlLogReadRole);
			securityRole.Delete();
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(2393562u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveSchemaSettingsForTenant--Exception removing crawllogreadpermission: {0}", ex7);
			throw;
		}
		try
		{
			RemoveSearchSubscriptionSettings(tenantId);
		}
		catch (Exception ex8)
		{
			ULS.SendTraceTag(21844058u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RemoveSchemaSettingsForTenant--Exception removing search subscription settings: {0}", ex8);
			throw;
		}
		stopwatch.Stop();
		stringBuilder.AppendFormat("[SchemaSettings: {0}]", stopwatch.Elapsed.TotalSeconds);
		stopwatch2.Stop();
		ULS.SendTraceTag(20313810u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::RemoveSearchConfigurationForTenant--Individual execution times: {0}", stringBuilder.ToString());
		ULS.SendTraceTag(20313811u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::RemoveSearchConfigurationForTenant--Total execution time: {0}", stopwatch2.ElapsedMilliseconds);
	}

	internal Guid EnsureSearchObjectOwner(SearchObjectOwner owner)
	{
		string text = "unknown";
		using (SqlCommand sqlCommand = new SqlCommand("\r\nDECLARE @OwnerId uniqueidentifier\r\nDECLARE @OwnersRestored int\r\n\r\nSET @OwnersRestored = 0\r\n\r\nEXEC dbo.proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT\r\nIF @OwnerId is not null\r\nBEGIN\r\n    DELETE dbo.MSSOwnersToDelete WHERE Id = @OwnerId\r\n    SET @OwnersRestored = @@ROWCOUNT\r\nEND\r\n\r\nSELECT @OwnerId,@OwnersRestored\r\n"))
		{
			sqlCommand.CommandType = CommandType.Text;
			owner.AddToCommand(sqlCommand);
			using SqlDataReader sqlDataReader = SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					Guid guid = sqlDataReader.GetGuid(0);
					int @int = sqlDataReader.GetInt32(1);
					ULS.SendTraceTag(18494090u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::EnsureSearchObjectOwner {0} OwnerId={1}, Restored={2}", owner, guid, @int);
					return guid;
				}
				text = "null owner ID";
			}
			else
			{
				text = "no data returned from SQL script";
			}
		}
		throw new InvalidOperationException("Failed to ensure search object owner exists, reason: " + text);
	}

	internal void RestoreCrawlState(SearchTopologySettings topologySettings, bool deferUpgradeActions)
	{
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(9246861u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::RestoreCrawlState starting, SearchApplication={0}, DeferUpgradeActions={1}", ((SPPersistedObject)this).DisplayName, deferUpgradeActions);
		SearchDatabaseTopologySettings searchDatabaseTopologySettings = new SearchDatabaseTopologySettings();
		SearchTopologyXmlTransformer.ReadDatabasesFromXml(topologySettings.TopologyXmlDocument, searchDatabaseTopologySettings);
		SearchTopology searchTopology = (SearchTopology)CreateTopology();
		SearchTopologyXmlTransformer.ReadTopologyComponentsFromXml(topologySettings.TopologyXmlDocument, searchTopology);
		if (SettingsSearchApi.GetCrawlStores().Count != searchDatabaseTopologySettings.CrawlDatabaseSettingsList.Count)
		{
			throw new InvalidOperationException("Number of crawl stores in the backup does not match the number of crawl databases in SSA.");
		}
		CrawlComponentCollection crawlComponentCollection = CrawlComponents;
		List<ISearchComponent> list = (from comp in ActiveTopology.GetComponents()
			where comp is Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent
			select comp).ToList();
		if (crawlComponentCollection.Count != list.Count)
		{
			throw new InvalidOperationException("Number of restored crawl components does not match the number of crawl components in active topology.");
		}
		List<ISearchComponent> crawlcomponentsInTopologyFile = (from comp in searchTopology.GetComponents()
			where comp is Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent
			select comp).ToList();
		if (EnumerableHelper.Count((IEnumerable)crawlComponentCollection) != EnumerableHelper.Count((IEnumerable)crawlcomponentsInTopologyFile))
		{
			throw new InvalidOperationException("Number of restored crawl components does not match the number of crawl components in topology file");
		}
		brStatus = BackupRestoreStatus.RestoreFixingTopology;
		appState = 2;
		SqlConnection.ClearAllPools();
		SettingsSearchApi.UpdateConfigurationAfterRestore(ApplicationName);
		((SPPersistedObject)this).Update();
		Microsoft.Office.Server.Search.Administration.Topology.Component component = (Microsoft.Office.Server.Search.Administration.Topology.Component)searchTopology.GetComponents().FirstOrDefault((ISearchComponent comp) => comp is Microsoft.Office.Server.Search.Administration.Topology.AdminComponent);
		if (component == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_NoAdminComponentError_Text, CultureInfo.CurrentCulture));
		}
		string serverName = component.ServerName;
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)this).Farm.Servers).GetValue<SPServer>(serverName);
		SearchServiceInstance searchServiceInstance = (((SPPersistedObject)(object)value == (SPPersistedObject)null) ? null : ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>());
		if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("There is no SearchServiceInstance in " + serverName + ". Failed to restore Search Crawl State.");
		}
		string adminIndexLocation = searchServiceInstance.DefaultIndexLocation;
		SettingsSearchApi.UpdateAdminComponentAfterRestore(serverName, adminIndexLocation);
		ULS.SendTraceTag(9320591u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updated admin component settings (Name : '{0}' , Server : '{1}') for search service application '{2}'.", component.Name, serverName, ((SPPersistedObject)this).DisplayName);
		ULS.SendTraceTag(9246862u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Attaching search crawl store databases for search service application '{0}'.", ((SPPersistedObject)this).DisplayName);
		foreach (DatabaseSettings crawlDatabaseSettings in searchDatabaseTopologySettings.CrawlDatabaseSettingsList)
		{
			SearchGathererDatabase searchGathererDatabase = SearchGathererDatabase.CreateInstance(((SPPersistedObject)this).Farm, crawlDatabaseSettings.ToDatabaseParameters(), (SPDatabaseValidation)2);
			((SPPersistedUpgradableObject)searchGathererDatabase).Invalidate();
			((SPPersistedObject)searchGathererDatabase).Update();
			SettingsSearchApi.UpdateCrawlStoreId(crawlDatabaseSettings.DatabaseId, ((SPPersistedObject)searchGathererDatabase).Id, ((SPPersistedObject)searchGathererDatabase).Name);
			if ((int)((SPPersistedUpgradableObject)searchGathererDatabase).IsBackwardsCompatible != 1 && deferUpgradeActions)
			{
				ULS.SendTraceTag(9320592u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Cannot restore service application without running upgrade actions. Database " + ((SPPersistedObject)searchGathererDatabase).DisplayName + " not backwards compatible.");
				throw new InvalidOperationException("Cannot restore service application without running upgrade actions. Database " + ((SPPersistedObject)searchGathererDatabase).DisplayName + " not backwards compatible.");
			}
		}
		ULS.SendTraceTag(9246863u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Resetting crawl components for search service application '{0}'.", ((SPPersistedObject)this).DisplayName);
		int i = 0;
		EnumerableHelper.ForEach<CrawlComponent>((IEnumerable<CrawlComponent>)crawlComponentCollection, (Action<CrawlComponent>)delegate(CrawlComponent crawlComponent)
		{
			SettingsSearchApi.UpdateCrawlComponentAfterRestore(crawlComponent.Id, crawlcomponentsInTopologyFile[i++].ServerName, adminIndexLocation);
		});
		RunPostRestore(null, deferUpgradeActions);
		ResetSystemManagerLocations();
		ActivateSearchTopologyInThirdPartyRestore(searchTopology);
		ULS.SendTraceTag(9246864u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Activated updated search topology '{0}' for search service application '{1}'.", ActiveTopology.TopologyId.ToString(), ((SPPersistedObject)this).DisplayName);
		brStatus = BackupRestoreStatus.RestorePostUpgrade;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(17377490u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting Provisioning of service application {0}.", ((SPPersistedObject)this).DisplayName);
		SearchServiceApplication searchApp = this;
		UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.RestoreCrawlState: call Provision() on restored service application", (SearchServiceApplicationUpdateDelegate)((SPPersistedObject)searchApp).Provision, (SearchServiceApplicationUpdateDelegate)delegate
		{
			SPPersistedObject val = (SPPersistedObject)(object)searchApp;
			SearchServiceApplication searchServiceApplication = val.Clone() as SearchServiceApplication;
			((SPPersistedObject)searchServiceApplication).Provision();
		}, 3);
		ULS.SendTraceTag(9246866u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::RestoreCrawlState completed");
	}

	internal static SPVssComponentDefinition CreateVSSComponentForDB(string logicalPath, string description, SPDatabase db)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		Guid guid = new Guid("f8544ac1-0611-4fa5-b04b-f7ee00b03277");
		Guid guid2 = new Guid("a65faa63-5ea8-4ebc-9dbd-a0c4db26912a");
		string name = ((SPPersistedObject)db).Name;
		string text = db.Server.Address;
		string text2 = db.ServiceInstance.NormalizedDataSource;
		bool flag = false;
		try
		{
			Version version = new Version("9.00.000");
			SqlSession session = SqlSession.GetSession(db.DatabaseConnectionString);
			SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('ServerName')");
			using SqlDataReader sqlDataReader = session.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				Version version2 = new Version(sqlDataReader.GetString(0));
				flag = version2 >= version;
				text2 = sqlDataReader.GetString(1);
			}
		}
		catch (SqlException)
		{
		}
		try
		{
			ManagementScope scope = new ManagementScope("\\\\" + Environment.MachineName + "\\root\\Microsoft\\SqlServer\\ComputerManagement");
			ManagementClass managementClass = new ManagementClass(scope, new ManagementPath("SqlServerAlias"), null);
			managementClass.Get();
			foreach (ManagementObject instance in managementClass.GetInstances())
			{
				if (string.Compare((string)instance.GetPropertyValue("AliasName"), text, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					text = (string)instance.GetPropertyValue("ServerName");
					text = text.Split('\\')[0];
					break;
				}
			}
		}
		catch (ManagementException)
		{
		}
		Guid guid3 = (flag ? guid2 : guid);
		return new SPVssComponentDefinition(guid3, text, logicalPath, name, description, text2);
	}

	private bool InitializeIsSupportedTopology(bool isTopologySupported)
	{
		isSupportedTopology = isTopologySupported;
		isSupportedTopologyInitialized = true;
		return isSupportedTopology;
	}

	private void ProcessSqlExceptionDuringRestore(SqlException sqlException, bool standby = false)
	{
		if (sqlException.Number == 3906)
		{
			ULS.SendTraceTag(3547411u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Warning: Search Application {0}: Failed to update read-only SQL database: {1}", ((SPPersistedObject)this).Name, sqlException.Message);
			return;
		}
		if (sqlException.Number == 4060 && standby)
		{
			ULS.SendTraceTag(17319683u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Warning: Search Application {0}: Failed to update offline SQL database: {1}", ((SPPersistedObject)this).Name, sqlException.Message);
			return;
		}
		throw sqlException;
	}

	private void ProcessDatabaseExceptionDuringRestore(DatabaseException dbException)
	{
		if (dbException.SqlErrorNumber == 3906)
		{
			ULS.SendTraceTag(6697936u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Warning: Search Application {0}: Failed to update read-only SQL database: {1}", ((SPPersistedObject)this).Name, dbException.Message);
			return;
		}
		throw dbException;
	}

	internal void UpdateAccessRulesForDatabases()
	{
		ULS.SendTraceTag(7156361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Update permissions for databases", ((SPPersistedObject)this).Name);
		foreach (SearchDatabase allSearchDatabase in AllSearchDatabases)
		{
			if (((SPPersistedObject)allSearchDatabase).Name.StartsWith("SearchCrawl", StringComparison.OrdinalIgnoreCase) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady))
			{
				ULS.SendTraceTag(34461402u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Application {0}: UpdatePermissions is skipped for {1} because CrawlWCSReady flight was turned on for this farm", ((SPPersistedObject)this).Name, ((SPPersistedObject)allSearchDatabase).Name);
				continue;
			}
			ULS.SendTraceTag(7156362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: UpdatePermissions for {1}", ((SPPersistedObject)this).Name, ((SPPersistedObject)allSearchDatabase).Name);
			try
			{
				allSearchDatabase.UpdateAccessRules(this);
			}
			catch (SqlException sqlException)
			{
				if (!SearchAdminUtils.IsSpo() || (!(allSearchDatabase is SearchSettingsDatabase) && !(allSearchDatabase is SearchAnalyticsReportingDatabase)) || IsPaused() != 2048)
				{
					throw;
				}
				ProcessSqlExceptionDuringRestore(sqlException, standby: true);
			}
		}
		ULS.SendTraceTag(7156363u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Update permissions for databases finished", ((SPPersistedObject)this).Name);
	}

	internal void SynchronizeDatabases()
	{
		ULS.SendTraceTag(1684747827u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Databases access rules synchronization", ((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)SearchAdminDatabase != (SPPersistedObject)null)
		{
			SearchAdminDatabase.SynchronizeAccessRules(this);
			if ((SPPersistedObject)(object)SearchSettingsDatabase != (SPPersistedObject)null)
			{
				try
				{
					SearchSettingsDatabase.SynchronizeAccessRules(this);
				}
				catch (SqlException sqlException)
				{
					ProcessSqlExceptionDuringRestore(sqlException);
				}
			}
			foreach (CrawlStore item in (IEnumerable<CrawlStore>)CrawlStores)
			{
				SearchDatabase database = item.Database;
				if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
				{
					try
					{
						database.SynchronizeAccessRules(this);
					}
					catch (SqlException sqlException2)
					{
						ProcessSqlExceptionDuringRestore(sqlException2);
					}
				}
			}
			foreach (AnalyticsReportingStore item2 in (IEnumerable<AnalyticsReportingStore>)AnalyticsReportingStores)
			{
				SearchDatabase database2 = item2.Database;
				if ((SPPersistedObject)(object)database2 != (SPPersistedObject)null)
				{
					try
					{
						database2.SynchronizeAccessRules(this);
					}
					catch (SqlException sqlException3)
					{
						ProcessSqlExceptionDuringRestore(sqlException3);
					}
				}
			}
			foreach (LinksStore item3 in (IEnumerable<LinksStore>)LinksStores)
			{
				SearchDatabase database3 = item3.Database;
				if ((SPPersistedObject)(object)database3 != (SPPersistedObject)null)
				{
					try
					{
						database3.SynchronizeAccessRules(this);
					}
					catch (SqlException sqlException4)
					{
						ProcessSqlExceptionDuringRestore(sqlException4);
					}
				}
			}
		}
		ULS.SendTraceTag(1684747828u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Databases access rules synchronization finished", ((SPPersistedObject)this).Name);
	}

	internal void InitDefaultTopology(SearchServiceInstance instance)
	{
		ULS.SendTraceTag(1684747829u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Application {0}: Creating Default topology", ((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)AdminComponent.DesiredServer == (SPPersistedObject)null)
		{
			AdminComponent.RequestMove(instance, instance.DefaultIndexLocation);
		}
		CrawlComponents.ForceRefresh();
		if (CrawlComponents.Count > 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ActiveCrawlTopologyAlreadyExists));
		}
		CrawlStore crawlStore = null;
		using (IEnumerator<CrawlStore> enumerator = ((IEnumerable<CrawlStore>)CrawlStores).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				CrawlStore current = enumerator.Current;
				crawlStore = current;
			}
		}
		if (crawlStore == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoCrawlStore));
		}
		LinksStore linksStore = null;
		using (IEnumerator<LinksStore> enumerator2 = ((IEnumerable<LinksStore>)LinksStores).GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				LinksStore current2 = enumerator2.Current;
				linksStore = current2;
			}
		}
		if (linksStore == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoLinksStore));
		}
		AnalyticsReportingStore analyticsReportingStore = null;
		using (IEnumerator<AnalyticsReportingStore> enumerator3 = ((IEnumerable<AnalyticsReportingStore>)AnalyticsReportingStores).GetEnumerator())
		{
			if (enumerator3.MoveNext())
			{
				AnalyticsReportingStore current3 = enumerator3.Current;
				analyticsReportingStore = current3;
			}
		}
		if (analyticsReportingStore == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoAnalyticsReportingStore));
		}
		try
		{
			ActivateDefaultSearchTopology(((SPPersistedObject)((SPServiceInstance)instance).Server).Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(594826u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search Application {0}: Failed to activate topology - {1}", ((SPPersistedObject)this).Name, ex);
		}
		SearchTopologyUtils.StartSearchQueryAndSiteSettingsServiceInstance(((SPPersistedObject)((SPServiceInstance)instance).Server).Name);
	}

	private void UpdatePartitionIdManagedProperty(bool enabled)
	{
		Schema schema = new Schema(this);
		ManagedProperty managedProperty = schema.AllManagedProperties["HostingPartition"];
		managedProperty.Retrievable = enabled;
		managedProperty.EnabledForScoping = enabled;
		managedProperty.Update();
	}

	private void LoadPartitionOptionsFromAdminDB()
	{
		Schema schema = new Schema(this);
		ManagedProperty managedProperty = schema.AllManagedProperties["HostingPartition"];
		SPPartitionOptions sPPartitionOptions = (managedProperty.Retrievable ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
		ULS.SendTraceTag(1360665u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LoadPartitionOptionsFromAdminDB, setting the value to {0}", sPPartitionOptions.ToString());
		SPServiceApplicationUtilities.SetPartitionOptions((SPServiceApplication)(object)this, sPPartitionOptions);
		((SPPersistedObject)this).Update();
	}

	private void NotifyUrlZoneMapUpdate(object sender, EventArgs e)
	{
		dirtyConfigProperties.Add(BackupRestoreProperties.UrlZoneOverrideMap);
		ULS.SendTraceTag(9000086u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "UrlZoneMap modified. Marking UrlZoneMap for Update.");
	}

	internal void CreateLinkListForApplication()
	{
		Guid id = ((SPPersistedObject)this).Id;
		string name = ((SPPersistedObject)this).Name;
		string text = id.ToString();
		text = "SSA" + text.Replace("-", "").Replace("{", "").Replace("}", "");
		ULS.SendTraceTag(1714841463u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CreateLinkListForApplication:Creating Link List for SSA {1} - key:{0}.", text, name);
		try
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1714841464u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Administration web application doesn't exist.");
				return;
			}
			SPSite val = ((SPWebApplication)local).Sites["/"];
			try
			{
				if (val == null)
				{
					ULS.SendTraceTag(1714841465u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The central admin site does not exist.");
					return;
				}
				SPWeb rootWeb = val.RootWeb;
				if (rootWeb == null)
				{
					ULS.SendTraceTag(1731295545u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The central admin web does not exist.");
					return;
				}
				SPList val2 = null;
				if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(text))
				{
					ULS.SendTraceTag(1731295585u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ProvisionLinksForYouList: found Links list for this Search Service Application by key.");
					string g = ((StringDictionary)(object)rootWeb.Properties)["SSA"];
					try
					{
						Guid guid = new Guid(g);
						val2 = rootWeb.Lists[guid];
						ULS.SendTraceTag(1731295586u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ProvisionLinksForYouList: get Links list for this Search Service Application by key.");
					}
					catch (SPException)
					{
					}
					catch (ArgumentException)
					{
					}
					catch (FormatException)
					{
					}
					catch (OverflowException)
					{
					}
				}
				if (val2 == null)
				{
					ULS.SendTraceTag(1731295587u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CreateLinkListForApplication: create new Links list for Search Service Application - {0}. ", "SSA");
					Guid guid2 = rootWeb.Lists.Add(text, StringResourceManager.GetString(LocStringId.S2Admin_LinksForYouListDescription), (SPListTemplateType)103);
					val2 = rootWeb.Lists[guid2];
					if (val2 == null)
					{
						ULS.SendTraceTag(1731295588u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CreateLinkListForApplication: Links list for Search Service Application doesn't exist - {0}.", "SSA");
					}
					else
					{
						ULS.SendTraceTag(1731295589u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CreateLinkListForApplication: verified Links list for Search Service Application exist- {0}", "SSA");
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1731295590u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication.CreateLinkListForApplication - can't access the central admin site: {0}", ex5);
		}
	}

	internal void ShortcutsSites(out string searchCenterUrl, out string centralAdminUrl)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		centralAdminUrl = string.Empty;
		searchCenterUrl = string.Empty;
		if (!SearchAdminUtils.IsMSSSKU() && !SearchAdminUtils.IsMSSExpressSKU())
		{
			return;
		}
		try
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1731295591u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Administration web application doesn't exist.");
			}
			else
			{
				SPSite val = ((SPWebApplication)local).Sites["/"];
				try
				{
					if (val == null)
					{
						ULS.SendTraceTag(1731295592u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The central admin site does not exist.");
					}
					else if (val.RootWeb != null)
					{
						centralAdminUrl = val.RootWeb.Url;
					}
					else
					{
						ULS.SendTraceTag(1731295593u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The central admin site RootWeb does not exist.");
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731295594u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication.ShortcutsSites - can't access the central admin site", ex);
		}
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)
		{
			foreach (SPSite item2 in (SPBaseCollection)item.Sites)
			{
				SPSite val2 = item2;
				if (!val2.RootWeb.WebTemplate.Equals("SRCHCEN", StringComparison.OrdinalIgnoreCase) && !val2.RootWeb.WebTemplate.Equals("SRCHCENTERLITE", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				SPServiceContext context = SPServiceContext.GetContext(val2);
				if (context != (SPServiceContext)null)
				{
					SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
					if ((SPPersistedObject)(object)defaultProxy != (SPPersistedObject)null)
					{
						SearchServiceApplicationProxy searchServiceApplicationProxy = defaultProxy as SearchServiceApplicationProxy;
						if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
						{
							if (((SPServiceApplication)this).IsConnected((SPServiceApplicationProxy)(object)searchServiceApplicationProxy))
							{
								searchCenterUrl = val2.RootWeb.Url;
								return;
							}
						}
						else
						{
							ULS.SendTraceTag(1731295595u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Incorrect type of proxy.", val2.RootWeb.Url);
						}
					}
					else
					{
						ULS.SendTraceTag(1731295596u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Can't get default proxy for site {0}.", val2.RootWeb.Url);
					}
				}
				else
				{
					ULS.SendTraceTag(1731295597u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Can't get setrvice context for site {0}.", val2.RootWeb.Url);
				}
			}
		}
	}

	private void SynchronizeDefaultContentSources()
	{
		ULS.SendTraceTag(1701209652u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "search application {0}: synchronizing default content sources", ((SPPersistedObject)this).Name);
		if (NeedsReset)
		{
			Reset(disableAlerts: true);
		}
		SearchServiceInstance local = SearchServiceInstance.Local;
		GathererApplication gathererApplication = new OSSIndexGathererApplication(local, this, AdminComponent.IndexLocation, CloudIndex);
		gathererApplication.PrimaryGathererProject.ProvisionContentSources();
		if (NeedsResume)
		{
			SearchApi.SetRequestToResumeSearchApplication(2, canWait: true);
			NeedsResume = false;
			((SPPersistedObject)this).Update();
		}
		UrlFixup.FixUp(((SPPersistedObject)this).Farm, this);
	}

	private void SetBackupCleanupStatus(BackupCleanupStatus status)
	{
		//IL_00c5: Expected O, but got Unknown
		ULS.SendTraceTag(2209418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Updating 'backupCleanupStatus' (Current - '{0}', New - '{1}') for '{2}'", backupCleanupStatus, status, ((SPPersistedObject)this).Name);
		int num = 4;
		while (true)
		{
			try
			{
				if (num == 4)
				{
					backupCleanupStatus = status;
					((SPPersistedObject)this).Update();
					break;
				}
				SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
				ULS.SendTraceTag(2209419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Retry (attempt - {0}) updating 'backupCleanupStatus' (Current - '{1}', New - '{2}') for '{3}'.", (4 - num).ToString(), searchServiceApplication.backupCleanupStatus, status, ((SPPersistedObject)this).Name);
				searchServiceApplication.backupCleanupStatus = status;
				((SPPersistedObject)searchServiceApplication).Update();
				break;
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				SPUpdatedConcurrencyException ex2 = ex;
				ULS.SendTraceTag(2209420u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to update 'backupCleanupStatus' for '{0}'. {1}", ((SPPersistedObject)this).Name, ((object)ex2).ToString());
				num--;
				if (num == 0)
				{
					ULS.SendTraceTag(2209421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Maximum retry count exceeded. Throw SPUpdatedConcurrencyException.");
					throw;
				}
			}
		}
	}

	private void BackupCleanupRequestToResumeIndexController(SearchAdminUtils.SearchApplicationPauseLevel level)
	{
		if (IsIndexControllerPaused(level, 2))
		{
			ULS.SendTraceTag(2209422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Index controller for '{0}' has been paused (Level = {1}, Reason = {2}).", ((SPPersistedObject)this).Name, level, 2);
			for (int num = 5; num > 0; num--)
			{
				if (SetRequestToResumeIndexController(level, 2))
				{
					ULS.SendTraceTag(2209423u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Completed index controller resume request (Level = {0}, Reason = {1}) for '{2}'.", level, 2, ((SPPersistedObject)this).Name);
					BackupCleanupStatus backupCleanupStatus = ((level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS) ? BackupCleanupStatus.IndexControllerCrawlsResumeRequested : BackupCleanupStatus.IndexControllerMasterMergeResumeRequested);
					SetBackupCleanupStatus(backupCleanupStatus);
					break;
				}
				Thread.Sleep(1000);
			}
		}
		else
		{
			ULS.SendTraceTag(2209424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Index controller for '{0}' is still resuming or already resumed.(Level = {1}, Reason = {2}).", ((SPPersistedObject)this).Name, level, 2);
			BackupCleanupStatus backupCleanupStatus2 = ((level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS) ? BackupCleanupStatus.IndexControllerCrawlsResumeRequested : BackupCleanupStatus.IndexControllerMasterMergeResumeRequested);
			SetBackupCleanupStatus(backupCleanupStatus2);
		}
	}

	private void BackupCleanupRequestToResumeCrawls()
	{
		if ((IsPaused() & 2) != 0)
		{
			ULS.SendTraceTag(2209425u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : '{0}' is paused (Level = {1}, Reason = {2}).", ((SPPersistedObject)this).Name, SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 2);
			for (int num = 5; num > 0; num--)
			{
				if (SearchApi.SetRequestToResumeSearchApplication(2, canWait: false))
				{
					ULS.SendTraceTag(2209426u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Completed crawler resume request (Level = {0}, Reason = {1}) for '{2}'.", SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 2, ((SPPersistedObject)this).Name);
					SetBackupCleanupStatus(BackupCleanupStatus.CrawlsAndFeedingResumeRequested);
					break;
				}
				Thread.Sleep(1000);
			}
		}
		else
		{
			ULS.SendTraceTag(2209427u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : '{0}' is still resuming or already resumed (Level = {1}, Reason = {2}).", ((SPPersistedObject)this).Name, SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 2);
			SetBackupCleanupStatus(BackupCleanupStatus.CrawlsAndFeedingResumeRequested);
		}
	}

	private void ResumeManagementAgentInBackupCleanup()
	{
		SearchAdminUtils.SearchApplicationPauseReason searchApplicationPauseReason = SearchAdminUtils.SearchApplicationPauseReason.SAPR_BACKUP_RESTORE;
		if (IsPaused() != (int)searchApplicationPauseReason)
		{
			SetBackupCleanupStatus(BackupCleanupStatus.ManagementAgentsResumed);
			return;
		}
		List<string> list = new List<string>();
		list.Add("AnalysisEngineComponent");
		list.Add("ContentTransformation/ContentEngine");
		list.Add("InteractionEngine");
		List<string> list2 = list;
		bool flag = true;
		foreach (string item in list2)
		{
			ULS.SendTraceTag(2209428u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Resuming management agent '{0}' for '{1}'.", item, ((SPPersistedObject)this).Name);
			flag = PauseResumeManagementAgent(item, searchApplicationPauseReason, pause: false) && flag;
			ULS.SendTraceTag(2209429u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Resumed management agent '{0}' for '{1}'.", item, ((SPPersistedObject)this).Name);
		}
		if (flag)
		{
			SetBackupCleanupStatus(BackupCleanupStatus.ManagementAgentsResumed);
		}
	}

	private void UpdateBackupCleanupStatusIfIndexControllerResumed(SearchAdminUtils.SearchApplicationPauseLevel level)
	{
		if (IsIndexControllerResumed(level, 2))
		{
			ULS.SendTraceTag(2209432u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Index controller for '{2}' is resumed (Level = {0}, Reason = {1}).", level, 2, ((SPPersistedObject)this).Name);
			BackupCleanupStatus backupCleanupStatus = ((level == SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS) ? BackupCleanupStatus.IndexControllerCrawlsResumed : BackupCleanupStatus.IndexControllerMasterMergeResumed);
			SetBackupCleanupStatus(backupCleanupStatus);
		}
		else
		{
			ULS.SendTraceTag(2209433u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Waiting until index controller for '{2}' completes resuming (Level = {0}, Reason = {1}).", level, 2, ((SPPersistedObject)this).Name);
		}
	}

	private void UpdateBackupCleanupStatusIfSSAResumedCrawls()
	{
		if (searchApi.IsSearchApplicationResumed(2))
		{
			ULS.SendTraceTag(2209434u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : '{0}' is resumed (Level = {1}, Reason = {2}).", ((SPPersistedObject)this).Name, SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 2);
			SetBackupCleanupStatus(BackupCleanupStatus.CrawlsAndFeedingResumed);
		}
		else
		{
			ULS.SendTraceTag(2209435u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Waiting until '{0}' completes resuming (Level = {1}, Reason = {2}).", ((SPPersistedObject)this).Name, SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, 2);
		}
	}

	private void RunBackupCleanupTask()
	{
		ULS.SendTraceTag(2209436u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Running cleanup task for '{0}'.", ((SPPersistedObject)this).Name);
		ULS.SendTraceTag(2209437u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Current status '{0}'.", backupCleanupStatus.ToString());
		if ((IsPaused() & 2) != 0)
		{
			if (backupCleanupStatus == BackupCleanupStatus.None)
			{
				BackupCleanupRequestToResumeIndexController(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS);
			}
			if (backupCleanupStatus == BackupCleanupStatus.IndexControllerCrawlsResumeRequested)
			{
				UpdateBackupCleanupStatusIfIndexControllerResumed(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS);
			}
			if (backupCleanupStatus == BackupCleanupStatus.IndexControllerCrawlsResumed)
			{
				ResumeManagementAgentInBackupCleanup();
			}
			if (backupCleanupStatus == BackupCleanupStatus.ManagementAgentsResumed)
			{
				BackupCleanupRequestToResumeCrawls();
			}
			return;
		}
		if (backupCleanupStatus != BackupCleanupStatus.IndexControllerMasterMergeResumeRequested && backupCleanupStatus != BackupCleanupStatus.IndexControllerMasterMergeResumed && backupCleanupStatus != BackupCleanupStatus.CrawlsAndFeedingResumed)
		{
			UpdateBackupCleanupStatusIfSSAResumedCrawls();
		}
		if (backupCleanupStatus == BackupCleanupStatus.CrawlsAndFeedingResumed)
		{
			BackupCleanupRequestToResumeIndexController(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE);
		}
		if (backupCleanupStatus == BackupCleanupStatus.IndexControllerMasterMergeResumeRequested)
		{
			UpdateBackupCleanupStatusIfIndexControllerResumed(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_MASTER_MERGE);
		}
		if (backupCleanupStatus == BackupCleanupStatus.IndexControllerMasterMergeResumed)
		{
			ResetBackupRestoreStates(BackupRestoreStatus.None, SearchApplicationState.Backup);
			SetBackupCleanupStatus(BackupCleanupStatus.None);
			ULS.SendTraceTag(2209438u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Backup Cleanup Task : Completed cleanup task for '{0}'.", ((SPPersistedObject)this).Name);
		}
	}

	private static void LogCorrelationId()
	{
		Guid guid = ULS.CorrelationGet();
		ULS.SendTraceTag(1718378803u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::Execute--Correlation Id: {0}", guid.ToString());
	}

	internal Guid GetPartitionId(Guid rawPartitionId)
	{
		return SPServiceApplicationUtilities.ResolvePartitionId((SPServiceApplication)(object)this, rawPartitionId);
	}

	private void LoadConfigSettingsFromAdminDB()
	{
		if (IsAdminDBOnline)
		{
			SearchAdminUtils.TryGetBoolProperty(this, "alertsEnabled", ref alertsEnabled);
			SearchAdminUtils.TryGetIntegerProperty(this, "alertNotificationQuota", ref alertNotificationQuota);
			SearchAdminUtils.TryGetStringProperty(this, "alertNotificationFormat", ref alertNotificationFormat);
			SearchAdminUtils.TryGetIntegerProperty(this, "alertNotificationFormatVersion", ref alertNotificationFormatVersion);
			SearchAdminUtils.TryGetStringProperty(this, "indexLocation", ref indexLocation);
			SearchAdminUtils.TryGetBoolProperty(this, "hitHighLightingEnabled", ref hitHighLightingEnabled);
			SearchAdminUtils.TryGetBoolProperty(this, "querySuggestionsEnabled", ref querySuggestionsEnabled);
			SearchAdminUtils.TryGetBoolProperty(this, "personalQuerySuggestionsEnabled", ref personalQuerySuggestionsEnabled);
			SearchAdminUtils.TryGetStringProperty(this, "searchCenterUrl", ref searchCenterUrl);
			SearchAdminUtils.TryGetStringProperty(this, "sharedSearchBoxSettings", ref searchCenterUrl);
			SearchAdminUtils.TryGetIntegerProperty(this, "headQueryFrequencyThreshold", ref headQueryFrequencyThreshold);
			SearchAdminUtils.TryGetBoolProperty(this, "verboseQueryMonitoring", ref verboseQueryMonitoring);
			SearchAdminUtils.TryGetIntegerProperty(this, "minutesBeforeAbandoningQueryComponent", ref minutesBeforeAbandoningQueryComponent);
			SearchAdminUtils.TryGetIntegerProperty(this, "minimumReadyQueryComponentsPerPartition", ref minimumReadyQueryComponentsPerPartition);
			SearchAdminUtils.TryGetIntegerPropertyList(this, "qp_PluggableSecurityTrimmerIds", ref qp_PluggableSecurityTrimmerIds);
			SearchAdminUtils.TryGetStringPropertyList(this, "qp_PluggableSecurityTrimmerTypeNames", ref qp_PluggableSecurityTrimmerTypeNames);
			SearchAdminUtils.TryGetStringPropertyList(this, "qp_PluggableSecurityTrimmerProperties", ref qp_PluggableSecurityTrimmerProperties);
			SearchAdminUtils.TryGetBoolPropertyList(this, "qp_PluggableSecurityTrimmerIsPrePhase", ref qp_PluggableSecurityTrimmerIsPrePhase);
			SearchAdminUtils.TryGetStringProperty(this, "nextDatabaseCleanup", ref nextDatabaseCleanup);
			SearchAdminUtils.TryGetBoolProperty(this, "diacriticSensitive", ref diacriticSensitive);
			SearchAdminUtils.TryGetStringPropertyList(this, "automaticallyCreatedStartAddresses", ref automaticallyCreatedStartAddresses);
			SearchAdminUtils.TryGetStringPropertyList(this, "queryAccessList", ref queryAccessList);
			SearchAdminUtils.TryGetGuidPropertyList(this, "farmIdsForAlerts", ref farmIdsForAlerts);
			SearchAdminUtils.TryGetBoolProperty(this, "nameNormalizationEnabled", ref nameNormalizationEnabled);
			SearchAdminUtils.TryGetIntegerProperty(this, "nameNormalizationPreferredNamePID", ref nameNormalizationPreferredNamePID);
			int intVal = 0;
			if (SearchAdminUtils.TryGetIntegerProperty(this, "defaultSearchProvider", ref intVal))
			{
				defaultSearchProvider = (Microsoft.Office.Server.Search.Query.SearchProvider)intVal;
			}
			List<byte> byteList = new List<byte>();
			SearchAdminUtils.TryGetBytePropertyList(this, "tripleDESKey", ref byteList);
			if (byteList.Count != 0)
			{
				tripleDESKey = byteList.ToArray();
			}
			else
			{
				tripleDESKey = null;
			}
			SearchAdminUtils.TryGetBoolProperty(this, "latencyBasedQueryThrottling", ref latencyBasedQueryThrottling);
			SearchAdminUtils.TryGetBoolProperty(this, "cpuBasedQueryThrottling", ref latencyBasedQueryThrottling);
			SearchAdminUtils.TryGetBoolProperty(this, "loadBasedQueryThrottling", ref latencyBasedQueryThrottling);
			SearchAdminUtils.TryGetBoolProperty(this, "useSimpleSchemaUI", ref useSimpleSchemaUI);
			SearchAdminUtils.TryGetIntegerProperty(this, "DefaultQueryTimeout", ref defaultQueryTimeout);
			SearchAdminUtils.TryGetIntegerProperty(this, "MaxQueryTimeout", ref maxQueryTimeout);
			SearchAdminUtils.TryGetIntegerProperty(this, "MinimumPartialQueryTimeout", ref minimumPartialQueryTimeout);
			SearchAdminUtils.TryGetIntegerProperty(this, "MaxKeywordQueryTextLength", ref maxKeywordQueryTextLength);
			SearchAdminUtils.TryGetIntegerProperty(this, "DiscoveryMaxKeywordQueryTextLength", ref discoveryMaxKeywordQueryTextLength);
			SearchAdminUtils.TryGetIntegerProperty(this, "DiscoveryMaxRowLimit", ref discoveryMaxRowLimit);
			SearchAdminUtils.TryGetIntegerProperty(this, "SPHomeMaxQueryTextLength", ref spHomeMaxQueryTextLength);
			SearchAdminUtils.TryGetIntegerProperty(this, "MaxRowLimit", ref maxRowLimit);
			SearchAdminUtils.TryGetIntegerProperty(this, "MaxRankingModels", ref maxRankingModels);
			SearchAdminUtils.TryGetSPEncryptedStringProperty(this, "aesEncryptionKey", ref aesEncryptionKey);
			SearchAdminUtils.TryGetBoolProperty(this, "AllowQueryDebugMode", ref allowQueryDebugMode);
			SearchAdminUtils.TryGetBoolProperty(this, "AllowPartialResults", ref allowPartialResults);
			SearchAdminUtils.TryGetBoolProperty(this, "ResetSynonymWeightToOne", ref resetSynonymWeightToOne);
			SearchAdminUtils.TryGetBoolProperty(this, "SearchSettingsDebugLogging", ref searchSettingsDebugLogging);
			SearchAdminUtils.TryGetDictionaryProperty(this, "UrlZoneOverrideMap", ref urlZoneOverrideMap);
			SearchAdminUtils.TryGetBoolProperty(this, "DisablePreviewMetadataSubmission", ref disablePreviewMetadataSubmission);
			SearchAdminUtils.TryGetBoolProperty(this, "cloudIndex", ref cloudIndex);
			SearchAdminUtils.TryGetBoolProperty(this, "SharedServiceMonitoringEnabled", ref sharedServiceMonitoringEnabled);
			SearchAdminUtils.TryGetIntegerProperty(this, "SharedServiceMonitoringInterval", ref sharedServiceMonitoringInterval);
			SearchAdminUtils.TryGetStringProperty(this, "SharedServiceMonitoringSpecification", ref sharedServiceMonitoringSpecification);
			SearchAdminUtils.TryGetGuidProperty(this, "SharedServiceMonitoringTenant", ref sharedServiceMonitoringTenant);
			SearchAdminUtils.TryGetIntegerProperty(this, "ClaimMappingTenantCacheLifetime", ref claimMappingTenantCacheLifetime);
			SearchAdminUtils.TryGetIntegerProperty(this, "ClaimMappingTenantCacheSize", ref claimMappingTenantCacheSize);
			SearchAdminUtils.TryGetIntegerProperty(this, "ClaimMappingClaimCacheLifetime", ref claimMappingClaimCacheLifetime);
			SearchAdminUtils.TryGetIntegerProperty(this, "ClaimMappingClaimCacheMaxSize", ref claimMappingClaimCacheMaxSize);
			SearchAdminUtils.TryGetIntegerProperty(this, "ClaimMappingClaimCacheSizeRatio", ref claimMappingClaimCacheSizeRatio);
			SearchAdminUtils.TryGetIntegerProperty(this, "IndexedSchemaQueryTimeout", ref indexedSchemaQueryTimeout);
			SearchAdminUtils.TryGetIntegerProperty(this, "HybridTenantMinQuota", ref hybridTenantMinQuota);
			SearchAdminUtils.TryGetIntegerProperty(this, "HybridTenantMaxQuota", ref hybridTenantMaxQuota);
			SearchAdminUtils.TryGetIntegerProperty(this, "HybridTenantQuotaBufferPercent", ref hybridTenantQuotaBufferPercent);
			SearchAdminUtils.TryGetStringProperty(this, "AadCredentialThumbprint", ref aadCredentialThumbprint);
			SearchAdminUtils.TryGetStringProperty(this, "SearchClientId", ref searchClientId);
			SearchAdminUtils.TryGetStringProperty(this, "cp_ContentProcessingEnrichmentServiceEndpoint", ref cp_ContentProcessingEnrichmentServiceEndpoint);
			SearchAdminUtils.TryGetStringProperty(this, "cp_ContentProcessingEnrichmentServiceTrigger", ref cp_ContentProcessingEnrichmentServiceTrigger);
			SearchAdminUtils.TryGetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceTimeout", ref cp_ContentProcessingEnrichmentServiceTimeout);
			SearchAdminUtils.TryGetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceMaxFieldSize", ref cp_ContentProcessingEnrichmentServiceMaxFieldSize);
			SearchAdminUtils.TryGetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceMaxRecordSize", ref cp_ContentProcessingEnrichmentServiceMaxRecordSize);
			SearchAdminUtils.TryGetStringPropertyList(this, "cp_ContentProcessingEnrichmentServiceHiddenFields", ref cp_ContentProcessingEnrichmentServiceHiddenFields);
			SearchAdminUtils.TryGetStringPropertyList(this, "cp_ContentProcessingEnrichmentServiceReadOnlyFields", ref cp_ContentProcessingEnrichmentServiceReadOnlyFields);
			SearchAdminUtils.TryGetStringPropertyList(this, "cp_ContentProcessingEnrichmentServiceInputFields", ref cp_ContentProcessingEnrichmentServiceInputFields);
			SearchAdminUtils.TryGetStringPropertyList(this, "cp_ContentProcessingEnrichmentServiceOutputFields", ref cp_ContentProcessingEnrichmentServiceOutputFields);
			int intVal2 = 0;
			SearchAdminUtils.TryGetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceFailureMode", ref intVal2);
			cp_ContentProcessingEnrichmentServiceFailureMode = (FailureMode)intVal2;
			SearchAdminUtils.TryGetBoolProperty(this, "cp_ContentProcessingEnrichmentServiceDebugMode", ref cp_ContentProcessingEnrichmentServiceDebugMode);
			SearchAdminUtils.TryGetBoolProperty(this, "cp_ContentProcessingEnrichmentServiceSendRawData", ref cp_ContentProcessingEnrichmentServiceSendRawData);
			SearchAdminUtils.TryGetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceMaxRawDataSize", ref cp_ContentProcessingEnrichmentServiceMaxRawDataSize);
			LoadComplianceConfigSettingsFromAdminDB();
			((SPIisWebServiceApplication)this).Update();
		}
	}

	internal void StoreConfigurationSettingsInAdminDB(bool checkPerPropertyFlag)
	{
		if (IsAdminDBOnline)
		{
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AlertsEnabled))
			{
				SearchAdminUtils.SetBoolProperty(this, "alertsEnabled", alertsEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AlertsEnabled);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AlertNotificationQuota))
			{
				SearchAdminUtils.SetIntegerProperty(this, "alertNotificationQuota", alertNotificationQuota);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AlertNotificationQuota);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AlertNotificationFormat))
			{
				SearchAdminUtils.SetStringProperty(this, "alertNotificationFormat", alertNotificationFormat);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AlertNotificationFormat);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AlertNotificationFormatVersion))
			{
				SearchAdminUtils.SetIntegerProperty(this, "alertNotificationFormatVersion", alertNotificationFormatVersion);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AlertNotificationFormatVersion);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.IndexLocation))
			{
				SearchAdminUtils.SetStringProperty(this, "indexLocation", indexLocation);
				dirtyConfigProperties.Remove(BackupRestoreProperties.IndexLocation);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.EnableHitHighlighting))
			{
				SearchAdminUtils.SetBoolProperty(this, "hitHighLightingEnabled", hitHighLightingEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.EnableHitHighlighting);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.QuerySuggestionsEnabled))
			{
				SearchAdminUtils.SetBoolProperty(this, "querySuggestionsEnabled", querySuggestionsEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.QuerySuggestionsEnabled);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.PersonalQuerySuggestionsEnabled))
			{
				SearchAdminUtils.SetBoolProperty(this, "personalQuerySuggestionsEnabled", personalQuerySuggestionsEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.PersonalQuerySuggestionsEnabled);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SearchCenterUrl))
			{
				SearchAdminUtils.SetStringProperty(this, "searchCenterUrl", searchCenterUrl);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SearchCenterUrl);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SharedSearchBoxSettings))
			{
				SearchAdminUtils.SetStringProperty(this, "sharedSearchBoxSettings", sharedSearchBoxSettings);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SharedSearchBoxSettings);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.HeadQueryFrequencyThreshold))
			{
				SearchAdminUtils.SetIntegerProperty(this, "headQueryFrequencyThreshold", headQueryFrequencyThreshold);
				dirtyConfigProperties.Remove(BackupRestoreProperties.HeadQueryFrequencyThreshold);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.VerboseQueryMonitoring))
			{
				SearchAdminUtils.SetBoolProperty(this, "verboseQueryMonitoring", verboseQueryMonitoring);
				dirtyConfigProperties.Remove(BackupRestoreProperties.VerboseQueryMonitoring);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MinutesBeforeAbandoningQueryComponent))
			{
				SearchAdminUtils.SetIntegerProperty(this, "minutesBeforeAbandoningQueryComponent", minutesBeforeAbandoningQueryComponent);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MinutesBeforeAbandoningQueryComponent);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MinutesBeforeAbandoningQueryComponent))
			{
				SearchAdminUtils.SetIntegerProperty(this, "minimumReadyQueryComponentsPerPartition", minimumReadyQueryComponentsPerPartition);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MinutesBeforeAbandoningQueryComponent);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.NextDatabaseCleanup))
			{
				SearchAdminUtils.SetStringProperty(this, "nextDatabaseCleanup", nextDatabaseCleanup);
				dirtyConfigProperties.Remove(BackupRestoreProperties.NextDatabaseCleanup);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.DiacriticSensitive))
			{
				SearchAdminUtils.SetBoolProperty(this, "diacriticSensitive", diacriticSensitive);
				dirtyConfigProperties.Remove(BackupRestoreProperties.DiacriticSensitive);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(qp_PluggableSecurityTrimmerIds, shadow_qp_PluggableSecurityTrimmerIds))
			{
				SearchAdminUtils.SetPropertyList(this, "qp_PluggableSecurityTrimmerIds", qp_PluggableSecurityTrimmerIds);
				CopyList(qp_PluggableSecurityTrimmerIds, ref shadow_qp_PluggableSecurityTrimmerIds);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(qp_PluggableSecurityTrimmerTypeNames, shadow_qp_PluggableSecurityTrimmerTypeNames))
			{
				SearchAdminUtils.SetPropertyList(this, "qp_PluggableSecurityTrimmerTypeNames", qp_PluggableSecurityTrimmerTypeNames);
				CopyList(qp_PluggableSecurityTrimmerTypeNames, ref shadow_qp_PluggableSecurityTrimmerTypeNames);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(qp_PluggableSecurityTrimmerProperties, shadow_qp_PluggableSecurityTrimmerProperties))
			{
				SearchAdminUtils.SetPropertyList(this, "qp_PluggableSecurityTrimmerProperties", qp_PluggableSecurityTrimmerProperties);
				CopyList(qp_PluggableSecurityTrimmerProperties, ref shadow_qp_PluggableSecurityTrimmerProperties);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(qp_PluggableSecurityTrimmerIsPrePhase, shadow_qp_PluggableSecurityTrimmerIsPrePhase))
			{
				SearchAdminUtils.SetPropertyList(this, "qp_PluggableSecurityTrimmerIsPrePhase", qp_PluggableSecurityTrimmerIsPrePhase);
				CopyList(qp_PluggableSecurityTrimmerIsPrePhase, ref shadow_qp_PluggableSecurityTrimmerIsPrePhase);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(automaticallyCreatedStartAddresses, shadow_AutomaticallyCreatedStartAddresses))
			{
				SearchAdminUtils.SetPropertyList(this, "automaticallyCreatedStartAddresses", automaticallyCreatedStartAddresses);
				CopyList(automaticallyCreatedStartAddresses, ref shadow_AutomaticallyCreatedStartAddresses);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(queryAccessList, shadow_QueryAccessList))
			{
				SearchAdminUtils.SetPropertyList(this, "queryAccessList", queryAccessList);
				CopyList(queryAccessList, ref shadow_QueryAccessList);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.TripleDESKey))
			{
				SearchAdminUtils.SetPropertyArray(this, "tripleDESKey", TripleDESKey);
				dirtyConfigProperties.Remove(BackupRestoreProperties.TripleDESKey);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AesEncryptionKey))
			{
				byte[] aESEncryptionKeyByteArray = GetAESEncryptionKeyByteArray(aesEncryptionKey);
				SearchAdminUtils.SetPropertyArray(this, "aesEncryptionKey", aESEncryptionKeyByteArray);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AesEncryptionKey);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.DefaultSearchProvider))
			{
				SearchAdminUtils.SetIntegerProperty(this, "defaultSearchProvider", (int)defaultSearchProvider);
				dirtyConfigProperties.Remove(BackupRestoreProperties.DefaultSearchProvider);
			}
			if (!checkPerPropertyFlag || !SequentiallyCompareList(farmIdsForAlerts, shadow_FarmIdsForAlerts))
			{
				SearchAdminUtils.SetPropertyList(this, "farmIdsForAlerts", farmIdsForAlerts);
				CopyList(farmIdsForAlerts, ref shadow_FarmIdsForAlerts);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.NameNormalizationEnabled))
			{
				SearchAdminUtils.SetBoolProperty(this, "nameNormalizationEnabled", nameNormalizationEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.NameNormalizationEnabled);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.NameNormalizationPreferredNamePID))
			{
				SearchAdminUtils.SetIntegerProperty(this, "nameNormalizationPreferredNamePID", nameNormalizationPreferredNamePID);
				dirtyConfigProperties.Remove(BackupRestoreProperties.NameNormalizationPreferredNamePID);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.LatencyBasedQueryThrottling))
			{
				SearchAdminUtils.SetBoolProperty(this, "latencyBasedQueryThrottling", latencyBasedQueryThrottling);
				dirtyConfigProperties.Remove(BackupRestoreProperties.LatencyBasedQueryThrottling);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.CpuBasedQueryThrottling))
			{
				SearchAdminUtils.SetBoolProperty(this, "cpuBasedQueryThrottling", cpuBasedQueryThrottling);
				dirtyConfigProperties.Remove(BackupRestoreProperties.LatencyBasedQueryThrottling);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.LoadBasedQueryThrottling))
			{
				SearchAdminUtils.SetBoolProperty(this, "loadBasedQueryThrottling", loadBasedQueryThrottling);
				dirtyConfigProperties.Remove(BackupRestoreProperties.LoadBasedQueryThrottling);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.CloudIndex))
			{
				SearchAdminUtils.SetBoolProperty(this, "cloudIndex", cloudIndex);
				dirtyConfigProperties.Remove(BackupRestoreProperties.CloudIndex);
			}
			if ((!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.QscProperties)) && SaveQscProperties())
			{
				dirtyConfigProperties.Remove(BackupRestoreProperties.QscProperties);
			}
			if ((!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.LingComponentsStatusProperties)) && SaveLingComponentsStatusProperties())
			{
				dirtyConfigProperties.Remove(BackupRestoreProperties.LingComponentsStatusProperties);
			}
			if ((!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.RecommendationsProperties)) && SaveRecommendationsProperties())
			{
				dirtyConfigProperties.Remove(BackupRestoreProperties.RecommendationsProperties);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.UseSimpleSchemaUI))
			{
				SearchAdminUtils.SetBoolProperty(this, "useSimpleSchemaUI", useSimpleSchemaUI);
				dirtyConfigProperties.Remove(BackupRestoreProperties.UseSimpleSchemaUI);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.DefaultQueryTimeout))
			{
				SearchAdminUtils.SetIntegerProperty(this, "DefaultQueryTimeout", defaultQueryTimeout);
				dirtyConfigProperties.Remove(BackupRestoreProperties.DefaultQueryTimeout);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MaxQueryTimeout))
			{
				SearchAdminUtils.SetIntegerProperty(this, "MaxQueryTimeout", maxQueryTimeout);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MaxQueryTimeout);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MinimumPartialQueryTimeout))
			{
				SearchAdminUtils.SetIntegerProperty(this, "MinimumPartialQueryTimeout", minimumPartialQueryTimeout);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MinimumPartialQueryTimeout);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MaxKeywordQueryTextLength))
			{
				SearchAdminUtils.SetIntegerProperty(this, "MaxKeywordQueryTextLength", maxKeywordQueryTextLength);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MaxKeywordQueryTextLength);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.DiscoveryMaxKeywordQueryTextLength))
			{
				SearchAdminUtils.SetIntegerProperty(this, "DiscoveryMaxKeywordQueryTextLength", discoveryMaxKeywordQueryTextLength);
				dirtyConfigProperties.Remove(BackupRestoreProperties.DiscoveryMaxKeywordQueryTextLength);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.DiscoveryMaxRowLimit))
			{
				SearchAdminUtils.SetIntegerProperty(this, "DiscoveryMaxRowLimit", discoveryMaxRowLimit);
				dirtyConfigProperties.Remove(BackupRestoreProperties.DiscoveryMaxRowLimit);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SPHomeMaxQueryTextLength))
			{
				SearchAdminUtils.SetIntegerProperty(this, "SPHomeMaxQueryTextLength", spHomeMaxQueryTextLength);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SPHomeMaxQueryTextLength);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MaxRowLimit))
			{
				SearchAdminUtils.SetIntegerProperty(this, "MaxRowLimit", maxRowLimit);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MaxRowLimit);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.MaxRankingModels))
			{
				SearchAdminUtils.SetIntegerProperty(this, "MaxRankingModels", maxRankingModels);
				dirtyConfigProperties.Remove(BackupRestoreProperties.MaxRankingModels);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AllowQueryDebugMode))
			{
				SearchAdminUtils.SetBoolProperty(this, "AllowQueryDebugMode", allowQueryDebugMode);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AllowQueryDebugMode);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AllowPartialResults))
			{
				SearchAdminUtils.SetBoolProperty(this, "AllowPartialResults", allowPartialResults);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AllowPartialResults);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ResetSynonymWeightToOne))
			{
				SearchAdminUtils.SetBoolProperty(this, "ResetSynonymWeightToOne", resetSynonymWeightToOne);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ResetSynonymWeightToOne);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SearchSettingsDebugLogging))
			{
				SearchAdminUtils.SetBoolProperty(this, "SearchSettingsDebugLogging", searchSettingsDebugLogging);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SearchSettingsDebugLogging);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.DisablePreviewMetadataSubmission))
			{
				SearchAdminUtils.SetBoolProperty(this, "DisablePreviewMetadataSubmission", disablePreviewMetadataSubmission);
				dirtyConfigProperties.Remove(BackupRestoreProperties.DisablePreviewMetadataSubmission);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.UrlZoneOverrideMap))
			{
				SearchAdminUtils.SetDictionaryProperty(this, "UrlZoneOverrideMap", urlZoneOverrideMap);
				dirtyConfigProperties.Remove(BackupRestoreProperties.UrlZoneOverrideMap);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SearchContentServiceEndpoint))
			{
				SearchAdminUtils.SetStringProperty(this, "SearchContentServiceEndpoint", searchContentServiceEndpoint);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SearchContentServiceEndpoint);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SharedServiceMonitoringEnabled))
			{
				SearchAdminUtils.SetBoolProperty(this, "SharedServiceMonitoringEnabled", sharedServiceMonitoringEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SharedServiceMonitoringEnabled);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SharedServiceMonitoringInterval))
			{
				SearchAdminUtils.SetIntegerProperty(this, "SharedServiceMonitoringInterval", sharedServiceMonitoringInterval);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SharedServiceMonitoringInterval);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SharedServiceMonitoringSpecification))
			{
				SearchAdminUtils.SetStringProperty(this, "SharedServiceMonitoringSpecification", sharedServiceMonitoringSpecification);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SharedServiceMonitoringSpecification);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SharedServiceMonitoringTenant))
			{
				SearchAdminUtils.SetGuidProperty(this, "SharedServiceMonitoringTenant", sharedServiceMonitoringTenant);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SharedServiceMonitoringTenant);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.OfficeGraphAzureBrokerEnabled))
			{
				SearchAdminUtils.SetBoolProperty(this, "officeGraphAzureBrokerEnabled", officeGraphAzureBrokerEnabled);
				dirtyConfigProperties.Remove(BackupRestoreProperties.OfficeGraphAzureBrokerEnabled);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ClaimMappingTenantCacheLifetime))
			{
				SearchAdminUtils.SetIntegerProperty(this, "ClaimMappingTenantCacheLifetime", claimMappingTenantCacheLifetime);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ClaimMappingTenantCacheLifetime);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ClaimMappingTenantCacheSize))
			{
				SearchAdminUtils.SetIntegerProperty(this, "ClaimMappingTenantCacheSize", claimMappingTenantCacheSize);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ClaimMappingTenantCacheSize);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ClaimMappingClaimCacheLifetime))
			{
				SearchAdminUtils.SetIntegerProperty(this, "ClaimMappingClaimCacheLifetime", claimMappingClaimCacheLifetime);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ClaimMappingClaimCacheLifetime);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ClaimMappingClaimCacheMaxSize))
			{
				SearchAdminUtils.SetIntegerProperty(this, "ClaimMappingClaimCacheMaxSize", claimMappingClaimCacheMaxSize);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ClaimMappingClaimCacheMaxSize);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ClaimMappingClaimCacheSizeRatio))
			{
				SearchAdminUtils.SetIntegerProperty(this, "ClaimMappingClaimCacheSizeRatio", claimMappingClaimCacheSizeRatio);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ClaimMappingClaimCacheSizeRatio);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.IndexedSchemaQueryTimeout))
			{
				SearchAdminUtils.SetIntegerProperty(this, "IndexedSchemaQueryTimeout", indexedSchemaQueryTimeout);
				dirtyConfigProperties.Remove(BackupRestoreProperties.IndexedSchemaQueryTimeout);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.HybridTenantMinQuota))
			{
				SearchAdminUtils.SetIntegerProperty(this, "HybridTenantMinQuota", hybridTenantMinQuota);
				dirtyConfigProperties.Remove(BackupRestoreProperties.HybridTenantMinQuota);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.HybridTenantMaxQuota))
			{
				SearchAdminUtils.SetIntegerProperty(this, "HybridTenantMaxQuota", hybridTenantMaxQuota);
				dirtyConfigProperties.Remove(BackupRestoreProperties.HybridTenantMaxQuota);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.HybridTenantQuotaBufferPercent))
			{
				SearchAdminUtils.SetIntegerProperty(this, "HybridTenantQuotaBufferPercent", hybridTenantQuotaBufferPercent);
				dirtyConfigProperties.Remove(BackupRestoreProperties.HybridTenantQuotaBufferPercent);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.AadCredentialThumbprint))
			{
				SearchAdminUtils.SetStringProperty(this, "AadCredentialThumbprint", aadCredentialThumbprint);
				dirtyConfigProperties.Remove(BackupRestoreProperties.AadCredentialThumbprint);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.SearchClientId))
			{
				SearchAdminUtils.SetStringProperty(this, "SearchClientId", searchClientId);
				dirtyConfigProperties.Remove(BackupRestoreProperties.SearchClientId);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceEndpoint))
			{
				SearchAdminUtils.SetStringProperty(this, "cp_ContentProcessingEnrichmentServiceEndpoint", cp_ContentProcessingEnrichmentServiceEndpoint);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceEndpoint);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceFailureMode))
			{
				SearchAdminUtils.SetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceFailureMode", (int)cp_ContentProcessingEnrichmentServiceFailureMode);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceFailureMode);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceHiddenFields))
			{
				SearchAdminUtils.SetPropertyList(this, "cp_ContentProcessingEnrichmentServiceHiddenFields", cp_ContentProcessingEnrichmentServiceHiddenFields);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceHiddenFields);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceInputFields))
			{
				SearchAdminUtils.SetPropertyList(this, "cp_ContentProcessingEnrichmentServiceInputFields", cp_ContentProcessingEnrichmentServiceInputFields);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceInputFields);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxFieldSize))
			{
				SearchAdminUtils.SetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceMaxFieldSize", cp_ContentProcessingEnrichmentServiceMaxFieldSize);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxFieldSize);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxRecordSize))
			{
				SearchAdminUtils.SetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceMaxRecordSize", cp_ContentProcessingEnrichmentServiceMaxRecordSize);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxRecordSize);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceOutputFields))
			{
				SearchAdminUtils.SetPropertyList(this, "cp_ContentProcessingEnrichmentServiceOutputFields", cp_ContentProcessingEnrichmentServiceOutputFields);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceOutputFields);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceReadOnlyFields))
			{
				SearchAdminUtils.SetPropertyList(this, "cp_ContentProcessingEnrichmentServiceReadOnlyFields", cp_ContentProcessingEnrichmentServiceReadOnlyFields);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceReadOnlyFields);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceTimeout))
			{
				SearchAdminUtils.SetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceTimeout", cp_ContentProcessingEnrichmentServiceTimeout);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceTimeout);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceTrigger))
			{
				SearchAdminUtils.SetStringProperty(this, "cp_ContentProcessingEnrichmentServiceTrigger", cp_ContentProcessingEnrichmentServiceTrigger);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceTrigger);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceDebugMode))
			{
				SearchAdminUtils.SetBoolProperty(this, "cp_ContentProcessingEnrichmentServiceDebugMode", cp_ContentProcessingEnrichmentServiceDebugMode);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceDebugMode);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceSendRawData))
			{
				SearchAdminUtils.SetBoolProperty(this, "cp_ContentProcessingEnrichmentServiceSendRawData", cp_ContentProcessingEnrichmentServiceSendRawData);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceSendRawData);
			}
			if (!checkPerPropertyFlag || dirtyConfigProperties.Contains(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxRawDataSize))
			{
				SearchAdminUtils.SetIntegerProperty(this, "cp_ContentProcessingEnrichmentServiceMaxRawDataSize", cp_ContentProcessingEnrichmentServiceMaxRawDataSize);
				dirtyConfigProperties.Remove(BackupRestoreProperties.ContentProcessingEnrichmentServiceMaxRawDataSize);
			}
			StoreComplianceConfigurationSettingsInAdminDB(checkPerPropertyFlag);
		}
	}

	internal void InitSearchAnalyticsPartitionInfo()
	{
		SearchAnalyticsSettings.InitPartitions();
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		try
		{
			LogCorrelationId();
			IImsService imsService = CreateIMSQueryInternal();
			return imsService.GetSearchTerms(properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747830u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetSearchTerms--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public IDictionary<string, string> GetServiceProperties()
	{
		return new Dictionary<string, string>();
	}

	public ResultTableCollection Execute(QueryProperties properties)
	{
		try
		{
			LogCorrelationId();
			if (UrlZoneOverride.IsActive())
			{
				ULS.SendTraceTag(9000087u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication:Alternate Access Mapping -- Override zone mapping is active.");
				UrlMapper.Instance().GetUrlMapping(properties);
			}
			if (SPSearchUtility.IsVersionO14(properties.ContractVersion))
			{
				int timeout = properties.Timeout;
				properties.Timeout = timeout;
			}
			ResultTableCollection resultTableCollection = null;
			if (properties is KeywordQueryProperties)
			{
				IImsService imsService = CreateIMSQueryInternal();
				return imsService.Execute(properties, ((SPPersistedObject)this).Id);
			}
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.NotSupported, ""));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747832u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::Execute--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public Microsoft.Office.Server.Search.Query.PropertyInformation[] GetProperties(QueryProperties properties)
	{
		try
		{
			LogCorrelationId();
			ISearchQueryServiceApplication searchQueryServiceApplication = CreateQueryInternal(properties);
			return searchQueryServiceApplication.GetProperties(properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747833u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public ScopeInformation[] GetScopes(QueryProperties properties)
	{
		try
		{
			if (properties == null)
			{
				return null;
			}
			LogCorrelationId();
			Microsoft.Office.Server.Search.Query.SearchProvider resultsProvider = properties.ResultsProvider;
			properties.ResultsProvider = Microsoft.Office.Server.Search.Query.SearchProvider.SharepointSearch;
			ISearchQueryServiceApplication searchQueryServiceApplication = CreateQueryInternal(properties);
			properties.ResultsProvider = resultsProvider;
			return searchQueryServiceApplication.GetScopes(properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747873u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetScopes--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public StringCollection GetQuerySuggestions(QueryProperties properties, int iNumberOfSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters)
	{
		try
		{
			QuerySuggestionResults querySuggestionsWithResults = GetQuerySuggestionsWithResults(properties, iNumberOfSuggestions, 0, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms: false);
			if (querySuggestionsWithResults == null)
			{
				return null;
			}
			StringCollection stringCollection = new StringCollection();
			QuerySuggestionQuery[] queries = querySuggestionsWithResults.Queries;
			foreach (QuerySuggestionQuery querySuggestionQuery in queries)
			{
				stringCollection.Add(querySuggestionQuery.Query);
			}
			return stringCollection;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2199697u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetQuerySuggestions--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		try
		{
			if (properties == null)
			{
				return null;
			}
			LogCorrelationId();
			IImsService imsService = CreateIMSQueryInternal();
			return imsService.GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3678427u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetQuerySuggestionsWithResults--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		try
		{
			if (properties == null)
			{
				return null;
			}
			LogCorrelationId();
			IImsService imsService = CreateIMSQueryInternal();
			return imsService.GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36570432u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetZeroTermsQuerySuggestionsWithResults--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		try
		{
			if (properties == null)
			{
				return null;
			}
			LogCorrelationId();
			IImsService imsService = CreateIMSQueryInternal();
			return imsService.GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747874u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetQueryCompletions--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public List<Uri> GetImsEndpointAddresses()
	{
		try
		{
			List<Uri> list = new List<Uri>();
			QueryProcessingTopologyHandler.GetImsAddresses(this, list);
			return list;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4204064u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetImsEndpointAddresses--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public IAzureApiConfiguration GetAzureApiConfiguration()
	{
		return GetAzureApiConfiguration(local: false);
	}

	public IAzureApiConfiguration GetAzureApiConfiguration(bool local)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AzureApiConfiguration val = new AzureApiConfiguration();
		val.EndPointAddress = TryGetProperty("SearchContentService_Endpoint", hasAllPropertiesYet: true, out var hasAllProperties);
		val.ServiceTenant = TryGetProperty("SearchContentService_ServiceTenant", hasAllProperties, out hasAllProperties);
		val.ContentFarmId = TryGetProperty("SearchContentService_ContentFarmId", hasAllProperties, out hasAllProperties);
		AzureApiConfiguration val2 = val;
		if (!SPKillSwitch.IsActivated(ResolveSystemTenantOnSearchFarmKillSwitch, "09/05/2016", "ResolveSystemTenantOnSearchFarmKillSwitch") && !local && "systemtenant".Equals(val2.ServiceTenant, StringComparison.OrdinalIgnoreCase))
		{
			val2.ServiceTenant = SharePointAdminUtils.GetSystemTenant();
		}
		if (!hasAllProperties)
		{
			ULS.SendTraceTag(9244995u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Mandatory properties missing for configuration {0}, returning null", val2);
			return null;
		}
		val2.TestId = TryGetProperty("SearchContentService_TestId", hasAllPropertiesYet: true, out hasAllProperties);
		val2.FarmId = TryGetProperty("SearchContentService_FarmId", hasAllProperties, out hasAllProperties);
		val2.EchoFarmId = TryGetProperty("SearchContentService_EchoFarmId", hasAllProperties, out hasAllProperties);
		val2.Owner = SearchContentServiceClientHelper.GetFarmOwnerIdentity();
		ULS.SendTraceTag(9244996u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Created configuration {0}", val2);
		return (IAzureApiConfiguration)(object)val2;
	}

	public PromotedResultsOperationsResult GetPromotedResultQueryRules(SearchObjectOwner searchObjectOwner, int offset, int numberOfRules)
	{
		try
		{
			return QueryRulePromotedResultsOperation.GetPromotedResultQueryRulesFromDb(searchObjectOwner, QueryRuleDatabaseManager, offset, numberOfRules);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19706968u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetPromotedResultQueryRules--Exception: {0}", Logs.ExceptionInfo(ex));
			throw;
		}
	}

	private string TryGetProperty(string propertyName, bool hasAllPropertiesYet, out bool hasAllProperties)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				string stringProperty = SsaUtil.GetStringProperty(this, propertyName, null);
				if (!string.IsNullOrEmpty(stringProperty))
				{
					hasAllProperties = hasAllPropertiesYet;
					return stringProperty;
				}
			}
			catch (FileNotFoundException)
			{
				break;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(9244997u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unknown exception '{0}' while trying to get property {1}", ex2.Message, propertyName);
			}
			Thread.Sleep(1000);
		}
		hasAllProperties = false;
		return null;
	}

	public PopularQueriesExportResults GetPopularQueries(int startQuery, int batchSize, SearchObjectOwner webOwner, SourceRecord source, DateTime timeStamp)
	{
		try
		{
			return PrepareQueriesForQuerySuggestions.GetPopularQueriesInSource(this, startQuery, batchSize, webOwner.SPWebId, source.Id, timeStamp);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1955847u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetPopularQueries--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public int ImportPopularQueries(SearchObjectOwner webOwner, SourceRecord source, List<PopularQuery> queries, int ownerVolume)
	{
		try
		{
			PrepareQueriesForQuerySuggestions prepareQueriesForQuerySuggestions = new PrepareQueriesForQuerySuggestions();
			return prepareQueriesForQuerySuggestions.ImportPopularQueries(this, webOwner.SPSiteSubscriptionId, webOwner.SPSiteId, webOwner.SPWebId, source.Id, queries, ownerVolume);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1955848u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetPopularQueries--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void GetMaxNumberRefinersLimits(out int warningLimit, out int errorLimit)
	{
		try
		{
			warningLimit = (int)GetSetting("Config:" + SearchSetting.Setting_Refinement_MaxNumRefinersLimitUI_Warning);
			errorLimit = (int)GetSetting("Config:" + SearchSetting.Setting_Refinement_MaxNumRefinersLimitUI_Error);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2406300u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetMaxNumberRefinersLimits--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public HighlightedString HighlightStringValue(QueryProperties properties, string strValue, bool fLastTermByPrefix)
	{
		try
		{
			LogCorrelationId();
			ISearchQueryServiceApplication searchQueryServiceApplication = CreateQueryInternal(properties);
			return searchQueryServiceApplication.HighlightStringValue(properties, strValue, fLastTermByPrefix);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747875u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::HighlightStringValue--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public HighlightedString HighlightStringValueQuerySuggestions(QueryProperties properties, string strValue, bool fLastTermByPrefix)
	{
		try
		{
			LogCorrelationId();
			ISearchQueryServiceApplication searchQueryServiceApplication = CreateQueryInternal(properties);
			return searchQueryServiceApplication.HighlightStringValueQuerySuggestions(properties, strValue, fLastTermByPrefix);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1717909816u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::HighlightStringValueQuerySuggestions--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public int[] GetClickFrequenciesForUrl(string url, DateTime referenceDate)
	{
		try
		{
			return QueryLogUtility.GetClickFrequenciesForUrlInternal(this, url, referenceDate);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747876u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetClickFrequenciesForUrl--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public string[] GetTopQueryStringsForUrl(string url, int topCount)
	{
		try
		{
			return QueryLogUtility.GetTopQueryStringsForUrlInternal(this, url, topCount);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747877u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetTopQueryStringsForUrl--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	[Obsolete("RecordPageClick should be used instead.")]
	public void RecordClick(QueryInfo Info)
	{
		try
		{
			if (Info == null)
			{
				throw new ArgumentNullException("Info");
			}
			if (Info.LogType != QueryLogType.Query)
			{
				Info.UserName = SearchAdminUtils.GetCurrentUserName();
				QueryLogger.RecordClick(this, Info);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747878u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RecordClick--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	internal int GetClientTypeId(string name)
	{
		return ClientTypeMap.GetId(name);
	}

	internal string GetClientType(int id)
	{
		return ClientTypeMap.GetName(id);
	}

	internal int AddClientType(string name)
	{
		return ClientTypeMap.Add(name);
	}

	internal int AddClientType(string name, int id = -1)
	{
		return ClientTypeMap.Add(name, id);
	}

	public void RecordPageImpression(QueryLogPageImpression pageImpression, PageImpressionInfo info)
	{
		try
		{
			QueryLogger.RecordPageImpression(this, pageImpression, info);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(299098u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RecordPageImpression--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void RecordPageClick(QueryLogPageClick click, QueryLogImmediacyInfo immediacy)
	{
		try
		{
			QueryLogger.RecordPageClick(this, click, immediacy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(299099u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::RecordPageClick--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		try
		{
			List<int> list = new List<int>();
			foreach (SPLanguage item in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(15))
			{
				SPLanguage val = item;
				list.Add(val.LCID);
			}
			return new SearchServiceApplicationInfo(((SPPersistedObject)this).Id, QueryLoggingEnabled, QuerySuggestionsEnabled, PersonalQuerySuggestionsEnabled, UseSimpleSchemaUI, GetESPConfigProperties(), DefaultSearchProvider, DefaultQueryTimeout, MaxQueryTimeout, MinimumPartialQueryTimeout, MaxKeywordQueryTextLength, SPRegionalSettings.GlobalServerLanguage.LCID, list, SearchCenterUrl, SharedSearchBoxSettings, DiscoveryMaxKeywordQueryTextLength, QueryLogSettings.TenantDailyLimit, AlertsEnabled, DiscoveryMaxRowLimit, MaxRowLimit, SPHomeMaxKeywordQueryTextLength);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747879u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetSearchServiceApplicationInfo--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	bool ISearchQueryServiceApplication.RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer buffer)
	{
		return ((ISearchHealthMonitoringServiceApplication)this).RecordUIQueryDoneEvent(buffer);
	}

	bool ISearchQueryServiceApplication.RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer buffer)
	{
		return ((ISearchHealthMonitoringServiceApplication)this).RecordWebPartQueryDoneEvent(buffer);
	}

	bool ISearchQueryServiceApplication.RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer buffer)
	{
		return ((ISearchHealthMonitoringServiceApplication)this).RecordOMQueryDoneEvent(buffer);
	}

	bool ISearchQueryServiceApplication.RecordQueryErrorEvent(QueryErrorDataBuffer buffer)
	{
		return ((ISearchHealthMonitoringServiceApplication)this).RecordQueryErrorEvent(buffer);
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		try
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
			{
				ULS.SendTraceTag(35414160u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::GetQueryCertParameterSpecification: using flighted version, getting certificate parameters in addition.");
				List<QueryParameterSpecification> queryParameterSpecification = QueryRuleDatabaseManager.GetQueryParameterSpecification(filter);
				string text = "";
				foreach (QueryParameterSpecification item in queryParameterSpecification)
				{
					foreach (string parameter in item.Parameters)
					{
						text = text + parameter + " ";
					}
				}
				ULS.SendTraceTag(36312258u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::GetQueryCertParameterSpecification: general query parameters - " + text);
				List<QueryParameterSpecification> queryCertParameterSpecification = QueryRuleDatabaseManager.GetQueryCertParameterSpecification(filter);
				string text2 = "";
				foreach (QueryParameterSpecification item2 in queryCertParameterSpecification)
				{
					foreach (string parameter2 in item2.Parameters)
					{
						text2 = text2 + parameter2 + " ";
					}
				}
				ULS.SendTraceTag(36312259u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::GetQueryCertParameterSpecification: certificate query parameters - " + text2);
				List<QueryParameterSpecification> list = queryParameterSpecification.Concat(queryCertParameterSpecification).ToList();
				string text3 = "";
				foreach (QueryParameterSpecification item3 in list)
				{
					foreach (string parameter3 in item3.Parameters)
					{
						text3 = text3 + parameter3 + " ";
					}
				}
				ULS.SendTraceTag(36312260u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::GetQueryCertParameterSpecification: combined parameters - " + text3);
				return list;
			}
			return QueryRuleDatabaseManager.GetQueryParameterSpecification(filter);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389890u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetQueryParameterSpecification--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public List<QueryParameterSpecification> GetUpdatedQueryParameterSpecifications(List<Guid> owners, DateTime fromTimestamp)
	{
		try
		{
			return QueryRuleDatabaseManager.GetUpdatedQueryParameterSpecifications(owners, fromTimestamp);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389891u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetQueryParameterSpecification--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	internal Dictionary<string, string> GetESPConfigProperties()
	{
		if (((SPPersistedObject)this).Properties == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] names = Enum.GetNames(typeof(FastServiceApplicationProperties));
		string[] array = names;
		foreach (string key in array)
		{
			if (((SPPersistedObject)this).Properties.ContainsKey(key) && ((SPPersistedObject)this).Properties[key] is string value)
			{
				dictionary.Add(key, value);
			}
		}
		return dictionary;
	}

	private void ValidateNonClaimsAuthentication(QueryProperties properties)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (properties == null || SearchAdminUtils.IsNullOrEmptyString(properties.Sid))
		{
			return;
		}
		IClaimsIdentity val = (IClaimsIdentity)Thread.CurrentPrincipal.Identity;
		if (val == null)
		{
			ULS.SendTraceTag(1718640949u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error while processing search alert at search service application '{0}'. The current principal identity does not implement IClaimsIdentity.", new object[1] { ((SPPersistedObject)this).Name }));
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The search alert at search service application '{0}' could not be processed as the current principal identity does not implement IClaimsIdentity.", new object[1] { ((SPPersistedObject)this).Name }));
		}
		if (val.Claims == null)
		{
			ULS.SendTraceTag(1718640950u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error while processing search alert at search service application '{0}'. The claims collection is NULL for the current IClaimsIdentity.", new object[1] { ((SPPersistedObject)this).Name }));
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The search alert at search service application '{0}' could not be processed as the collection of claims is null for the current IClaimsIdentity.", new object[1] { ((SPPersistedObject)this).Name }));
		}
		Guid guid = Guid.Empty;
		foreach (Claim claim in val.Claims)
		{
			if (claim != null && claim.ClaimType == SPClaimTypes.FarmId)
			{
				try
				{
					guid = new Guid(claim.Value);
				}
				catch (ArgumentNullException ex)
				{
					ULS.SendTraceTag(1718640951u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "The search alert at search service application '{0}' could not be processed. because the claim value is null: {1}", new object[2]
					{
						((SPPersistedObject)this).Name,
						ex
					}));
					throw;
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(1718640952u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "The search alert at search service application '{0}' could not be processed because the claim value is not in the format of System.Guid: {1}", new object[2]
					{
						((SPPersistedObject)this).Name,
						ex2
					}));
					throw;
				}
				break;
			}
		}
		if (guid != Guid.Empty)
		{
			bool flag = false;
			if (farmIdsForAlerts != null)
			{
				foreach (Guid farmIdsForAlert in farmIdsForAlerts)
				{
					if (farmIdsForAlert == guid)
					{
						flag = true;
						break;
					}
				}
			}
			if (!(guid != ((SPPersistedObject)SPFarm.Local).Id) || flag)
			{
				return;
			}
			ULS.SendTraceTag(1718640953u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error while processing search alert at search service application '{0}'. Farm Id '{1}' does not exist in the FarmIdsForAlerts property or is not the local farm id '{2}'.", new object[3]
			{
				((SPPersistedObject)this).Name,
				guid.ToString(),
				((SPPersistedObject)SPFarm.Local).Id.ToString()
			}));
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Error while processing search alert at search service application '{0}'. Farm Id '{1}' does not exist in the FarmIdsForAlerts property or is not the local farm id '{2}'.", new object[3]
			{
				((SPPersistedObject)this).Name,
				guid.ToString(),
				((SPPersistedObject)SPFarm.Local).Id.ToString()
			}));
		}
		ULS.SendTraceTag(1718562866u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error while processing search alert at search service application '{0}'. The claim of type FarmId does not exist.", new object[1] { ((SPPersistedObject)this).Name }));
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Error while processing search alert at search service application '{0}'. The claim of type FarmId does not exist.", new object[1] { ((SPPersistedObject)this).Name }));
	}

	private ISearchQueryServiceApplication CreateQueryInternal(QueryProperties properties, bool executeInvocation = false)
	{
		ValidateNonClaimsAuthentication(properties);
		SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this);
		if (properties.PartitionId == Guid.Empty != (partitionOptions == SPPartitionOptions.UnPartitioned))
		{
			throw new PartitionOptionsMismatchException();
		}
		if (properties.ResultsProvider == Microsoft.Office.Server.Search.Query.SearchProvider.Default)
		{
			properties.ResultsProvider = DefaultSearchProvider;
		}
		if (properties.ResultsProvider == Microsoft.Office.Server.Search.Query.SearchProvider.FASTSearch)
		{
			return (ISearchQueryServiceApplication)CreateFASTQueryInternal();
		}
		if (properties is FullTextSqlQueryProperties)
		{
			return (ISearchQueryServiceApplication)CreateFullTextSqlQueryInternal(properties as FullTextSqlQueryProperties);
		}
		if (properties is KeywordQueryProperties)
		{
			return (ISearchQueryServiceApplication)CreateKeywordQueryInternal(properties as KeywordQueryProperties);
		}
		throw new NotSupportedException(properties.GetType().ToString());
	}

	private KeywordQueryInternal CreateKeywordQueryInternal(KeywordQueryProperties properties)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		KeywordQueryInternal val = new KeywordQueryInternal(this);
		((QueryInternal)val).QueryProperties = properties;
		return val;
	}

	private IImsService CreateIMSQueryInternal()
	{
		if (!string.IsNullOrWhiteSpace(SearchQueryEndpointUri) && Flighting.IsFeatureEnabled("TWSSearchQueryEndpoint", TimeSpan.FromMinutes(5.0)) && Flighting.IsFeatureEnabled("TWSSsaUseQueryHttpClient", TimeSpan.FromMinutes(5.0)))
		{
			if (imsHttpClient == null)
			{
				imsHttpClient = new HttpImsClient(SearchQueryEndpointUri);
			}
			return imsHttpClient;
		}
		if (imsQueryInternal == null)
		{
			imsQueryInternal = new _ImsQueryInternalType(this, new ImsClientSettings
			{
				Id = ((SPPersistedObject)this).Id,
				ApplicationName = ApplicationName,
				DefaultQueryTimeout = DefaultQueryTimeout,
				ProbeInterval = ProbeInterval,
				ProbeTimeout = ProbeTimeout,
				UseStaticLoadBalancer = true,
				QueryPerformanceCounterManager = QueryPerformanceCounterManager
			});
		}
		return imsQueryInternal;
	}

	private FullTextSqlQueryInternal CreateFullTextSqlQueryInternal(FullTextSqlQueryProperties properites)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		FullTextSqlQueryInternal val = new FullTextSqlQueryInternal(this);
		((QueryInternal)val).QueryProperties = properites;
		return val;
	}

	private FASTQueryInternal CreateFASTQueryInternal()
	{
		return new FASTQueryInternal(this);
	}

	internal ResultTableCollection ExecuteQueryForImsOperator(QueryProperties queryproperties)
	{
		try
		{
			KeywordQueryInternal val = CreateKeywordQueryInternal(queryproperties as KeywordQueryProperties);
			return ((QueryInternal)val).Execute();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(536659u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::ExecuteQueryForSearchApp--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void ForceCompactGraphIndexOnAllCells()
	{
		SystemClient val = null;
		try
		{
			val = GetSystemClient();
			IIndexControllerManagementAgent managementAgentClient = ((AbstractSystemClient)val).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)val).NodeName, "IndexController");
			IndexSystemModel indexSystemModel = ((IIndexManagement)managementAgentClient).GetIndexSystemModel("graphsearchmodel");
			foreach (string item in IndexSystemModelTopologyHelpers.Fragments(indexSystemModel.Topology))
			{
				foreach (string item2 in IndexSystemModelTopologyHelpers.CellsInFragment(indexSystemModel.Topology, item))
				{
					string nodeName = IndexSystemModelTopologyHelpers.NodeFromCell(indexSystemModel.Topology, item2);
					string agentName = string.Format("{0}{1}.GraphServer.GraphIndex", "graphsearchmodel", item2);
					ForceCompactGraphIndexOnSingleCell(val, nodeName, agentName);
				}
			}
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
			ULS.SendTraceTag(6164742u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to force compaction on graph partitions. Message: {0}.", ex3.Message);
			throw;
		}
		finally
		{
			if (val != null)
			{
				((AbstractSystemClient)val).Disconnect();
			}
		}
	}

	public void ForceCompactGraphIndexOnSingleCell(string nodeName, string agentName)
	{
		SystemClient val = null;
		try
		{
			val = GetSystemClient();
			ForceCompactGraphIndexOnSingleCell(val, nodeName, agentName);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(6164743u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to force compaction on graph partition {0}.", agentName);
			throw;
		}
		finally
		{
			if (val != null)
			{
				((AbstractSystemClient)val).Disconnect();
			}
		}
	}

	private void ForceCompactGraphIndexOnSingleCell(SystemClient client, string nodeName, string agentName)
	{
		IGraphServerAgent managementAgentClient = ((AbstractSystemClient)client).GetManagementAgentClient<IGraphServerAgent>(nodeName, agentName);
		managementAgentClient.ForceCompaction();
	}

	private void ThrowIfNotSearchAdmin()
	{
		UserVerification.ThrowIfNotSearchAdmin(this);
	}

	private void ThrowIfSPFSKU()
	{
		if (SearchAdminUtils.IsSPFSKU())
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.PowerShell_SPFNotSupported));
		}
	}

	private static bool SequentiallyCompareList<T>(List<T> srcList, List<T> desList)
	{
		if (srcList == null || desList == null)
		{
			if (srcList == null && desList == null)
			{
				return true;
			}
			return false;
		}
		if (srcList.Count != desList.Count)
		{
			return false;
		}
		for (int i = 0; i < srcList.Count; i++)
		{
			if (!srcList[i].Equals(desList[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static void CopyList<T>(List<T> srcList, ref List<T> desList)
	{
		if (srcList == null)
		{
			return;
		}
		if (desList == null)
		{
			desList = new List<T>();
		}
		else
		{
			desList.Clear();
		}
		foreach (T src in srcList)
		{
			desList.Add(src);
		}
	}

	internal static void UpdateIgnoreSPUpdatedConcurrencyException(string description, SearchServiceApplicationUpdateDelegate updateDelegate, SearchServiceApplicationUpdateDelegate retryUpdateDelegate, int retryLimit)
	{
		SearchServiceApplication.TryIgnoreSPException<SPUpdatedConcurrencyException>(description, updateDelegate, retryUpdateDelegate, retryLimit, useDelay: false, 5);
	}

	internal static void CreateOrFetchIgnoreSPDuplicateObjectException(string description, SearchServiceApplicationUpdateDelegate createDelegate, SearchServiceApplicationUpdateDelegate fetchDelegate, int retryLimit)
	{
		SearchServiceApplication.TryIgnoreSPException<SPDuplicateObjectException>(description, createDelegate, fetchDelegate, retryLimit, useDelay: true, 5);
	}

	internal static void TryIgnoreSPException<T>(string description, SearchServiceApplicationUpdateDelegate tryActionDelegate, SearchServiceApplicationUpdateDelegate retryActionDelegate, int retryLimit, bool useDelay = false, int timeoutInSec = 5) where T : Exception
	{
		if (string.IsNullOrWhiteSpace(description))
		{
			throw new ArgumentNullException("description");
		}
		if (tryActionDelegate == null)
		{
			throw new ArgumentNullException("tryActionDelegate");
		}
		if (++retryLimit <= 0)
		{
			retryLimit = 1;
		}
		int num = retryLimit;
		while (retryLimit > 0)
		{
			retryLimit--;
			try
			{
				if (retryLimit == num - 1 || retryActionDelegate == null)
				{
					tryActionDelegate();
				}
				else
				{
					retryActionDelegate();
				}
				break;
			}
			catch (T val)
			{
				if (retryLimit == 0)
				{
					ULS.SendTraceTag(19416902u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Concat(description, ": Failed to complete Action. Throw ", typeof(T), ": ", val));
					throw;
				}
				ULS.SendTraceTag(19416903u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Concat(description, ": Ignore", typeof(T), " and will try again. Attempt - ", retryLimit));
				if (useDelay)
				{
					Thread.Sleep(timeoutInSec * 1000);
				}
			}
		}
	}

	internal SPObjectStatus GetManagedMetaDataServiceStatus()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		MetadataWebServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<MetadataWebServiceProxy>();
		if ((int)((SPPersistedObject)value).Status != 0)
		{
			ULS.SendTraceTag(1622530u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Managed Metadata Web Service {0} (Id:{1}) is not online. Status: {2}", ((SPPersistedObject)value).Name, ((SPPersistedObject)value).Id, ((SPPersistedObject)value).Status);
			return ((SPPersistedObject)value).Status;
		}
		return (SPObjectStatus)0;
	}

	internal bool GetTermStoreAvailability()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1622533u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Administration web application doesn't exist.");
		}
		else
		{
			SPSite val = ((SPWebApplication)local).Sites["/"];
			try
			{
				if (val != null)
				{
					TaxonomySession taxonomySession = new TaxonomySession(val);
					if (taxonomySession.OfflineTermStoreNames.Count > 0)
					{
						ULS.SendTraceTag(1622535u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "At least one TermStore is offline. TermStore: {0}", taxonomySession.OfflineTermStoreNames[0]);
						return false;
					}
					return true;
				}
				ULS.SendTraceTag(1622534u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The central admin site does not exist.");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return false;
	}

	internal MetadataWebServiceApplicationProxy FindDefaultMMAProxy()
	{
		SPServiceApplicationProxyGroup serviceApplicationProxyGroup = ((SPServiceApplication)this).ServiceApplicationProxyGroup;
		MetadataWebServiceApplicationProxy result = null;
		int num = 0;
		foreach (SPServiceApplicationProxy proxy in serviceApplicationProxyGroup.Proxies)
		{
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = proxy as MetadataWebServiceApplicationProxy;
			if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null && metadataWebServiceApplicationProxy.IsDefaultKeywordTaxonomy)
			{
				result = metadataWebServiceApplicationProxy;
				num++;
			}
		}
		if (num == 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unable to locate Managed Metadata Proxy which is default keyword taxonomy for SSA {0}", new object[1] { ((SPPersistedObject)this).Id }));
		}
		if (num > 1)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Expected 1 Managed Metadata Proxy which is default keyword taxonomy for SSA {0}, but located {1}", new object[2]
			{
				((SPPersistedObject)this).Id,
				num
			}));
		}
		return result;
	}

	internal static void ExecuteForEachTaxonomyDatabase(MetadataWebServiceApplicationProxy proxy, Func<Guid, bool> processDatabase)
	{
		ULS.SendTraceTag(7353472u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Retrieving all databases known to contain taxonomy data");
		List<Guid> allMappedDatabases = proxy.GetAllMappedDatabases();
		allMappedDatabases.Add(Guid.Empty);
		ULS.SendTraceTag(7353473u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Iterating through {0} databases", allMappedDatabases.Count);
		int num = 0;
		int num2 = 0;
		foreach (Guid item in allMappedDatabases)
		{
			try
			{
				ULS.SendTraceTag(7353474u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Processing database with ID '{0}'", item);
				bool flag = processDatabase(item);
				num++;
				if (!flag)
				{
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7353475u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error processing database '{0}': {1}", item, ex.ToString());
				num2++;
			}
		}
		ULS.SendTraceTag(7353476u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Successfully processed {0} databases; errors processing {1} databases", num, num2);
	}

	internal ISchemaDatabase CreateSchemaDatabase()
	{
		return new SchemaDatabase(SearchSettingsDatabaseConnectionString);
	}

	internal IRankingDatabase CreateRankingDatabase()
	{
		return new RankingDatabase(this);
	}

	public List<ManagedPropertyInfo> GetManagedProperties()
	{
		return new List<ManagedPropertyInfo>(GetManagedProperties(null, 0, null, useFilterOnAliases: false));
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner)
	{
		try
		{
			return SchemaOperations.GetManagedProperties(filterString, includeMappedCrawledPropertiesNum, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748140u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetManagedProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner, bool useFilterOnAliases)
	{
		try
		{
			return SchemaOperations.GetManagedProperties(filterString, includeMappedCrawledPropertiesNum, owner, useFilterOnAliases);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2188419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetManagedProperties--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ManagedPropertyInfoCollection GetManagedProperties(SearchObjectOwner owner, bool refinableManagedProperties)
	{
		try
		{
			return SchemaOperations.GetManagedProperties(owner, refinableManagedProperties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36287070u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetNonImplicitManagedProperties--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ManagedPropertyInfoCollection QueryManagedProperties(string filterString, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases, SearchObjectOwner owner)
	{
		try
		{
			return SchemaOperations.QueryManagedProperties(filterString, count, lastPropertyName, forward, includeMappedCrawledPropertiesNum, useFilterOnAliases, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2360782u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::QueryManagedProperties--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ManagedPropertyInfo CreateManagedProperty(string managedPropertyName, ManagedDataType type, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedPropertyName, "managedPropertyName");
			DataVerification.ThrowIfNull(type, "type");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("CreateManagedProperty");
			return SchemaOperations.CreateManagedProperty(managedPropertyName, type, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365005u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::CreateManagedProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public ManagedPropertyInfo SetManagedPropertyMappings(ManagedPropertyInfo managedProperty, IEnumerable<MappingInfo> mappingCollection, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(mappingCollection, "mappingCollection");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("SetManagedPropertyMappings");
			return SchemaOperations.SetManagedPropertyMappings(managedProperty, mappingCollection, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365006u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetManagedPropertyMappings--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public List<MappingInfo> GetManagedPropertyMappings(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetManagedPropertyMappings(managedProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365007u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetManagedPropertyMappings--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void SetManagedPropertyAliases(ManagedPropertyInfo managedProperty, string[] aliases, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(aliases, "aliases");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("SetManagedPropertyAliases");
			SchemaOperations.SetManagedPropertyAliases(managedProperty, aliases, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365008u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetManagedPropertyAliases--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public string[] GetManagedPropertyAliases(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetManagedPropertyAliases(managedProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365009u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetManagedPropertyAliases--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public ManagedPropertyInfo GetManagedProperty(string managedPropertyName, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedPropertyName, "managedPropertyName");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetManagedProperty(managedPropertyName, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365010u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetManagedProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void DeleteManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("DeleteManagedProperty");
			SchemaOperations.DeleteManagedProperty(managedProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365012u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DeleteManagedProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public ManagedPropertyInfo UpdateManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("UpdateManagedProperty");
			return SchemaOperations.UpdateManagedProperty(managedProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365013u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::UpdateManagedProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public CategoryInfoCollection GetAllCategories(SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetAllCategories(owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365014u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetAllCategories--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public List<CrawledPropertyInfo> QueryCrawledProperties(CategoryInfo category, string findString, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.QueryCrawledProperties(category, findString, count, lastPropset, lastPropertyName, forward, includeManagedMappedProperties, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365015u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::QueryCrawledProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public List<CrawledPropertyInfo> GetAllCrawledProperties(string filterString, string categoryName, int numManagedPropertyMapping, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetAllCrawledProperties(filterString, categoryName, numManagedPropertyMapping, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365016u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetAllCrawledProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(propertySet, "propertySet");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetCrawledProperty(propertySet, name, includeNumSamples, includeManagedMappedProperties, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365017u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetCrawledProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public CrawledPropertyInfo PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCrawledProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(implicitCrawledProperty, "implicitCrawledProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.PromoteImplicitCrawledProperty(implicitCrawledProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6113088u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::PromoteCrawledProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public CrawledPropertyInfo UpdateCrawledProperty(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(crawledProperty, "crawledProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			DataVerification.ThrowIfInvalidString(crawledProperty.Name, "crawledProperty.Name", StringRestrictions.MustNotBeNull, 0);
			VerifyCanModifySchema("UpdateCrawledProperty");
			return SchemaOperations.UpdateCrawledProperty(crawledProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365018u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::UpdateCrawledProperty--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void DeleteCategory(CategoryInfo category, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(category, "catInfo");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("DeleteCategory");
			SchemaOperations.DeleteCategory(category, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365019u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DeleteCategory--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public CategoryInfo UpdateCategory(string categoryName, CategoryInfo category, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(categoryName, "categoryName");
			DataVerification.ThrowIfNull(category, "catInfo");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("UpdateCategory");
			return SchemaOperations.UpdateCategory(categoryName, category, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365020u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::UpdateCategory--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void DeleteUnmappedProperties(CategoryInfo category, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(category, "catInfo");
			DataVerification.ThrowIfNull(owner, "owner");
			VerifyCanModifySchema("DeleteUnmappedProperties");
			SchemaOperations.DeleteUnmappedProperties(category, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365021u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DeleteUnmappedProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public List<CrawledPropertyInfo> GetMappedCrawledProperties(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(managedProperty, "managedProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetMappedCrawledProperties(managedProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365022u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetMappedCrawledProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public ManagedPropertyInfoCollection GetMappedManagedProperties(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(crawledProperty, "crawledProperty");
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetMappedManagedProperties(crawledProperty, owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1365023u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetMappedManagedPropertiesProperties--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public SearchSchemaConfigurationSettings ExportSchema(SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.ExportSchema(owner);
		}
		catch (Exception ex)
		{
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public IEnumerable<string> ImportSchema(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			DataVerification.ThrowIfNull(importSchema, "importObject");
			VerifyCanModifySchema("ImportSchema");
			EnsureSearchObjectOwner(owner);
			return SchemaOperations.ImportSchema(owner, importSchema);
		}
		catch (Exception ex)
		{
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public IEnumerable<string> ImportSchemaWithRestrictions(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			DataVerification.ThrowIfNull(importSchema, "importObject");
			VerifyCanModifySchema("ImportSchema");
			EnsureSearchObjectOwner(owner);
			return SchemaOperations.ImportSchemaWithRestrictions(owner, importSchema);
		}
		catch (Exception ex)
		{
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public IEnumerable<string> ImportSchemaMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			DataVerification.ThrowIfNull(importSchema, "importObject");
			VerifyCanModifySchema("ImportSchema");
			EnsureSearchObjectOwner(owner);
			return SchemaOperations.ImportSchemaMigration(owner, importSchema, isTenantMove);
		}
		catch (Exception ex)
		{
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public IEnumerable<string> ImportSchemaWithRestrictionsMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			DataVerification.ThrowIfNull(importSchema, "importObject");
			VerifyCanModifySchema("ImportSchema");
			EnsureSearchObjectOwner(owner);
			return SchemaOperations.ImportSchemaWithRestrictionsMigration(owner, importSchema, isTenantMove);
		}
		catch (Exception ex)
		{
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public AliasInfoCollection GetAllAliases(SearchObjectOwner owner)
	{
		DataVerification.ThrowIfNull(owner, "owner");
		return SchemaOperations.GetAllAliases(owner);
	}

	public IEnumerable<string> GetAllFullTextIndexes(SearchObjectOwner owner)
	{
		try
		{
			DataVerification.ThrowIfNull(owner, "owner");
			return SchemaOperations.GetAllFullTextIndexes(owner);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5837971u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetAllFullTextIndexes--Exception: {0}", ex.ToString());
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	private void VerifyCanModifySchema(string name)
	{
		if (IsPaused() != 0)
		{
			ULS.SendTraceTag(2115781u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::{0}--Application is paused, cannot modify schema", name);
			throw new CouldNotModifySchemaException(StringResourceManager.GetString(LocStringId.Schema_CannotModifyWhilePaused));
		}
	}

	void IServiceInstanceProvisioningApplication.ProvisionLocal(SPServiceInstance serviceInstance)
	{
		((SPServiceApplication)this).ProvisionLocal(serviceInstance);
	}

	public QueryRuleCollection GetQueryRules(SearchObjectFilter querRuleFilter)
	{
		try
		{
			return QueryRuleDatabaseManager.GetQueryRules(querRuleFilter);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetQueryRules");
			throw;
		}
	}

	public QueryRuleCollection GetQueryRulesBatched(SearchObjectFilter queryRuleFilter, int batchSize, int start, out int totalRules)
	{
		try
		{
			return QueryRuleDatabaseManager.GetQueryRulesBatched(queryRuleFilter, batchSize, start, out totalRules);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetQueryRulesBatched");
			throw;
		}
	}

	public void RemoveQueryRule(QueryRule queryRule)
	{
		try
		{
			queryRule.ReparentChildren();
			QueryRuleDatabaseManager.RemoveQueryRule(queryRule);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "RemoveQueryRule");
			throw;
		}
	}

	public Microsoft.Office.Server.Search.Query.Rules.BestBetCollection GetBestBets(SearchObjectFilter querRuleFilter)
	{
		try
		{
			return QueryRuleDatabaseManager.GetBestBets(querRuleFilter);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetBestBets");
			throw;
		}
	}

	public void RemoveBestBet(Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet)
	{
		try
		{
			QueryRuleDatabaseManager.RemoveBestBet(bestBet);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "RemoveBestBet");
			throw;
		}
	}

	public void CommitBestBet(ref Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet)
	{
		try
		{
			QueryRuleDatabaseManager.CommitBestBet(ref bestBet);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "CommitBestBet");
			throw;
		}
	}

	public UserSegmentCollection GetUserSegments(SearchObjectFilter userSegmentFilter)
	{
		try
		{
			return QueryRuleDatabaseManager.GetUserSegments(userSegmentFilter);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetUserSegments");
			throw;
		}
	}

	public void RemoveUserSegment(UserSegment userSegment)
	{
		try
		{
			QueryRuleDatabaseManager.RemoveUserSegment(userSegment);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "RemoveUserSegment");
			throw;
		}
	}

	public void CommitUserSegment(ref UserSegment userSegment)
	{
		try
		{
			QueryRuleDatabaseManager.CommitUserSegment(ref userSegment);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "CommitUserSegment");
			throw;
		}
	}

	public void UpdateQueryRuleActiveStatus(QueryRule queryRule)
	{
		try
		{
			queryRule.ReparentChildren();
			QueryRuleDatabaseManager.UpdateQueryRuleActiveStatus(queryRule);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "ChangeQueryRuleActiveStatus");
			throw;
		}
	}

	public void CommitQueryRule(ref QueryRule queryRule)
	{
		try
		{
			queryRule.ReparentChildren();
			QueryRuleDatabaseManager.CommitQueryRule(ref queryRule);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "CommitQueryRule");
			throw;
		}
	}

	public void CommitQueryRuleGroup(ref QueryRuleGroup queryRuleGroup)
	{
		try
		{
			queryRuleGroup.ReparentChildren();
			QueryRuleDatabaseManager.CommitQueryRuleGroup(ref queryRuleGroup);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "CommitQueryRuleGroup");
			throw;
		}
	}

	public void RemoveQueryRuleGroup(QueryRuleGroup queryRuleGroup)
	{
		try
		{
			queryRuleGroup.ReparentChildren();
			QueryRuleDatabaseManager.RemoveQueryRuleGroup(queryRuleGroup);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "RemoveQueryRuleGroup");
			throw;
		}
	}

	public QueryRuleGroupCollection GetQueryRuleGroups(SearchObjectFilter queryRuleGroupFilter)
	{
		try
		{
			return QueryRuleDatabaseManager.GetQueryRuleGroups(queryRuleGroupFilter);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetQueryRuleGroups");
			throw;
		}
	}

	public QueryRuleGroupCollection GetQueryRuleGroupsBatched(SearchObjectFilter queryRuleGroupFilter, int batchSize, int start, out int totalRuleGroups)
	{
		try
		{
			return QueryRuleDatabaseManager.GetQueryRuleGroupsBatched(queryRuleGroupFilter, batchSize, start, out totalRuleGroups);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetQueryRuleGroupsBatched");
			throw;
		}
	}

	public IEnumerable<string> GetExistingResultTableTypes(SearchObjectFilter queryRuleFilter)
	{
		try
		{
			return QueryRuleDatabaseManager.GetExistingResultTableTypes(queryRuleFilter);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetExistingResultTableTypes");
			throw;
		}
	}

	public ScopesManagerInfo GetScopesManagerInfo()
	{
		try
		{
			return ScopesAdministrationDatabase.GetScopesManagerInfo();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747881u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopesManagerInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public VolatileScopesManagerInfo GetVolatileScopesManagerInfo()
	{
		try
		{
			return ScopesAdministrationDatabase.GetVolatileScopesManagerInfo();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747882u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetVolatileScopesManagerInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetScopesManagerInfo(ScopesManagerInfo scopesManagerInfo)
	{
		try
		{
			ThrowIfNotSearchAdmin();
			DataVerification.ThrowIfNull(scopesManagerInfo, "scopesManagerInfo");
			ScopesAdministrationDatabase.SetScopesManagerInfo(scopesManagerInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747883u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetScopesManagerInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void StartScopesCompilation()
	{
		try
		{
			ThrowIfNotSearchAdmin();
			ScopesAdministrationDatabase.StartScopesCompilation();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747884u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::StartScopesCompilation--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetScopesCount()
	{
		try
		{
			ThrowIfNotSearchAdmin();
			return ScopesAdministrationDatabase.GetScopesCount();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747885u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopesCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetVisibleScopesCount()
	{
		try
		{
			ThrowIfNotSearchAdmin();
			return ScopesAdministrationDatabase.GetVisibleScopesCount();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747886u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetVisibleScopesCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<ScopeInfo> GetScopesInfo()
	{
		try
		{
			return ScopesAdministrationDatabase.GetScopesInfo();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747887u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopesInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<ScopeInfo> GetScopesForConsumer(string consumerName)
	{
		try
		{
			return ScopesAdministrationDatabase.GetScopesForConsumer(consumerName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747888u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopesForConsumer--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<ScopeInfo> GetUnusedScopesForConsumer(string consumerName)
	{
		try
		{
			return ScopesAdministrationDatabase.GetUnusedScopesForConsumer(consumerName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747889u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetUnusedScopesForConsumer--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetScopeIDFromName(string consumerName, string name)
	{
		try
		{
			return ScopesAdministrationDatabase.GetScopeIDFromName(consumerName, name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747890u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopeIDFromName--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetDisplayGroupsCount()
	{
		try
		{
			return ScopesAdministrationDatabase.GetDisplayGroupsCount();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747891u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetDisplayGroupsCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<DisplayGroupInfo> GetDisplayGroupsInfo()
	{
		try
		{
			return ScopesAdministrationDatabase.GetDisplayGroupsInfo();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747892u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetDisplayGroupsInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<DisplayGroupInfo> GetDisplayGroupsForConsumer(string consumerName)
	{
		try
		{
			return ScopesAdministrationDatabase.GetDisplayGroupsForConsumer(consumerName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747893u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetDisplayGroupsForConsumer--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetDisplayGroupIDFromName(string consumerName, string name)
	{
		try
		{
			return ScopesAdministrationDatabase.GetDisplayGroupIDFromName(consumerName, name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747894u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetDisplayGroupIDFromName--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int AddScope(ScopeInfo scopeInfo, out int statusCode)
	{
		try
		{
			DataVerification.ThrowIfNull(scopeInfo, "scopeInfo");
			if (scopeInfo.ConsumerName.Equals("shared"))
			{
				ThrowIfNotSearchAdmin();
			}
			return ScopesAdministrationDatabase.AddScope(scopeInfo, out statusCode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747895u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddScope--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void DropScope(int scopeId)
	{
		try
		{
			ScopesAdministrationDatabase.DropScope(scopeId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747896u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DropScope--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<int> GetContainingDisplayGroups(int scopeId)
	{
		try
		{
			return ScopesAdministrationDatabase.GetContainingDisplayGroups(scopeId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747897u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetContainingDisplayGroups--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ScopeInfo GetScopeInfo(int scopeId)
	{
		try
		{
			return ScopesAdministrationDatabase.GetScopeInfo(scopeId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684747898u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopeInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ScopeInfo GetVolatileScopeInfo(int scopeId)
	{
		try
		{
			return ScopesAdministrationDatabase.GetVolatileScopeInfo(scopeId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748080u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetVolatileScopeInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetScopeInfo(ScopeInfo scopeInfo)
	{
		try
		{
			DataVerification.ThrowIfNull(scopeInfo, "scopeInfo");
			if (scopeInfo.ConsumerName.Equals("shared"))
			{
				ThrowIfNotSearchAdmin();
			}
			ScopesAdministrationDatabase.SetScopeInfo(scopeInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748081u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetScopeInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetRulesCount(int scopeId, out int statusCode)
	{
		try
		{
			return ScopesAdministrationDatabase.GetRulesCount(scopeId, out statusCode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748082u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetRulesCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<RuleInfo> GetRulesInfo(int scopeId, out int statusCode)
	{
		try
		{
			return ScopesAdministrationDatabase.GetRulesInfo(scopeId, out statusCode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748083u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetRulesInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int AddRule(RuleInfo ruleInfo, int scopeId)
	{
		try
		{
			DataVerification.ThrowIfNull(ruleInfo, "ruleInfo");
			return ScopesAdministrationDatabase.AddRule(ruleInfo, scopeId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748084u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddRule--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void DropRule(int ruleId)
	{
		try
		{
			ScopesAdministrationDatabase.DropRule(ruleId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748085u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DropRule--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public RuleInfo GetRuleInfo(int ruleId)
	{
		try
		{
			return ScopesAdministrationDatabase.GetRuleInfo(ruleId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748086u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetRuleInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetRuleInfo(RuleInfo ruleInfo)
	{
		try
		{
			DataVerification.ThrowIfNull(ruleInfo, "ruleInfo");
			ScopesAdministrationDatabase.SetRuleInfo(ruleInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748087u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetRuleInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int AddDisplayGroup(DisplayGroupInfo displayGroupInfo, out int statusCode)
	{
		try
		{
			DataVerification.ThrowIfNull(displayGroupInfo, "displayGroupInfo");
			return ScopesAdministrationDatabase.AddDisplayGroup(displayGroupInfo, out statusCode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748088u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddDisplayGroup--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void DropDisplayGroup(int displayGroupId)
	{
		try
		{
			ScopesAdministrationDatabase.DropDisplayGroup(displayGroupId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748089u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DropDisplayGroup--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public DisplayGroupInfo GetDisplayGroupInfo(int displayGroupId)
	{
		try
		{
			return ScopesAdministrationDatabase.GetDisplayGroupInfo(displayGroupId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748129u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetDisplayGroupInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetDisplayGroupInfo(DisplayGroupInfo displayGroupInfo)
	{
		try
		{
			DataVerification.ThrowIfNull(displayGroupInfo, "displayGroupInfo");
			ScopesAdministrationDatabase.SetDisplayGroupInfo(displayGroupInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748130u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetDisplayGroupInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<int> GetDisplayGroupListInfo(int displayGroupId)
	{
		try
		{
			return ScopesAdministrationDatabase.GetDisplayGroupListInfo(displayGroupId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748131u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetDisplayGroupListInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetDisplayGroupListInfo(int displayGroupId, List<int> scopeIds)
	{
		try
		{
			DataVerification.ThrowIfNull(scopeIds, "scopeIds");
			ScopesAdministrationDatabase.SetDisplayGroupListInfo(displayGroupId, scopeIds);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748132u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetDisplayGroupListInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void DeleteConsumer(string consumerName)
	{
		try
		{
			DataVerification.ThrowIfInvalidString(consumerName, "consumerName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty, int.MaxValue);
			ScopesAdministrationDatabase.DropConsumer(consumerName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748133u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DeleteConsumer--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int AddConsumer(string consumerName)
	{
		try
		{
			DataVerification.ThrowIfInvalidString(consumerName, "consumerName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty, int.MaxValue);
			return ScopesAdministrationDatabase.AddConsumer(consumerName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748134u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddConsumer--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public string GetSearchApplicationDisplayName()
	{
		try
		{
			return ((SPPersistedObject)this).DisplayName;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748135u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSearchApplicationDisplayName--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<string> GetConsumers()
	{
		try
		{
			return ScopesAdministrationDatabase.GetConsumers();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748136u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetConsumers--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetScopeRowCount(string scopeName, Guid consumerId)
	{
		return GetRowCountForQuery("scope:\"" + ScopesManager.EncodeForUseAsQueryLiteral(scopeName) + "\"", scopeName, consumerId);
	}

	private int GetRowCountForQuery(string query, string scopeName, Guid consumerId)
	{
		try
		{
			KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties(setDefaults: true);
			keywordQueryProperties.SiteId = consumerId;
			keywordQueryProperties.SelectProperties.Add("WorkId");
			keywordQueryProperties.SelectProperties.Add("Title");
			keywordQueryProperties.ContractVersion = SPSearchUtility.O14ContractVersion;
			Guid guid = Guid.NewGuid();
			keywordQueryProperties.Id = guid.ToString();
			keywordQueryProperties.CorrelationId = ULS.CorrelationGetVisibleID();
			keywordQueryProperties.QueryText = query;
			keywordQueryProperties.EnableQueryRules = false;
			keywordQueryProperties.BypassResultTypes = true;
			keywordQueryProperties.ProcessBestBets = false;
			keywordQueryProperties.ProcessPersonalFavorites = false;
			ScopeCache scopeCache = ScopeCache.GetScopeCache(this);
			ScopeInformation scope = null;
			scopeCache.TryGetSharedScope(0, out scope);
			Guid sourceId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
			if (scope.Name.Equals(scopeName))
			{
				sourceId = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
			}
			keywordQueryProperties.SourceId = sourceId;
			ResultTableCollection resultTableCollection = Execute(keywordQueryProperties);
			return resultTableCollection.Filter(guid.ToString(), "TableType", KnownTableTypes.RelevantResults).FirstOrDefault()?.TotalRows ?? 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetScopeRowCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetUrlRuleCount(string matchString)
	{
		return GetRowCountForQuery("site:\"" + ScopesManager.EncodeForUseAsQueryLiteral(matchString) + "\"", string.Empty, Guid.Empty);
	}

	public int GetPropertyQueryRuleCount(string propertyName, string propertyValue)
	{
		return GetRowCountForQuery(propertyName + "=\"" + ScopesManager.EncodeForUseAsQueryLiteral(propertyValue) + "\"", string.Empty, Guid.Empty);
	}

	public string GetContentSourceNameFromID(int contentSourceID)
	{
		try
		{
			Content content = new Content(this);
			ContentSource contentSource = content.ContentSources[contentSourceID];
			return contentSource.Name;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1975262u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetContentSourceNameFromID--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<string> GetContentSourceNames()
	{
		try
		{
			Content content = new Content(this);
			List<string> list = new List<string>();
			foreach (ContentSource contentSource in content.ContentSources)
			{
				list.Add(contentSource.Name);
			}
			return list;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetContentSourceNames--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public List<string> GetChangedConsumers(ref long lastChangeTimeStamp)
	{
		try
		{
			return ScopesAdministrationDatabase.GetChangedConsumers(ref lastChangeTimeStamp);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748142u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetChangedConsumers--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ConsumerInfo GetConsumerInformation(string consumerName)
	{
		try
		{
			return ScopesAdministrationDatabase.GetConsumerInformation(consumerName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748143u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetConsumerInformation--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public string GetSearchApplicationName()
	{
		try
		{
			return ((SPPersistedObject)this).Name;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748144u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSearchApplicationName--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Keyword GetSpecialTerm(string term, string consumerGroupId)
	{
		try
		{
			return SpecialTermDatabase.GetSpecialTerm(term, consumerGroupId);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748145u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSpecialTerm--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SpecialTerm_NotFound, StringResourceManager.GetString(LocStringId.SpecialTerm_NotFound)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSpecialTerm--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public void AddSpecialTerm(ref Keyword term, string consumerGroupId)
	{
		try
		{
			SpecialTermDatabase.AddSpecialTerm(ref term, consumerGroupId);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748147u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddSpecialTerm--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SpecialTerm_DuplicateError, string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), term.Term)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748148u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddSpecialTerm--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfo(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		try
		{
			return SpecialTermDatabase.GetSpecialTermsInfo(view, filter, value, consumerGpId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748149u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSpecialTermsInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetSpecialTermsCount(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		try
		{
			return SpecialTermDatabase.GetSpecialTermsCount(view, filter, value, consumerGpId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748150u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSpecialTermsCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void DropSpecialTerm(Keyword term)
	{
		try
		{
			SpecialTermDatabase.DropSpecialTerm(term);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748151u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DropSpecialTerm--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetSpecialTermInfo(Keyword term, string consumerGpId)
	{
		try
		{
			SpecialTermDatabase.SetSpecialTermInfo(term, consumerGpId);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748152u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetSpecialTermInfo--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SpecialTerm_DuplicateError, string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), term.Term)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748153u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetSpecialTermInfo--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfoForBestBet(BestBet parentBestBet)
	{
		try
		{
			return SpecialTermDatabase.GetSpecialTermsInfoForBestBet(parentBestBet);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748154u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSpecialTermsInfoForBestBet--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetSpecialTermsCountForBestBet(BestBet parentBestBet)
	{
		try
		{
			return SpecialTermDatabase.GetSpecialTermsCountForBestBet(parentBestBet);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748336u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSpecialTermsCountForBestBet--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public BestBet GetBestBet(Uri url, string consumerGpId)
	{
		try
		{
			return SpecialTermDatabase.GetBestBet(url, consumerGpId);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748337u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBet--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.BestBet_NotFound, StringResourceManager.GetString(LocStringId.BestBet_NotFound)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748338u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBet--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public BestBet GetBestBetForSpecialTerm(Uri url, Keyword parentSpecialTerm, string consumerGpId)
	{
		try
		{
			return SpecialTermDatabase.GetBestBetForSpecialTerm(url, parentSpecialTerm, consumerGpId);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748339u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetForSpecialTerm--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.BestBet_NotFound, StringResourceManager.GetString(LocStringId.BestBet_NotFound)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748340u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetForSpecialTerm--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public void AddNewBestBet(ref BestBet bestBet, Keyword specialTerm, int order, string consumerGpId)
	{
		try
		{
			SpecialTermDatabase.AddBestBet(ref bestBet, specialTerm, order, consumerGpId);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748341u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddBestBet--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.BestBet_OrderDuplicationError, StringResourceManager.GetString(LocStringId.BestBet_OrderDuplicationError)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748342u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddBestBet--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public void AddBestBetLink(BestBet bestBet, Keyword parentSpecialTerm, int order)
	{
		try
		{
			SpecialTermDatabase.AddBestBetLink(bestBet, parentSpecialTerm, order);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748343u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddBestBetLink--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.BestBet_OrderDuplicationError, StringResourceManager.GetString(LocStringId.BestBet_OrderDuplicationError)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748344u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddBestBetLink--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public void RemoveBestBetLink(Keyword parentSpecialTerm, BestBet bestBet)
	{
		try
		{
			SpecialTermDatabase.RemoveBestBetLink(parentSpecialTerm, bestBet);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748345u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::RemoveBestBetLink--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Dictionary<Uri, BestBet> GetBestBetsInfoForSpecialTerm(Keyword st, ref ArrayList bestBetIds)
	{
		try
		{
			return SpecialTermDatabase.GetBestBetsInfoForSpecialTerm(st, ref bestBetIds);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748385u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetsInfoForSpecialTerm--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetBestBetsCountForSpecialTerm(Keyword st)
	{
		try
		{
			return SpecialTermDatabase.GetBestBetsCountForSpecialTerm(st);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748386u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetsCountForSpecialTerm--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ArrayList GetBestBetsOrderInfoForSpecialTerm(Keyword st)
	{
		try
		{
			return SpecialTermDatabase.GetBestBetsOrderInfoForSpecialTerm(st);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748387u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetsOrderInfoForSpecialTerm--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Dictionary<Uri, BestBet> GetBestBetsInfo(BestBetFilter filter, string value, string consumerGpId)
	{
		try
		{
			return SpecialTermDatabase.GetBestBetsInfo(filter, value, consumerGpId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748388u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetsInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public int GetBestBetsCount(BestBetFilter filter, string value, string consumerGpId)
	{
		try
		{
			return SpecialTermDatabase.GetBestBetsCount(filter, value, consumerGpId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748389u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetBestBetsCount--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void SetBestBetInfo(BestBet bestBet, string consumerGpId)
	{
		try
		{
			SpecialTermDatabase.SetBestBetInfo(bestBet, consumerGpId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748390u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::SetBestBetInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void UpdateBestBetsOrder(Keyword parentSpecialTerm, ArrayList bestBetIds)
	{
		try
		{
			SpecialTermDatabase.UpdateBestBetsOrder(parentSpecialTerm, bestBetIds);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748391u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::UpdateBestBetsOrder--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Synonym GetSynonym(string term, Keyword parentSpecialTerm)
	{
		try
		{
			return SpecialTermDatabase.GetSynonym(term, parentSpecialTerm);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748392u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSynonym--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.Synonym_NotFound, StringResourceManager.GetString(LocStringId.Synonym_NotFound)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748393u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSynonym--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public int GetSynonymsCountForSpecialTerm(Keyword parentSpecialTerm)
	{
		try
		{
			return SpecialTermDatabase.GetSynonymsCountForSpecialTerm(parentSpecialTerm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748394u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSynonymsCountForSpecialTerm--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void AddSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		try
		{
			SpecialTermDatabase.AddSynonym(syn, parentSpecialTerm);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1684748395u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddSynonym--Exception: {0}", ex.ToString());
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SpecialTerm_DuplicateError, string.Format(StringResourceManager.GetString(LocStringId.SpecialTerm_DuplicateError), syn.Term)));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684748396u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::AddSynonym--Exception: {0}", ex2.ToString());
			throw;
		}
	}

	public void DropSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		try
		{
			SpecialTermDatabase.DropSynonym(syn, parentSpecialTerm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748397u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::DropSynonym--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Dictionary<string, Synonym> GetSynonymsInfoSpecialTerm(Keyword parentSpecialTerm)
	{
		try
		{
			return SpecialTermDatabase.GetSynonymsInfoSpecialTerm(parentSpecialTerm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748398u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSynonymsInfoSpecialTerm--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void AddResultSource(SourceRecord source)
	{
		try
		{
			QueryPipelineDatabase.AddResultSource(source);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "AddResultSource");
			throw;
		}
	}

	public void DeleteResultSource(string sourceName, SearchObjectOwner owner)
	{
		try
		{
			QueryPipelineDatabase.DeleteResultSource(sourceName, owner);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "DeleteResultSource");
			throw;
		}
	}

	public SourceRecord UpdateResultSource(SourceRecord source)
	{
		try
		{
			return QueryPipelineDatabase.UpdateResultSource(source);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "UpdateResultSource");
			throw;
		}
	}

	public DateTime? UpdateResultSourceActiveValue(Guid sourceId, SearchObjectOwner owner, bool active)
	{
		try
		{
			return QueryPipelineDatabase.UpdateResultSourceActiveValue(sourceId, owner, active);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "UpdateResultSourceActiveValue");
			throw;
		}
	}

	public SourceRecord GetResultSourceById(Guid sourceId, SearchObjectOwner owner)
	{
		try
		{
			return QueryPipelineDatabase.GetResultSourceById(sourceId, owner);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetResultSourceById");
			throw;
		}
	}

	public SourceRecord GetResultSourceByName(string name, SearchObjectOwner owner)
	{
		try
		{
			return QueryPipelineDatabase.GetResultSourceByName(name, owner);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetResultSourceByName");
			throw;
		}
	}

	public List<SourceRecord> GetResultSourceList(SearchObjectFilter filter, bool includeInactive)
	{
		try
		{
			return QueryPipelineDatabase.GetResultSourceList(filter, includeInactive);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetResultSourceList");
			throw;
		}
	}

	public List<SourceRecord> GetResultSourceListWithDefault(SearchObjectFilter filter, bool includeInactive, out SourceRecord defaultSource)
	{
		try
		{
			return QueryPipelineDatabase.GetResultSourceListWithDefault(filter, includeInactive, out defaultSource);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetResultSourceList");
			throw;
		}
	}

	public SourceRecord GetDefaultResultSource(SearchObjectOwner owner)
	{
		try
		{
			return QueryPipelineDatabase.GetDefaultResultSource(owner);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetDefaultResultSource");
			throw;
		}
	}

	public SourceRecord UpdateDefaultResultSource(Guid sourceId, SearchObjectOwner owner)
	{
		try
		{
			return QueryPipelineDatabase.UpdateDefaultResultSource(sourceId, owner);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetDefaultResultSource");
			throw;
		}
	}

	public List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider> GetSearchProviderList()
	{
		try
		{
			return QueryPipelineDatabase.GetSearchProviderList();
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetSearchProviderList");
			throw;
		}
	}

	public IDictionary<Guid, string> GetResultSourceNamesByIds(IEnumerable<Guid> sourceIds)
	{
		try
		{
			return QueryPipelineDatabase.GetResultSourceNamesByIds(sourceIds);
		}
		catch (Exception ex)
		{
			QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetResultSourceNamesByIds");
			throw;
		}
	}

	public long GetLastLocationConfigurationUpdate(long oldUpdateStamp)
	{
		try
		{
			return FederationDatabase.GetLastLocationConfigurationUpdate(oldUpdateStamp);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748399u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetLastLocationConfigurationUpdate--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public string GetLocationDescription(int id)
	{
		try
		{
			return FederationDatabase.GetLocationDescription(id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748400u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetLocationDescription--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void AddNewLocationConfiguration(LocationConfiguration configuration)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	public void UpdateLocationConfiguration(LocationConfiguration configuration)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	public void PutLocationVisualization(int id, Visualization visualization, bool shouldFirstDeleteAllVisualisations)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
	}

	public bool DeleteLocationConfiguration(int id)
	{
		LocationConfiguration.ThrowNotSupportedExceptionOnUpdateFromLegacyOM();
		return false;
	}

	public Dictionary<string, Visualization> GetSharepointLocationVisualizations(int id)
	{
		try
		{
			return FederationDatabase.GetSharepointLocationVisualizations(id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748405u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSharepointLocationVisualizations--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Dictionary<string, Visualization> GetLocationVisualizations(int id)
	{
		try
		{
			return (Dictionary<string, Visualization>)FederationDatabase.GetLocationVisualisations(id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748406u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetLocationVisualizations--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public LocationConfiguration[] GetLocationConfigurations(out long lastUpdate, out bool useCrawlProxy)
	{
		try
		{
			return FederationDatabase.GetLocationConfigurations(out lastUpdate, out useCrawlProxy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748407u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetLocationConfigurations--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public SearchProxyInfo GetProxyInfo()
	{
		try
		{
			return new SearchProxyInfo(SearchService.UseCrawlProxyForFederation, SearchService.WebProxy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684748408u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetProxyInfo--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public ResultItemType AddResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		try
		{
			return type.SaveToDatabase(ResultItemTypeDatabase);
		}
		catch (Exception ex)
		{
			if (WrapExceptionsForProxy)
			{
				QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "AddResultItemType");
			}
			throw;
		}
	}

	public ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? internalID, SearchObjectOwner owner, bool IncludeHigherLevel, bool WrapExceptionsForProxy = false)
	{
		try
		{
			return ResultItemTypeDatabase.GetResultItemTypes(id, internalID, owner, IncludeHigherLevel);
		}
		catch (Exception ex)
		{
			if (WrapExceptionsForProxy)
			{
				QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "GetResultItemTypes");
			}
			throw;
		}
	}

	public ResultItemType UpdateResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		try
		{
			return type.SaveToDatabase(ResultItemTypeDatabase);
		}
		catch (Exception ex)
		{
			if (WrapExceptionsForProxy)
			{
				QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "UpdateResultItemType");
			}
			throw;
		}
	}

	public void DeleteResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		try
		{
			type.DropFromDatabase(ResultItemTypeDatabase);
		}
		catch (Exception ex)
		{
			if (WrapExceptionsForProxy)
			{
				QueryPipelineErrorHandler.HandleKnownQueryPipelineExceptionsInSsa(ex, "DeleteResultItemType");
			}
			throw;
		}
	}

	public bool IsAnyResultItemTypeChanged(DateTime since, out DateTime nextModifiedSince)
	{
		try
		{
			return ResultItemTypeDatabase.IsAnyModified(since, out nextModifiedSince);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1955660u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::ResultItemTypeDatabase.IsAnyModified--Exception: {0}", ex);
			throw;
		}
	}

	public UserPreferenceSerializeHelper GetUserPreferenceSerializeHelper(byte[] userID)
	{
		try
		{
			SqlSession searchSettingsStoreSqlSession = SearchSettingsStoreSqlSession;
			return UserPreferenceSerializeHelper.GetUserPreferenceSerializeHelper(searchSettingsStoreSqlSession, Guid.Empty, userID);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701590633u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetUserPreferenceSerializeHelper--Exception: {0}", ex);
			throw;
		}
	}

	public int SetUserPreferenceSerializeHelper(byte[] userID, UserPreferenceSerializeHelper preference)
	{
		try
		{
			SqlSession searchSettingsStoreSqlSession = SearchSettingsStoreSqlSession;
			return UserPreferenceSerializeHelper.SetUserPreferenceSerializeHelper(searchSettingsStoreSqlSession, userID, preference);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701590634u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::SetUserPreferenceSerializeHelper--Exception: {0}", ex);
			throw;
		}
	}

	public UserPreferenceSerializeHelper GetUserPreferenceSerializeHelperForTenant(Guid tenantId, byte[] userID)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("GetUserPreferenceSerializeHelperForTenant", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				SqlSession searchSettingsStoreSqlSession = SearchSettingsStoreSqlSession;
				return UserPreferenceSerializeHelper.GetUserPreferenceSerializeHelper(searchSettingsStoreSqlSession, tenantId, userID);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2142792u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetUserPreferenceSerializeHelpert--Exception: {0}", ex);
			throw;
		}
	}

	public int SetUserPreferenceSerializeHelperSuggestionSettings(Guid tenantId, byte[] userID, string strUserName, bool fEnableQuerySuggestions, bool fEnablePersonalSuggestions, UserPreferenceSerializeHelper preference)
	{
		try
		{
			SqlSession searchSettingsStoreSqlSession = SearchSettingsStoreSqlSession;
			return UserPreferenceSerializeHelper.SetUserPreferenceSerializeHelper(searchSettingsStoreSqlSession, tenantId, userID, strUserName, fEnableQuerySuggestions, fEnablePersonalSuggestions, preference);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1679440u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::SetUserPreferenceSerializeHelperSuggestionSettings--Exception: {0}", ex);
			throw;
		}
	}

	public int ClearUserClickHistory(Guid tenantId, byte[] userID, string strUserName, UserPreferenceSerializeHelper preference)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(4794591u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::ClearUserClickHistory called for user '{0}'", strUserName);
		}
		try
		{
			SqlSession searchSettingsStoreSqlSession = SearchSettingsStoreSqlSession;
			return UserPreferenceSerializeHelper.ClearUserClickHistory(searchSettingsStoreSqlSession, tenantId, userID, strUserName, preference);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(833614u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::ClearUserClickHistory--Exception: {0}", ex);
			throw;
		}
	}

	internal static string GetTenantUserKey(string tenantId, string userName)
	{
		return tenantId + "|" + userName;
	}

	public List<AuthorityPage> GetAuthorityPages(SearchObjectOwner owner)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		return ranking.GetAuthorityPages();
	}

	public void AddAuthorityPage(SearchObjectOwner owner, string url, int level)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		EnsureSearchObjectOwner(owner);
		ranking.AddAuthorityPage(url, level);
	}

	public void DeleteAuthorityPage(SearchObjectOwner owner, string url)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		try
		{
			string url2 = Uri.UnescapeDataString(url);
			ranking.DeleteAuthorityPage(url2);
		}
		catch (Exception)
		{
		}
		ranking.DeleteAuthorityPage(url);
	}

	public void UpdateAuthorityPageUrl(SearchObjectOwner owner, string oldUrl, string newUrl)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.UpdateAuthorityPageUrl(oldUrl, newUrl);
	}

	public List<DemotedSite> GetDemotedSites(SearchObjectOwner owner)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		return ranking.GetDemotedSites();
	}

	public void AddDemotedSite(SearchObjectOwner owner, string url)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		EnsureSearchObjectOwner(owner);
		ranking.AddDemotedSite(url);
	}

	public void DeleteDemotedSite(SearchObjectOwner owner, string url)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.DeleteDemotedSite(url);
	}

	public List<string> GetQuerySuggestionCandidates(SearchObjectOwner owner, Guid sourceId)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		return ranking.GetQuerySuggestionCandidates(sourceId);
	}

	public List<int> GetLanguageResources(SearchObjectOwner owner)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		return ranking.GetLanguageResources();
	}

	public List<LanguageResourcePhrase> GetLanguagePhrases(SearchObjectOwner owner, LanguageResourceType type, CultureInfo culture)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		return ranking.GetLanguagePhrases(type, culture);
	}

	public void AddLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.AddLanguageResourcePhrase(languageResourcePhrase);
	}

	public void RemoveLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.RemoveLanguageResourcePhrase(languageResourcePhrase);
	}

	public List<RankingModel> GetRankingModels(SearchObjectOwner owner, RankingFilter rankingFilter)
	{
		Ranking ranking = new Ranking(this, rankingFilter, owner);
		return ranking.GetRankingModels();
	}

	public void AddRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.AddRankingModel(model);
	}

	public void UpdateRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.UpdateRankingModel(model);
	}

	public void RemoveRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.RemoveRankingModel(model);
	}

	public void MakeDefaultRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		Ranking ranking = new Ranking(this, RankingFilter.Administration, owner);
		ranking.MakeDefault(model);
	}

	public int GetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, out SiteSettingsUpgradeStatus status)
	{
		int num = -1;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSiteCollectionUpgradeStatus");
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = spSiteId;
			sqlCommand.Parameters.Add("@Timeout", SqlDbType.SmallInt).Value = minutesBeforeAbortingUpgradeSiteSettings;
			sqlCommand.Parameters.Add("@UpgradeStatus", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
			SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
			status = (SiteSettingsUpgradeStatus)(short)sqlCommand.Parameters["@UpgradeStatus"].Value;
			return (int)sqlCommand.Parameters["@ReturnValue"].Value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394831u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetSiteCollectionUpgradeStatus--Exception: {0}", ex);
			throw;
		}
	}

	public int SetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, SiteSettingsUpgradeStatus status, int statusChangeSequence, out SiteSettingsUpgradeStatus originalStatus, out int newStatusChangeSequence)
	{
		int num = -1;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetSiteCollectionUpgradeStatus");
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = spSiteId;
			sqlCommand.Parameters.Add("@Timeout", SqlDbType.SmallInt).Value = minutesBeforeAbortingUpgradeSiteSettings;
			sqlCommand.Parameters.Add("@NewUpgradeStatus", SqlDbType.SmallInt).Value = status;
			sqlCommand.Parameters.Add("@StatusChangeSequence", SqlDbType.Int).Value = statusChangeSequence;
			sqlCommand.Parameters.Add("@OriginalUpgradeStatus", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add("@NewStatusChangeSequence", SqlDbType.Int).Direction = ParameterDirection.Output;
			SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
			originalStatus = (SiteSettingsUpgradeStatus)(short)sqlCommand.Parameters["@OriginalUpgradeStatus"].Value;
			newStatusChangeSequence = (int)sqlCommand.Parameters["@NewStatusChangeSequence"].Value;
			return (int)sqlCommand.Parameters["@ReturnValue"].Value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394832u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::SetSiteCollectionUpgradeStatus--Exception: {0}", ex);
			throw;
		}
	}

	public AlertManagerInfo GetSearchAlertManagerInfo()
	{
		try
		{
			AlertManagerInfo alertManagerInfo = new AlertManagerInfo();
			alertManagerInfo.SearchAlertsEnabled = AlertsEnabled;
			alertManagerInfo.SearchAlertNotificationQuota = AlertNotificationQuota;
			alertManagerInfo.SearchAlertNotificationFormatVersion = alertNotificationFormatVersion;
			return alertManagerInfo;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718641200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSearchAlertManagerInfo--Exception: {0}", ex);
			throw;
		}
	}

	public string GetSearchAlertNotificationFormat()
	{
		try
		{
			return alertNotificationFormat;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718641201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::GetSearchAlertNotificationFormat--Exception: {0}", ex);
			throw;
		}
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappings(SearchObjectOwner owner)
	{
		return QueryClientTypeDatabaseManager.GetQueryClientTypeMappings(owner);
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingById(int clientTypeId, SearchObjectOwner owner)
	{
		return QueryClientTypeDatabaseManager.GetQueryClientTypeMappingById(clientTypeId, owner);
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingByName(string clientType, SearchObjectOwner owner)
	{
		return QueryClientTypeDatabaseManager.GetQueryClientTypeMappingByName(clientType, owner);
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappingsByThrottlingTier(QueryThrottlingTier tier, SearchObjectOwner owner)
	{
		return QueryClientTypeDatabaseManager.GetQueryClientTypeMappingsByThrottlingTier(tier, owner);
	}

	public void CommitQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		QueryClientTypeDatabaseManager.CommitQueryClientTypeMapping(clientTypeMapping);
	}

	public void DeleteQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		QueryClientTypeDatabaseManager.DeleteQueryClientTypeMapping(clientTypeMapping);
	}

	public bool IsQueryThrottlingEnabled()
	{
		if (!latencyBasedQueryThrottling && !cpuBasedQueryThrottling)
		{
			return loadBasedQueryThrottling;
		}
		return true;
	}

	public void SendAnalyticsUsageEventsToEventStore(IList<AnalyticsUsageEvent> entriesList)
	{
		AnalyticsServiceApplicationImpl.SendAnalyticsUsageEventsToEventStore(entriesList);
	}

	public void SendAnalyticsUsageEvents(IList<AnalyticsUsageEvent> entriesList)
	{
		AnalyticsServiceApplicationImpl.SendAnalyticsUsageEvents(entriesList);
	}

	public void SendAnalyticsSignals(IList<AnalyticsSignal> signals)
	{
		AnalyticsServiceApplicationImpl.SendAnalyticsSignals(signals);
	}

	public SignalStoreResult SendAnalyticsSignals(IList<AnalyticsSignal> signals, SignalStoreArguments arguments)
	{
		return AnalyticsServiceApplicationImpl.SendAnalyticsSignals(signals, arguments);
	}

	public string GetQueryTermsForUser(string userName, Guid tenantId, DateTime startTime)
	{
		return AnalyticsServiceApplicationImpl.GetQueryTermsForUser(userName, tenantId, startTime);
	}

	public AnalyticsItemData GetAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId)
	{
		return AnalyticsServiceApplicationImpl.GetAnalyticsItemData(eventType, tenantId, siteId, itemId);
	}

	public IList<AnalyticsItemData> GetAnalyticsItemsData(int eventType, Guid tenantId, Guid siteId, IList<string> itemIds)
	{
		return AnalyticsServiceApplicationImpl.GetAnalyticsItemsData(eventType, tenantId, siteId, itemIds);
	}

	public AnalyticsItemDataBatch GetGlobalAnalyticsItemDataBatch(int eventType, DateTime since, int batchSize, ContinuationTokenItemData token)
	{
		return AnalyticsServiceApplicationImpl.GetGlobalAnalyticsItemDataBatch(eventType, since, batchSize, token);
	}

	public AnalyticsItemData GetRollupAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, Guid scopeId)
	{
		return AnalyticsServiceApplicationImpl.GetRollupAnalyticsItemData(eventType, tenantId, siteId, scopeId);
	}

	public AnalyticsItemData GetTenantAnalyticsItemData(int eventType, Guid tenantId)
	{
		return AnalyticsServiceApplicationImpl.GetTenantAnalyticsItemData(eventType, tenantId);
	}

	public IList<QueryReportData> GetSearchReport(int reportType, Guid tenantId, Guid siteId, DateTime reportDate, bool bDaily, uint maxRows)
	{
		return AnalyticsServiceApplicationImpl.GetSearchReport(reportType, tenantId, siteId, reportDate, bDaily, maxRows);
	}

	public AnalyticsTenantSettingsData GetRawAnayticsTenantSettings(Guid tenantId)
	{
		return AnalyticsServiceApplicationImpl.GetRawAnayticsTenantSettings(tenantId);
	}

	public void UpsertRawAnalyticsTenantSettings(AnalyticsTenantSettingsData ts)
	{
		AnalyticsServiceApplicationImpl.UpsertRawAnalyticsTenantSettings(ts);
	}

	public void DeleteAnalyticsTenantSettings(Guid tenantId)
	{
		AnalyticsServiceApplicationImpl.DeleteAnalyticsTenantSettings(tenantId);
	}

	public AnalyticsTenantSettingsDataBatch GetRawAnalyticsTenantSettingsBatch(int batchSize, Guid lastTenantId)
	{
		return AnalyticsServiceApplicationImpl.GetRawAnalyticsTenantSettingsBatch(batchSize, lastTenantId);
	}

	public AnalyticsTenantConfig GetAnalyticsTenantConfiguration(Guid tenantId)
	{
		return AnalyticsServiceApplicationImpl.GetAnalyticsTenantConfiguration(tenantId);
	}

	public AnalyticsEventTypeDefinition GetAnalyticsEventTypeDefinition(Guid tenantId, int eventType)
	{
		return AnalyticsServiceApplicationImpl.GetAnalyticsEventTypeDefinition(tenantId, eventType);
	}

	public IList<AnalyticsEventTypeDefinition> GetAnalyticsEventTypeDefinitions(Guid tenantId, AnalyticsEventTypes filter)
	{
		return AnalyticsServiceApplicationImpl.GetAnalyticsEventTypeDefinitions(tenantId, filter);
	}

	public void DeleteAllUsageDataForTenant(Guid tenantId)
	{
		AnalyticsServiceApplicationImpl.DeleteAllUsageDataForTenant(tenantId);
	}

	public void DeleteRecommendationsDataForTenant(Guid tenantId)
	{
		AnalyticsServiceApplicationImpl.DeleteRecommendationsDataForTenant(tenantId);
	}

	public void DeleteStandardEventUsageDataForTenant(Guid tenantId, int eventType)
	{
		AnalyticsServiceApplicationImpl.DeleteStandardEventUsageDataForTenant(tenantId, eventType);
	}

	public void DeleteCustomEventUsageDataForTenant(Guid tenantId, Guid appEventTypeId)
	{
		AnalyticsServiceApplicationImpl.DeleteCustomEventUsageDataForTenant(tenantId, appEventTypeId);
	}

	public void DeleteStandardEventUsageDataForSite(Guid tenantId, Guid siteId, int eventType)
	{
		AnalyticsServiceApplicationImpl.DeleteStandardEventUsageDataForSite(tenantId, siteId, eventType);
	}

	public void DeleteCustomEventUsageDataForSite(Guid tenantId, Guid siteId, Guid appEventTypeId)
	{
		AnalyticsServiceApplicationImpl.DeleteCustomEventUsageDataForSite(tenantId, siteId, appEventTypeId);
	}

	internal override ISPScaleOutDatabaseMapProvider GetMapProvider()
	{
		return new SearchServiceApplicationMapProvider(this);
	}

	internal override void AttachDatabase(SPScaleOutDatabase database)
	{
		ULS.SendTraceTag(1671631u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "SearchServiceApplication.AttachDatabase start");
		SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = database as SearchAnalyticsReportingDatabase;
		if (!((SPPersistedObject)(object)searchAnalyticsReportingDatabase == (SPPersistedObject)null))
		{
			try
			{
				AnalyticsReportingDatabaseList.Add(searchAnalyticsReportingDatabase);
				AnalyticsReportingStores.Register(searchAnalyticsReportingDatabase);
				try
				{
					searchAnalyticsReportingDatabase.SynchronizeAccessRules(this);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(2623252u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "SearchServiceApplication.AttachDatabase ({0}). Syncronize SQL access failed. Can be ignored if the DB being attached already has all the required SQL permissions.", ((SPPersistedObject)database).Name);
					ULS.SendTraceTag(2623253u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "SearchServiceApplication.AttachDatabase Exception: '{0}'.", ex.Message);
				}
				((SPPersistedObject)this).Update();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1671632u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "SearchServiceApplication.AttachDatabase Exception: '{0}'.", ex2.Message);
				throw;
			}
		}
		ULS.SendTraceTag(1671633u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "SearchServiceApplication.AttachDatabase end");
	}

	internal override void DetachDatabase(SPScaleOutDatabase database)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1671634u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "SearchServiceApplication.DetachDatabase {0} ({1}) start", ((SPPersistedObject)database).Name, ((SPPersistedObject)database).Id);
		SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = null;
		foreach (SearchAnalyticsReportingDatabase analyticsReportingDatabase in AnalyticsReportingDatabaseList)
		{
			if (((SPPersistedObject)analyticsReportingDatabase).Id == ((SPPersistedObject)database).Id)
			{
				searchAnalyticsReportingDatabase = analyticsReportingDatabase;
				break;
			}
		}
		if ((SPPersistedObject)(object)searchAnalyticsReportingDatabase != (SPPersistedObject)null)
		{
			AnalyticsReportingDatabaseList.Remove(searchAnalyticsReportingDatabase);
			try
			{
				SettingsSearchApi.DeleteAnalyticsReportingStore(((SPPersistedObject)searchAnalyticsReportingDatabase).Id);
				AnalyticsReportingStores.ForceRefresh();
			}
			catch (KeyNotFoundException ex)
			{
				ULS.SendTraceTag(1671635u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "SearchServiceApplication.DetachDatabase ignoring {0}.", ex.GetType());
			}
			((SPPersistedObject)this).Update();
			ULS.SendTraceTag(1671636u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "SearchServiceApplication.DetachDatabase end");
			return;
		}
		ULS.SendTraceTag(909383u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Database to detach does not exist in the service application. Database name: {0}, Server: {1}", ((SPPersistedObject)database).Name, ((SPDatabase)database).NormalizedDataSource);
		throw new SPException(StringResourceManager.GetString(LocStringId.Analytics_ReportingDatabaseDoesNotExists));
	}

	internal override SPScaleOutDatabase CreateAndProvisionDatabase(SPDatabaseParameters databaseParameters)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(909384u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "CreateAndProvisionDatabase {0} start", databaseParameters.Database);
		SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = SearchAnalyticsReportingDatabase.CreateInstance(SPFarm.Local, databaseParameters, (SPDatabaseValidation)0);
		if (DoesDatabaseExist(((SPDatabase)searchAnalyticsReportingDatabase).NormalizedDataSource, ((SPPersistedObject)searchAnalyticsReportingDatabase).Name))
		{
			ULS.SendTraceTag(909385u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsReportingDatabase already exists {0}, {1}. Deleting the database object.", ((SPPersistedObject)searchAnalyticsReportingDatabase).Name, ((SPDatabase)searchAnalyticsReportingDatabase).NormalizedDataSource);
			((SPPersistedObject)searchAnalyticsReportingDatabase).Delete();
			throw new SPException(StringResourceManager.GetString(LocStringId.Analytics_ReportingDatabaseExists));
		}
		if (base.DeferUpgradeActions)
		{
			((SPPersistedUpgradableObject)searchAnalyticsReportingDatabase).ShouldDeferUpgradeActions = true;
			((SPPersistedUpgradableObject)searchAnalyticsReportingDatabase).Invalidate();
		}
		bool flag = ((SPDatabase)searchAnalyticsReportingDatabase).Exists && !((SPDatabase)searchAnalyticsReportingDatabase).IsEmpty();
		if (flag && !base.DeferUpgradeActions)
		{
			((SPPersistedUpgradableObject)searchAnalyticsReportingDatabase).NeedsUpgrade = true;
			if (!SPManager.PeekIsUpgradeRunning())
			{
				SPManager.Instance.RunUpgradeSession((IUpgradable)(object)searchAnalyticsReportingDatabase, false);
			}
			else
			{
				((SPPersistedUpgradableObject)searchAnalyticsReportingDatabase).Upgrade();
			}
		}
		searchAnalyticsReportingDatabase.Provision(flag);
		ULS.SendTraceTag(909386u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "CreateAndProvisionDatabase end");
		return searchAnalyticsReportingDatabase;
	}

	internal override IList<SPScaleOutDatabase> GetScaleOutDatabases()
	{
		ULS.SendTraceTag(909387u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "SearchServiceApplication (SearchAnalyticsReportingDatabase) GetScaleOutDatabases");
		List<SPScaleOutDatabase> list = new List<SPScaleOutDatabase>();
		foreach (SearchAnalyticsReportingDatabase analyticsReportingDatabase in AnalyticsReportingDatabases)
		{
			if ((SPPersistedObject)(object)analyticsReportingDatabase != (SPPersistedObject)null)
			{
				list.Add(analyticsReportingDatabase);
			}
		}
		return list;
	}

	private bool DoesDatabaseExist(string dataSource, string databaseName)
	{
		if (string.IsNullOrEmpty(dataSource) || string.IsNullOrEmpty(databaseName))
		{
			return false;
		}
		foreach (SearchAnalyticsReportingDatabase analyticsReportingDatabase in AnalyticsReportingDatabases)
		{
			if ((SPPersistedObject)(object)analyticsReportingDatabase != (SPPersistedObject)null && string.Compare(((SPDatabase)analyticsReportingDatabase).NormalizedDataSource, dataSource, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(((SPPersistedObject)analyticsReportingDatabase).Name, databaseName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public object GetSetting(string name)
	{
		return SearchSetting.GetSetting(name, SearchSettings);
	}

	public void UpdateSetting(string name, object value)
	{
		SearchSetting.UpdateSetting(name, value, SearchSettings);
	}

	public void RestoreDefaultSetting(string name)
	{
		SearchSetting.RestoreDefaultSetting(name, SearchSettings);
	}

	bool ISearchHealthMonitoringServiceApplication.RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer buffer)
	{
		foreach (AggregatedUIQueryLatencyDataBuffer value in buffer.AggregatedQueryTimings.Values)
		{
			ULSEvent.eventUIQueryTimingsReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, value.NumQueries, value.TotalQueryTimeMs, value.ExclusiveWebpartTimeMs, value.InclusiveWebpartTimeMs, value.TenantId, value.ApplicationType, value.ResultPageUrl, value.ImsFlow, value.CustomTags);
		}
		foreach (VerboseUIQueryLatencyDataBuffer value2 in buffer.VerboseQueryTimings.Values)
		{
			ULSEvent.eventUIQueryVerboseTimingsReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, value2.CorrelationId.ToString(), value2.QueryTerms, value2.Url, value2.TotalQueryTimeMs, value2.ExclusiveWebpartTimeMs, value2.InclusiveWebpartTimeMs);
		}
		if (!VerboseQueryMonitoring)
		{
			return VerboseQueryMonitoringOverallComponent();
		}
		return true;
	}

	bool ISearchHealthMonitoringServiceApplication.RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer buffer)
	{
		foreach (VerboseWebPartQueryLatencyDataBuffer verboseQueryTiming in buffer.VerboseQueryTimings)
		{
			ULSEvent.eventWebPartQueryTimingsReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, verboseQueryTiming.CorrelationId.ToString(), verboseQueryTiming.WebPartId.ToString(), verboseQueryTiming.WebPartTitle, verboseQueryTiming.ExclusiveWebpartTimeMs, verboseQueryTiming.InclusiveWebpartTimeMs);
		}
		if (!VerboseQueryMonitoring)
		{
			return VerboseQueryMonitoringOverallComponent();
		}
		return true;
	}

	bool ISearchHealthMonitoringServiceApplication.RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer buffer)
	{
		foreach (AggregatedOMQueryLatencyDataBuffer value in buffer.AggregatedQueryTimings.Values)
		{
			ULSEvent.eventOMQueryTimingsReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, value.NumQueries, value.TotalQueryTimeMs, value.IMSProxyTimeMs, value.QPTimeMs, value.TenantId, value.ApplicationType, value.ResultPageUrl, value.ImsFlow, value.CustomTags, value.Constellation);
		}
		foreach (Dictionary<int, AggregatedOMQueryLatencyDataBuffer> value2 in buffer.bucketedQueryTimings.Values)
		{
			foreach (AggregatedOMQueryLatencyDataBuffer value3 in value2.Values)
			{
				ULSEvent.eventOMQueryBucketTimingsReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, value3.NumQueries, value3.TotalQueryTimeMs, value3.IMSProxyTimeMs, value3.QPTimeMs, value3.TenantId, value3.ApplicationType, value3.ResultPageUrl, value3.ImsFlow, value3.CustomTags, value3.Constellation);
			}
		}
		foreach (VerboseOMQueryLatencyDataBuffer value4 in buffer.VerboseQueryTimings.Values)
		{
			ULSEvent.eventOMQueryVerboseTimingsReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, value4.CorrelationId.ToString(), value4.QueryTerms, value4.TotalQueryTimeMs, value4.IMSProxyTimeMs, value4.QPTimeMs, value4.QPMachine, value4.NumHitsRequested, value4.Constellation);
		}
		if (!VerboseQueryMonitoring)
		{
			return VerboseQueryMonitoringOverallComponent();
		}
		return true;
	}

	private bool VerboseQueryMonitoringOverallComponent()
	{
		bool result = VerboseQueryMonitoring;
		try
		{
			result = (bool)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerbose + "_Overall");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(906370u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::VerboseQueryMonitoringOverallComponent--Exception: {0}", ex.ToString());
		}
		return result;
	}

	bool ISearchHealthMonitoringServiceApplication.RecordQueryErrorEvent(QueryErrorDataBuffer buffer)
	{
		foreach (VerboseQueryErrorDataBuffer verboseQueryTiming in buffer.VerboseQueryTimings)
		{
			ULSEvent.eventQueryErrorReceived.Send(buffer.EventTime, ((SPPersistedObject)this).Id.ToString(), buffer.MachineName, verboseQueryTiming.CorrelationId.ToString(), verboseQueryTiming.Operation, verboseQueryTiming.Exception);
		}
		if (!VerboseQueryMonitoring)
		{
			return (bool)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerbose + "_Overall");
		}
		return true;
	}

	internal static void ReportQueryTags(Guid ssaId, QueryProperties properties, string eventOriginComponent, string constellation)
	{
		ULSEvent.eventQueryTags.Send(ssaId.ToString(), properties.CorrelationId.ToString(), properties.CorrelationId.ToString(), properties.PartitionId.ToString(), properties.ClientType, properties.ResultsUrl, "", properties.Id, properties.SourceId.ToString(), properties.QueryTag, eventOriginComponent ?? "OM", string.Empty, constellation);
	}

	public QueryHealthMonitoringSettings GetQueryHealthMonitoringSettings(string component)
	{
		QueryHealthMonitoringSettings queryHealthMonitoringSettings = new QueryHealthMonitoringSettings();
		try
		{
			queryHealthMonitoringSettings.LatencyTrendBucketMs = (int)GetSetting("Config:qhm_LatencyTrendBucketMs");
			queryHealthMonitoringSettings.LatencyTrendUseAggregation = (bool)GetSetting("Config:qhm_LatencyTrendUseAggregation");
			bool flag = string.Compare(component, "QueryTags", StringComparison.InvariantCultureIgnoreCase) == 0;
			queryHealthMonitoringSettings.VerboseQueryMonitoring = VerboseQueryMonitoring;
			if (!queryHealthMonitoringSettings.VerboseQueryMonitoring)
			{
				if (flag)
				{
					queryHealthMonitoringSettings.VerboseQueryMonitoring = VerboseQueryMonitoring;
					string[] queryHealthMonitoringConfigurableComponents = TraceDiagnosticsProvider.QueryHealthMonitoringConfigurableComponents;
					foreach (string text in queryHealthMonitoringConfigurableComponents)
					{
						if ((bool)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerbose + "_" + text))
						{
							queryHealthMonitoringSettings.VerboseQueryMonitoring = true;
							break;
						}
					}
				}
				else
				{
					queryHealthMonitoringSettings.VerboseQueryMonitoring = VerboseQueryMonitoring || (bool)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerbose + "_" + component);
				}
			}
			string text2 = (string)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerboseFilterValues);
			if (flag)
			{
				string[] queryHealthMonitoringConfigurableComponents2 = TraceDiagnosticsProvider.QueryHealthMonitoringConfigurableComponents;
				foreach (string text3 in queryHealthMonitoringConfigurableComponents2)
				{
					text2 += ";";
					text2 += (string)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerboseFilterValues + "_" + text3);
				}
			}
			else
			{
				text2 += ";";
				text2 += (string)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerboseFilterValues + "_" + component);
			}
			string[] array = text2.Split(';');
			string[] array2 = array;
			foreach (string text4 in array2)
			{
				if (string.IsNullOrEmpty(text4))
				{
					continue;
				}
				string[] array3 = text4.Split('=');
				if (array3.Length == 2)
				{
					string key = array3[0];
					string text5 = array3[1];
					if (categoryToFilterTypeMap.ContainsKey(key))
					{
						QueryAggregatorFilterType queryAggregatorFilterType = categoryToFilterTypeMap[key];
						string[] verboseFilters;
						string[] array4 = (verboseFilters = queryHealthMonitoringSettings.VerboseFilters);
						nint num = (nint)queryAggregatorFilterType;
						array4[(int)queryAggregatorFilterType] = verboseFilters[num] + text5 + ";";
					}
				}
			}
			queryHealthMonitoringSettings.VerboseLatencyThreshold = (int)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerboseLatencyThresholdMs);
			if (!flag)
			{
				int num2 = (int)GetSetting("Config:" + TraceDiagnosticsProvider.QueryHealthMonitoringVerboseLatencyThresholdMs + "_" + component);
				if (num2 < queryHealthMonitoringSettings.VerboseLatencyThreshold)
				{
					queryHealthMonitoringSettings.VerboseLatencyThreshold = num2;
				}
			}
			queryHealthMonitoringSettings.AggregatedBufferFlushTimeoutMinutes = (int)GetSetting("Config:qhm_AggregationIntervalMinutes");
			queryHealthMonitoringSettings.BufferFlushThreshold = (int)GetSetting("Config:qhm_BufferFlushThreshold");
			string text6 = (string)GetSetting("Config:qhm_AggregationFilters");
			if (string.Equals(component, "Overall", StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(17683619u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trace aggregation config: '{0}'", text6);
			}
			if (!flag)
			{
				text6 += ";";
				text6 += (string)GetSetting("Config:qhm_AggregationFilters_" + component);
			}
			string[] array5 = text6.Split(';');
			string[] array6 = array5;
			foreach (string key2 in array6)
			{
				if (categoryToFilterTypeMap.ContainsKey(key2))
				{
					QueryAggregatorFilterType queryAggregatorFilterType2 = categoryToFilterTypeMap[key2];
					queryHealthMonitoringSettings.AggregatorFilters[(int)queryAggregatorFilterType2] = true;
				}
			}
			queryHealthMonitoringSettings.MaxSizeMb = (int)GetSetting("Config:qhm_MaxSizeMB");
			string text7 = (flag ? "Overall" : component);
			int num3 = (int)GetSetting("Config:qhm_MaxSizeMB_" + text7);
			if (num3 > 0)
			{
				queryHealthMonitoringSettings.MaxSizeMb = num3;
			}
			queryHealthMonitoringSettings.RetentionPeriodDays = (int)GetSetting("Config:qhm_RetentionPeriodDays");
			text7 = (flag ? "Overall" : component);
			int num4 = (int)GetSetting("Config:qhm_RetentionPeriodDays_" + text7);
			if (num4 > 0)
			{
				queryHealthMonitoringSettings.RetentionPeriodDays = num4;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(906371u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::GetQueryHealthMonitoringSettings--Exception: {0}", ex.ToString());
		}
		return queryHealthMonitoringSettings;
	}

	public Dictionary<string, QueryHealthMonitoringSettings> GetQueryHealthMonitoringSettingsForComponents(string[] components)
	{
		Dictionary<string, QueryHealthMonitoringSettings> dictionary = new Dictionary<string, QueryHealthMonitoringSettings>();
		foreach (string text in components)
		{
			dictionary[text] = GetQueryHealthMonitoringSettings(text);
		}
		return dictionary;
	}

	private static bool IsPeopleSearchSource(ContentSource cs)
	{
		string[] source = new string[4] { "sps3", "sps3s", "sps4", "sps4s" };
		if (cs == null)
		{
			return false;
		}
		foreach (Uri startAddress in cs.StartAddresses)
		{
			if (!source.Contains(startAddress.Scheme))
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetSharePointContentSources()
	{
		ULS.SendTraceTag(2478169u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Fetching content source info.");
		Content content = new Content(this);
		List<int> list = new List<int>();
		string text = string.Empty;
		if (content != null)
		{
			ContentSourceCollection contentSources = content.ContentSources;
			if (contentSources != null && contentSources.Count > 0)
			{
				foreach (ContentSource item in contentSources)
				{
					if (item == null)
					{
						ULS.SendTraceTag(2478170u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Null content source found in the collection for SSA: {0}", ((SPPersistedObject)this).Name);
					}
					else if (item.Type == ContentSourceType.SharePoint && item.CrawlStatus != CrawlStatus.CrawlingFull && !IsPeopleSearchSource(item))
					{
						list.Add(item.Id);
						text = text + item.Name + " ,";
					}
				}
			}
			ULS.SendTraceTag(2478171u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Returning Content sources {0}", text.TrimEnd(','));
		}
		else
		{
			ULS.SendTraceTag(2478172u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Cannot retrieve sources for SSA {0}. Content object is null", ((SPPersistedObject)this).Name);
		}
		return list;
	}

	public DataTable GetListCrawlInfo(Guid tenantId, string listUrl)
	{
		ULS.SendTraceTag(1975263u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, $"Requesting crawl log data for {listUrl}, tenantID: {tenantId}");
		CrawlLog crawlLog = new CrawlLog(this, (tenantId == Guid.Empty) ? ((Guid?)null) : new Guid?(tenantId));
		DataTable allCrawlHistory = new DataTable();
		try
		{
			allCrawlHistory = crawlLog.GetCrawledUrls(getCountOnly: false, 2147483647L, listUrl, isLike: true, -1, -1, -1, DateTime.Now.AddHours(-24.0), DateTime.MaxValue);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(2397786u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, $"There are missing arguments while retriving crawl info for {listUrl}, or domain was never crawled");
		}
		DataTable dataTable = new DataTable("GetListCrawlInfo");
		dataTable.Columns.Add(new DataColumn("TimeStamp", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("FullScheduleInfo", typeof(string)));
		dataTable.Columns.Add(new DataColumn("IncrementalScheduleInfo", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ContinuousCrawlInterval", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ContinuousCrawlStatus", typeof(string)));
		if (allCrawlHistory.Rows.Count != 0)
		{
			Content content = new Content(((SPPersistedObject)this).Clone() as SearchServiceApplication);
			if (content.ContentSources.Where((ContentSource t) => t.Id == (int)allCrawlHistory.Rows[0]["ContentSourceID"]).Any())
			{
				ContentSource contentSource = content.ContentSources[(int)allCrawlHistory.Rows[0]["ContentSourceID"]];
				DataRow dataRow = dataTable.NewRow();
				dataRow["TimeStamp"] = (from t in allCrawlHistory.AsEnumerable()
					select t.Field<DateTime>("TimeStamp")).Max();
				dataRow["FullScheduleInfo"] = ((contentSource.FullCrawlSchedule == null) ? null : contentSource.FullCrawlSchedule.Description);
				dataRow["IncrementalScheduleInfo"] = ((contentSource.IncrementalCrawlSchedule == null) ? null : contentSource.IncrementalCrawlSchedule.Description);
				dataRow["ContinuousCrawlInterval"] = ((contentSource.GetProperty("ContinuousCrawlInterval") == null || string.IsNullOrEmpty(contentSource.GetProperty("ContinuousCrawlInterval").ToString())) ? GetProperty("ContinuousCrawlInterval") : contentSource.GetProperty("ContinuousCrawlInterval"));
				dataRow["ContinuousCrawlStatus"] = contentSource.ContinuousCrawlStatus.ToString(CultureInfo.InvariantCulture);
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	public void RecrawlTenant(Guid tenantId, bool peopleContentOnly = false)
	{
		CrawlLog crawlLog = null;
		ULS.SendTraceTag(4575942u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RecrawlTenant: Requesting recrawl of tenant {0}.", tenantId);
		crawlLog = new CrawlLog(this, tenantId);
		crawlLog.RecrawlTenant(peopleContentOnly);
	}

	public void GetRecrawlProgress(Guid tenantId, DateTime startTime, out long totalCount, out long successesSinceTimeStamp, out long errorsSinceTimeStamp)
	{
		totalCount = 0L;
		successesSinceTimeStamp = 0L;
		errorsSinceTimeStamp = 0L;
		CrawlLog crawlLog = null;
		ULS.SendTraceTag(4575943u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RecrawlTenant: Getting recrawl progress of tenant {0}.", tenantId);
		crawlLog = new CrawlLog(this, tenantId);
		crawlLog.GetRecrawlProgress(startTime, out totalCount, out successesSinceTimeStamp, out errorsSinceTimeStamp);
	}

	public DataTable GetCrawledUrls(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		int isDeleted = -1;
		if (errorLevel == 0)
		{
			isDeleted = 0;
		}
		return GetCrawledUrlsEx(tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, -1, isDeleted, orderByLastRepositoryModifiedTime: false, appOnlyRequest: false);
	}

	public DataTable GetCrawledUrlsEx(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime, bool appOnlyRequest)
	{
		CrawlLog crawlLog = null;
		if (tenantId.HasValue)
		{
			ULS.SendTraceTag(1353939u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCrawledUrls: Requesting crawl log for tenant {0}. Query string is {1} and errorlevel is {2}", tenantId.Value, queryString, errorLevel);
			if (!appOnlyRequest)
			{
				SecurityRole securityRole = new SecurityRole(this, tenantId.Value, SecurityRole.CrawlLogReadRole);
				SPClaimsOperationContextScope val = SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(tenantId.Value), (ExpFeatureId?)ExpFeatureId.SearchClaimsContext);
				try
				{
					SPAcl<SecurityRoleRights> sPAcl = securityRole.GetSPAcl();
					if (!sPAcl.DoesUserHavePermissions(SecurityRoleRights.Read))
					{
						ULS.SendTraceTag(1353940u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetCrawledUrls: Current user does not have permission to access crawl log data for tenant {0}", tenantId.Value);
						throw new UnauthorizedAccessException();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			crawlLog = new CrawlLog(this, tenantId.Value);
		}
		else
		{
			crawlLog = new CrawlLog(this);
		}
		if (crawlLog == null)
		{
			ULS.SendTraceTag(2392462u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetCrawedlUrls: CrawlLog instance is unexpectedly null.");
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(1353941u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCrawedlUrls: Requesting crawl log data");
		return crawlLog.GetCrawledUrls(getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime);
	}

	public List<string> RemoveDocumentsFromSearchResults(Guid tenantID, List<string> urlsToRemove)
	{
		ULS.SendTraceTag(1705414u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RemoveDocumentsFromSearchResults: Requesting removal of {0} documents by tenant {1}", urlsToRemove.Count, tenantID.ToString());
		CrawlLog crawlLog = new CrawlLog(this, tenantID);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		List<string> list = new List<string>();
		foreach (string item2 in urlsToRemove)
		{
			int? docIDFromDisplayURL = crawlLog.GetDocIDFromDisplayURL(item2);
			if (!docIDFromDisplayURL.HasValue)
			{
				list.Add(item2);
			}
			else
			{
				dictionary.Add(docIDFromDisplayURL.Value, item2);
			}
		}
		List<int> list2 = dictionary.Keys.ToList();
		if (dictionary.Count > 0)
		{
			list2 = crawlLog.RemoveDocumentsFromSearchResults(dictionary.Keys.ToList());
		}
		foreach (int item3 in list2)
		{
			if (!dictionary.ContainsKey(item3))
			{
				ULS.SendTraceTag(1705416u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "RemoveDocumentsFromSearchResults:  Failed to remove docID {0} for tenant {1}.  But did not find this docID in the original list!", item3, tenantID.ToString());
			}
			else
			{
				string item = dictionary[item3];
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> CheckURLsToRemove(Guid tenantID, List<string> urlsToRemove)
	{
		ULS.SendTraceTag(2487321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CheckURLsToRemove: Checking removal of {0} documents by tenant {1}", urlsToRemove.Count, tenantID.ToString());
		CrawlLog crawlLog = new CrawlLog(this, tenantID);
		List<string> list = new List<string>();
		foreach (string item in urlsToRemove)
		{
			try
			{
				if (!crawlLog.GetDocIDFromDisplayURL(item).HasValue)
				{
					list.Add(item);
				}
			}
			catch (Exception)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Dictionary<int, string> GetDocIDsToRemove(Guid tenantID, List<string> urlsToRemove)
	{
		ULS.SendTraceTag(2487322u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetDocIDsToRemove: Checking removal of {0} documents by tenant {1}", urlsToRemove.Count, tenantID.ToString());
		CrawlLog crawlLog = new CrawlLog(this, tenantID);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		new List<string>();
		foreach (string item in urlsToRemove)
		{
			try
			{
				int? docIDFromDisplayURL = crawlLog.GetDocIDFromDisplayURL(item);
				if (docIDFromDisplayURL.HasValue && !crawlLog.CheckIfItemRemoved(docIDFromDisplayURL.Value))
				{
					dictionary.Add(docIDFromDisplayURL.Value, item);
				}
			}
			catch (Exception)
			{
			}
		}
		return dictionary;
	}

	public List<int> CheckIfItemsRemoved(Guid tenantID, List<int> itemsToRemove)
	{
		CrawlLog crawlLog = new CrawlLog(this, tenantID);
		List<int> list = new List<int>();
		foreach (int item in itemsToRemove)
		{
			if (crawlLog.CheckIfItemRemoved(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void UpdateCrawlLogPrincipal(Guid tenantId, List<string> newUsers, List<string> deletedUsers)
	{
		if ((newUsers == null || newUsers.Count == 0) && (deletedUsers == null || deletedUsers.Count == 0))
		{
			ULS.SendTraceTag(2148046u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "UpdateCrawlLogPrincipal in SSA: newUsers and deletedUsers is null or empty. Not updating crawllog permissions.");
			return;
		}
		ULS.SendTraceTag(2148047u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UpdateCrawlLogPrincipal: Updating crawllog read permission for tenant id {0} with {1} new users and {2} deleted users", tenantId, newUsers?.Count ?? 0, deletedUsers?.Count ?? 0);
		SecurityRole role = new SecurityRole(this, tenantId, SecurityRole.CrawlLogReadRole);
		try
		{
			AddAndRemoveCrawlLogPrincipal(role, newUsers, deletedUsers);
		}
		catch (UpdatedConcurrencyException)
		{
			AddAndRemoveCrawlLogPrincipal(role, newUsers, deletedUsers);
			ULS.SendTraceTag(2148048u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "UpdateCrawlLogReadPermission: Update concurrency exception hit. Retrying...");
		}
		ULS.SendTraceTag(2148049u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UpdateCrawlLogReadPermission: Updating crawllog read permission for tenant id {0} with {1} new users and {2} deleted users", tenantId, newUsers?.Count ?? 0, deletedUsers?.Count ?? 0);
	}

	public List<string> GetCrawlLogPrincipal(Guid tenantId)
	{
		ULS.SendTraceTag(2148050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCrawlLogPrincipal: Getting crawllog permission for tenant id {0}", tenantId);
		SecurityRole securityRole = new SecurityRole(this, tenantId, SecurityRole.CrawlLogReadRole);
		List<string> list = new List<string>();
		if (securityRole.DoesRoleExists())
		{
			SPAcl<SecurityRoleRights> sPAcl = securityRole.GetSPAcl();
			foreach (SPAce<SecurityRoleRights> item in sPAcl)
			{
				list.Add(item.PrincipalName);
			}
		}
		ULS.SendTraceTag(2148051u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCrawlLogPrincipal: {0} users have crawl log read permission for tenant id {1}", list.Count, tenantId);
		return list;
	}

	private static void AddAndRemoveCrawlLogPrincipal(SecurityRole role, List<string> newUsers, List<string> deletedUsers)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		string text = "###";
		SPClaimsOperationContextScope val = SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(role.TenantId), (ExpFeatureId?)ExpFeatureId.SearchClaimsContext);
		try
		{
			SPAcl<SecurityRoleRights> sPAcl = role.GetSPAcl();
			if (newUsers != null && newUsers.Count > 0)
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlLogPermissionsDetails))
				{
					foreach (string newUser in newUsers)
					{
						sPAcl.Add(newUser.Trim(), SecurityRoleRights.Read, SecurityRoleRights.None);
					}
				}
				else
				{
					foreach (string newUser2 in newUsers)
					{
						if (newUser2 != null && newUser2.Contains(text))
						{
							string[] array = newUser2.Split(new string[1] { text }, StringSplitOptions.None);
							if (EnumerableHelper.Count((IEnumerable)array) != 4)
							{
								ULS.SendTraceTag(18391907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "AddAndRemoveCrawlLogPrincipal: The user strings received are expected to have 4 parts, split by ###. Value sent omitted. Received {0} parts", EnumerableHelper.Count((IEnumerable)array));
								throw new ArgumentException("The user value received does not have the expected format!");
							}
							string text2 = array[0].Trim();
							string text3 = array[1].Trim();
							SPIdentifierType val2 = (SPIdentifierType)Convert.ToInt32(array[2].Trim(), CultureInfo.InvariantCulture);
							byte[] array2 = Convert.FromBase64String(array[3].Trim());
							sPAcl.Add(text2, text3, val2, array2, SecurityRoleRights.Read, SecurityRoleRights.None);
						}
						else
						{
							sPAcl.Add(newUser2.Trim(), SecurityRoleRights.Read, SecurityRoleRights.None);
						}
					}
				}
			}
			if (deletedUsers != null && deletedUsers.Count > 0)
			{
				foreach (string deletedUser in deletedUsers)
				{
					sPAcl.Remove(deletedUser.Trim());
				}
			}
			role.Acl = sPAcl;
			role.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, DiscoveryAction[] actions, bool userInitiated)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				return ExecuteFunctionWithRetry("InvokeDiscoveryActions", () => DiscoveryManager.InvokeDiscoveryActions(discoveryConsoleId, rawPartitionId, actions, userInitiated));
			}
			return DiscoveryManager.InvokeDiscoveryActions(discoveryConsoleId, rawPartitionId, actions, userInitiated);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151352u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::InvokeDiscoveryActions--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public DiscoverySource[] ValidateSources(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, string filter, Dictionary<string, string> properties)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				return ExecuteFunctionWithRetry("ValidateSources", () => DiscoveryManager.ValidateSources(discoveryConsoleId, rawPartitionId, sourceType, filter, properties));
			}
			return DiscoveryManager.ValidateSources(discoveryConsoleId, rawPartitionId, sourceType, filter, properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151353u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::ValidateSources--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public DiscoverySource[] GetHoldStatus(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, Guid holdId, Dictionary<string, string> properties)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				return ExecuteFunctionWithRetry("GetHoldStatus", () => DiscoveryManager.GetHoldStatus(discoveryConsoleId, rawPartitionId, sourceType, holdId, properties));
			}
			return DiscoveryManager.GetHoldStatus(discoveryConsoleId, rawPartitionId, sourceType, holdId, properties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19206361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::GetHoldStatus--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public DiscoveryAction[] GetDiscoveryActions(Guid rawPartitionId)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				return ExecuteFunctionWithRetry("GetDiscoveryActions", () => DiscoveryManager.GetDiscoveryActions(rawPartitionId));
			}
			return DiscoveryManager.GetDiscoveryActions(rawPartitionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151600u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::GetDiscoveryActions--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void ReportDiscoveryActionStatus(Guid rawPartitionId, DiscoveryActionStatus[] statuses)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				ExecuteFunctionWithRetry("ReportDiscoveryActionStatus", delegate
				{
					DiscoveryManager.ReportDiscoveryActionStatus(rawPartitionId, statuses);
					return true;
				});
			}
			else
			{
				DiscoveryManager.ReportDiscoveryActionStatus(rawPartitionId, statuses);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151601u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::ReportDiscoveryActionStatus--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public DiscoveryActionStatus[] GetAllStatus(Guid rawPartitionId)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				return ExecuteFunctionWithRetry("GetAllStatus", () => DiscoveryManager.GetAllStatus(rawPartitionId));
			}
			return DiscoveryManager.GetAllStatus(rawPartitionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151602u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::GetAllStatus--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void ClearDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, Guid[] actionIds)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				ExecuteFunctionWithRetry("ClearDiscoveryActions", delegate
				{
					DiscoveryManager.ClearDiscoveryActions(discoveryConsoleId, rawPartitionId, actionIds);
					return true;
				});
			}
			else
			{
				DiscoveryManager.ClearDiscoveryActions(discoveryConsoleId, rawPartitionId, actionIds);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151603u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::ClearDiscoveryActions--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public void ClearOldDiscoveryActions()
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				ExecuteFunctionWithRetry("ClearOldDiscoveryActions", delegate
				{
					DiscoveryManager.ClearOldDiscoveryActions();
					return true;
				});
			}
			else
			{
				DiscoveryManager.ClearOldDiscoveryActions();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1836151604u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::ClearOldDiscoveryActions--Exception: {0}", ex.ToString());
			throw;
		}
	}

	public Dictionary<string, long> GetNonIndexableItemStatistics(Guid partitionId, Guid discoveryConsoleId, string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(ExecuteFunctionWithRetryKillSwitch, "10/25/2016", "ExecuteFunctionWithRetryKillSwitch"))
			{
				return ExecuteFunctionWithRetry("GetNonIndexableItemStatistics", () => DiscoveryManager.GetNonIndexableItemStatistics(partitionId, discoveryConsoleId, mailboxes, federationSettings));
			}
			return DiscoveryManager.GetNonIndexableItemStatistics(partitionId, discoveryConsoleId, mailboxes, federationSettings);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2148052u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchServiceApplication::GetNonIndexableItemStatistics--Exception: {0}", ex.ToString());
			throw;
		}
	}

	internal T ExecuteFunctionWithRetry<T>(string name, Func<T> function)
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				return function();
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(20492737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Uncaught exception while executing '{0}': {1}, retrying", name, Logs.ExceptionInfo(ex3));
				if (i >= 2)
				{
					throw;
				}
			}
		}
		return default(T);
	}

	private RankingTunerServiceApplication RankingTunerServiceApplicationImpl(SearchObjectOwner owner)
	{
		return new RankingTunerServiceApplication(this, owner);
	}

	public List<RankingModel> GetAllRankingModels(SearchObjectOwner searchObjectOwner, bool includeDrafts)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetAllRankingModels(includeDrafts);
	}

	public TunableRankingModel GetTunableModelDetails(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetTunableModelDetails(modelId);
	}

	public int SetTunableModelDetails(SearchObjectOwner searchObjectOwner, TunableRankingModel trm)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).SetTunableModelDetails(trm);
	}

	public bool IsManuallyTunableModel(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).IsManuallyTunableModel(modelId);
	}

	public int CopyModelForTuning(SearchObjectOwner searchObjectOwner, Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).CopyModelForTuning(baseModelId, newModelId, newDraftModelId, sourceId, newModelName, restrictToLinear);
	}

	public int SaveTuningModel(SearchObjectOwner searchObjectOwner, Guid modelId, Guid draftModelId, string modelName, bool restrictToLinear)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).SaveTuningModel(modelId, draftModelId, modelName, restrictToLinear);
	}

	public int CreateDraftModelForTuning(SearchObjectOwner searchObjectOwner, Guid modelId, Guid newDraftModelId, bool restrictToLinear)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).CreateDraftModelForTuning(modelId, newDraftModelId, restrictToLinear);
	}

	public int DeleteDraftTuningModel(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).DeleteDraftTuningModel(modelId);
	}

	public int BeginTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).BeginTuningSession(draftModelId);
	}

	public bool VerifyTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId, int sessionId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).VerifyTuningSession(draftModelId, sessionId);
	}

	public int DeleteTuningModel(SearchObjectOwner searchObjectOwner, Guid modelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).DeleteTuningModel(modelId);
	}

	public int CreateOrUpdateQuerySet(SearchObjectOwner searchObjectOwner, int querySetId, string querySetName, Guid modelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).CreateOrUpdateQuerySet(querySetId, querySetName, modelId);
	}

	public int DeleteQuerySet(SearchObjectOwner searchObjectOwner, int querySetId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).DeleteQuerySet(querySetId);
	}

	public List<QuerySet> GetAllQuerySets(SearchObjectOwner searchObjectOwner, Guid rankingModelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetAllQuerySets(rankingModelId);
	}

	public List<StaticFeature> TunableStaticFeaturesInDB(SearchObjectOwner searchObjectOwner, bool includeExotic)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).TunableStaticFeaturesInDB(includeExotic);
	}

	public List<DynamicFeature> TunableDynamicFeaturesInDB(SearchObjectOwner searchObjectOwner, bool includeExotic)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).TunableDynamicFeaturesInDB(includeExotic);
	}

	public Dictionary<int, string> PidToFriendlyNameMap(SearchObjectOwner searchObjectOwner)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).PidToFriendlyNameMap();
	}

	public Dictionary<string, int> FriendlyNameToPidMap(SearchObjectOwner searchObjectOwner)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).FriendlyNameToPidMap();
	}

	public List<StaticFeature> TunableStaticFeaturesInModel(SearchObjectOwner searchObjectOwner, Guid modelId, bool restrictToLinear)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).TunableStaticFeaturesInModel(modelId, restrictToLinear);
	}

	public List<DynamicFeature> TunableDynamicFeaturesInModel(SearchObjectOwner searchObjectOwner, Guid modelId, bool restrictToLinear)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).TunableDynamicFeaturesInModel(modelId, restrictToLinear);
	}

	public List<TuningQuery> SampleQueriesForTuning(SearchObjectOwner searchObjectOwner, QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).SampleQueriesForTuning(samplingMethod, numQueries, sourceId);
	}

	public List<TuningQuery> GetQueriesInQuerySet(SearchObjectOwner searchObjectOwner, int QuerySetId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetQueriesInQuerySet(QuerySetId);
	}

	public int AddQueryToQuerySet(SearchObjectOwner searchObjectOwner, int QuerySetId, string userQuery)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddQueryToQuerySet(QuerySetId, userQuery);
	}

	public int DeleteQueryFromSet(SearchObjectOwner searchObjectOwner, int QuerySetId, string userQuery)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).DeleteQueryFromSet(QuerySetId, userQuery);
	}

	public int AddSingleJudgementForQuery(SearchObjectOwner searchObjectOwner, string userQuery, string Url, short LabelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddSingleJudgementForQuery(userQuery, Url, LabelId);
	}

	public int AddSingleJudgementForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId, int DocId, short LabelId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddSingleJudgementForTuningQuery(QueryId, DocId, LabelId);
	}

	public int AddJudgementsForQuery(SearchObjectOwner searchObjectOwner, TuningQuery queryWithJudgements)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddJudgementsForQuery(queryWithJudgements);
	}

	public int AddTuningDocument(SearchObjectOwner searchObjectOwner, string Url)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddTuningDocument(Url);
	}

	public List<JudgedDocument> GetJudgementsForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetJudgementsForTuningQuery(QueryId);
	}

	public List<JudgedDocument> GetJudgementsForQuery(SearchObjectOwner searchObjectOwner, string query)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetJudgementsForQuery(query);
	}

	public Dictionary<int, double> GetAggregateMetricsForModel(SearchObjectOwner searchObjectOwner, Guid rankingModelId, DisplayMetrics MetricType)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetAggregateMetricsForModel(rankingModelId, MetricType);
	}

	public Dictionary<int, double> GetQueryLevelMetricsForModel(SearchObjectOwner searchObjectOwner, Guid rankingModelId, int QuerySetId, DisplayMetrics MetricType)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetQueryLevelMetricsForModel(rankingModelId, QuerySetId, MetricType);
	}

	public int LogEvaluation(SearchObjectOwner searchObjectOwner, Guid ModelId, int QueryId, DisplayMetrics MetricType, double Value)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).LogEvaluation(ModelId, QueryId, MetricType, Value);
	}

	public int LogEvaluationRun(SearchObjectOwner searchObjectOwner, Guid ModelId, int QuerySetId, DisplayMetrics MetricType, double Value)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).LogEvaluationRun(ModelId, QuerySetId, MetricType, Value);
	}

	public int CreateModel(SearchObjectOwner searchObjectOwner, Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).CreateModel(rankingModelId, modelSource, modelName, modelDescription, staticFeatures, dynamicFeatures, secondLayerWeights, secondLayerThresholds, defaultWeight);
	}

	public Features SetupRequiredTuningFeatures(SearchObjectOwner searchObjectOwner, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).SetupRequiredTuningFeatures(staticFeatures, dynamicFeatures);
	}

	public Features GetFeaturesFromDB(SearchObjectOwner searchObjectOwner)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetFeaturesFromDB();
	}

	public Fields GetFieldsFromDB(SearchObjectOwner searchObjectOwner)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetFieldsFromDB();
	}

	public Fields SetupRequiredTuningFields(SearchObjectOwner searchObjectOwner, List<DynamicFeature> dynamicFeatures)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).SetupRequiredTuningFields(dynamicFeatures);
	}

	public int LogFeatureVectorForQDoc(SearchObjectOwner searchObjectOwner, int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).LogFeatureVectorForQDoc(QueryId, DocId, rankLogXML, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted);
	}

	public Dictionary<int, double> GetStaticFeaturesForDoc(SearchObjectOwner searchObjectOwner, int DocId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetStaticFeaturesForDoc(DocId);
	}

	public Dictionary<int, double> GetDynamicFeaturesForQDoc(SearchObjectOwner searchObjectOwner, int QueryId, int DocId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetDynamicFeaturesForQDoc(QueryId, DocId);
	}

	public int GetIdForContextKey(SearchObjectOwner searchObjectOwner, string ContextName)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetIdForContextKey(ContextName);
	}

	public int AddContextValueFromIdForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId, int ContextId, string ContextVal)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddContextValueFromIdForTuningQuery(QueryId, ContextId, ContextVal);
	}

	public int AddContextValueFromKeyForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId, string ContextKey, string ContextVal)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddContextValueFromKeyForTuningQuery(QueryId, ContextKey, ContextVal);
	}

	public List<TuningQueryContext> GetContextValuesForTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetContextValuesForTuningQuery(QueryId);
	}

	public List<TuningQueryContext> PickContextValuesForQuery(SearchObjectOwner searchObjectOwner, string UserQuery)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).PickContextValuesForQuery(UserQuery);
	}

	public TuningQuery GetTuningQuery(SearchObjectOwner searchObjectOwner, int QueryId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetTuningQuery(QueryId);
	}

	public JudgedDocument GetTuningDocument(SearchObjectOwner searchObjectOwner, int DocId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).GetTuningDocument(DocId);
	}

	public QuerySet AddSetForClicksOnHeadQueries(SearchObjectOwner searchObjectOwner, Guid rankingModelId, Guid sourceId)
	{
		return RankingTunerServiceApplicationImpl(searchObjectOwner).AddSetForClicksOnHeadQueries(rankingModelId, sourceId);
	}

	public void SetQueryThrottlingLatencyGoal(int goal)
	{
		ThrowIfSPFSKU();
		SetQueryThrottlingLatencyGoal(goal, null);
	}

	public void SetQueryThrottlingLatencyGoal(int goal, Guid? tenantId)
	{
		ThrowIfSPFSKU();
		ThrowIfNotSearchAdmin();
		ULS.SendTraceTag(1439244u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing query throttling latency goal for tenant '{0}' from '{1}' to '{2}'", tenantId.HasValue ? tenantId.Value.ToString() : SearchObjectOwner.DefaultTenantId.ToString(), GetQueryThrottlingLatencyGoal(tenantId), goal);
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.SetQueryThrottlingLatencyGoal(goal, tenantId);
	}

	public void ResetQueryThrottlingLatencyGoal(Guid tenantId)
	{
		ThrowIfSPFSKU();
		ThrowIfNotSearchAdmin();
		ULS.SendTraceTag(1439245u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Resetting query throttling latency goal for tenant '{0}' from '{1}' to '{2}'", tenantId.ToString(), GetQueryThrottlingLatencyGoal(tenantId), GetQueryThrottlingLatencyGoal());
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.ResetQueryThrottlingLatencyGoal(tenantId);
	}

	public int GetQueryThrottlingLatencyGoal()
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetQueryThrottlingLatencyGoal(null);
	}

	public int GetQueryThrottlingLatencyGoal(Guid? tenantId)
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetQueryThrottlingLatencyGoal(tenantId);
	}

	public void SetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, int multiplier)
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.SetQueryThrottlingLatencyMultiplier(tier, multiplier, null);
	}

	public void SetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, int multiplier, Guid? tenantId)
	{
		ThrowIfSPFSKU();
		ThrowIfNotSearchAdmin();
		ULS.SendTraceTag(1439246u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing query throttling latency multiper for tenant '{0}' tier '{1}' from '{2}' to '{3}'", tenantId.HasValue ? tenantId.Value.ToString() : SearchObjectOwner.DefaultTenantId.ToString(), tier.ToString(), GetQueryThrottlingLatencyMultiplier(tier, tenantId), multiplier);
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.SetQueryThrottlingLatencyMultiplier(tier, multiplier, tenantId);
	}

	public void ResetQueryThrottlingLatencyMultipliers(Guid tenantId)
	{
		ThrowIfSPFSKU();
		ThrowIfNotSearchAdmin();
		ULS.SendTraceTag(1439247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Resetting query throttling latency multipliers for tenant '{0}", tenantId.ToString());
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.ResetQueryThrottlingLatencyMultipliers(tenantId);
	}

	public int GetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier)
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetQueryThrottlingLatencyMultiplier(tier, null);
	}

	public int GetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, Guid? tenantId)
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetQueryThrottlingLatencyMultiplier(tier, tenantId);
	}

	public List<Guid> GetQueryThrottlingLatencyOverridenTenants()
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetQueryThrottlingLatencyOverridenTenants();
	}

	public void SetCPUQueryThrottlingThreshold(int threshold)
	{
		ThrowIfSPFSKU();
		ThrowIfNotSearchAdmin();
		ULS.SendTraceTag(1439248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing CPU based query throttling threshold from '{0}' to '{1}'", GetCPUQueryThrottlingThreshold(), threshold);
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.SetCPUQueryThrottlingThreshold(threshold);
	}

	public int GetCPUQueryThrottlingThreshold()
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetCPUQueryThrottlingThreshold();
	}

	public void SetLoadBasedQueryThrottlingThreshold(int threshold)
	{
		ThrowIfSPFSKU();
		ThrowIfNotSearchAdmin();
		ULS.SendTraceTag(1439249u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing load based query throttling threshold from '{0}' to '{1}'", GetLoadBasedQueryThrottlingThreshold(), threshold);
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.SetLoadBasedQueryThrottlingThreshold(threshold);
	}

	public int GetLoadBasedQueryThrottlingThreshold()
	{
		ThrowIfSPFSKU();
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetLoadBasedQueryThrottlingThreshold();
	}

	private void ProvisionThrottlingSettings()
	{
		SetQueryThrottlingLatencyGoal(2);
		foreach (KeyValuePair<QueryThrottlingTier, int> latencyMultiplier in QueryThrottlingDefaults.LatencyMultipliers)
		{
			SetQueryThrottlingLatencyMultiplier(latencyMultiplier.Key, latencyMultiplier.Value);
		}
		SetCPUQueryThrottlingThreshold(98);
		SetLoadBasedQueryThrottlingThreshold(50);
	}

	private void ProvisionClientTypeMappings()
	{
		foreach (QueryClientTypeMapping systemQueryClientTypeMapping in QueryClientTypeUtils.SystemQueryClientTypeMappings)
		{
			try
			{
				if (GetClientTypeId(systemQueryClientTypeMapping.ClientType) != systemQueryClientTypeMapping.ClientTypeId)
				{
					AddClientType(systemQueryClientTypeMapping.ClientType, systemQueryClientTypeMapping.ClientTypeId);
					CommitQueryClientTypeMapping(systemQueryClientTypeMapping);
				}
			}
			catch (SearchObjectDuplicateNameException)
			{
			}
		}
	}

	public int IsUrlMappingCachedWithHash(Guid subscriptionId, SPUrlZone zone, string siteCollectionHash)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return IsUrlMappingCachedInternal(subscriptionId, zone, siteCollectionHash);
	}

	public int IsUrlMappingCached(Guid subscriptionId, SPUrlZone zone)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return IsUrlMappingCachedInternal(subscriptionId, zone, string.Empty);
	}

	private int IsUrlMappingCachedInternal(Guid subscriptionId, SPUrlZone zone, string siteCollectionHash)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UrlMappingDatabaseManager urlMappingDatabaseManager = new UrlMappingDatabaseManager(this);
			Tuple<Guid, SPUrlZone, string> tuple = new Tuple<Guid, SPUrlZone, string>(subscriptionId, zone, siteCollectionHash);
			UrlMapping urlMap = urlMappingDatabaseManager.GetUrlMap(tuple);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SearchServiceApplication::IsUrlMappingCachedInternal, mapping:{0}, tenantId:{1}, zone:{2}, siteCollectionHash:{3}", (urlMap == null) ? "NULL" : urlMap.LastUpdated.Millisecond.ToString(), subscriptionId, zone, siteCollectionHash));
			if (urlMap == null)
			{
				return 0;
			}
			if (urlMap.LastUpdated.Millisecond == UrlMappingConstants.StateUrlMapCacheUpdateAllowed)
			{
				if (DateTime.UtcNow - urlMap.LastUpdated > UrlMappingConstants.RefreshInterval)
				{
					urlMappingDatabaseManager.SetCacheUpdateInProgress(tuple);
					return 1;
				}
			}
			else
			{
				if (urlMap.LastUpdated.Millisecond == UrlMappingConstants.StateUrlMapCacheUpdateBlocked)
				{
					if (DateTime.UtcNow - urlMap.LastUpdated > UrlMappingConstants.CacheUpdateInProgressInterval)
					{
						urlMappingDatabaseManager.SetCacheUpdateInProgress(tuple);
						return 1;
					}
					return 3;
				}
				if (DateTime.UtcNow - urlMap.LastUpdated > UrlMappingConstants.RefreshInterval)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::IsUrlMappingCachedInternal-Inconsistent cache state: {0}", urlMap.LastUpdated.Millisecond);
					urlMappingDatabaseManager.SetCacheUpdateInProgress(tuple);
					return 1;
				}
			}
			return 2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9028508u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::IsUrlMappingCachedInternal--Exception: {0}", ex);
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public UrlMapping GetUrlMapping(Tuple<Guid, SPUrlZone, string> key)
	{
		try
		{
			UrlMappingDatabaseManager urlMappingDatabaseManager = new UrlMappingDatabaseManager(this);
			return urlMappingDatabaseManager.GetUrlMap(key);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9028509u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetUrlMapping--Exception: {0}", ex);
			return null;
		}
	}

	public void UpdateUrlMapping(Tuple<Guid, SPUrlZone, string> key, UrlMapping mapping)
	{
		try
		{
			UrlMappingDatabaseManager urlMappingDatabaseManager = new UrlMappingDatabaseManager(this);
			urlMappingDatabaseManager.UpdateUrlMap(key, mapping);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9028510u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::UpdateUrlMapping--Exception: {0}", ex);
		}
	}

	public void AddQueryExclusionRule(string property, string value)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.AddExclusionRule(property, value);
	}

	public void AddQueryExclusionRule(string property, string exclusionOperator, string value)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.AddExclusionRule(property, exclusionOperator, value);
	}

	public void AddQueryExclusionRule(string[] properties, string[] exclusionOperators, string[] values)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.AddExclusionRule(properties, exclusionOperators, values);
	}

	public void RemoveQueryExclusionRule(string property, string value)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.RemoveExclusionRule(property, value, partialMatch: true);
	}

	public void RemoveQueryExclusionRule(string property, string value, bool partialMatch = true)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.RemoveExclusionRule(property, value, partialMatch);
	}

	public void RemoveQueryExclusionRule(string property, string exclusionOperator, string value, bool partialMatch = false)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.RemoveExclusionRule(property, exclusionOperator, value, partialMatch);
	}

	public void RemoveQueryExclusionRule(string[] properties, string[] exclusionOperators, string[] values, bool partialMatch = false)
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		queryThrottlingOperations.RemoveExclusionRule(properties, exclusionOperators, values, partialMatch);
	}

	public IEnumerable<string> GetQueryExclusionRules()
	{
		using IQueryThrottlingOperations queryThrottlingOperations = QueryThrottlingSettingsManager;
		return queryThrottlingOperations.GetQueryExclusionRules();
	}

	public void ExportQueryConfiguration(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage)
	{
		PackageManager.ExportQueryConfiguration(owningScope, out outPackage);
	}

	public bool ExportQueryConfigurationChunk(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage, int chunkNo, int chunkSize)
	{
		return PackageManager.ExportQueryConfigurationChunk(owningScope, out outPackage, chunkNo, chunkSize);
	}

	public void ImportQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters)
	{
		PackageManager.ImportQueryConfiguration(owningScope, package, queryTemplateParameters);
	}

	public void ImportQueryConfigurationFull(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport)
	{
		PackageManager.ImportQueryConfigurationFull(owningScope, package, queryTemplateParameters, isFullTenantImport);
	}

	public void DeleteQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package)
	{
		PackageManager.DeleteQueryConfiguration(owningScope, package);
	}

	public List<Uri> GetCtsEndpointAddresses()
	{
		try
		{
			return ContentProcessingTopologyHandler.GetCtsAddresses(this);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4796417u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetCtsEndpointAddresses--Exception: {0}", ex);
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void SubmitDocumentPreviewMetadata(Guid tenantId, Guid documentId, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		SubmitDocumentPreviewMetadataEx(tenantId, documentId, Guid.Empty, Guid.Empty, Guid.Empty, null, searchDocumentId, previewMetadataInfo);
	}

	public void SubmitDocumentPreviewMetadataEx(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		if (DisablePreviewMetadataSubmission)
		{
			ULS.SendTraceTag(5285841u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceApplication::SubmitDocumentPreviewMetadataEx--Metadata submission is disabled, bailing out");
		}
		else
		{
			DocumentPreviewMetadataSubmitter.SubmitDocumentPreviewMetadata(this, documentId, tenantId, webId, siteId, listId, crawlUrl, searchDocumentId, previewMetadataInfo);
		}
	}

	public void OnboardCloudHybridSearchTenant(HybridOnboardingInformation onboardingInfo)
	{
		long val = onboardingInfo.StorageLimit * (100 + HybridTenantQuotaBufferPercent) / 100;
		val = Math.Max(val, HybridTenantMinQuota);
		val = Math.Min(val, HybridTenantMaxQuota);
		ULS.SendTraceTag(20043852u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchContentService: Calculated quota for tenant {0} ({1}): PurchasedStorage={2} MB, Min={3}, Max={4}, Buffer={5}, Quota={6}", onboardingInfo.SpSiteSubscription, onboardingInfo.PortalUrl, onboardingInfo.StorageLimit, HybridTenantMinQuota, HybridTenantMaxQuota, HybridTenantQuotaBufferPercent, val);
		PushTenantHandler.PreparePushTenant(this, onboardingInfo.ToPushTenantInformation2());
		SearchContentServiceBackendClient.Get(this).AddTenantIdMapping(onboardingInfo.Realm, onboardingInfo.SpSiteSubscription, val);
	}

	private static long EstimateTenantStorageLimit(PushTenantInformation tenantInfo)
	{
		long result = 0L;
		try
		{
			ClientContext appClientContext = SearchContentServiceClientHelper.GetAppClientContext(tenantInfo.PortalUrl);
			try
			{
				Site site = appClientContext.Site;
				((ClientRuntimeContext)appClientContext).Load<Site>(site, new Expression<Func<Site, object>>[0]);
				((ClientObject)site).Retrieve(new string[1] { "Usage" });
				((ClientRuntimeContext)appClientContext).ExecuteQuery();
				UsageInfo usage = site.Usage;
				result = (long)((double)usage.Storage / usage.StoragePercentageUsed / 1048576.0);
			}
			finally
			{
				((IDisposable)appClientContext)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20043853u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchContentService: Failed to look up storage limit for tenant {0} ({1}): {2}", tenantInfo.IndexPartitionId, tenantInfo.PortalUrl, ex.Message);
		}
		return result;
	}

	public void PreparePushTenant(PushTenantInformation tenantInfo)
	{
		HybridOnboardingInformation hybridOnboardingInformation = new HybridOnboardingInformation();
		hybridOnboardingInformation.AdOu = tenantInfo.AdOU;
		hybridOnboardingInformation.PortalUrl = tenantInfo.PortalUrl;
		hybridOnboardingInformation.Realm = tenantInfo.PushTenantId.ToString().ToLowerInvariant();
		hybridOnboardingInformation.SpSiteSubscription = tenantInfo.IndexPartitionId;
		hybridOnboardingInformation.Urn = tenantInfo.Urn;
		hybridOnboardingInformation.CertificateThumbprint = tenantInfo.CurrentCertificateThumbprint;
		hybridOnboardingInformation.StorageLimit = EstimateTenantStorageLimit(tenantInfo);
		HybridOnboardingInformation onboardingInfo = hybridOnboardingInformation;
		OnboardCloudHybridSearchTenant(onboardingInfo);
	}

	internal void PreparePushTenant2(PushTenantInformation2 tenantInfo)
	{
		OnboardCloudHybridSearchTenant(ToHybridOnboardingInformation(tenantInfo));
	}

	internal HybridOnboardingInformation ToHybridOnboardingInformation(PushTenantInformation2 tenantInfo)
	{
		if (tenantInfo == null)
		{
			return null;
		}
		HybridOnboardingInformation hybridOnboardingInformation = new HybridOnboardingInformation();
		hybridOnboardingInformation.AdOu = tenantInfo.AdOU;
		hybridOnboardingInformation.PortalUrl = tenantInfo.PortalUrl;
		hybridOnboardingInformation.Realm = tenantInfo.PushTenantId.ToString().ToLowerInvariant();
		hybridOnboardingInformation.SpSiteSubscription = tenantInfo.IndexPartitionId;
		hybridOnboardingInformation.Urn = tenantInfo.Urn;
		hybridOnboardingInformation.CertificateThumbprint = tenantInfo.CurrentCertificateThumbprint;
		hybridOnboardingInformation.StorageLimit = EstimateTenantStorageLimit(ToPushTenantInformation(tenantInfo));
		hybridOnboardingInformation.HybridFeatures = tenantInfo.HybridFeatures;
		return hybridOnboardingInformation;
	}

	internal PushTenantInformation ToPushTenantInformation(PushTenantInformation2 pushTenantInformation2)
	{
		if (pushTenantInformation2 == null)
		{
			return null;
		}
		PushTenantInformation pushTenantInformation3 = new PushTenantInformation();
		pushTenantInformation3.AdOU = pushTenantInformation2.AdOU;
		pushTenantInformation3.CurrentCertificateThumbprint = pushTenantInformation2.CurrentCertificateThumbprint;
		pushTenantInformation3.IndexPartitionId = pushTenantInformation2.IndexPartitionId;
		pushTenantInformation3.PortalUrl = pushTenantInformation2.PortalUrl;
		pushTenantInformation3.PushTenantId = pushTenantInformation2.PushTenantId;
		pushTenantInformation3.Urn = pushTenantInformation2.Urn;
		return pushTenantInformation3;
	}

	public PushTenantInformation GetPushTenantInfo(Guid pushTenantId)
	{
		return ToPushTenantInformation(PushTenantHandler.GetPushTenantInfo(this, pushTenantId));
	}

	public HybridOnboardingInformation GetHybridOnboardingInformation(Guid pushTenantId)
	{
		return ToHybridOnboardingInformation(PushTenantHandler.GetPushTenantInfo(this, pushTenantId));
	}

	internal PushTenantInformation2 GetPushTenantInfo2(Guid pushTenantId)
	{
		return PushTenantHandler.GetPushTenantInfo(this, pushTenantId);
	}

	public long DeleteAllHybridContentForTenant(Guid tenantId)
	{
		if (GetPushTenantInfo(tenantId) == null)
		{
			throw new InvalidOperationException("Cannot delete hybrid content for tenant that is not registered.");
		}
		return SearchContentServiceBackendClient.Get(this).StartHybridContentDeleteTask(tenantId);
	}

	public HybridTenantInformation RefeedAllHybridContentForTenants(List<Guid> siteSubscriptionIds)
	{
		ULS.SendTraceTag(34927813u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::RefeedAllHybridContentForTenant tenant count: {0}", EnumerableHelper.Count((IEnumerable)siteSubscriptionIds));
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		string createdBy = "dummyName_goid";
		if (current != null)
		{
			createdBy = current.Name + "_goid";
		}
		return SearchContentServiceBackendClient.Get(this, createdBy).StartHybridContentRefeedTask(this, siteSubscriptionIds);
	}

	public List<RefeedTenantInformation> GetTenantsWithHybridContent(Guid? siteSubscriptionId)
	{
		ULS.SendTraceTag(34927814u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchServiceApplication::GetTenantsWithHybridContent  {0}", siteSubscriptionId.HasValue ? ("SiteSubscriptionId:" + siteSubscriptionId.ToString()) : "Farm");
		return SearchContentServiceBackendClient.Get(this).GetTenantsWithHybridContent(this, siteSubscriptionId);
	}

	public long GetHybridRefeedStatus(long taskId)
	{
		throw new NotImplementedException();
	}

	public void SaveCustomSensitiveTypeDefinition(Guid tenantId, string definition)
	{
		CustomClassificationOM.SaveCustomSensitiveTypeDefinition(this, tenantId, definition);
	}

	public void DeleteCustomSensitiveTypeDefinition(Guid tenantId)
	{
		CustomClassificationOM.DeleteCustomSensitiveTypeDefinition(this, tenantId);
	}

	public void UpdateTenantClassification(TenantClassificationConfiguration classificationConfig)
	{
		TenantClassificationAccessor.UpdateConfiguration(classificationConfig);
	}

	public TenantClassificationConfiguration GetTenantClassificationConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		return TenantClassificationAccessor.GetConfiguration(tenantId, siteSubscriptionId);
	}

	private bool IsValidHostName(string hostname)
	{
		try
		{
			IPHostEntry hostEntry = Dns.GetHostEntry(hostname);
			return hostEntry != null;
		}
		catch (SocketException)
		{
			return false;
		}
	}

	private string GetSearchContentServiceFrontendAddress()
	{
		string stringProperty = SsaUtil.GetStringProperty(this, "SearchContentService_ExternalPushEndpoint", "");
		if (!string.IsNullOrEmpty(stringProperty))
		{
			return stringProperty;
		}
		string stringProperty2 = SsaUtil.GetStringProperty(this, "SearchContentService_Endpoint", "");
		if (string.IsNullOrEmpty(stringProperty2))
		{
			throw new InvalidOperationException("Cannot determine SearchContentService endpoint, endpoint address is not set.");
		}
		Uri uri = new Uri(stringProperty2);
		UriBuilder uriBuilder = new UriBuilder(uri);
		string text = uriBuilder.Host.ToLowerInvariant();
		if (text.Contains("backend"))
		{
			string text2 = text.Replace("backend", "frontendexternal");
			if (!IsValidHostName(text2))
			{
				text2 = text.Replace("backend", "frontend");
				if (!IsValidHostName(text2))
				{
					text2 = text.Replace("backend", "feeding");
					if (!IsValidHostName(text2))
					{
						throw new InvalidOperationException("Cannot determine SearchContentService endpoint from backend URL; transformed hostname is not valid.");
					}
				}
			}
			uriBuilder.Host = text2;
		}
		else
		{
			if ((!text.Contains("feedingservice") && !text.Contains("frontend")) || uriBuilder.Port != 8443)
			{
				throw new InvalidOperationException("Cannot determine SearchContentService endpoint from backend URL, no matching transformation rule.");
			}
			uriBuilder.Port = 443;
		}
		return uriBuilder.ToString();
	}

	public PushTenantServiceInfo GetPushServiceInfo(Guid siteSubscriptionId)
	{
		if (GetPushTenantInfo(siteSubscriptionId) != null)
		{
			PushTenantServiceInfo pushTenantServiceInfo = new PushTenantServiceInfo("", siteSubscriptionId.ToString(), GetSearchContentServiceFrontendAddress(), ValidContentEncryptionCertificates(siteSubscriptionId), PushTenantManager.DefaultServiceProperties, DateTime.UtcNow.Add(PushTenantManager.CertificatePollInterval));
			pushTenantServiceInfo.ServiceProperties["SearchContentService_ContentFarmId"] = SsaUtil.GetStringProperty(this, "SearchContentService_ContentFarmId", "");
			pushTenantServiceInfo.ServiceProperties["IsOnboarded"] = true;
			return pushTenantServiceInfo;
		}
		PushTenantServiceInfo pushTenantServiceInfo2 = new PushTenantServiceInfo("", siteSubscriptionId.ToString(), "", null, PushTenantManager.DefaultServiceProperties, DateTime.UtcNow.Add(PushTenantManager.CertificatePollInterval));
		pushTenantServiceInfo2.ServiceProperties["IsOnboarded"] = false;
		return pushTenantServiceInfo2;
	}

	public ArrayList GetScsEndPointInfo()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(SsaUtil.GetStringProperty(this, "SearchContentService_FarmId", ""));
		arrayList.Add(SsaUtil.GetStringProperty(this, "SearchContentService_Endpoint", ""));
		return arrayList;
	}

	public List<string> GetEmailDigestRecipients(Guid? tenantId)
	{
		try
		{
			return EmailDigestHandler.GetEmailDigestRecipients(tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7083981u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetEmailDigestRecipients--Exception: {0}", ex);
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void UpdateEmailDigestSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		try
		{
			EmailDigestHandler.UpdateEmailDigestSentTime(updatedPeople, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7083982u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::UpdateEmailDigestSentTime--Exception: {0}", ex);
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	internal void ScsMutateSsa<T>(string key, T value, Action<SearchServiceApplication, T> mutator)
	{
		ULS.SendTraceTag(22320905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property migrated {0} = [{1}]", key, value);
		SearchServiceApplication searchServiceApplication = this;
		for (int i = 0; i < 10; i++)
		{
			try
			{
				mutator(searchServiceApplication, value);
				((SPPersistedObject)searchServiceApplication).Update();
				break;
			}
			catch (SPUpdatedConcurrencyException)
			{
				searchServiceApplication = ((SPPersistedObject)this).Clone() as SearchServiceApplication;
			}
		}
	}

	private string ScsGetAndMigrateString(string key, Action<SearchServiceApplication, string> mutator, string fallback)
	{
		ULS.SendTraceTag(22320906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} not persisted", key);
		string text = SsaUtil.GetStringProperty(this, key, null, forceProperty: true) ?? fallback;
		if (text != null)
		{
			ScsMutateSsa(key, text, mutator);
		}
		return text;
	}

	private int ScsGetAndMigrateInt(string key, Action<SearchServiceApplication, int> mutator, int fallback)
	{
		ULS.SendTraceTag(22320907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search content service configuration property {0} not persisted", key);
		int num = SsaUtil.GetIntProperty(this, key, int.MinValue, retry: false, forceProperty: true);
		if (num == int.MinValue)
		{
			num = fallback;
		}
		if (num != int.MinValue)
		{
			ScsMutateSsa(key, num, mutator);
		}
		return num;
	}

	private CertificateSynchronizer CreateCertificateSynchronizer()
	{
		X509KeyStoreFactory keyStoreFactory = new X509KeyStoreFactory(StoreLocation.LocalMachine);
		X509CertificateFactory certificateFactory = new X509CertificateFactory(GetContentPushEncryptionCertificateMaxAge(), StoreLocation.LocalMachine);
		Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers.SqlSessionWrapper sqlSession = new Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers.SqlSessionWrapper(SearchSettingsStoreSqlSession);
		return new CertificateSynchronizer(sqlSession, keyStoreFactory, certificateFactory);
	}

	public void SynchronizeContentPushEncryptionCertificates(string farmSecretName, string certificatePassword)
	{
		ULS.SendTraceTag(7124244u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trying to synchronized content push encryption certificates for user '{0}'", GetCurrentUserString());
		CertificateSynchronizer certificateSynchronizer = CreateCertificateSynchronizer();
		certificateSynchronizer.Synchronize(farmSecretName, GenerateSecureString(certificatePassword));
		ULS.SendTraceTag(6651908u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Synchronized content push encryption certificates for user '{0}'", GetCurrentUserString());
	}

	public void CreateContentPushEncryptionCertificates()
	{
		Guid empty = Guid.Empty;
		ULS.SendTraceTag(7124245u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trying to create content push certificate for tenant '{0}' by user '{1}'.", empty, GetCurrentUserString());
		string text = ((SPPersistedObject)((SPPersistedObject)this).Farm).Properties["FarmLabel"] as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The {0} property is not set on the SPFarm, unable to create certificate.", new object[1] { "FarmLabel" }));
		}
		CertificateSynchronizer certificateSynchronizer = CreateCertificateSynchronizer();
		certificateSynchronizer.CreateCertificate(empty, text);
		ULS.SendTraceTag(6651909u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Created content push certificate for tenant '{0}' in '{1}' by user '{2}'.", empty, text, GetCurrentUserString());
	}

	private int GetContentPushEncryptionCertificateMaxAge()
	{
		int num = DefaultEncryptionCertificateMaxAgeInDays;
		try
		{
			object property = GetProperty(DefaultEncryptionCertificateMaxAgePropertyName);
			num = Convert.ToInt32(property);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(6651910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content Push encryption certificate max age not set, using fallback value {0}", num);
		}
		return num;
	}

	private SecureString GenerateSecureString(string insecureString)
	{
		SecureString secureString = new SecureString();
		foreach (char c in insecureString)
		{
			secureString.AppendChar(c);
		}
		secureString.MakeReadOnly();
		return secureString;
	}

	public IEnumerable<byte[]> ValidContentEncryptionCertificates(Guid tenantId)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		IEnumerable<byte[]> certificates = null;
		string farmLabel = ((SPPersistedObject)((SPPersistedObject)this).Farm).Properties["FarmLabel"] as string;
		if (string.IsNullOrWhiteSpace(farmLabel))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The {0} property is not set on the SPFarm, unable to retrieve certificates.", new object[1] { "FarmLabel" }));
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			X509KeyStoreFactory keyStoreFactory = new X509KeyStoreFactory(StoreLocation.LocalMachine);
			CertificateReader certificateReader = new CertificateReader(keyStoreFactory);
			ULS.SendTraceTag(6673373u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Reading certificates for tenant '{0}' in farm '{1}' with user '{2}'.", tenantId, farmLabel, GetCurrentUserString());
			certificates = certificateReader.ExportCertificates(farmLabel, tenantId).ToList();
		});
		return certificates;
	}

	public bool NeedsToSynchronizeContentPushEncryptionCertificates()
	{
		CertificateSynchronizer certificateSynchronizer = CreateCertificateSynchronizer();
		return certificateSynchronizer.NeedsSynchronization();
	}

	internal static string GetCurrentUserString()
	{
		string arg = string.Empty;
		if (ServiceSecurityContext.Current != null && ServiceSecurityContext.Current.WindowsIdentity != null && ServiceSecurityContext.Current.WindowsIdentity.Name != null)
		{
			arg = ServiceSecurityContext.Current.WindowsIdentity.Name;
		}
		string arg2 = string.Empty;
		if (WindowsIdentity.GetCurrent() != null && WindowsIdentity.GetCurrent().Name != null)
		{
			arg2 = WindowsIdentity.GetCurrent().Name;
		}
		string arg3 = string.Empty;
		if (SearchAdminUtils.GetCurrentUserName() != null)
		{
			arg3 = SearchAdminUtils.GetCurrentUserName();
		}
		return $"[{arg}][{arg2}][{arg3}]";
	}

	public List<ViralNotificationRecipient> GetViralNotificationRecipients(Guid? tenantId)
	{
		try
		{
			return ViralNotificationHandler.GetViralNotificationRecipients(tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7643978u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::GetViralNotificationRecipients--Exception: {0}", ex);
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	public void UpdateViralNotificationSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		try
		{
			ViralNotificationHandler.UpdateViralNotificationSentTime(updatedPeople, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7643979u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceApplication::UpdateViralNotificationSentTime--Exception: {0}", ex);
			ExceptionUtilities.TranslateExceptionToFaultException(ex);
			throw;
		}
	}

	private SearchUnifiedComplianceSettings EnsureComplianceSettings()
	{
		List<SearchSetting> list = SearchSettings;
		if (list == null)
		{
			throw new InvalidOperationException("EnsureComplianceSettings: search settings cannot be initialized.");
		}
		if (complianceSettings == null)
		{
			throw new InvalidOperationException("complianceSettings field in SearchServiceApplication should always not be null.");
		}
		complianceSettings.EnsureInitialization(this, list, dirtyConfigProperties);
		return complianceSettings;
	}

	private void StoreComplianceConfigurationSettingsInAdminDB(bool checkPerPropertyFlag)
	{
		SearchUnifiedComplianceSettings searchUnifiedComplianceSettings = EnsureComplianceSettings();
		searchUnifiedComplianceSettings.StoreConfigurationSettingsInAdminDB(this, checkPerPropertyFlag);
	}

	private void LoadComplianceConfigSettingsFromAdminDB()
	{
		SearchUnifiedComplianceSettings searchUnifiedComplianceSettings = EnsureComplianceSettings();
		searchUnifiedComplianceSettings.LoadConfigSettingsFromAdminDB(this);
	}

	public void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.AddSearchSubscriptionSettings(tenantId, settings);
	}

	public void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.RemoveSearchSubscriptionSettings(tenantId, forceRemove);
	}

	public SearchSubscriptionSettingsConfigurationSettings ExportSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		return searchSubscriptionSettingsStore.ExportSearchSubscriptionSettings(owningScope);
	}

	public void ImportSearchSubscriptionSettings(SearchObjectOwner owningScope, SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.ImportSearchSubscriptionSettings(owningScope, searchSubscriptionSettingsConfigurationSettings);
	}

	public void DeleteSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.DeleteSearchSubscriptionSettings(owningScope);
	}

	public void InitializeTenant(Guid tenantId, Guid realmId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.InitializeTenant(tenantId, realmId);
	}

	public void UpsertSearchTenantSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.UpsertSearchTenantSettings(tenantId, settings);
	}

	public void SetSearchTenantActive(Guid tenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.SetSearchTenantActive(tenantId);
	}

	public void SetSearchTenantInactive(Guid tenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.SetSearchTenantInactive(tenantId);
	}

	public void SetSearchTenantReadonly(Guid tenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.SetSearchTenantReadonly(tenantId);
	}

	public void SetSearchTenantReadWrite(Guid tenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.SetSearchTenantReadWrite(tenantId);
	}

	public void RemoveSearchTenantSettingsProperties(Guid tenantId, IEnumerable<string> properties)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.RemoveSearchTenantSettingsProperties(tenantId, properties);
	}

	public void ImportSearchTenantSettings(SearchTenantSettings settings)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.ImportSearchTenantSettings(settings);
	}

	public SearchTenantSettings ExportSearchTenantSettings(Guid tenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		return searchSubscriptionSettingsStore.ExportSearchTenantSettings(tenantId);
	}

	public void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		searchSubscriptionSettingsStore.SetTenantRoutingSettings(tenantId, tenantRoutingSettings, realmIdInsteadOfTenantId);
	}

	public TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		SearchSubscriptionSettingsStore searchSubscriptionSettingsStore = new SearchSubscriptionSettingsStore(((SPPersistedObject)this).Id);
		return searchSubscriptionSettingsStore.GetTenantRoutingSettings(tenantId, realmIdInsteadOfTenantId);
	}

	public SearchTaxonomySets GetSearchTaxonomySets()
	{
		return SearchTaxonomySets.GetTaxonomyDictionariesForUpdate(this);
	}

	public void PushSearchTaxonomyUpdate(IEnumerable<SearchTaxonomyUpdate> updates)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			throw new RuntimeException("SearchServiceApplication is not online");
		}
		SearchTaxonomyStore searchTaxonomyStore = new SearchTaxonomyStore(((SPPersistedObject)this).Id);
		searchTaxonomyStore.PushSearchTaxonomyUpdate(updates);
	}

	public void RemoveOldTaxonomyTerms()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SearchAdminUtils.IsSpo())
		{
			SearchObjectAccessChecker.CheckParentFarmRights(this, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		}
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			throw new RuntimeException("SearchServiceApplication is not online");
		}
		SearchTaxonomyStore searchTaxonomyStore = new SearchTaxonomyStore(((SPPersistedObject)this).Id);
		searchTaxonomyStore.RemoveOldTaxonomySets();
	}

	public void FailoverIndexComponents(IEnumerable<string> failoverServerNames)
	{
		ULS.SendTraceTag(36560903u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failing over index components on hosts [{0}]", string.Join(",", failoverServerNames.ToList()));
		foreach (ISearchTopology activeTopology in ActiveTopologies)
		{
			try
			{
				activeTopology.FailoverIndexComponents(failoverServerNames);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36560904u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Got exception ({0}) when failing over on constellation {1}. Ignoring this constellation", ex.ToString(), activeTopology.ConstellationName);
			}
		}
	}
}
