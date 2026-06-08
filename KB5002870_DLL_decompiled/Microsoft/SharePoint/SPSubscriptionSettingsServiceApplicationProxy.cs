using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("6CF86D4A-A3AF-482d-929A-58A0698FF4E6")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubscriptionSettingsServiceApplicationProxyBackupBehavior]
internal sealed class SPSubscriptionSettingsServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	private delegate void CodeBlock(ISubscriptionSettingsServiceApplication serviceApplication);

	internal const string OptimizedEndpointAddressSuffix = "optimized";

	internal const string OptimizedEndpointConfigurationName = "http";

	internal const string SecureEndpointAddressSuffix = "secure";

	internal const string SecureEndpointConfigurationName = "https";

	[Persisted]
	private SPRoundRobinServiceLoadBalancer m_loadBalancer;

	[Persisted]
	private SPSubscriptionSettingsSimpleAdminService m_localAdminApplication;

	private string m_EndpointConfigurationName;

	private ChannelFactory<ISubscriptionSettingsServiceApplication> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	private SPChannelInvoke<ISubscriptionSettingsServiceApplication> m_ChannelInvoker;

	private static readonly Guid LocalAdminApplicationKillswitch = new Guid("EE75A26C-16BB-4FF9-B98C-1D041513C3CC");

	private static readonly string[] SkipMethods = new string[2] { "StoreObject", "RemoveObject" };

	public override string DisplayName => TypeName;

	public override string TypeName => SPResource.GetString("SubscriptionSettingsServiceApplicationProxyTypeName");

	internal SPSubscriptionSettingsSimpleAdminService LocalAdminApplication
	{
		get
		{
			return m_localAdminApplication;
		}
		set
		{
			m_localAdminApplication = value;
		}
	}

	internal static SPSubscriptionSettingsServiceApplicationProxy Local
	{
		get
		{
			if (SPSiteSubscriptionPropertyCollection.ShouldStopReadsFromSubsSettingsDB(Guid.Empty) && SPFarm.CheckFlag((ServerDebugFlags)54000))
			{
				ULS.SendTraceTag(36501193u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSubscriptionSettingsServiceApplicationProxy:Local - Flight ShouldStopReadsFromSubsSettingsDB is ON and SubscriptionSettingsDatabaseLogicallyRemoved is TRUE: Creating NULL subs-settings proxy");
				return null;
			}
			return GetApplicationProxy(SPFarm.Local);
		}
	}

	public SPSubscriptionSettingsServiceApplicationProxy()
	{
	}

	internal SPSubscriptionSettingsServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
		m_loadBalancer = new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
	}

	internal List<SPSiteSubscriptionFeaturePack> GetAllFeaturePacks()
	{
		SPSiteSubscriptionFeaturePack sPSiteSubscriptionFeaturePack = null;
		List<SPSiteSubscriptionFeaturePack> list = new List<SPSiteSubscriptionFeaturePack>();
		IEnumerable<Guid> propertySetIds = GetPropertySetIds(SPSiteSubscriptionSettingsObjectType.FeaturePack);
		if (propertySetIds != null)
		{
			foreach (Guid item in propertySetIds)
			{
				if (Guid.Empty != item)
				{
					sPSiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExisting(this, item, 0L, string.Empty);
					list.Add(sPSiteSubscriptionFeaturePack);
				}
			}
		}
		return list;
	}

	internal SPSubscriptionSettingsPropertySetResult GetPropertySet(Guid propertySetId, Guid typeId)
	{
		SPSubscriptionSettingsPropertySetResult result = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetPropertySet"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				result = channel.GetPropertySet(propertySetId, typeId);
			});
		}
		return result;
	}

	internal SPSubscriptionSettingsPropertySetInfo SetPropertySet(SPSubscriptionSettingsPropertySet propertySet, bool isDualWrite = false)
	{
		SPSubscriptionSettingsPropertySetInfo info = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.SetPropertySet"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				info = channel.SetPropertySet(propertySet);
			});
		}
		return info;
	}

	internal void DeletePropertySet(Guid propertySetId, Guid typeId, long version, bool isDualWrite = false)
	{
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.DeletePropertySet"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				channel.DeletePropertySet(propertySetId, typeId, version);
			});
		}
	}

	internal List<Guid> GetPropertySetIds(Guid typeId)
	{
		List<Guid> result = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetPropertySetIds"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				result = channel.GetPropertySetIds(typeId);
			});
		}
		return result;
	}

	internal void SetMapping(Guid subscriptionId, Guid typeId, Guid propertySetId)
	{
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.SetMapping"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				channel.SetMapping(subscriptionId, typeId, propertySetId);
			});
		}
	}

	internal void DeleteMapping(Guid subscriptionId, Guid typeId)
	{
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.DeleteMapping"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				channel.DeleteMapping(subscriptionId, typeId);
			});
		}
	}

	internal SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId, bool isDualWrite = false)
	{
		SPSubscriptionSettingsPropertySetResult result = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetSubscriptionPropertySet"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				result = channel.GetSubscriptionPropertySet(subscriptionId, typeId);
			});
		}
		return result;
	}

	internal SPSubscriptionSettingsPropertySetInfo SetSubscriptionPropertySet(Guid subscriptionId, SPSubscriptionSettingsPropertySet propertySet, bool isDualWrite = false)
	{
		SPSubscriptionSettingsPropertySetInfo info = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.SetSubscriptionPropertySet"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				info = channel.SetSubscriptionPropertySet(subscriptionId, propertySet);
			});
		}
		return info;
	}

	internal SPSubscriptionMetadata GetSubscriptionMetadata(Guid subscriptionId, bool isDualWrite = false)
	{
		SPSubscriptionMetadata metadata = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetSubscriptionMetadata"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				metadata = channel.GetSubscriptionMetadata(subscriptionId);
			});
		}
		return metadata;
	}

	internal void PutSubscriptionMetadata(SPSiteSubscriptionMetadata metadata, bool isDualWrite = false)
	{
		if (string.IsNullOrEmpty(metadata.Name))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2380615u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
		}
		SPSubscriptionMetadata newMetadata = new SPSubscriptionMetadata(metadata);
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.PutSubscriptionMetadata"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				channel.PutSubscriptionMetadata(newMetadata);
			});
		}
	}

	internal void DeleteSubscriptionMetadata(Guid subscriptionId, bool isDualWrite = false)
	{
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.DeleteSubscriptionMetadata"))
		{
			ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
			{
				channel.DeleteSubscriptionMetadata(subscriptionId);
			});
		}
	}

	public override void Provision()
	{
		Status = SPObjectStatus.Provisioning;
		Update();
		m_loadBalancer.Provision();
		base.Provision();
		Update();
	}

	public override void Unprovision(bool deleteData)
	{
		Status = SPObjectStatus.Unprovisioning;
		Update();
		m_loadBalancer.Unprovision();
		base.Unprovision(deleteData);
		Update();
	}

	private void ExecuteOnChannel(CodeBlock codeBlock)
	{
		if (m_ChannelInvoker == null)
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelInvoker == null)
				{
					Configuration clientConfiguration = OpenClientConfiguration(SPUtility.GetCurrentGenericSetupPath("WebClients\\SubscriptionSettings"));
					SPChannelInvokeSettings sPChannelInvokeSettings = new SPChannelInvokeSettings(clientConfiguration, m_loadBalancer);
					sPChannelInvokeSettings.RequireDelegation = false;
					m_ChannelInvoker = new SPChannelInvoke<ISubscriptionSettingsServiceApplication>(sPChannelInvokeSettings);
				}
			}
		}
		try
		{
			m_ChannelInvoker.ExecuteOnChannel(codeBlock.Invoke);
		}
		catch (Exception ex)
		{
			if (ex is FaultException<SPSubscriptionSettingsActionFault> ex2)
			{
				ProcessActionFaults(ex2.Detail);
			}
			throw new SPException(SPResource.GetString("SiteSubscriptionSettingsUnavailable"));
		}
	}

	private ISubscriptionSettingsServiceApplication GetChannel(Uri address)
	{
		EndpointAddress address2 = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (m_ChannelFactory == null || !endpointConfigurationName.Equals(m_EndpointConfigurationName))
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null || !endpointConfigurationName.Equals(m_EndpointConfigurationName))
				{
					m_ChannelFactory = CreateChannelFactory<ISubscriptionSettingsServiceApplication>(endpointConfigurationName);
					m_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		return m_ChannelFactory.CreateChannelAsProcess(address2);
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SubscriptionSettings");
		Configuration configuration = OpenClientConfiguration(currentGenericSetupPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		configurationChannelFactory.ConfigureCredentials(SPServiceAuthenticationMode.Claims);
		return configurationChannelFactory;
	}

	private string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("null");
		}
		string empty = string.Empty;
		string text = address.ToString();
		if (text.EndsWith("optimized", StringComparison.OrdinalIgnoreCase))
		{
			return "http";
		}
		if (text.EndsWith("secure", StringComparison.OrdinalIgnoreCase))
		{
			return "https";
		}
		ULS.SendTraceTag(1718054448u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "The address '{0}' does not map to a support endpoint configuration.  The operation cannot continue.", text);
		throw new InvalidOperationException();
	}

	private static void ProcessCommonExceptions(Exception ex, SPServiceLoadBalancerContext context)
	{
		ULS.SendTraceTag(1651863862u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "An error occurred while contacting the subscription settings service at '{0}'.  Exception details: {1}", context.EndpointAddress, ex.ToString());
		if (ex is FaultException<SPSubscriptionSettingsActionFault> ex2)
		{
			ProcessActionFaults(ex2.Detail);
		}
		if (ex is TimeoutException)
		{
			context.Status = SPServiceLoadBalancerStatus.Failed;
		}
		if (ex is CommunicationException)
		{
			context.Status = SPServiceLoadBalancerStatus.Failed;
		}
		throw new SPException(SPResource.GetString("SiteSubscriptionSettingsUnavailable"));
	}

	private static void ProcessActionFaults(SPSubscriptionSettingsActionFault fault)
	{
		switch (fault.FaultType)
		{
		case SPSubscriptionSettingsActionFaultType.ArgumentNullException:
			throw new ArgumentNullException(fault.Message);
		case SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException:
			throw new ArgumentOutOfRangeException(fault.Message);
		case SPSubscriptionSettingsActionFaultType.SPDatabaseException:
			throw new SPDatabaseException(fault.Message);
		case SPSubscriptionSettingsActionFaultType.SPDeletedConcurrencyException:
			throw new SPDeletedConcurrencyException();
		case SPSubscriptionSettingsActionFaultType.SPUpdatedConcurrencyException:
			throw new SPUpdatedConcurrencyException();
		case SPSubscriptionSettingsActionFaultType.ArgumentException:
			throw new ArgumentNullException(fault.Message);
		case SPSubscriptionSettingsActionFaultType.SPException:
			throw new SPException(fault.Message);
		default:
			throw new SPException(fault.Message);
		}
	}

	private static SPSubscriptionSettingsServiceApplicationProxy GetApplicationProxy(SPFarm farm)
	{
		if (null == farm)
		{
			throw new SPException(SPResource.GetString("NoFarmObject"));
		}
		SPSubscriptionSettingsServiceApplicationProxy result = null;
		SPSubscriptionSettingsServiceProxy sPSubscriptionSettingsServiceProxy = farm.GetObject(SPConstants.DefaultLocalObjectName, farm.Id, typeof(SPSubscriptionSettingsServiceProxy)) as SPSubscriptionSettingsServiceProxy;
		if (null != sPSubscriptionSettingsServiceProxy)
		{
			result = farm.GetObject(SPConstants.DefaultLocalObjectName, sPSubscriptionSettingsServiceProxy.Id, typeof(SPSubscriptionSettingsServiceApplicationProxy)) as SPSubscriptionSettingsServiceApplicationProxy;
		}
		return result;
	}

	private static void LogUnexpectedCall(Guid subscriptionId = default(Guid), bool reverseCallIsBlocked = false)
	{
		StackTrace stackTrace = new StackTrace(1);
		StackFrame[] frames = stackTrace.GetFrames();
		if (ShouldLogUnexpectedCall(frames))
		{
			string name = frames[0].GetMethod().Name;
			string text = string.Join(" @ ", frames.Select((StackFrame frame) => frame.GetMethod().Name).ToArray());
			if (reverseCallIsBlocked)
			{
				ULS.SendTraceTag(24380865u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Blocking Method {0} for SiteSubscription [{1}] from call stack: {2}.", name, subscriptionId, text);
			}
			else
			{
				ULS.SendTraceTag(7214464u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Method {0} should not be called inside SPO anymore, but the SiteSubscription [{1}] still invokes it in call stack: {2}.", name, subscriptionId, text);
			}
		}
	}

	private static bool ShouldLogUnexpectedCall(StackFrame[] frames)
	{
		if (frames != null && frames.Length > 0)
		{
			if (frames.Length > 2)
			{
				string immediateCallerMethod = frames[1].GetMethod().Name;
				if (!SPTenantStore.BypassSubscriptionSettingsServiceOnWrite && SkipMethods.Any((string m) => string.Equals(immediateCallerMethod, m, StringComparison.OrdinalIgnoreCase)))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
