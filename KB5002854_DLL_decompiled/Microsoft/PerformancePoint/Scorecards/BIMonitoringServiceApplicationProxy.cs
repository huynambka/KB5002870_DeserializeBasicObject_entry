using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.Threading;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
[Guid("5D21D0F2-4F05-46D4-925D-015304E222D0")]
[IisWebServiceApplicationProxyBackupBehavior]
public sealed class BIMonitoringServiceApplicationProxy : SPIisWebServiceApplicationProxy, IBIMonitoringServiceApplicationProxy
{
	private class CachedRenderedResult
	{
		public string Html;

		public string Script;

		public string MimeType;

		public string ViewHtml;

		public byte[] BytesImageData;

		public DateTime Expiration;

		public CachedRenderedResult(string html, string script, DateTime exp)
		{
			Html = html;
			Script = script;
			Expiration = exp;
		}

		public CachedRenderedResult(string type, string view, byte[] bytes, DateTime exp)
		{
			MimeType = type;
			ViewHtml = view;
			BytesImageData = bytes;
			Expiration = exp;
		}
	}

	private delegate void CodeBlock(IBIMonitoringServiceApplication serviceContract);

	[Persisted]
	private readonly SPServiceLoadBalancer m_LoadBalancer;

	private string m_EndpointConfigurationName;

	private ChannelFactory<IBIMonitoringServiceApplication> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	private ICache _cache = new ServerCache();

	public override string TypeName => "PerformancePoint Service Application Proxy";

	public static BIMonitoringServiceApplicationProxy Default
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			if ((SPServiceContext)null == SPServiceContext.Current)
			{
				throw new InvalidOperationException(ServerCommonResources.GetString("BIMonitoring_Service_Context_Not_Known"));
			}
			BIMonitoringServiceApplicationProxy bIMonitoringServiceApplicationProxy = (BIMonitoringServiceApplicationProxy)(object)SPServiceContext.Current.GetDefaultProxy(typeof(BIMonitoringServiceApplicationProxy));
			if ((SPPersistedObject)null == (SPPersistedObject)(object)bIMonitoringServiceApplicationProxy)
			{
				ULSEvent.eventPpsServiceApplicationNotConfiguredForWebApplication.Send();
				BpmException ex = new BpmException(ServerCommonResources.GetString("BIMonitoring_Application_Proxy_Not_Found"), (ErrorCode)23010);
				ex.EventLogged = true;
				throw ex;
			}
			return bIMonitoringServiceApplicationProxy;
		}
	}

	public BIMonitoringServiceApplicationProxy()
	{
		_ = PerfMon.Global;
	}

	public static BIMonitoringServiceApplicationProxy Create(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
	{
		return Create(name, serviceProxy, serviceApplicationAddress, SPPartitionOptions.UnPartitioned);
	}

	internal static BIMonitoringServiceApplicationProxy Create(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
	{
		BIMonitoringServiceApplicationProxy bIMonitoringServiceApplicationProxy = new BIMonitoringServiceApplicationProxy(name, serviceProxy, serviceApplicationAddress, partitionOptions);
		((SPPersistedObject)bIMonitoringServiceApplicationProxy).Update();
		return bIMonitoringServiceApplicationProxy;
	}

	private BIMonitoringServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (partitionOptions != SPPartitionOptions.UnPartitioned)
		{
			throw new NotSupportedException();
		}
		m_LoadBalancer = (SPServiceLoadBalancer)new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
		SPServiceApplicationProxyUtilities.SetPartitionOptions((SPServiceApplicationProxy)(object)this, partitionOptions);
	}

	public override void Provision()
	{
		m_LoadBalancer.Provision();
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Update();
	}

	public override void Unprovision(bool deleteData)
	{
		m_LoadBalancer.Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Update();
	}

	private SPServiceLoadBalancerContext GetBalancerContext()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		if (val == null)
		{
			throw new BpmException(string.Empty, (ErrorCode)0);
		}
		return val;
	}

	private string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		if (address.Scheme == Uri.UriSchemeHttp)
		{
			return "http";
		}
		if (address.Scheme == Uri.UriSchemeNetTcp)
		{
			if (address.AbsolutePath.EndsWith("/secure", StringComparison.OrdinalIgnoreCase))
			{
				return "tcp-secure";
			}
			return "tcp";
		}
		throw new NotSupportedException();
	}

	private IBIMonitoringServiceApplication GetChannel(Uri address)
	{
		EndpointAddress endpointAddress = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (m_ChannelFactory == null || endpointConfigurationName != m_EndpointConfigurationName)
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null || endpointConfigurationName != m_EndpointConfigurationName)
				{
					if (m_ChannelFactory != null)
					{
						((IDisposable)m_ChannelFactory).Dispose();
					}
					m_ChannelFactory = CreateChannelFactory<IBIMonitoringServiceApplication>(endpointConfigurationName);
					m_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		IBIMonitoringServiceApplication iBIMonitoringServiceApplication = SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<IBIMonitoringServiceApplication>(m_ChannelFactory, endpointAddress);
		((IClientChannel)iBIMonitoringServiceApplication).Open();
		return iBIMonitoringServiceApplication;
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		if (endpointConfigurationName == null)
		{
			throw new ArgumentNullException("endpointConfigurationName");
		}
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\PpsMonitoringServer");
		Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(currentGenericSetupPath);
		ChannelFactory<T> channelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		channelFactory.Endpoint.Behaviors.Add(new BIMonitoringEndpointBehavior());
		SPChannelFactoryOperations.ConfigureCredentials<T>(channelFactory, (SPServiceAuthenticationMode)0);
		return channelFactory;
	}

	private Guid GetRawPartitionId()
	{
		SPContext current = SPContext.Current;
		Guid siteSubscriptionId = Guid.Empty;
		if (current != null)
		{
			siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(current.SiteSubscription.Id);
		}
		return SPServiceApplicationProxyUtilities.GetRawPartitionId((SPServiceApplicationProxy)(object)this, siteSubscriptionId);
	}

	private static Exception HandleChannelException(Exception ex, SPServiceLoadBalancerContext loadBalancerContext)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		if (ex is FaultException<BpmException>)
		{
			FaultException<BpmException> ex2 = ex as FaultException<BpmException>;
			if (ServerUtils.IsAccessDeniedException((Exception)(object)ex2.Detail))
			{
				ServerUtils.UnauthorizedAccessDetected = true;
				if (SPSecurity.CatchAccessDeniedException)
				{
					SPUtility.HandleAccessDenied((Exception)(object)ex2.Detail);
				}
			}
			return (Exception)(object)ex2.Detail;
		}
		if (ex is TimeoutException || ex is EndpointNotFoundException || ex is ProtocolException)
		{
			loadBalancerContext.Status = (SPServiceLoadBalancerStatus)1;
			ULSEvent.eventPpsServiceApplicationUnavailable_s.Send(ex.ToString());
			BpmException ex3 = new BpmException(ServerCommonResources.GetString("AppUnavailable"), (ErrorCode)23031);
			ex3.EventLogged = true;
			return (Exception)(object)ex3;
		}
		if (ex is ThreadAbortException)
		{
			ULSEvent.eventPpsServiceApplicationProxyThreadAborted.Send();
			BpmException ex4 = new BpmException(ServerCommonResources.GetString("AppProxyThreadAborted"), (ErrorCode)23030);
			ex4.EventLogged = true;
			return (Exception)(object)ex4;
		}
		return ServerUtils.HandleException(ex);
	}

	private void ExecuteOnChannel(CodeBlock codeBlock)
	{
		SPServiceLoadBalancerContext val = null;
		try
		{
			val = GetBalancerContext();
			IChannel channel = (IChannel)GetChannel(val.EndpointAddress);
			try
			{
				codeBlock((IBIMonitoringServiceApplication)channel);
				channel.Close();
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, val);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		catch (Exception ex2)
		{
			throw ServerUtils.HandleException(ex2);
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	public DataSource CreateDataSource(string listUrl, DataSource dataSource)
	{
		DataSource result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.CreateDataSource(listUrl, dataSource);
		});
		return result;
	}

	public DataSource UpdateDataSource(DataSource dataSource)
	{
		DataSource result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.UpdateDataSource(dataSource);
		});
		return result;
	}

	public DataSource GetDataSource(RepositoryLocation location)
	{
		DataSource result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetDataSource(location);
		});
		return result;
	}

	public void DeleteDataSource(RepositoryLocation location)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.DeleteDataSource(location);
		});
	}

	public KpiCollection GetKpisFromScorecard(RepositoryLocation scorecardLocation)
	{
		KpiCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetKpisFromScorecard(scorecardLocation);
		});
		return result;
	}

	public void SaveFilterValues(RepositoryLocation elementLocation, ParameterDefinition parameterDefinition, List<string> selections)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.SaveFilterValues(elementLocation, parameterDefinition, selections);
		});
	}

	public ReportView GetAnalyticReportView(RepositoryLocation analyticReportViewLocation)
	{
		ReportView result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetAnalyticReportView(analyticReportViewLocation);
		});
		return result;
	}

	public ReportView GetStrategyMapReportView(RepositoryLocation strategyMapReportViewLocation)
	{
		ReportView result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetStrategyMapReportView(strategyMapReportViewLocation);
		});
		return result;
	}

	public int GetLatestAnalyticReportVersion(Guid analyticReportViewId)
	{
		int result = 0;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetLatestAnalyticReportVersion(analyticReportViewId);
		});
		return result;
	}

	public Guid SaveTemporaryAnalyticReport(ReportView reportView)
	{
		Guid result = Guid.Empty;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.SaveTemporaryAnalyticReport(reportView);
		});
		return result;
	}

	public Guid SaveTemporaryStrategyMapReport(ReportView reportView)
	{
		Guid result = Guid.Empty;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.SaveTemporaryStrategyMapReport(reportView);
		});
		return result;
	}

	public MemberCollection GetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetQueryResultMembers(analyticReportViewLocation, formattingDimensionName);
		});
		return result;
	}

	public Annotation GetAnnotation(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath)
	{
		Annotation result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetAnnotation(scorecardLocation, tupleCollection, cellPath);
		});
		return result;
	}

	public Annotation GetAnnotationByID(Guid annotationID)
	{
		Annotation result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetAnnotationByID(annotationID);
		});
		return result;
	}

	public AnnotationCollection GetAllAnnotationsByScorecardLocation(RepositoryLocation scorecardLoc)
	{
		AnnotationCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetAllAnnotationsByScorecardLocation(scorecardLoc);
		});
		return result;
	}

	public Annotation CreateAnnotation(Annotation annotation)
	{
		Annotation result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.CreateAnnotation(annotation);
		});
		return result;
	}

	public Annotation UpdateAnnotation(Annotation annotation)
	{
		Annotation result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.UpdateAnnotation(annotation);
		});
		return result;
	}

	public void DeleteAnnotation(Guid annotationID)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.DeleteAnnotation(annotationID);
		});
	}

	public void TrimAnnotationByScorecardLocation(RepositoryLocation scorecardLocation)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.TrimAnnotationByScorecardLocation(scorecardLocation);
		});
	}

	public void TrimAnnotationByOwner(string Owner)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.TrimAnnotationByOwner(Owner);
		});
	}

	public void TrimAnnotationUntouchedSince(DateTime untouchedSince)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.TrimAnnotationUntouchedSince(untouchedSince);
		});
	}

	public string[] GetDatabaseNamesFromDataSource(DataSource dataSource)
	{
		string[] result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetDatabaseNamesFromDataSource(dataSource);
		});
		return result;
	}

	public string GetMdx(RepositoryLocation analyticReportViewLocation)
	{
		string result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetMdx(analyticReportViewLocation);
		});
		return result;
	}

	public NameInfoCollection GetCubeNameInfos(DataSource dataSource)
	{
		NameInfoCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetCubeNameInfos(dataSource);
		});
		return result;
	}

	public DataSet GetPreviewDataSet(int maxRecords, DataSource dataSource)
	{
		DataSet result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetPreviewDataSet(maxRecords, dataSource);
		});
		return result;
	}

	public bool TestConnection(DataSource dataSource)
	{
		bool result = false;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.TestConnection(dataSource);
		});
		return result;
	}

	public Cube GetCubeMetaData(RepositoryLocation dataSourceLocation)
	{
		Cube result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetCubeMetaData(dataSourceLocation);
		});
		return result;
	}

	public Cube GetCubeMetaDataForDataSource(DataSource dataSource)
	{
		Cube result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetCubeMetaDataForDataSource(dataSource);
		});
		return result;
	}

	public DimensionCollection GetDimensions(RepositoryLocation dataSourceLocation)
	{
		DimensionCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetDimensions(dataSourceLocation);
		});
		return result;
	}

	public DimensionCollection GetDimensionsFromDataSource(DataSource dataSource)
	{
		DimensionCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetDimensionsFromDataSource(dataSource);
		});
		return result;
	}

	public Cube GetCube(RepositoryLocation dataSourceLocation)
	{
		Cube result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetCube(dataSourceLocation);
		});
		return result;
	}

	public Cube GetCubeFromDataSource(DataSource dataSource)
	{
		Cube result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetCubeFromDataSource(dataSource);
		});
		return result;
	}

	public MemberCollection QueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryDimensionRootMembers(dataSourceLocation, dimensionName);
		});
		return result;
	}

	public MemberCollection QueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryDimensionRootMembersFromDataSource(dataSource, dimensionName);
		});
		return result;
	}

	public MemberCollection QueryTransformMembers(RepositoryLocation dataSourceLocation, MemberCollection memberCollection, QueryTransformMembersType transformType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			result = channel.QueryTransformMembers(dataSourceLocation, memberCollection, transformType);
		});
		return result;
	}

	public MemberCollection QueryChildMembers(RepositoryLocation dataSourceLocation, string memberUniqueName)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryChildMembers(dataSourceLocation, memberUniqueName);
		});
		return result;
	}

	public MemberCollection QueryChildMembersFromDataSource(DataSource dataSource, string memberUniqueName)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryChildMembersFromDataSource(dataSource, memberUniqueName);
		});
		return result;
	}

	public MemberCollection QueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryChildMembersByRangeFromDataSource(dataSource, self, start, count);
		});
		return result;
	}

	public Member QueryRelatedMember(RepositoryLocation dataSourceLocation, string memberUniqueName, MemberRelationship relationship)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Member result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			result = channel.QueryRelatedMember(dataSourceLocation, memberUniqueName, relationship);
		});
		return result;
	}

	public Member QueryRelatedMemberFromDataSource(DataSource dataSource, string memberUniqueName, MemberRelationship relationship)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Member result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			result = channel.QueryRelatedMemberFromDataSource(dataSource, memberUniqueName, relationship);
		});
		return result;
	}

	public NamedSetCollection QueryNamedSets(RepositoryLocation dataSourceLocation)
	{
		NamedSetCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryNamedSets(dataSourceLocation);
		});
		return result;
	}

	public NamedSetCollection QueryNamedSetsFromDataSource(DataSource dataSource)
	{
		NamedSetCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryNamedSetsFromDataSource(dataSource);
		});
		return result;
	}

	public void MaintenanceJob()
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.MaintenanceJob();
		});
	}

	public SettingCollection GetSettings()
	{
		SettingCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetSettings();
		});
		return result;
	}

	public Setting GetSetting(string key)
	{
		Setting result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetSetting(key);
		});
		return result;
	}

	public string GetSettingValue(string key)
	{
		string key2 = "ApplicationSettingValue_" + ((SPPersistedObject)this).Id.ToString() + "_" + key;
		string setting = _cache.Get(key2) as string;
		if (setting == null)
		{
			ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
			{
				setting = channel.GetSettingValue(key);
			});
			if (setting != null)
			{
				_cache.Set(key2, setting, TimeSpan.FromSeconds(1.0));
			}
		}
		return setting;
	}

	public void UpdateSettingValue(string key, string value)
	{
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			channel.UpdateSettingValue(key, value);
		});
		string key2 = "ApplicationSettingValue_" + ((SPPersistedObject)this).Id.ToString() + "_" + key;
		_cache.Remove(key2);
	}

	public AnnotationSetting GetAnnotationSetting()
	{
		AnnotationSetting result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetAnnotationSetting();
		});
		return result;
	}

	public string[] ValidateKpi(RepositoryLocation location)
	{
		string[] result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.ValidateKpi(location);
		});
		return result;
	}

	public string[] ValidateScorecard(RepositoryLocation location)
	{
		string[] result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.ValidateScorecard(location);
		});
		return result;
	}

	public URLValidationResult ValidateSiteCollection(out string siteCollectionUrl, out string siteUrl)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between I4 and Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		siteCollectionUrl = string.Empty;
		siteUrl = string.Empty;
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			return (URLValidationResult)7;
		}
		try
		{
			siteCollectionUrl = SPContext.Current.Site.Url;
			if (SPContext.Current.Site.RootWeb != null && SPContext.Current.Web != null && SPContext.Current.Site.RootWeb.ID != SPContext.Current.Web.ID)
			{
				string url = SPContext.Current.Web.Url;
				if (url.Length > siteCollectionUrl.Length)
				{
					siteUrl = url.Substring(siteCollectionUrl.Length).TrimStart('/');
				}
			}
		}
		catch (Exception)
		{
			if (siteCollectionUrl.Length > 0)
			{
				return (URLValidationResult)8;
			}
			return (URLValidationResult)7;
		}
		URLValidationResult result = (URLValidationResult)5;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			result = channel.ValidateSiteCollection();
		});
		try
		{
			if (1 == (int)result)
			{
				if (siteUrl.Length > 0)
				{
					return (URLValidationResult)2;
				}
				return result;
			}
			return result;
		}
		catch (Exception ex2)
		{
			throw ServerUtils.HandleException(ex2);
		}
	}

	public GridViewData GenerateView(RepositoryLocation scorecardLocation, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags)
	{
		GridViewData result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GenerateView(scorecardLocation, pageFilters, propertyBags);
		});
		return result;
	}

	public GridViewData GenerateViewDirect(Scorecard scorecard, KpiCollection kpis, DataSourceCollection dataSources, IndicatorCollection indicators, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags)
	{
		GridViewData result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GenerateViewDirect(scorecard, kpis, dataSources, indicators, pageFilters, propertyBags);
		});
		return result;
	}

	public KpiCollection GetAsKpis(DataSource dataSource, string listUrl)
	{
		KpiCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetAsKpis(dataSource, listUrl);
		});
		return result;
	}

	public DataTable GetParameterDisplayData(RepositoryLocation providerLocation, ParameterDefinition parameterDefinition, RepositoryLocation parameterSourceLocation, WebPartContext webPartContext)
	{
		DataTable result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetParameterDisplayData(providerLocation, parameterDefinition, parameterSourceLocation, webPartContext);
		});
		return result;
	}

	public DataTable GetFilterDisplayData(RepositoryLocation filterLocation, ParameterDefinition parameterDefinition, List<string> selections, bool useSavedUserSelections, bool selectionsOnly, WebPartContext webPartContext)
	{
		DataTable result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetFilterDisplayData(filterLocation, parameterDefinition, selections, useSavedUserSelections, selectionsOnly, webPartContext);
		});
		return result;
	}

	public DataTable GetParameterMessageData(RepositoryLocation providerLocation, ParameterMessage parameterMessage, RepositoryLocation parameterSourceLocation, ParameterMapping parameterMapping, WebPartContext webPartContext)
	{
		DataTable result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetParameterMessageData(providerLocation, parameterMessage, parameterSourceLocation, parameterMapping, webPartContext);
		});
		return result;
	}

	public MemberCollection QueryTimeIntelligence(RepositoryLocation dataSourceLocation, DateTime currentTime, string formula)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryTimeIntelligence(dataSourceLocation, currentTime, formula);
		});
		return result;
	}

	public MemberCollection QueryTimeIntelligenceDirect(DataSource dataSource, DateTime currentTime, string formula)
	{
		MemberCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.QueryTimeIntelligenceDirect(dataSource, currentTime, formula);
		});
		return result;
	}

	public CustomFCODefinitionCollection GetRegisteredCustomFCOs(CustomFCOType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CustomFCODefinitionCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			result = channel.GetRegisteredCustomFCOs(type);
		});
		return result;
	}

	private void TryGetRenderedHtmlFromCache(string proxyCacheKey, out string html, out string script)
	{
		html = null;
		script = null;
		if (!string.IsNullOrEmpty(proxyCacheKey) && _cache.Get("RenderedHtml_" + proxyCacheKey) is CachedRenderedResult cachedRenderedResult)
		{
			html = cachedRenderedResult.Html;
			script = cachedRenderedResult.Script;
		}
	}

	private void SetRenderedHtmlToCache(string proxyCacheKey, DateTime proxyCacheExpiration, string html, string script)
	{
		if (!string.IsNullOrEmpty(proxyCacheKey) && (!(_cache.Get("RenderedHtml_" + proxyCacheKey) is CachedRenderedResult cachedRenderedResult) || cachedRenderedResult.Expiration < proxyCacheExpiration))
		{
			CachedRenderedResult obj = new CachedRenderedResult(html, script, proxyCacheExpiration);
			_cache.Set("RenderedHtml_" + proxyCacheKey, obj, proxyCacheExpiration - DateTime.UtcNow);
		}
	}

	private void TryGetRenderedImageFromCache(string proxyCacheKey, out string mimetype, out string viewhtml, out byte[] bytesimage)
	{
		mimetype = string.Empty;
		viewhtml = string.Empty;
		bytesimage = null;
		if (!string.IsNullOrEmpty(proxyCacheKey) && _cache.Get("RenderedImage_" + proxyCacheKey) is CachedRenderedResult cachedRenderedResult)
		{
			mimetype = cachedRenderedResult.MimeType;
			viewhtml = cachedRenderedResult.ViewHtml;
			bytesimage = cachedRenderedResult.BytesImageData;
		}
	}

	private void SetRenderedImageToCache(string proxyCacheKey, DateTime proxyCacheExpiration, string mimetype, string viewhtml, byte[] bytesimage)
	{
		if (!string.IsNullOrEmpty(proxyCacheKey) && (!(_cache.Get("RenderedImage_" + proxyCacheKey) is CachedRenderedResult cachedRenderedResult) || cachedRenderedResult.Expiration < proxyCacheExpiration))
		{
			CachedRenderedResult obj = new CachedRenderedResult(mimetype, viewhtml, bytesimage, proxyCacheExpiration);
			_cache.Set("RenderedImage_" + proxyCacheKey, obj, proxyCacheExpiration - DateTime.UtcNow);
		}
	}

	public void CreateReportHtml(out string html, out string script, bool accessibilityMode, AjaxOlapRenderRequestRecord renderRequest)
	{
		if (renderRequest == null)
		{
			throw new ArgumentNullException("renderRequest");
		}
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				RepositoryLocation reportLocation = RepositoryLocation.CreateFromUriString(renderRequest.ReportLocation);
				PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHitBase);
				bool valueAsBool = AppSettings.GetValueAsBool("ApplicationProxyCacheEnabled");
				iBIMonitoringServiceApplication.CreateReportHtml(valueAsBool, out var proxyCacheKey, out var proxyCacheSubs, out var proxyCacheExpiration, out html, out script, renderRequest.TargetControlId, renderRequest.TargetControlType, renderRequest.OlapContextId, renderRequest.Height, renderRequest.Width, reportLocation, renderRequest.Inputs, renderRequest.NavigationAction, renderRequest.ViewProperties, accessibilityMode);
				if (string.IsNullOrEmpty(html))
				{
					TryGetRenderedHtmlFromCache(proxyCacheKey, out html, out script);
					if (string.IsNullOrEmpty(html))
					{
						iBIMonitoringServiceApplication.CreateReportHtml(proxyCacheAttempt: false, out proxyCacheKey, out proxyCacheSubs, out proxyCacheExpiration, out html, out script, renderRequest.TargetControlId, renderRequest.TargetControlType, renderRequest.OlapContextId, renderRequest.Height, renderRequest.Width, reportLocation, renderRequest.Inputs, renderRequest.NavigationAction, renderRequest.ViewProperties, accessibilityMode);
						if (!string.IsNullOrEmpty(html))
						{
							SetRenderedHtmlToCache(proxyCacheKey, proxyCacheExpiration, html, script);
						}
					}
					else
					{
						PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHit);
					}
				}
				if (proxyCacheSubs != null)
				{
					if (!string.IsNullOrEmpty(html))
					{
						html = proxyCacheSubs.Execute(html);
					}
					if (!string.IsNullOrEmpty(script))
					{
						script = proxyCacheSubs.Execute(script);
					}
				}
				channel.Close();
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	public string CreateNavigationMetadata(string targetControlId, string targetControlType, string olapContextId, string metadataContextId, string reportId, string metadataAction)
	{
		RepositoryLocation loc = RepositoryLocation.CreateFromUriString(reportId);
		string result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.CreateNavigationMetadata(targetControlId, targetControlType, olapContextId, metadataContextId, loc, metadataAction);
		});
		return result;
	}

	public ResourceDependencies GetFilterDependencies(RepositoryLocation filterLocation)
	{
		ResourceDependencies result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetFilterDependencies(filterLocation);
		});
		return result;
	}

	public void RenderFilter(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation filterLocation, string renderTargetId, Unit availableHeight, Unit availableWidth, WebPartContext webPartContext)
	{
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				iBIMonitoringServiceApplication.RenderFilter(out html, out script, out webPartContextUpdate, filterLocation, renderTargetId, availableHeight.ToString(CultureInfo.InvariantCulture), availableWidth.ToString(CultureInfo.InvariantCulture), webPartContext);
				channel.Close();
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	public ResourceDependencies GetReportDependencies(RepositoryLocation reportLocation)
	{
		ResourceDependencies result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetReportDependencies(reportLocation);
		});
		return result;
	}

	public void RenderReport(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation reportLocation, string renderTargetId, Unit availableHeight, Unit availableWidth, WebPartContext webPartContext, bool isAccessibilityMode)
	{
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHitBase);
				bool valueAsBool = AppSettings.GetValueAsBool("ApplicationProxyCacheEnabled");
				iBIMonitoringServiceApplication.RenderReport(valueAsBool, out var proxyCacheKey, out var proxyCacheSubs, out var proxyCacheExpiration, out html, out script, out webPartContextUpdate, reportLocation, renderTargetId, availableHeight.ToString(CultureInfo.InvariantCulture), availableWidth.ToString(CultureInfo.InvariantCulture), webPartContext, isAccessibilityMode);
				if (string.IsNullOrEmpty(html))
				{
					TryGetRenderedHtmlFromCache(proxyCacheKey, out html, out script);
					if (string.IsNullOrEmpty(html))
					{
						iBIMonitoringServiceApplication.RenderReport(proxyCacheAttempt: false, out proxyCacheKey, out proxyCacheSubs, out proxyCacheExpiration, out html, out script, out webPartContextUpdate, reportLocation, renderTargetId, availableHeight.ToString(CultureInfo.InvariantCulture), availableWidth.ToString(CultureInfo.InvariantCulture), webPartContext, isAccessibilityMode);
						if (!string.IsNullOrEmpty(html))
						{
							SetRenderedHtmlToCache(proxyCacheKey, proxyCacheExpiration, html, script);
						}
					}
					else
					{
						PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHit);
					}
				}
				if (proxyCacheSubs != null)
				{
					if (!string.IsNullOrEmpty(html))
					{
						html = proxyCacheSubs.Execute(html);
					}
					if (!string.IsNullOrEmpty(script))
					{
						script = proxyCacheSubs.Execute(script);
					}
				}
				channel.Close();
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	private static string SerializeSettings(ExportSettings exportSettings)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.RegisterConverters(new JavaScriptConverter[1]
		{
			new ExportSettingsConverter()
		});
		return javaScriptSerializer.Serialize(exportSettings);
	}

	public bool ReportSupportsExportFormat(ExportFormat itemFormat, RepositoryLocation reportLocation)
	{
		bool result = false;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.ReportSupportsExportFormat(itemFormat, reportLocation);
		});
		return result;
	}

	public OfficeExportInfo ExportReport(ExportSettings exportSettings, RepositoryLocation reportLocation, WebPartContext webPartContext)
	{
		OfficeExportInfo result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.ExportReport(SerializeSettings(exportSettings), reportLocation, webPartContext);
		});
		return result;
	}

	public bool ScorecardSupportsExportFormat(ExportFormat itemFormat, RepositoryLocation scorecardLocation)
	{
		bool result = false;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.ScorecardSupportsExportFormat(itemFormat, scorecardLocation);
		});
		return result;
	}

	public OfficeExportInfo ExportScorecard(ExportSettings exportSettings, RepositoryLocation scorecardLocation, WebPartContext webPartContext)
	{
		OfficeExportInfo result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.ExportScorecard(SerializeSettings(exportSettings), scorecardLocation, webPartContext);
		});
		return result;
	}

	public ResourceDependencies GetScorecardDependencies(RepositoryLocation scorecardLocation)
	{
		ResourceDependencies result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetScorecardDependencies(scorecardLocation);
		});
		return result;
	}

	public void RenderScorecard(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation scorecardLoc, string renderTargetId, Unit availableHeight, Unit availableWidth, WebPartContext webPartContext, bool isAccessibilityMode)
	{
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHitBase);
				bool valueAsBool = AppSettings.GetValueAsBool("ApplicationProxyCacheEnabled");
				iBIMonitoringServiceApplication.RenderScorecard(valueAsBool, out var proxyCacheKey, out var proxyCacheSubs, out var proxyCacheExpiration, out html, out script, out webPartContextUpdate, scorecardLoc, renderTargetId, availableHeight.ToString(CultureInfo.InvariantCulture), availableWidth.ToString(CultureInfo.InvariantCulture), webPartContext, isAccessibilityMode);
				if (string.IsNullOrEmpty(html))
				{
					TryGetRenderedHtmlFromCache(proxyCacheKey, out html, out script);
					if (string.IsNullOrEmpty(html))
					{
						iBIMonitoringServiceApplication.RenderScorecard(proxyCacheAttempt: false, out proxyCacheKey, out proxyCacheSubs, out proxyCacheExpiration, out html, out script, out webPartContextUpdate, scorecardLoc, renderTargetId, availableHeight.ToString(), availableWidth.ToString(), webPartContext, isAccessibilityMode);
						if (!string.IsNullOrEmpty(html))
						{
							SetRenderedHtmlToCache(proxyCacheKey, proxyCacheExpiration, html, script);
						}
					}
					else
					{
						PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHit);
					}
				}
				if (proxyCacheSubs != null)
				{
					if (!string.IsNullOrEmpty(html))
					{
						html = proxyCacheSubs.Execute(html);
					}
					if (!string.IsNullOrEmpty(script))
					{
						script = proxyCacheSubs.Execute(script);
					}
				}
				channel.Close();
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	public void RenderScorecardAjaxControl(out string html, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation scorecardLocation, string renderTargetId, string scorecardControlId, string scorecardControlType, WebPartContext webPartContext)
	{
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				iBIMonitoringServiceApplication.RenderScorecardAjaxControl(out html, out webPartContextUpdate, scorecardLocation, renderTargetId, scorecardControlId, scorecardControlType, webPartContext);
				channel.Close();
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	public string GetRenderControlPreview(RepositoryLocation fcoLocation, string viewType, string width, string height, string nav, string isDesigner, string pageQuery)
	{
		string result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetRenderControlPreview(fcoLocation, viewType, width, height, nav, isDesigner, pageQuery);
		});
		return result;
	}

	public string GetDrillThroughPreview(RepositoryLocation fcoLocation, string isScorecard, string page, string tupleXml, string resultTableIndex, string isAccessibleMode, out string title, out byte[] officeDocumentBytes, out string documentFileName)
	{
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				string drillThroughPreview = iBIMonitoringServiceApplication.GetDrillThroughPreview(fcoLocation, isScorecard, page, tupleXml, resultTableIndex, isAccessibleMode, out title, out officeDocumentBytes, out documentFileName);
				channel.Close();
				return drillThroughPreview;
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	public DecompRenderResultRecord DecompAutoExpand(string navigationContext, DecompQueryParameters queryParameters, string levelUniqueName, string itemUniqueName)
	{
		DecompRenderResultRecord result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.DecompAutoExpand(navigationContext, queryParameters, levelUniqueName, itemUniqueName);
		});
		return result;
	}

	public DecompRenderResultRecord DecompExpand(string navigationContext, DecompQueryParameters queryParameters, string levelUniqueName, string itemUniqueName, string navigationItemUniqueName)
	{
		DecompRenderResultRecord result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.DecompExpand(navigationContext, queryParameters, levelUniqueName, itemUniqueName, navigationItemUniqueName);
		});
		return result;
	}

	public DecompNavigationList DecompCreateNavigationList(string navigationContext, string levelUniqueName, string itemUniqueName)
	{
		DecompNavigationList result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.DecompCreateNavigationList(navigationContext, levelUniqueName, itemUniqueName);
		});
		return result;
	}

	public DecompMemberProperties DecompGetMemberProperties(string navigationContext, string itemUniqueName)
	{
		DecompMemberProperties result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.DecompGetMemberProperties(navigationContext, itemUniqueName);
		});
		return result;
	}

	public DecompRenderResultRecord DecompStartAnalyze(string type, string location, DecompTupleRecord tupleRecord, DecompQueryParameters queryParameters, string viewState)
	{
		DecompRenderResultRecord result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.DecompStartAnalyze(type, location, tupleRecord, queryParameters, viewState);
		});
		return result;
	}

	public bool GetReportViewImageData(string tempFcoLocation, string externalkey, int height, int width, int colStart, int colCount, out string mimeType, out string viewHtml, out byte[] bytesImageData)
	{
		SPServiceLoadBalancerContext balancerContext = GetBalancerContext();
		try
		{
			IChannel channel = (IChannel)GetChannel(balancerContext.EndpointAddress);
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = channel as IBIMonitoringServiceApplication;
			try
			{
				RepositoryLocation tempFcoLocation2 = RepositoryLocation.CreateFromUriString(tempFcoLocation);
				PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHitBase);
				bool valueAsBool = AppSettings.GetValueAsBool("ApplicationProxyCacheEnabled");
				string key;
				DateTime proxyCacheExpiration;
				bool reportViewImageData = iBIMonitoringServiceApplication.GetReportViewImageData(valueAsBool, externalkey, out key, out proxyCacheExpiration, tempFcoLocation2, height, width, colStart, colCount, out mimeType, out viewHtml, out bytesImageData);
				if (reportViewImageData && string.IsNullOrEmpty(mimeType))
				{
					TryGetRenderedImageFromCache(key, out mimeType, out viewHtml, out bytesImageData);
					if (string.IsNullOrEmpty(mimeType))
					{
						reportViewImageData = iBIMonitoringServiceApplication.GetReportViewImageData(proxyCacheAttempt: false, externalkey, out key, out proxyCacheExpiration, tempFcoLocation2, height, width, colStart, colCount, out mimeType, out viewHtml, out bytesImageData);
						if (!string.IsNullOrEmpty(mimeType))
						{
							SetRenderedImageToCache(key, proxyCacheExpiration, mimeType, viewHtml, bytesImageData);
						}
					}
					else
					{
						PerfMon.Global.Increment(PerfMonCounter.ApplicationProxyCacheHit);
					}
				}
				channel.Close();
				return reportViewImageData;
			}
			catch (Exception ex)
			{
				throw HandleChannelException(ex, balancerContext);
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
		finally
		{
			balancerContext.EndOperation();
		}
	}

	public FirstClassElementCollection GetListItems(string listUrl)
	{
		FirstClassElementCollection result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetListItems(listUrl);
		});
		return result;
	}

	public DependentElementInfo GetDependentElements(List<RepositoryLocation> missingItems)
	{
		DependentElementInfo result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetDependentElements(missingItems);
		});
		return result;
	}

	public ParameterSearchResultRecord GetRemainingSearchResults(ParameterSearchRequest parameterSearchRequest, WebPartContext webPartContext)
	{
		if (parameterSearchRequest == null)
		{
			throw new ArgumentNullException("parameterSearchRequest");
		}
		if (webPartContext == null)
		{
			throw new ArgumentNullException("webPartContext");
		}
		RepositoryLocation parameterLocation = RepositoryLocation.CreateFromUriString(parameterSearchRequest.ParameterLocation);
		string searchTerm = SPHttpUtility.UrlKeyValueDecode(parameterSearchRequest.SearchTerm);
		ParameterSearchResultRecord result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.GetRemainingSearchResults(parameterLocation, searchTerm, webPartContext);
		});
		return result;
	}

	public ParameterSearchResultRecord SearchParameterDisplayData(ParameterSearchRequest parameterSearchRequest, WebPartContext webPartContext)
	{
		if (parameterSearchRequest == null)
		{
			throw new ArgumentNullException("parameterSearchRequest");
		}
		if (webPartContext == null)
		{
			throw new ArgumentNullException("webPartContext");
		}
		RepositoryLocation parameterLocation = RepositoryLocation.CreateFromUriString(parameterSearchRequest.ParameterLocation);
		string searchTerm = SPHttpUtility.UrlKeyValueDecode(parameterSearchRequest.SearchTerm);
		ParameterSearchResultRecord result = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			result = channel.SearchParameterDisplayData(parameterLocation, searchTerm, webPartContext);
		});
		return result;
	}

	public ParameterGetRemainingResultRecord GetRemainingParameterDisplayData(RepositoryLocation parameterLocation, WebPartContext webPartContext)
	{
		if (parameterLocation == null)
		{
			throw new ArgumentNullException("parameterLocation");
		}
		if (webPartContext == null)
		{
			throw new ArgumentNullException("webPartContext");
		}
		ParameterGetRemainingResultRecord displayData = null;
		ExecuteOnChannel(delegate(IBIMonitoringServiceApplication channel)
		{
			displayData = channel.GetRemainingParameterDisplayData(parameterLocation, webPartContext);
		});
		return displayData;
	}
}
