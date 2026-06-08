using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Security;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
[Guid("B35438A3-9778-4ea3-8E4F-6DAC0BD9CE89")]
[IisWebServiceApplicationProxyBackupBehavior]
[ReflectionPermission(SecurityAction.Assert, Unrestricted = true)]
[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[WebPermission(SecurityAction.Assert, Unrestricted = true)]
public sealed class BdcServiceApplicationProxy : SPIisWebServiceApplicationProxy, IDisposable
{
	private delegate T ExecuteDelegate<T>(IBdcServiceApplication bdcsa);

	private const int LockTimeout = 100000;

	private const int MaxBdcSize = 500000;

	private static IDictionary<Guid, BdcServiceApplicationProxyState> serviceApplicationProxyStateByServiceApplicationProxyId;

	private static IDictionary<Guid, LoadController> serviceApplicationProxyLoadControllers;

	private static object syncRoot;

	[Persisted]
	private SPServiceLoadBalancer loadBalancer;

	private BdcServiceApplicationProxyState bdcServiceApplicationProxyState;

	private static ReaderWriterLock rwLock;

	private static IDictionary<EndpointAddress, ChannelFactory<IBdcServiceApplication>> channelFactoriesByEndpoint;

	private LoadController loadController;

	private static PermissionSet channelPerms;

	private static WebPermission webPermission;

	[Persisted]
	private Dictionary<SystemType, bool> systemTypesEnabled = new Dictionary<SystemType, bool>();

	private static SPStackTraceLogger<string> _stackLogger;

	private bool disposed;

	public override string TypeName => Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplicationProxy_TypeName");

	public override SPAdministrationLink ManageLink => new SPAdministrationLink("/_admin/BDC/ViewBDCApplication.aspx?AppId=" + base.Id.ToString());

	static BdcServiceApplicationProxy()
	{
		serviceApplicationProxyStateByServiceApplicationProxyId = new Dictionary<Guid, BdcServiceApplicationProxyState>();
		serviceApplicationProxyLoadControllers = new Dictionary<Guid, LoadController>();
		syncRoot = new object();
		rwLock = new ReaderWriterLock();
		channelFactoriesByEndpoint = new Dictionary<EndpointAddress, ChannelFactory<IBdcServiceApplication>>();
		channelPerms = new PermissionSet(null);
		webPermission = new WebPermission(NetworkAccess.Connect, new Regex(".*"));
		_stackLogger = new SPStackTraceLogger<string>(delegate(StackTrace stack, string stackStr, string hash)
		{
			new StackTraceHash(stackStr, hash).WriteLog();
		}, delegate(string hash, string op)
		{
			new StackTraceLog(hash, "BdcServiceApplicationProxy", op, null, null).WriteLog();
		});
		channelPerms.AddPermission(webPermission);
	}

	public BdcServiceApplicationProxy()
	{
	}

	public bool IsSystemTypeEnabled(SystemType systemType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if (systemTypesEnabled.ContainsKey(systemType))
		{
			flag = systemTypesEnabled[systemType];
		}
		ULS.SendTraceTag(402009u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IsSystemTypeEnabled[{0}] : {1}", systemType, flag);
		return flag;
	}

	public void EnableSystemType(SystemType systemType, bool value)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		if (!localOrThrow.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(402010u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Access Denied to SetSystemTypeEnable");
			throw new AccessDeniedException();
		}
		ULS.SendTraceTag(402011u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting system type '{0}', enabled - {1}", systemType, value);
		lock (syncRoot)
		{
			systemTypesEnabled[systemType] = value;
		}
		Update();
	}

	internal BdcServiceApplicationProxy(string name, BdcServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
		SPServiceApplicationProxyUtilities.SetPartitionOptions(this, partitionOptions);
		loadBalancer = new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
		Status = SPObjectStatus.Disabled;
	}

	internal void ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		string[] tmpErrors = null;
		MetadataObjectStruct tmpStruct = readStruct;
		Pair<string[], MetadataObjectStruct> val = Execute("ReadSlicedXml", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			serviceApplication.ReadSlicedXml(xml, out tmpErrors, packageContents, parentStruct, ref tmpStruct, CultureInfo.CurrentUICulture.LCID);
			return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = val.First;
		readStruct = val.Second;
	}

	internal string WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents)
	{
		return Execute("WriteSlicedXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.WriteSlicedXml(metadataObjectStruct, packageContents), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AdministrationMetadataCatalog CreateAdminCatalogWithoutCanary(Guid partitionId)
	{
		AdministrationMetadataCatalogStruct rawValues = new AdministrationMetadataCatalogStruct(0u, partitionId.ToString(), isCached: true, 0, partitionId);
		MetadataObjectStruct metadataObjectStruct = Execute("CreateWithoutCanary_" + rawValues.GetType().Name, 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, null), performCanaryCheck: false, isChannelThatDelegatesIdentity: true);
		return new AdministrationMetadataCatalog(metadataObjectStruct.Id, partitionId, this);
	}

	public AdministrationMetadataCatalog GetAdministrationMetadataCatalog()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Guid empty = Guid.Empty;
		return GetCatalogPairForSubscriber(empty).Second;
	}

	public DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Guid empty = Guid.Empty;
		return GetCatalogPairForSubscriber(empty).First;
	}

	public LoadController GetLoadController()
	{
		if (loadController == null)
		{
			lock (syncRoot)
			{
				if (loadController == null)
				{
					ULS.SendTraceTag(1717974126u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Assigning LoadController for proxy : {0}", Name);
					serviceApplicationProxyLoadControllers.TryGetValue(base.Id, out loadController);
					if (loadController == null)
					{
						loadController = new LoadController(this);
						serviceApplicationProxyLoadControllers[base.Id] = loadController;
					}
				}
			}
		}
		return loadController;
	}

	internal Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> GetCatalogPairForSubscriber(Guid siteSubscriptionId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Guid rawPartitionId = SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
		return GetCatalogPairForPartition(rawPartitionId);
	}

	internal Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> GetCatalogPairForPartition(Guid partitionId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetServiceApplicationProxyState().GetCatalogPair(partitionId);
	}

	internal void RemoveCatalogPairForPartition(Guid partitionId)
	{
		GetServiceApplicationProxyState().RemoveCatalogPair(partitionId);
	}

	internal bool DoesCatalogPairForPartitionExist(Guid partitionId)
	{
		return GetServiceApplicationProxyState().DoesCatalogPairExist(partitionId);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1717974127u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplicationProxy::Provision()");
		Status = SPObjectStatus.Provisioning;
		Update();
		loadBalancer.Provision();
		base.Provision();
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(1717974128u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplicationProxy::Provision()");
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(1717974129u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplicationProxy::Unprovision() for proxy : {0}", Name);
		Status = SPObjectStatus.Unprovisioning;
		Update();
		loadBalancer.Unprovision();
		StopCacheInvalidationStateTracker();
		StopLoadContollerRefresher();
		base.Unprovision(deleteData);
		Status = SPObjectStatus.Disabled;
		Update();
		ULS.SendTraceTag(1717974130u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplicationProxy::Unprovision() for proxy : {0}", Name);
	}

	public override void Delete()
	{
		ULS.SendTraceTag(1717974131u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplicationProxy::Delete() for proxy : {0}", Name);
		StopCacheInvalidationStateTracker();
		StopLoadContollerRefresher();
		base.Delete();
		ULS.SendTraceTag(1717974132u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplicationProxy::Delete() for proxy : {0}", Name);
	}

	private T Execute<T>(string operationName, uint maxRunningTime, ExecuteDelegate<T> operation, bool performCanaryCheck, bool isChannelThatDelegatesIdentity)
	{
		using (new SPMonitoredScope("Bdc ExecuteOnChannel: " + operationName))
		{
			SPServiceLoadBalancerContext sPServiceLoadBalancerContext = null;
			if (performCanaryCheck)
			{
				PerformWriteSecurityChecks();
			}
			_stackLogger.LogStack(2, operationName);
			int num = 0;
			bool flag = false;
			object obj = null;
			do
			{
				try
				{
					flag = false;
					ULS.SendTraceTag(1717974133u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc loadBalancer.BeginOperation()");
					using (new SPMonitoredScope("Bdc LoadBalancer.BeginOperation()", 1000u))
					{
						sPServiceLoadBalancerContext = loadBalancer.BeginOperation();
					}
					ULS.SendTraceTag(1717974134u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc loadBalancer.BeginOperation()");
					ULS.SendTraceTag(1717974135u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc proxy.GetChannel()");
					IBdcServiceApplication bdcServiceApplication = null;
					using (new SPMonitoredScope("Bdc proxy.GetChannel()", 1000u))
					{
						bdcServiceApplication = GetChannel(sPServiceLoadBalancerContext.EndpointAddress, isChannelThatDelegatesIdentity);
					}
					ULS.SendTraceTag(1717974136u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc proxy.GetChannel()");
					IClientChannel clientChannel = bdcServiceApplication as IClientChannel;
					using (new OperationContextScope(clientChannel))
					{
						if (BdcAccessControlList.IsOnTenantAdminSite())
						{
							MessageHeader<bool> messageHeader = new MessageHeader<bool>(content: true);
							OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader.GetUntypedHeader("IsTenantAdmin", "Bdc"));
						}
						if (BdcAccessControlList.CameThroughRemoteAdminService)
						{
							MessageHeader<bool> messageHeader2 = new MessageHeader<bool>(content: true);
							OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader2.GetUntypedHeader("CameThroughRemoteAdminService", "Bdc"));
						}
						try
						{
							ULS.SendTraceTag(1717974137u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc '" + operationName + "' in BdcServiceApplicationProxy.");
							if (maxRunningTime < 0)
							{
								using (new SPMonitoredScope(operationName))
								{
									obj = operation(bdcServiceApplication);
								}
							}
							else
							{
								using (new SPMonitoredScope(operationName, maxRunningTime))
								{
									channelPerms.Assert();
									try
									{
										obj = operation(bdcServiceApplication);
									}
									finally
									{
										CodeAccessPermission.RevertAssert();
									}
								}
							}
							ULS.SendTraceTag(1717974138u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc '" + operationName + "' in BdcServiceApplicationProxy.");
						}
						finally
						{
							try
							{
								clientChannel.Close();
							}
							catch (CommunicationObjectFaultedException)
							{
								clientChannel.Abort();
								throw;
							}
							catch (TimeoutException)
							{
								clientChannel.Abort();
								throw;
							}
						}
					}
				}
				catch (FaultException<BdcExceptionState> ex3)
				{
					BdcException reconstructException = ex3.Detail.ReconstructException;
					reconstructException.ExceptionHelper = ExceptionHelper.Instance;
					throw reconstructException;
				}
				catch (FaultException<MetadataExceptionState> ex4)
				{
					throw ex4.Detail.ReconstructException;
				}
				catch (FaultException<PackageFormatExceptionState> ex5)
				{
					throw ex5.Detail.ReconstructException;
				}
				catch (FaultException<ArgumentException> ex6)
				{
					ArgumentException detail = ex6.Detail;
					throw new ArgumentException(detail.Message, detail);
				}
				catch (FaultException<InvalidOperationException> ex7)
				{
					InvalidOperationException detail2 = ex7.Detail;
					throw new InvalidOperationException(detail2.Message, detail2);
				}
				catch (FaultException<ArgumentNullException> ex8)
				{
					ArgumentNullException detail3 = ex8.Detail;
					throw new ArgumentNullException(detail3.Message, detail3);
				}
				catch (FaultException<ArgumentOutOfRangeException> ex9)
				{
					ArgumentOutOfRangeException detail4 = ex9.Detail;
					throw new ArgumentOutOfRangeException(detail4.Message, detail4);
				}
				catch (CommunicationException ex10)
				{
					ULS.SendTraceTag(2425929u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Logging unknown/unexpected client side exception: " + ex10.GetType().Name + ". This will cause this application server to be removed from the load balancer queue. Exception: " + ex10.ToString());
					if (ex10 is ServerTooBusyException || ex10 is EndpointNotFoundException)
					{
						flag = true;
					}
					sPServiceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
					ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceApplicationProxyUnexpectedException, null, Name, ex10.Message);
					if (!flag || num + 1 >= 2)
					{
						throw FilteredCommunicationException(ex10, SPResource.GetString("BDCUnknownError"));
					}
					ULS.SendTraceTag(2762753u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retriable exception has occured. Retry number {0}. Maximum number of retries are {1}", num + 1, 2);
				}
				catch (Exception ex11)
				{
					ULS.SendTraceTag(1717974320u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Logging unknown/unexpected client side exception: " + ex11.GetType().Name + ". This will cause this application server to be removed from the load balancer queue. Exception: " + ex11.ToString());
					if (sPServiceLoadBalancerContext != null)
					{
						sPServiceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
					}
					ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceApplicationProxyUnexpectedException, null, Name, ex11.Message);
					throw;
				}
				finally
				{
					num++;
					if (sPServiceLoadBalancerContext != null)
					{
						ULS.SendTraceTag(1717974321u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering loadBalancer.EndOperation()");
						using (new SPMonitoredScope("loadBalancer.EndOperation()", 1000u))
						{
							sPServiceLoadBalancerContext.EndOperation();
						}
						ULS.SendTraceTag(1717974322u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed loadBalancer.EndOperation()");
					}
				}
			}
			while (num < 2 && flag);
			return (T)obj;
		}
	}

	public Guid GetServiceApplicationId()
	{
		return Execute("GetServiceApplicationId", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetServiceApplicationId(), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal Guid[] GetAllPartitionIds()
	{
		return Execute("GetAllPartitionIds", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllPartitionIds(), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
	{
		return Execute("GetAllLocalizedNames", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllLocalizedNames(metadataObjectStruct, settingId, merged), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
	{
		return Execute("GetAllLocalizedNames", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllLocalizedNames(metadataObjectId, partitionId, settingId, merged), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
	{
		return Execute("GetAllProperties", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllProperties(metadataObjectStruct, settingId, merged), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
	{
		return Execute("GetAllProperties", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllProperties(metadataObjectId, partitionId, settingId, merged), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId)
	{
		Execute("SaveLocalizedName", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.SaveLocalizedName(metadataObjectStruct, lcid, name, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Execute("ClearLocalizedNames", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.ClearLocalizedNames(metadataObjectStruct, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId)
	{
		Execute("RemoveLocalizedName", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.RemoveLocalizedName(metadataObjectStruct, lcid, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct)
	{
		Execute("SaveProperty", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.SaveProperty(metadataObjectStruct, propertyStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Execute("ClearProperties", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.ClearProperties(metadataObjectStruct, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId)
	{
		Execute("RemoveProperty", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.RemoveProperty(metadataObjectStruct, name, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallBack, string settingId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return Execute("HaveRights", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.HaveRights(metadataObjectStruct, rights, fallBack, settingId), performCanaryCheck: false, isChannelThatDelegatesIdentity: true);
	}

	internal AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback)
	{
		return Execute("GetAccessControlEntries", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAccessControlEntries(metadataObjectStruct, settingId, fallback), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId)
	{
		Execute("SetAccessControlEntries", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.SetAccessControlEntries(metadataObjectStruct, aces, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct)
	{
		return Execute("Create_" + rawValues.GetType().Name, 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, parentStruct), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct)
	{
		return Execute("Update_" + metadataObjectStruct.GetType().Name, 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Update(metadataObjectStruct), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void Delete(MetadataObjectStruct metadataObjectStruct)
	{
		Execute("Delete_" + metadataObjectStruct.GetType().Name, uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.Delete(metadataObjectStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void MergeXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string[] tmpErrors = null;
		MetadataObjectStruct tmpStruct = mergedStruct;
		Pair<string[], MetadataObjectStruct> val = Execute("MergeXml", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			serviceApplication.MergeXml(xml, out tmpErrors, packageContents, parentStruct, ref tmpStruct, settingId, CultureInfo.CurrentUICulture.LCID);
			return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = val.First;
		mergedStruct = val.Second;
	}

	internal void ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		string[] tmpErrors = null;
		MetadataObjectStruct tmpStruct = readStruct;
		Pair<string[], MetadataObjectStruct> val = Execute("ReadXml", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			serviceApplication.ReadXml(xml, out tmpErrors, packageContents, parentStruct, ref tmpStruct, CultureInfo.CurrentUICulture.LCID);
			return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = val.First;
		readStruct = val.Second;
	}

	internal string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId)
	{
		return Execute("WriteXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.WriteXml(metadataObjectStruct, packageContents, settingId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct)
	{
		Execute("CopyAclAcrossChildren", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.CopyAclAcrossChildren(metadataObjectStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Execute("CopyAclAcrossChildren", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.CopyAclAcrossChildrenForSetting(metadataObjectStruct, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Execute("CopyAclToSetting", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.CopyAclToSetting(metadataObjectStruct, settingId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince()
	{
		return Execute("GetCacheInvalidationRecordsSince", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetCacheInvalidationRecordsSince(DateTime.Now.AddMinutes(-5.0)), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, bool updateModel)
	{
		ValidateBdcModelSize(xml.Length);
		Guid partitionId = Guid.Empty;
		if (SPServiceContext.Current != null)
		{
			partitionId = SPServiceContext.Current.SiteSubscriptionId;
		}
		ModelStruct[] modelsByName = GetModelsByName("*", CultureInfo.CurrentCulture.LCID, partitionId);
		if (modelsByName != null)
		{
			ValidateNumberOfBdcModels(modelsByName.Length);
		}
		string[] tmpErrors = null;
		ModelStruct result = Execute("ImportPackage", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ImportPackage(xml, out tmpErrors, packageContents, adminStruct, settingId, CultureInfo.CurrentUICulture.LCID, updateModel), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = tmpErrors;
		return result;
	}

	internal ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, bool updateModel, Guid jobId)
	{
		ValidateBdcModelSize(xml.Length);
		Guid guid = Guid.Empty;
		if (SPServiceContext.Current != null)
		{
			guid = SPServiceContext.Current.SiteSubscriptionId;
			if (guid == Guid.Empty)
			{
				guid = SPServiceApplicationUtilities.DefaultPartitionId;
			}
		}
		ModelStruct[] modelsByName = GetModelsByName("*", CultureInfo.CurrentCulture.LCID, guid);
		if (modelsByName != null)
		{
			ValidateNumberOfBdcModels(modelsByName.Length);
		}
		string[] tmpErrors = null;
		ModelStruct result = Execute("ImportPackage", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ImportPackage(xml, out tmpErrors, packageContents, adminStruct, settingId, CultureInfo.CurrentUICulture.LCID, updateModel, jobId), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = tmpErrors;
		return result;
	}

	private void ValidateBdcModelSize(int length)
	{
		int value = -1;
		bool flag = false;
		if (loadController == null)
		{
			loadController = new LoadController(this);
		}
		if (SPServiceContext.Current != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
			flag = settings.TryGetAdminProperty("MaxBdcModelSize", out value);
		}
		if (!flag)
		{
			try
			{
				if (loadController.IsThrottleRuleEnabled((ThrottleScope)0, (ThrottleType)6))
				{
					value = loadController.GetThrottleRuleDefault((ThrottleScope)0, (ThrottleType)6);
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1953928u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.Message);
			}
		}
		if (value > 0 && length > value)
		{
			throw new QuotaExceededException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_ModelMaxSizeError"), new object[1] { value }));
		}
	}

	private void ValidateNumberOfBdcModels(int numberOfModels)
	{
		int value = -1;
		bool flag = false;
		if (loadController == null)
		{
			loadController = new LoadController(this);
		}
		if (SPServiceContext.Current != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
			flag = settings.TryGetAdminProperty("MaxNumberOfBdcModel", out value);
		}
		if (!flag)
		{
			try
			{
				if (loadController.IsThrottleRuleEnabled((ThrottleScope)0, (ThrottleType)7))
				{
					value = loadController.GetThrottleRuleDefault((ThrottleScope)0, (ThrottleType)7);
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1953929u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.Message);
			}
		}
		if (value > 0 && numberOfModels >= value)
		{
			ULS.SendTraceTag(2484064u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Blocking model import as number of BDC models, in a tenant, reached its threshold value {0}.", value);
			throw new QuotaExceededException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxNumberOfModelExceededError"), new object[1] { value }));
		}
	}

	internal double GetImportProgress(Guid jobId, Guid partitionId)
	{
		return Execute("GetImportProgress", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetImportProgress(jobId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId)
	{
		return Execute("ExportPackage", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ExportPackage(modelStruct, packageContents, settingId), performCanaryCheck: false, isChannelThatDelegatesIdentity: true);
	}

	internal ModelStruct GetModelById(uint modelId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetModelById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelById(modelId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId)
	{
		return Execute("GetModelsByName", 10000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelsByName(wildcardedName, callerCultureLcid, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ModelStruct GetModelByName(string name, Guid partitionId)
	{
		return Execute("GetModelByName", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelByName(name, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId)
	{
		return Execute("GetModelsByEntityId", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelsByEntityId(entityId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal void AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct)
	{
		Execute("AddEntityToModel", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.AddEntityToModel(modelStruct, entityStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct)
	{
		Execute("RemoveEntityFromModel", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.RemoveEntityFromModel(modelStruct, entityStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void DeleteNoCascade(MetadataObjectStruct metadataObjectStruct)
	{
		Execute("DeleteNoCascade", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.DeleteNoCascade(metadataObjectStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal ModelStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, bool updateModel)
	{
		string[] tmpErrors = null;
		ModelStruct result = Execute("ReadXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ReadXml(xml, out tmpErrors, packageContents, applicationRegistryStruct, CultureInfo.CurrentUICulture.LCID, updateModel), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = tmpErrors;
		return result;
	}

	internal List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetLobSystemAllAssembliesBytes", 20000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemAllAssembliesBytes(lobSystemStruct), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetLobSystemProxyAssemblyBytesByLobSystemId", 20000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemProxyAssemblyBytesByLobSystemId(lobSystemStruct), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetLobSystemDataByLobSystem", 20000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemDataByLobSystem(lobSystemStruct), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId)
	{
		Execute("SetLobSystemDataByLobSystemId", 20000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.SetLobSystemDataByLobSystemId(lobSystemId, proxyGenerationResult, partitionId);
			return (object)null;
		}, performCanaryCheck: false, isChannelThatDelegatesIdentity: true);
	}

	internal LobSystemStruct GetLobSystemByName(string name, Guid partitionId)
	{
		return Execute("GetLobSystemByName", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemByName(name, partitionId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal LobSystemStruct[] GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId)
	{
		return Execute("GetLobSystemsLikeName", 10000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemsLikeName(searchLikeName, callerCultureLcid, partitionId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId)
	{
		return Execute("GetLobSystemsReferencedByEntitiesAssociatedWithModel", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelId, queryMode, partitionId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal LobSystemStruct GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetLobSystemById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemById(lobSystemId, performErrorCheck, partitionId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal int GetEntityCount(uint lobSystemId, Guid partitionId)
	{
		return Execute("GetEntityCount", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityCount(lobSystemId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetSystemUtilityTypeNameForLobSystem", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
	{
		Execute("GenerateProxyAssemblyForLobSystem", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.GenerateProxyAssemblyForLobSystem(lobSystemStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
	{
		BdcEventBroker.Instance.NotifyObjectCacheInvalidation(typeof(ILobSystemStruct));
		BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(typeof(IMetadataObject));
		Execute("DeleteProxyAssemblyForLobSystem", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.DeleteProxyAssemblyForLobSystem(lobSystemStruct);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId)
	{
		return Execute("GetLobSystemInstancesForLobSystem", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemInstancesForLobSystem(lobSystemId, partitionId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal LobSystemInstanceStruct GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetLobSystemInstanceById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemInstanceById(lobSystemInstanceId, performErrorCheck, partitionId), performCanaryCheck: false, BdcAccessControlList.CameThroughRemoteAdminService);
	}

	internal DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
	{
		return Execute("GetDataClassesForSystem", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetDataClassesForSystem(lobSystemId, activeOnly, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal DataClassStruct GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetDataClassById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetDataClassById(dataClassId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesReferencedByModelId", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesReferencedByModelId(metadataObjectId, mode, activeOnly, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct[] GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesLikeNameAndNamespace", 20000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, callerCultureLcid, activeOnly, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId)
	{
		return Execute("GetEntityWithNameAndNamespace", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityWithNameAndNamespace(@namespace, name, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId)
	{
		return Execute("GetEntityWithNameAndNamespaceAndVersion", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesForSystem", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesForAssociationAndRole", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId)
	{
		string[] innerNamespaces = null;
		string[] innerNames = null;
		Execute("GetEntityNameAndNamespacesForAssociationAndRole", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.GetEntityNameAndNamespacesForAssociationAndRole(associationId, role, out innerNamespaces, out innerNames, partitionId);
			return (object)null;
		}, performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
		namespaces = innerNamespaces;
		names = innerNames;
	}

	internal void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId)
	{
		Execute("SetDefaultActionForEntity", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.SetDefaultActionForEntity(entityStruct, actionName, partitionId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal EntityStruct GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetEntityById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityById(entityId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct)
	{
		return Execute("Create_" + rawValues.GetType().Name, 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, lobSystemStruct, modelStruct), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal EntityStruct Activate(EntityStruct rawValues)
	{
		return Execute("Activate", 15000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Activate(rawValues), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal EntityStruct Deactivate(EntityStruct rawValues)
	{
		return Execute("Deactivate", 10000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Deactivate(rawValues), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] rawValues, bool validate, ModelStruct modelStruct)
	{
		EntityStruct[] refRawValues = rawValues;
		ActivationErrorRecordStruct[] result = Execute("BulkSwitchActiveOrValidate", 60000u, (IBdcServiceApplication serviceApplication) => serviceApplication.BulkSwitchActiveOrValidate(ref refRawValues, validate, modelStruct), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		rawValues = refRawValues;
		return result;
	}

	internal ActionStruct GetActionById(uint actionId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetActionById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionById(actionId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId)
	{
		return Execute("GetActionsForEntity", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionsForEntity(entityId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ActionParameterStruct GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetActionParameterById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionParameterById(actionParameterId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId)
	{
		return Execute("GetActionParametersForAction", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionParametersForAction(actionId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal IdentifierStruct GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetIdentifierById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetIdentifierById(identifierId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId)
	{
		return Execute("GetIdentifiersForEntity", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetIdentifiersForEntity(entityId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal MethodStruct GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetMethodById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodById(methodId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId)
	{
		return Execute("GetMethodsForDataClass", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodsForDataClass(dataClassId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal bool IsMethodInstantiated(uint methodId, Guid partitionId)
	{
		return Execute("IsMethodInstantiated", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.IsMethodInstantiated(methodId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal FilterDescriptorStruct GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetFilterDescriptorById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetFilterDescriptorById(filterDescriptorId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetFilterDescriptorsForMethod", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetFilterDescriptorsForMethod(methodId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal MethodInstanceStruct GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetMethodInstanceById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodInstanceById(methodInstanceId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId)
	{
		return Execute("GetMethodInstancesForDataClass", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodInstancesForDataClass(dataClassId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetMethodInstancesForMethod", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodInstancesForMethod(methodId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal bool CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		uint mid = 0u;
		bool result = Execute("CheckPathInMethodInstances", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			uint methodInstanceId2;
			bool result2 = serviceApplication.CheckPathInMethodInstances(dataClassId, dottedPath, type, partitionId, out methodInstanceId2);
			mid = methodInstanceId2;
			return result2;
		}, performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
		methodInstanceId = mid;
		return result;
	}

	internal ParameterStruct GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetParameterById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetParameterById(parameterId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetParametersForMethod", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetParametersForMethod(methodId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId)
	{
		return Execute("IsParameterReferencedByMethodInstance", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.IsParameterReferencedByMethodInstance(parameterId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct)
	{
		return Execute("GetTypeReflectorTypeNameForParameter", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeReflectorTypeNameForParameter(parameterStruct), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
	{
		return Execute("GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct[] GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct)
	{
		return Execute("GetFieldTypeDescriptorsByMethodInstance", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetFieldTypeDescriptorsByMethodInstance(methodInstanceName, entityStruct), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetTypeDescriptorById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeDescriptorById(typeDescriptorId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId)
	{
		return Execute("GetRootTypeDescriptorForParameter", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetRootTypeDescriptorForParameter(parameterId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId)
	{
		return Execute("GetTypeDescriptorsByNameAndLevelForParameter", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeDescriptorsByNameAndLevelForParameter(name, parameterId, level, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId)
	{
		return Execute("GetChildTypeDescriptorsForTypeDescriptor", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptorId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId)
	{
		return Execute("GetTypeDescriptorsForFilterDescriptor", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeDescriptorsForFilterDescriptor(filterDescriptorId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId)
	{
		return Execute("GetDefaultValuesForTypeDescriptor", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetDefaultValuesForTypeDescriptor(typeDescriptorId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId)
	{
		Execute("SetDefaultValuesForTypeDescriptor", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.SetDefaultValuesForTypeDescriptor(defaultValueStruct, partitionId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId)
	{
		Execute("DeleteDefaultValueForTypeDescriptor", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.DeleteDefaultValueForTypeDescriptor(typeDescriptorId, methodInstanceId, partitionId);
			return (DefaultValueStruct[])null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
	{
		return Execute("GetLevelForTypeDescriptor", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLevelForTypeDescriptor(typeDescriptorStruct), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct)
	{
		return Execute("Create_" + rawValues.GetType().Name, 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, parentTypeDescriptorStruct, parameterStruct), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal TypeDescriptorStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct)
	{
		string[] tmpErrors = null;
		TypeDescriptorStruct result = Execute("ReadXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ReadXml(xml, out tmpErrors, packageContents, parameterStruct, parentTypeDescriptorStruct, CultureInfo.CurrentUICulture.LCID), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = tmpErrors;
		return result;
	}

	internal TypeDescriptorStruct MergeXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId)
	{
		string[] tmpErrors = null;
		TypeDescriptorStruct result = Execute("MergeXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.MergeXml(xml, out tmpErrors, packageContents, parameterStruct, parentTypeDescriptorStruct, settingId, CultureInfo.CurrentUICulture.LCID), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		errors = tmpErrors;
		return result;
	}

	internal AssociationStruct GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetAssociationById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationById(associationId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId)
	{
		return Execute("GetAssociationsForEntityAndRole", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationsForEntityAndRole(entityId, role, activeOnly, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId)
	{
		return Execute("GetAssociationsForDataClass", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationsForDataClass(dataClassId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetAssociationsForMethod", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationsForMethod(methodId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId)
	{
		return Execute("GetAssociationMembersInRole", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationMembersInRole(associationId, role, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationGroupStruct GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetAssociationGroupById", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationGroupById(associationGroupId, performErrorCheck, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId)
	{
		return Execute("GetAssociationGroupsForEntity", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationGroupsForEntity(entityId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId)
	{
		return Execute("GetAssociationReferencesForAssociationGroup", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationReferencesForAssociationGroup(associationGroupId, partitionId), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct)
	{
		AssociationReferenceStruct tmpRefStruct = associationReferenceStruct;
		associationGroupStruct = Execute("AddAssociationReferenceToAssociationGroup", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref tmpRefStruct), performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
		associationReferenceStruct = tmpRefStruct;
		return associationGroupStruct;
	}

	internal void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId)
	{
		Execute("DeleteAssociationReferenceFromAssociationGroup", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, partitionId);
			return (object)null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: true);
	}

	internal SafetyNetStruct[] GetThrottlingRules()
	{
		return Execute("GetThrottlingRules", 1000u, (IBdcServiceApplication serviceApplication) => serviceApplication.GetThrottlingRules(), performCanaryCheck: false, isChannelThatDelegatesIdentity: false);
	}

	internal void AddThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		Execute("AddThrottlingRule", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.AddThrottlingRule(safetyNetStruct);
			return (SafetyNetStruct[])null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: false);
	}

	internal void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		Execute("RemoveThrottlingRule", 1000u, delegate(IBdcServiceApplication serviceApplication)
		{
			serviceApplication.RemoveThrottlingRule(safetyNetStruct);
			return (SafetyNetStruct[])null;
		}, performCanaryCheck: true, isChannelThatDelegatesIdentity: false);
	}

	internal string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		DatabaseBackedMetadataCatalog first = GetCatalogPairForPartition(methodInstanceStruct.PartitionId).First;
		AbstractMaterializer.LocalCacheInvalidate(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache | MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, first);
		Microsoft.SharePoint.BusinessData.MetadataModel.View view = new Microsoft.SharePoint.BusinessData.MetadataModel.View((IMethodInstance)first.GetById(methodInstanceStruct.Id, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.MethodInstance)));
		return view.GetXmlSchema();
	}

	internal void InvalidateCacheNow()
	{
		bdcServiceApplicationProxyState.cacheInvalidationStateTracker.CheckStatus(null);
	}

	internal void StopCacheInvalidationStateTracker()
	{
		ULS.SendTraceTag(1717974323u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "StopCacheInvalidationStateTracker called for application proxy {0}", base.Id);
		BdcServiceApplicationProxyState value = bdcServiceApplicationProxyState;
		if (value == null)
		{
			lock (syncRoot)
			{
				serviceApplicationProxyStateByServiceApplicationProxyId.TryGetValue(base.Id, out value);
			}
		}
		if (value != null && value.cacheInvalidationStateTracker != null)
		{
			ULS.SendTraceTag(1717974324u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Stopping the cache invalidataion state tracker, for application proxy : {0}", base.Id);
			value.cacheInvalidationStateTracker.Stop();
		}
	}

	internal void StopLoadContollerRefresher()
	{
		ULS.SendTraceTag(1717974325u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "StopLoadContollerRefresher called for application proxy {0}", base.Id);
		LoadController value = loadController;
		if (value == null)
		{
			lock (syncRoot)
			{
				serviceApplicationProxyLoadControllers.TryGetValue(base.Id, out value);
			}
		}
		if (value != null)
		{
			ULS.SendTraceTag(1717974326u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Stopping the load controller for refresh, for application proxy : {0}", base.Id);
			value.Stop();
		}
	}

	private static string GetEndpointConfigurationName(Uri address)
	{
		string text = null;
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeHttp)
		{
			return "http";
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplicationProxy_UnsupportedEndpoint"));
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private IBdcServiceApplication GetChannel(Uri address, bool isChannelThatDelegatesIdentity)
	{
		EndpointAddress endpointAddress = new EndpointAddress(address);
		ChannelFactory<IBdcServiceApplication> value = null;
		rwLock.AcquireReaderLock(100000);
		try
		{
			channelFactoriesByEndpoint.TryGetValue(endpointAddress, out value);
			if (value == null)
			{
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(100000);
				try
				{
					channelFactoriesByEndpoint.TryGetValue(endpointAddress, out value);
					if (value == null)
					{
						string endpointConfigurationName = GetEndpointConfigurationName(address);
						Configuration configuration = OpenClientConfiguration(SPUtility.GetCurrentGenericSetupPath("WebClients\\Bdc"));
						value = new ConfigurationChannelFactory<IBdcServiceApplication>(endpointConfigurationName, configuration, null);
						value.ConfigureCredentials(SPServiceAuthenticationMode.Claims);
						channelFactoriesByEndpoint[endpointAddress] = value;
					}
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		if (isChannelThatDelegatesIdentity)
		{
			return value.CreateChannelActingAsLoggedOnUser(endpointAddress);
		}
		return value.CreateChannelAsProcess(endpointAddress);
	}

	private BdcServiceApplicationProxyState GetServiceApplicationProxyState()
	{
		if (bdcServiceApplicationProxyState == null)
		{
			lock (syncRoot)
			{
				if (bdcServiceApplicationProxyState == null)
				{
					ULS.SendTraceTag(1717974327u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Assigning bdcServiceApplicationProxyState for proxy : {0}", Name);
					serviceApplicationProxyStateByServiceApplicationProxyId.TryGetValue(base.Id, out bdcServiceApplicationProxyState);
					if (bdcServiceApplicationProxyState == null)
					{
						bdcServiceApplicationProxyState = new BdcServiceApplicationProxyState(this);
						serviceApplicationProxyStateByServiceApplicationProxyId[base.Id] = bdcServiceApplicationProxyState;
					}
				}
			}
		}
		return bdcServiceApplicationProxyState;
	}

	private static void PerformWriteSecurityChecks()
	{
		FormDigestWrapper.ValidateFormDigest();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed && disposing && loadController != null)
		{
			loadController.Dispose();
		}
	}

	private Exception FilteredCommunicationException(CommunicationException ex, string message)
	{
		if (ex is FaultException)
		{
			ULS.SendTraceTag(2425930u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "exception is faultexception");
			return new FaultException(message);
		}
		return ex.GetType().Name switch
		{
			"ActionNotSupportedException" => new ActionNotSupportedException(message), 
			"AddressAccessDeniedException" => new AddressAccessDeniedException(message), 
			"AddressAlreadyInUseException" => new AddressAlreadyInUseException(message), 
			"ChannelTerminatedException" => new ChannelTerminatedException(message), 
			"CommunicationObjectAbortedException" => new CommunicationObjectAbortedException(message), 
			"CommunicationObjectFaultedException" => new CommunicationObjectFaultedException(message), 
			"MessageFilterException" => new MessageFilterException(message), 
			"EndpointNotFoundException" => new EndpointNotFoundException(message), 
			"FaultException" => new FaultException(message), 
			"PoisonMessageException" => new PoisonMessageException(message), 
			"ProtocolException" => new ProtocolException(message), 
			"MessageSecurityException" => new MessageSecurityException(message), 
			"SecurityAccessDeniedException" => new SecurityAccessDeniedException(message), 
			"SecurityNegotiationException" => new SecurityNegotiationException(message), 
			"ServerTooBusyException" => new ServerTooBusyException(message), 
			"ServiceActivationException" => new AddressAccessDeniedException(message), 
			_ => new CommunicationException(message), 
		};
	}
}
