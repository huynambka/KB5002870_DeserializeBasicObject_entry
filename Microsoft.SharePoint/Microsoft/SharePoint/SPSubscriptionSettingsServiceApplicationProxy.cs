using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F1B RID: 7963
	[Guid("6CF86D4A-A3AF-482d-929A-58A0698FF4E6")]
	[SubscriptionSettingsServiceApplicationProxyBackupBehavior]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSubscriptionSettingsServiceApplicationProxy : SPIisWebServiceApplicationProxy
	{
		// Token: 0x06013BDA RID: 80858 RVA: 0x007A8C8C File Offset: 0x007A6E8C
		public SPSubscriptionSettingsServiceApplicationProxy()
		{
		}

		// Token: 0x06013BDB RID: 80859 RVA: 0x007A8C9F File Offset: 0x007A6E9F
		internal SPSubscriptionSettingsServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
			: base(name, serviceProxy, serviceApplicationAddress)
		{
			this.m_loadBalancer = new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
		}

		// Token: 0x17005F55 RID: 24405
		// (get) Token: 0x06013BDC RID: 80860 RVA: 0x007A8CC1 File Offset: 0x007A6EC1
		public override string DisplayName
		{
			get
			{
				return this.TypeName;
			}
		}

		// Token: 0x17005F56 RID: 24406
		// (get) Token: 0x06013BDD RID: 80861 RVA: 0x007A8CC9 File Offset: 0x007A6EC9
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x17005F57 RID: 24407
		// (get) Token: 0x06013BDE RID: 80862 RVA: 0x007A8CDB File Offset: 0x007A6EDB
		// (set) Token: 0x06013BDF RID: 80863 RVA: 0x007A8CE3 File Offset: 0x007A6EE3
		internal SPSubscriptionSettingsSimpleAdminService LocalAdminApplication
		{
			get
			{
				return this.m_localAdminApplication;
			}
			set
			{
				this.m_localAdminApplication = value;
			}
		}

		// Token: 0x06013BE0 RID: 80864 RVA: 0x007A8CEC File Offset: 0x007A6EEC
		internal List<SPSiteSubscriptionFeaturePack> GetAllFeaturePacks()
		{
			List<SPSiteSubscriptionFeaturePack> list = new List<SPSiteSubscriptionFeaturePack>();
			IEnumerable<Guid> propertySetIds = this.GetPropertySetIds(SPSiteSubscriptionSettingsObjectType.FeaturePack);
			if (propertySetIds != null)
			{
				foreach (Guid guid in propertySetIds)
				{
					if (Guid.Empty != guid)
					{
						SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExisting(this, guid, 0L, string.Empty);
						list.Add(spsiteSubscriptionFeaturePack);
					}
				}
			}
			return list;
		}

		// Token: 0x06013BE1 RID: 80865 RVA: 0x007A8D94 File Offset: 0x007A6F94
		internal SPSubscriptionSettingsPropertySetResult GetPropertySet(Guid propertySetId, Guid typeId)
		{
			SPSubscriptionSettingsPropertySetResult result = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetPropertySet"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					result = channel.GetPropertySet(propertySetId, typeId);
				});
			}
			return result;
		}

		// Token: 0x06013BE2 RID: 80866 RVA: 0x007A8E20 File Offset: 0x007A7020
		internal SPSubscriptionSettingsPropertySetInfo SetPropertySet(SPSubscriptionSettingsPropertySet propertySet, bool isDualWrite = false)
		{
			SPSubscriptionSettingsPropertySetInfo info = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.SetPropertySet"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					info = channel.SetPropertySet(propertySet);
				});
			}
			return info;
		}

		// Token: 0x06013BE3 RID: 80867 RVA: 0x007A8EAC File Offset: 0x007A70AC
		internal void DeletePropertySet(Guid propertySetId, Guid typeId, long version, bool isDualWrite = false)
		{
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.DeletePropertySet"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					channel.DeletePropertySet(propertySetId, typeId, version);
				});
			}
		}

		// Token: 0x06013BE4 RID: 80868 RVA: 0x007A8F30 File Offset: 0x007A7130
		internal List<Guid> GetPropertySetIds(Guid typeId)
		{
			List<Guid> result = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetPropertySetIds"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					result = channel.GetPropertySetIds(typeId);
				});
			}
			return result;
		}

		// Token: 0x06013BE5 RID: 80869 RVA: 0x007A8FBC File Offset: 0x007A71BC
		internal void SetMapping(Guid subscriptionId, Guid typeId, Guid propertySetId)
		{
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.SetMapping"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					channel.SetMapping(subscriptionId, typeId, propertySetId);
				});
			}
		}

		// Token: 0x06013BE6 RID: 80870 RVA: 0x007A9040 File Offset: 0x007A7240
		internal void DeleteMapping(Guid subscriptionId, Guid typeId)
		{
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.DeleteMapping"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					channel.DeleteMapping(subscriptionId, typeId);
				});
			}
		}

		// Token: 0x06013BE7 RID: 80871 RVA: 0x007A90C8 File Offset: 0x007A72C8
		internal SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId, bool isDualWrite = false)
		{
			SPSubscriptionSettingsPropertySetResult result = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetSubscriptionPropertySet"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					result = channel.GetSubscriptionPropertySet(subscriptionId, typeId);
				});
			}
			return result;
		}

		// Token: 0x06013BE8 RID: 80872 RVA: 0x007A915C File Offset: 0x007A735C
		internal SPSubscriptionSettingsPropertySetInfo SetSubscriptionPropertySet(Guid subscriptionId, SPSubscriptionSettingsPropertySet propertySet, bool isDualWrite = false)
		{
			SPSubscriptionSettingsPropertySetInfo info = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.SetSubscriptionPropertySet"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					info = channel.SetSubscriptionPropertySet(subscriptionId, propertySet);
				});
			}
			return info;
		}

		// Token: 0x06013BE9 RID: 80873 RVA: 0x007A91E8 File Offset: 0x007A73E8
		internal SPSubscriptionMetadata GetSubscriptionMetadata(Guid subscriptionId, bool isDualWrite = false)
		{
			SPSubscriptionMetadata metadata = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.GetSubscriptionMetadata"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					metadata = channel.GetSubscriptionMetadata(subscriptionId);
				});
			}
			return metadata;
		}

		// Token: 0x06013BEA RID: 80874 RVA: 0x007A9268 File Offset: 0x007A7468
		internal void PutSubscriptionMetadata(SPSiteSubscriptionMetadata metadata, bool isDualWrite = false)
		{
			if (string.IsNullOrEmpty(metadata.Name))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2380615U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
			}
			SPSubscriptionMetadata newMetadata = new SPSubscriptionMetadata(metadata);
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.PutSubscriptionMetadata"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					channel.PutSubscriptionMetadata(newMetadata);
				});
			}
		}

		// Token: 0x06013BEB RID: 80875 RVA: 0x007A9320 File Offset: 0x007A7520
		internal void DeleteSubscriptionMetadata(Guid subscriptionId, bool isDualWrite = false)
		{
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplicationProxy.DeleteSubscriptionMetadata"))
			{
				this.ExecuteOnChannel(delegate(ISubscriptionSettingsServiceApplication channel)
				{
					channel.DeleteSubscriptionMetadata(subscriptionId);
				});
			}
		}

		// Token: 0x06013BEC RID: 80876 RVA: 0x007A937C File Offset: 0x007A757C
		public override void Provision()
		{
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			this.m_loadBalancer.Provision();
			base.Provision();
			this.Update();
		}

		// Token: 0x06013BED RID: 80877 RVA: 0x007A93A2 File Offset: 0x007A75A2
		public override void Unprovision(bool deleteData)
		{
			this.Status = SPObjectStatus.Unprovisioning;
			this.Update();
			this.m_loadBalancer.Unprovision();
			base.Unprovision(deleteData);
			this.Update();
		}

		// Token: 0x06013BEE RID: 80878 RVA: 0x007A93CC File Offset: 0x007A75CC
		private void ExecuteOnChannel(SPSubscriptionSettingsServiceApplicationProxy.CodeBlock codeBlock)
		{
			if (this.m_ChannelInvoker == null)
			{
				lock (this.m_ChannelFactoryLock)
				{
					if (this.m_ChannelInvoker == null)
					{
						Configuration configuration = this.OpenClientConfiguration(SPUtility.GetCurrentGenericSetupPath("WebClients\\SubscriptionSettings"));
						this.m_ChannelInvoker = new SPChannelInvoke<ISubscriptionSettingsServiceApplication>(new SPChannelInvokeSettings(configuration, this.m_loadBalancer)
						{
							RequireDelegation = false
						});
					}
				}
			}
			try
			{
				this.m_ChannelInvoker.ExecuteOnChannel(new Action<ISubscriptionSettingsServiceApplication>(codeBlock.Invoke));
			}
			catch (Exception ex)
			{
				FaultException<SPSubscriptionSettingsActionFault> faultException = ex as FaultException<SPSubscriptionSettingsActionFault>;
				if (faultException != null)
				{
					SPSubscriptionSettingsServiceApplicationProxy.ProcessActionFaults(faultException.Detail);
				}
				throw new SPException(SPResource.GetString("SiteSubscriptionSettingsUnavailable", new object[0]));
			}
		}

		// Token: 0x06013BEF RID: 80879 RVA: 0x007A94A0 File Offset: 0x007A76A0
		private ISubscriptionSettingsServiceApplication GetChannel(Uri address)
		{
			EndpointAddress endpointAddress = new EndpointAddress(address, new AddressHeader[0]);
			string endpointConfigurationName = this.GetEndpointConfigurationName(address);
			if (this.m_ChannelFactory == null || !endpointConfigurationName.Equals(this.m_EndpointConfigurationName))
			{
				lock (this.m_ChannelFactoryLock)
				{
					if (this.m_ChannelFactory == null || !endpointConfigurationName.Equals(this.m_EndpointConfigurationName))
					{
						this.m_ChannelFactory = this.CreateChannelFactory<ISubscriptionSettingsServiceApplication>(endpointConfigurationName);
						this.m_EndpointConfigurationName = endpointConfigurationName;
					}
				}
			}
			return this.m_ChannelFactory.CreateChannelAsProcess<ISubscriptionSettingsServiceApplication>(endpointAddress);
		}

		// Token: 0x06013BF0 RID: 80880 RVA: 0x007A953C File Offset: 0x007A773C
		private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SubscriptionSettings");
			Configuration configuration = this.OpenClientConfiguration(currentGenericSetupPath);
			ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
			configurationChannelFactory.ConfigureCredentials<T>(SPServiceAuthenticationMode.Claims);
			return configurationChannelFactory;
		}

		// Token: 0x06013BF1 RID: 80881 RVA: 0x007A9570 File Offset: 0x007A7770
		private string GetEndpointConfigurationName(Uri address)
		{
			if (null == address)
			{
				throw new ArgumentNullException("null");
			}
			string text = string.Empty;
			string text2 = address.ToString();
			if (text2.EndsWith("optimized", StringComparison.OrdinalIgnoreCase))
			{
				text = "http";
			}
			else
			{
				if (!text2.EndsWith("secure", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1718054448U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "The address '{0}' does not map to a support endpoint configuration.  The operation cannot continue.", new object[] { text2 });
					throw new InvalidOperationException();
				}
				text = "https";
			}
			return text;
		}

		// Token: 0x06013BF2 RID: 80882 RVA: 0x007A95F4 File Offset: 0x007A77F4
		private static void ProcessCommonExceptions(Exception ex, SPServiceLoadBalancerContext context)
		{
			ULS.SendTraceTag(1651863862U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "An error occurred while contacting the subscription settings service at '{0}'.  Exception details: {1}", new object[]
			{
				context.EndpointAddress,
				ex.ToString()
			});
			FaultException<SPSubscriptionSettingsActionFault> faultException = ex as FaultException<SPSubscriptionSettingsActionFault>;
			if (faultException != null)
			{
				SPSubscriptionSettingsServiceApplicationProxy.ProcessActionFaults(faultException.Detail);
			}
			TimeoutException ex2 = ex as TimeoutException;
			if (ex2 != null)
			{
				context.Status = SPServiceLoadBalancerStatus.Failed;
			}
			CommunicationException ex3 = ex as CommunicationException;
			if (ex3 != null)
			{
				context.Status = SPServiceLoadBalancerStatus.Failed;
			}
			throw new SPException(SPResource.GetString("SiteSubscriptionSettingsUnavailable", new object[0]));
		}

		// Token: 0x06013BF3 RID: 80883 RVA: 0x007A9680 File Offset: 0x007A7880
		private static void ProcessActionFaults(SPSubscriptionSettingsActionFault fault)
		{
			switch (fault.FaultType)
			{
			case SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException:
				throw new ArgumentOutOfRangeException(fault.Message);
			case SPSubscriptionSettingsActionFaultType.ArgumentNullException:
				throw new ArgumentNullException(fault.Message);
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

		// Token: 0x17005F58 RID: 24408
		// (get) Token: 0x06013BF4 RID: 80884 RVA: 0x007A970B File Offset: 0x007A790B
		internal static SPSubscriptionSettingsServiceApplicationProxy Local
		{
			get
			{
				if (SPSiteSubscriptionPropertyCollection.ShouldStopReadsFromSubsSettingsDB(Guid.Empty) && SPFarm.CheckFlag(ServerDebugFlags.SubscriptionSettingsDatabaseLogicallyRemoved))
				{
					ULS.SendTraceTag(36501193U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSubscriptionSettingsServiceApplicationProxy:Local - Flight ShouldStopReadsFromSubsSettingsDB is ON and SubscriptionSettingsDatabaseLogicallyRemoved is TRUE: Creating NULL subs-settings proxy");
					return null;
				}
				return SPSubscriptionSettingsServiceApplicationProxy.GetApplicationProxy(SPFarm.Local);
			}
		}

		// Token: 0x06013BF5 RID: 80885 RVA: 0x007A9748 File Offset: 0x007A7948
		private static SPSubscriptionSettingsServiceApplicationProxy GetApplicationProxy(SPFarm farm)
		{
			if (null == farm)
			{
				throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPSubscriptionSettingsServiceApplicationProxy spsubscriptionSettingsServiceApplicationProxy = null;
			SPSubscriptionSettingsServiceProxy spsubscriptionSettingsServiceProxy = farm.GetObject(SPConstants.DefaultLocalObjectName, farm.Id, typeof(SPSubscriptionSettingsServiceProxy)) as SPSubscriptionSettingsServiceProxy;
			if (null != spsubscriptionSettingsServiceProxy)
			{
				spsubscriptionSettingsServiceApplicationProxy = farm.GetObject(SPConstants.DefaultLocalObjectName, spsubscriptionSettingsServiceProxy.Id, typeof(SPSubscriptionSettingsServiceApplicationProxy)) as SPSubscriptionSettingsServiceApplicationProxy;
			}
			return spsubscriptionSettingsServiceApplicationProxy;
		}

		// Token: 0x06013BF6 RID: 80886 RVA: 0x007A97D0 File Offset: 0x007A79D0
		private static void LogUnexpectedCall(Guid subscriptionId = default(Guid), bool reverseCallIsBlocked = false)
		{
			StackTrace stackTrace = new StackTrace(1);
			StackFrame[] frames = stackTrace.GetFrames();
			if (SPSubscriptionSettingsServiceApplicationProxy.ShouldLogUnexpectedCall(frames))
			{
				string name = frames[0].GetMethod().Name;
				string text = string.Join(" @ ", frames.Select<StackFrame, string>((StackFrame frame) => frame.GetMethod().Name).ToArray<string>());
				if (reverseCallIsBlocked)
				{
					ULS.SendTraceTag(24380865U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Blocking Method {0} for SiteSubscription [{1}] from call stack: {2}.", new object[] { name, subscriptionId, text });
					return;
				}
				ULS.SendTraceTag(7214464U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Method {0} should not be called inside SPO anymore, but the SiteSubscription [{1}] still invokes it in call stack: {2}.", new object[] { name, subscriptionId, text });
			}
		}

		// Token: 0x06013BF7 RID: 80887 RVA: 0x007A98BC File Offset: 0x007A7ABC
		private static bool ShouldLogUnexpectedCall(StackFrame[] frames)
		{
			if (frames != null && frames.Length > 0)
			{
				if (frames.Length > 2)
				{
					string immediateCallerMethod = frames[1].GetMethod().Name;
					if (!SPTenantStore.BypassSubscriptionSettingsServiceOnWrite && SPSubscriptionSettingsServiceApplicationProxy.SkipMethods.Any<string>((string m) => string.Equals(immediateCallerMethod, m, StringComparison.OrdinalIgnoreCase)))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0400CEE6 RID: 52966
		internal const string OptimizedEndpointAddressSuffix = "optimized";

		// Token: 0x0400CEE7 RID: 52967
		internal const string OptimizedEndpointConfigurationName = "http";

		// Token: 0x0400CEE8 RID: 52968
		internal const string SecureEndpointAddressSuffix = "secure";

		// Token: 0x0400CEE9 RID: 52969
		internal const string SecureEndpointConfigurationName = "https";

		// Token: 0x0400CEEA RID: 52970
		[Persisted]
		private SPRoundRobinServiceLoadBalancer m_loadBalancer;

		// Token: 0x0400CEEB RID: 52971
		[Persisted]
		private SPSubscriptionSettingsSimpleAdminService m_localAdminApplication;

		// Token: 0x0400CEEC RID: 52972
		private string m_EndpointConfigurationName;

		// Token: 0x0400CEED RID: 52973
		private ChannelFactory<ISubscriptionSettingsServiceApplication> m_ChannelFactory;

		// Token: 0x0400CEEE RID: 52974
		private object m_ChannelFactoryLock = new object();

		// Token: 0x0400CEEF RID: 52975
		private SPChannelInvoke<ISubscriptionSettingsServiceApplication> m_ChannelInvoker;

		// Token: 0x0400CEF0 RID: 52976
		private static readonly Guid LocalAdminApplicationKillswitch = new Guid("EE75A26C-16BB-4FF9-B98C-1D041513C3CC");

		// Token: 0x0400CEF1 RID: 52977
		private static readonly string[] SkipMethods = new string[] { "StoreObject", "RemoveObject" };

		// Token: 0x02001F1C RID: 7964
		// (Invoke) Token: 0x06013BFB RID: 80891
		private delegate void CodeBlock(ISubscriptionSettingsServiceApplication serviceApplication);
	}
}
