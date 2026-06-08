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
using System.ServiceModel.Channels;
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

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003870 RID: 14448
	[Guid("B35438A3-9778-4ea3-8E4F-6DAC0BD9CE89")]
	[IisWebServiceApplicationProxyBackupBehavior]
	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
	[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
	[ReflectionPermission(SecurityAction.Assert, Unrestricted = true)]
	[WebPermission(SecurityAction.Assert, Unrestricted = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class BdcServiceApplicationProxy : SPIisWebServiceApplicationProxy, IDisposable
	{
		// Token: 0x0602162C RID: 136748 RVA: 0x00B9CEA0 File Offset: 0x00B9B0A0
		static BdcServiceApplicationProxy()
		{
			BdcServiceApplicationProxy.channelPerms.AddPermission(BdcServiceApplicationProxy.webPermission);
		}

		// Token: 0x0602162D RID: 136749 RVA: 0x00B9CF54 File Offset: 0x00B9B154
		public BdcServiceApplicationProxy()
		{
		}

		// Token: 0x0602162E RID: 136750 RVA: 0x00B9CF68 File Offset: 0x00B9B168
		public bool IsSystemTypeEnabled(SystemType systemType)
		{
			bool flag = true;
			if (this.systemTypesEnabled.ContainsKey(systemType))
			{
				flag = this.systemTypesEnabled[systemType];
			}
			ULS.SendTraceTag(402009U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IsSystemTypeEnabled[{0}] : {1}", new object[] { systemType, flag });
			return flag;
		}

		// Token: 0x0602162F RID: 136751 RVA: 0x00B9CFC4 File Offset: 0x00B9B1C4
		public void EnableSystemType(SystemType systemType, bool value)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			if (!localOrThrow.CurrentUserIsAdministrator())
			{
				ULS.SendTraceTag(402010U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Access Denied to SetSystemTypeEnable");
				throw new AccessDeniedException();
			}
			ULS.SendTraceTag(402011U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting system type '{0}', enabled - {1}", new object[] { systemType, value });
			lock (BdcServiceApplicationProxy.syncRoot)
			{
				this.systemTypesEnabled[systemType] = value;
			}
			this.Update();
		}

		// Token: 0x06021630 RID: 136752 RVA: 0x00B9D06C File Offset: 0x00B9B26C
		internal BdcServiceApplicationProxy(string name, BdcServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
			: base(name, serviceProxy, serviceApplicationAddress)
		{
			SPServiceApplicationProxyUtilities.SetPartitionOptions(this, partitionOptions);
			this.loadBalancer = new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
			this.Status = SPObjectStatus.Disabled;
		}

		// Token: 0x06021631 RID: 136753 RVA: 0x00B9D0F4 File Offset: 0x00B9B2F4
		internal void ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct)
		{
			string[] tmpErrors = null;
			MetadataObjectStruct tmpStruct = readStruct;
			Pair<string[], MetadataObjectStruct> pair = this.Execute<Pair<string[], MetadataObjectStruct>>("ReadSlicedXml", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.ReadSlicedXml(xml, out tmpErrors, packageContents, parentStruct, ref tmpStruct, CultureInfo.CurrentUICulture.LCID);
				return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
			}, true, true);
			errors = pair.First;
			readStruct = pair.Second;
		}

		// Token: 0x06021632 RID: 136754 RVA: 0x00B9D178 File Offset: 0x00B9B378
		internal string WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents)
		{
			return this.Execute<string>("WriteSlicedXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.WriteSlicedXml(metadataObjectStruct, packageContents), false, false);
		}

		// Token: 0x06021633 RID: 136755 RVA: 0x00B9D1CC File Offset: 0x00B9B3CC
		internal AdministrationMetadataCatalog CreateAdminCatalogWithoutCanary(Guid partitionId)
		{
			AdministrationMetadataCatalogStruct rawValues = new AdministrationMetadataCatalogStruct(0U, partitionId.ToString(), true, 0, partitionId);
			MetadataObjectStruct metadataObjectStruct = this.Execute<MetadataObjectStruct>("CreateWithoutCanary_" + rawValues.GetType().Name, 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, null), false, true);
			return new AdministrationMetadataCatalog(metadataObjectStruct.Id, partitionId, this);
		}

		// Token: 0x1700A875 RID: 43125
		// (get) Token: 0x06021634 RID: 136756 RVA: 0x00B9D23C File Offset: 0x00B9B43C
		public override string TypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplicationProxy_TypeName");
			}
		}

		// Token: 0x1700A876 RID: 43126
		// (get) Token: 0x06021635 RID: 136757 RVA: 0x00B9D250 File Offset: 0x00B9B450
		public override SPAdministrationLink ManageLink
		{
			get
			{
				return new SPAdministrationLink("/_admin/BDC/ViewBDCApplication.aspx?AppId=" + base.Id.ToString());
			}
		}

		// Token: 0x06021636 RID: 136758 RVA: 0x00B9D280 File Offset: 0x00B9B480
		public AdministrationMetadataCatalog GetAdministrationMetadataCatalog()
		{
			Guid empty = Guid.Empty;
			return this.GetCatalogPairForSubscriber(empty).Second;
		}

		// Token: 0x06021637 RID: 136759 RVA: 0x00B9D2A4 File Offset: 0x00B9B4A4
		public DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog()
		{
			Guid empty = Guid.Empty;
			return this.GetCatalogPairForSubscriber(empty).First;
		}

		// Token: 0x06021638 RID: 136760 RVA: 0x00B9D2C8 File Offset: 0x00B9B4C8
		public LoadController GetLoadController()
		{
			if (this.loadController == null)
			{
				lock (BdcServiceApplicationProxy.syncRoot)
				{
					if (this.loadController == null)
					{
						ULS.SendTraceTag(1717974126U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Assigning LoadController for proxy : {0}", new object[] { this.Name });
						BdcServiceApplicationProxy.serviceApplicationProxyLoadControllers.TryGetValue(base.Id, out this.loadController);
						if (this.loadController == null)
						{
							this.loadController = new LoadController(this);
							BdcServiceApplicationProxy.serviceApplicationProxyLoadControllers[base.Id] = this.loadController;
						}
					}
				}
			}
			return this.loadController;
		}

		// Token: 0x06021639 RID: 136761 RVA: 0x00B9D384 File Offset: 0x00B9B584
		internal Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> GetCatalogPairForSubscriber(Guid siteSubscriptionId)
		{
			Guid rawPartitionId = SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
			return this.GetCatalogPairForPartition(rawPartitionId);
		}

		// Token: 0x0602163A RID: 136762 RVA: 0x00B9D3A0 File Offset: 0x00B9B5A0
		internal Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> GetCatalogPairForPartition(Guid partitionId)
		{
			return this.GetServiceApplicationProxyState().GetCatalogPair(partitionId);
		}

		// Token: 0x0602163B RID: 136763 RVA: 0x00B9D3AE File Offset: 0x00B9B5AE
		internal void RemoveCatalogPairForPartition(Guid partitionId)
		{
			this.GetServiceApplicationProxyState().RemoveCatalogPair(partitionId);
		}

		// Token: 0x0602163C RID: 136764 RVA: 0x00B9D3BC File Offset: 0x00B9B5BC
		internal bool DoesCatalogPairForPartitionExist(Guid partitionId)
		{
			return this.GetServiceApplicationProxyState().DoesCatalogPairExist(partitionId);
		}

		// Token: 0x0602163D RID: 136765 RVA: 0x00B9D3CC File Offset: 0x00B9B5CC
		public override void Provision()
		{
			ULS.SendTraceTag(1717974127U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplicationProxy::Provision()");
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			this.loadBalancer.Provision();
			base.Provision();
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(1717974128U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplicationProxy::Provision()");
		}

		// Token: 0x0602163E RID: 136766 RVA: 0x00B9D430 File Offset: 0x00B9B630
		public override void Unprovision(bool deleteData)
		{
			ULS.SendTraceTag(1717974129U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplicationProxy::Unprovision() for proxy : {0}", new object[] { this.Name });
			this.Status = SPObjectStatus.Unprovisioning;
			this.Update();
			this.loadBalancer.Unprovision();
			this.StopCacheInvalidationStateTracker();
			this.StopLoadContollerRefresher();
			base.Unprovision(deleteData);
			this.Status = SPObjectStatus.Disabled;
			this.Update();
			ULS.SendTraceTag(1717974130U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplicationProxy::Unprovision() for proxy : {0}", new object[] { this.Name });
		}

		// Token: 0x0602163F RID: 136767 RVA: 0x00B9D4C4 File Offset: 0x00B9B6C4
		public override void Delete()
		{
			ULS.SendTraceTag(1717974131U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplicationProxy::Delete() for proxy : {0}", new object[] { this.Name });
			this.StopCacheInvalidationStateTracker();
			this.StopLoadContollerRefresher();
			base.Delete();
			ULS.SendTraceTag(1717974132U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplicationProxy::Delete() for proxy : {0}", new object[] { this.Name });
		}

		// Token: 0x06021640 RID: 136768 RVA: 0x00B9D534 File Offset: 0x00B9B734
		private T Execute<T>(string operationName, uint maxRunningTime, BdcServiceApplicationProxy.ExecuteDelegate<T> operation, bool performCanaryCheck, bool isChannelThatDelegatesIdentity)
		{
			T t;
			using (new SPMonitoredScope("Bdc ExecuteOnChannel: " + operationName))
			{
				SPServiceLoadBalancerContext spserviceLoadBalancerContext = null;
				if (performCanaryCheck)
				{
					BdcServiceApplicationProxy.PerformWriteSecurityChecks();
				}
				BdcServiceApplicationProxy._stackLogger.LogStack(2, operationName);
				int num = 0;
				bool flag = false;
				object obj = null;
				do
				{
					try
					{
						flag = false;
						ULS.SendTraceTag(1717974133U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc loadBalancer.BeginOperation()");
						using (new SPMonitoredScope("Bdc LoadBalancer.BeginOperation()", 1000U, new ISPScopedPerformanceMonitor[0]))
						{
							spserviceLoadBalancerContext = this.loadBalancer.BeginOperation();
						}
						ULS.SendTraceTag(1717974134U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc loadBalancer.BeginOperation()");
						ULS.SendTraceTag(1717974135U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc proxy.GetChannel()");
						IBdcServiceApplication bdcServiceApplication = null;
						using (new SPMonitoredScope("Bdc proxy.GetChannel()", 1000U, new ISPScopedPerformanceMonitor[0]))
						{
							bdcServiceApplication = this.GetChannel(spserviceLoadBalancerContext.EndpointAddress, isChannelThatDelegatesIdentity);
						}
						ULS.SendTraceTag(1717974136U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc proxy.GetChannel()");
						IClientChannel clientChannel = bdcServiceApplication as IClientChannel;
						using (new OperationContextScope(clientChannel))
						{
							bool flag2 = BdcAccessControlList.IsOnTenantAdminSite();
							if (flag2)
							{
								MessageHeader<bool> messageHeader = new MessageHeader<bool>(true);
								OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader.GetUntypedHeader("IsTenantAdmin", "Bdc"));
							}
							if (BdcAccessControlList.CameThroughRemoteAdminService)
							{
								MessageHeader<bool> messageHeader2 = new MessageHeader<bool>(true);
								OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader2.GetUntypedHeader("CameThroughRemoteAdminService", "Bdc"));
							}
							try
							{
								ULS.SendTraceTag(1717974137U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc '" + operationName + "' in BdcServiceApplicationProxy.");
								if (maxRunningTime < 0U)
								{
									using (new SPMonitoredScope(operationName))
									{
										obj = operation(bdcServiceApplication);
										goto IL_01EC;
									}
								}
								using (new SPMonitoredScope(operationName, maxRunningTime, new ISPScopedPerformanceMonitor[0]))
								{
									BdcServiceApplicationProxy.channelPerms.Assert();
									try
									{
										obj = operation(bdcServiceApplication);
									}
									finally
									{
										CodeAccessPermission.RevertAssert();
									}
								}
								IL_01EC:
								ULS.SendTraceTag(1717974138U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc '" + operationName + "' in BdcServiceApplicationProxy.");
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
					catch (FaultException<BdcExceptionState> faultException)
					{
						BdcException reconstructException = faultException.Detail.ReconstructException;
						reconstructException.ExceptionHelper = ExceptionHelper.Instance;
						throw reconstructException;
					}
					catch (FaultException<MetadataExceptionState> faultException2)
					{
						throw faultException2.Detail.ReconstructException;
					}
					catch (FaultException<PackageFormatExceptionState> faultException3)
					{
						throw faultException3.Detail.ReconstructException;
					}
					catch (FaultException<ArgumentException> faultException4)
					{
						ArgumentException detail = faultException4.Detail;
						throw new ArgumentException(detail.Message, detail);
					}
					catch (FaultException<InvalidOperationException> faultException5)
					{
						InvalidOperationException detail2 = faultException5.Detail;
						throw new InvalidOperationException(detail2.Message, detail2);
					}
					catch (FaultException<ArgumentNullException> faultException6)
					{
						ArgumentNullException detail3 = faultException6.Detail;
						throw new ArgumentNullException(detail3.Message, detail3);
					}
					catch (FaultException<ArgumentOutOfRangeException> faultException7)
					{
						ArgumentOutOfRangeException detail4 = faultException7.Detail;
						throw new ArgumentOutOfRangeException(detail4.Message, detail4);
					}
					catch (CommunicationException ex)
					{
						ULS.SendTraceTag(2425929U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Logging unknown/unexpected client side exception: " + ex.GetType().Name + ". This will cause this application server to be removed from the load balancer queue. Exception: " + ex.ToString());
						if (ex is ServerTooBusyException || ex is EndpointNotFoundException)
						{
							flag = true;
						}
						spserviceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
						ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceApplicationProxyUnexpectedException, null, new object[] { this.Name, ex.Message });
						if (!flag || num + 1 >= 2)
						{
							throw this.FilteredCommunicationException(ex, SPResource.GetString("BDCUnknownError", new object[0]));
						}
						ULS.SendTraceTag(2762753U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retriable exception has occured. Retry number {0}. Maximum number of retries are {1}", new object[]
						{
							num + 1,
							2
						});
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1717974320U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Logging unknown/unexpected client side exception: " + ex2.GetType().Name + ". This will cause this application server to be removed from the load balancer queue. Exception: " + ex2.ToString());
						if (spserviceLoadBalancerContext != null)
						{
							spserviceLoadBalancerContext.Status = SPServiceLoadBalancerStatus.Failed;
						}
						ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceApplicationProxyUnexpectedException, null, new object[] { this.Name, ex2.Message });
						throw;
					}
					finally
					{
						num++;
						if (spserviceLoadBalancerContext != null)
						{
							ULS.SendTraceTag(1717974321U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering loadBalancer.EndOperation()");
							using (new SPMonitoredScope("loadBalancer.EndOperation()", 1000U, new ISPScopedPerformanceMonitor[0]))
							{
								spserviceLoadBalancerContext.EndOperation();
							}
							ULS.SendTraceTag(1717974322U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed loadBalancer.EndOperation()");
						}
					}
				}
				while (num < 2 && flag);
				t = (T)((object)obj);
			}
			return t;
		}

		// Token: 0x06021641 RID: 136769 RVA: 0x00B9DBF8 File Offset: 0x00B9BDF8
		public Guid GetServiceApplicationId()
		{
			return this.Execute<Guid>("GetServiceApplicationId", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetServiceApplicationId(), false, false);
		}

		// Token: 0x06021642 RID: 136770 RVA: 0x00B9DC31 File Offset: 0x00B9BE31
		internal Guid[] GetAllPartitionIds()
		{
			return this.Execute<Guid[]>("GetAllPartitionIds", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllPartitionIds(), false, false);
		}

		// Token: 0x06021643 RID: 136771 RVA: 0x00B9DC84 File Offset: 0x00B9BE84
		internal LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
		{
			return this.Execute<LocalizedNameStruct[]>("GetAllLocalizedNames", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllLocalizedNames(metadataObjectStruct, settingId, merged), false, false);
		}

		// Token: 0x06021644 RID: 136772 RVA: 0x00B9DCF4 File Offset: 0x00B9BEF4
		internal LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
		{
			return this.Execute<LocalizedNameStruct[]>("GetAllLocalizedNames", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllLocalizedNames(metadataObjectId, partitionId, settingId, merged), false, false);
		}

		// Token: 0x06021645 RID: 136773 RVA: 0x00B9DD64 File Offset: 0x00B9BF64
		internal PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
		{
			return this.Execute<PropertyStruct[]>("GetAllProperties", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllProperties(metadataObjectStruct, settingId, merged), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021646 RID: 136774 RVA: 0x00B9DDD8 File Offset: 0x00B9BFD8
		internal PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
		{
			return this.Execute<PropertyStruct[]>("GetAllProperties", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAllProperties(metadataObjectId, partitionId, settingId, merged), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021647 RID: 136775 RVA: 0x00B9DE54 File Offset: 0x00B9C054
		internal void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId)
		{
			this.Execute<object>("SaveLocalizedName", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.SaveLocalizedName(metadataObjectStruct, lcid, name, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x06021648 RID: 136776 RVA: 0x00B9DEC0 File Offset: 0x00B9C0C0
		internal void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			this.Execute<object>("ClearLocalizedNames", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.ClearLocalizedNames(metadataObjectStruct, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x06021649 RID: 136777 RVA: 0x00B9DF24 File Offset: 0x00B9C124
		internal void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId)
		{
			this.Execute<object>("RemoveLocalizedName", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.RemoveLocalizedName(metadataObjectStruct, lcid, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x0602164A RID: 136778 RVA: 0x00B9DF88 File Offset: 0x00B9C188
		internal void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct)
		{
			this.Execute<object>("SaveProperty", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.SaveProperty(metadataObjectStruct, propertyStruct);
				return null;
			}, true, true);
		}

		// Token: 0x0602164B RID: 136779 RVA: 0x00B9DFE8 File Offset: 0x00B9C1E8
		internal void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			this.Execute<object>("ClearProperties", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.ClearProperties(metadataObjectStruct, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x0602164C RID: 136780 RVA: 0x00B9E04C File Offset: 0x00B9C24C
		internal void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId)
		{
			this.Execute<object>("RemoveProperty", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.RemoveProperty(metadataObjectStruct, name, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x0602164D RID: 136781 RVA: 0x00B9E0BC File Offset: 0x00B9C2BC
		internal bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallBack, string settingId)
		{
			return this.Execute<bool>("HaveRights", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.HaveRights(metadataObjectStruct, rights, fallBack, settingId), false, true);
		}

		// Token: 0x0602164E RID: 136782 RVA: 0x00B9E12C File Offset: 0x00B9C32C
		internal AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback)
		{
			return this.Execute<AccessControlEntryStruct[]>("GetAccessControlEntries", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAccessControlEntries(metadataObjectStruct, settingId, fallback), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x0602164F RID: 136783 RVA: 0x00B9E19C File Offset: 0x00B9C39C
		internal void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId)
		{
			this.Execute<object>("SetAccessControlEntries", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.SetAccessControlEntries(metadataObjectStruct, aces, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x06021650 RID: 136784 RVA: 0x00B9E200 File Offset: 0x00B9C400
		internal MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct)
		{
			return this.Execute<MetadataObjectStruct>("Create_" + rawValues.GetType().Name, 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, parentStruct), true, true);
		}

		// Token: 0x06021651 RID: 136785 RVA: 0x00B9E26C File Offset: 0x00B9C46C
		internal MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct)
		{
			return this.Execute<MetadataObjectStruct>("Update_" + metadataObjectStruct.GetType().Name, 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Update(metadataObjectStruct), true, true);
		}

		// Token: 0x06021652 RID: 136786 RVA: 0x00B9E2D0 File Offset: 0x00B9C4D0
		internal void Delete(MetadataObjectStruct metadataObjectStruct)
		{
			this.Execute<object>("Delete_" + metadataObjectStruct.GetType().Name, uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.Delete(metadataObjectStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021653 RID: 136787 RVA: 0x00B9E378 File Offset: 0x00B9C578
		internal void MergeXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId)
		{
			string[] tmpErrors = null;
			MetadataObjectStruct tmpStruct = mergedStruct;
			Pair<string[], MetadataObjectStruct> pair = this.Execute<Pair<string[], MetadataObjectStruct>>("MergeXml", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.MergeXml(xml, out tmpErrors, packageContents, parentStruct, ref tmpStruct, settingId, CultureInfo.CurrentUICulture.LCID);
				return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
			}, true, true);
			errors = pair.First;
			mergedStruct = pair.Second;
		}

		// Token: 0x06021654 RID: 136788 RVA: 0x00B9E43C File Offset: 0x00B9C63C
		internal void ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct)
		{
			string[] tmpErrors = null;
			MetadataObjectStruct tmpStruct = readStruct;
			Pair<string[], MetadataObjectStruct> pair = this.Execute<Pair<string[], MetadataObjectStruct>>("ReadXml", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.ReadXml(xml, out tmpErrors, packageContents, parentStruct, ref tmpStruct, CultureInfo.CurrentUICulture.LCID);
				return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
			}, true, true);
			errors = pair.First;
			readStruct = pair.Second;
		}

		// Token: 0x06021655 RID: 136789 RVA: 0x00B9E4C8 File Offset: 0x00B9C6C8
		internal string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId)
		{
			return this.Execute<string>("WriteXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.WriteXml(metadataObjectStruct, packageContents, settingId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021656 RID: 136790 RVA: 0x00B9E528 File Offset: 0x00B9C728
		internal void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct)
		{
			this.Execute<object>("CopyAclAcrossChildren", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.CopyAclAcrossChildren(metadataObjectStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021657 RID: 136791 RVA: 0x00B9E57C File Offset: 0x00B9C77C
		internal void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			this.Execute<object>("CopyAclAcrossChildren", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.CopyAclAcrossChildrenForSetting(metadataObjectStruct, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x06021658 RID: 136792 RVA: 0x00B9E5D8 File Offset: 0x00B9C7D8
		internal void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
		{
			this.Execute<object>("CopyAclToSetting", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.CopyAclToSetting(metadataObjectStruct, settingId);
				return null;
			}, true, true);
		}

		// Token: 0x06021659 RID: 136793 RVA: 0x00B9E641 File Offset: 0x00B9C841
		internal CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince()
		{
			return this.Execute<CacheInvalidationRecordStruct[]>("GetCacheInvalidationRecordsSince", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetCacheInvalidationRecordsSince(DateTime.Now.AddMinutes(-5.0)), false, false);
		}

		// Token: 0x0602165A RID: 136794 RVA: 0x00B9E6B0 File Offset: 0x00B9C8B0
		internal ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, bool updateModel)
		{
			this.ValidateBdcModelSize(xml.Length);
			Guid guid = Guid.Empty;
			if (SPServiceContext.Current != null)
			{
				guid = SPServiceContext.Current.SiteSubscriptionId;
			}
			ModelStruct[] modelsByName = this.GetModelsByName("*", CultureInfo.CurrentCulture.LCID, guid);
			if (modelsByName != null)
			{
				this.ValidateNumberOfBdcModels(modelsByName.Length);
			}
			string[] tmpErrors = null;
			ModelStruct modelStruct = this.Execute<ModelStruct>("ImportPackage", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ImportPackage(xml, out tmpErrors, packageContents, adminStruct, settingId, CultureInfo.CurrentUICulture.LCID, updateModel), true, true);
			errors = tmpErrors;
			return modelStruct;
		}

		// Token: 0x0602165B RID: 136795 RVA: 0x00B9E7BC File Offset: 0x00B9C9BC
		internal ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, bool updateModel, Guid jobId)
		{
			this.ValidateBdcModelSize(xml.Length);
			Guid guid = Guid.Empty;
			if (SPServiceContext.Current != null)
			{
				guid = SPServiceContext.Current.SiteSubscriptionId;
				if (guid == Guid.Empty)
				{
					guid = SPServiceApplicationUtilities.DefaultPartitionId;
				}
			}
			ModelStruct[] modelsByName = this.GetModelsByName("*", CultureInfo.CurrentCulture.LCID, guid);
			if (modelsByName != null)
			{
				this.ValidateNumberOfBdcModels(modelsByName.Length);
			}
			string[] tmpErrors = null;
			ModelStruct modelStruct = this.Execute<ModelStruct>("ImportPackage", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ImportPackage(xml, out tmpErrors, packageContents, adminStruct, settingId, CultureInfo.CurrentUICulture.LCID, updateModel, jobId), true, true);
			errors = tmpErrors;
			return modelStruct;
		}

		// Token: 0x0602165C RID: 136796 RVA: 0x00B9E894 File Offset: 0x00B9CA94
		private void ValidateBdcModelSize(int length)
		{
			int num = -1;
			bool flag = false;
			if (this.loadController == null)
			{
				this.loadController = new LoadController(this);
			}
			if (SPServiceContext.Current != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
				flag = settings.TryGetAdminProperty("MaxBdcModelSize", out num);
			}
			if (!flag)
			{
				try
				{
					if (this.loadController.IsThrottleRuleEnabled(ThrottleScope.Global, ThrottleType.ModelSize))
					{
						num = this.loadController.GetThrottleRuleDefault(ThrottleScope.Global, ThrottleType.ModelSize);
					}
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(1953928U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.Message);
				}
			}
			if (num > 0 && length > num)
			{
				throw new QuotaExceededException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_ModelMaxSizeError"), new object[] { num }));
			}
		}

		// Token: 0x0602165D RID: 136797 RVA: 0x00B9E968 File Offset: 0x00B9CB68
		private void ValidateNumberOfBdcModels(int numberOfModels)
		{
			int num = -1;
			bool flag = false;
			if (this.loadController == null)
			{
				this.loadController = new LoadController(this);
			}
			if (SPServiceContext.Current != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
				flag = settings.TryGetAdminProperty("MaxNumberOfBdcModel", out num);
			}
			if (!flag)
			{
				try
				{
					if (this.loadController.IsThrottleRuleEnabled(ThrottleScope.Global, ThrottleType.MaxNumberOfModels))
					{
						num = this.loadController.GetThrottleRuleDefault(ThrottleScope.Global, ThrottleType.MaxNumberOfModels);
					}
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(1953929U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.Message);
				}
			}
			if (num > 0 && numberOfModels >= num)
			{
				ULS.SendTraceTag(2484064U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Blocking model import as number of BDC models, in a tenant, reached its threshold value {0}.", new object[] { num });
				throw new QuotaExceededException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxNumberOfModelExceededError"), new object[] { num }));
			}
		}

		// Token: 0x0602165E RID: 136798 RVA: 0x00B9EA80 File Offset: 0x00B9CC80
		internal double GetImportProgress(Guid jobId, Guid partitionId)
		{
			return this.Execute<double>("GetImportProgress", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetImportProgress(jobId, partitionId), false, false);
		}

		// Token: 0x0602165F RID: 136799 RVA: 0x00B9EAE4 File Offset: 0x00B9CCE4
		internal string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId)
		{
			return this.Execute<string>("ExportPackage", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ExportPackage(modelStruct, packageContents, settingId), false, true);
		}

		// Token: 0x06021660 RID: 136800 RVA: 0x00B9EB48 File Offset: 0x00B9CD48
		internal ModelStruct GetModelById(uint modelId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ModelStruct>("GetModelById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelById(modelId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021661 RID: 136801 RVA: 0x00B9EBB0 File Offset: 0x00B9CDB0
		internal ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId)
		{
			return this.Execute<ModelStruct[]>("GetModelsByName", 10000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelsByName(wildcardedName, callerCultureLcid, partitionId), false, false);
		}

		// Token: 0x06021662 RID: 136802 RVA: 0x00B9EC14 File Offset: 0x00B9CE14
		internal ModelStruct GetModelByName(string name, Guid partitionId)
		{
			return this.Execute<ModelStruct>("GetModelByName", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelByName(name, partitionId), false, false);
		}

		// Token: 0x06021663 RID: 136803 RVA: 0x00B9EC70 File Offset: 0x00B9CE70
		internal ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId)
		{
			return this.Execute<ModelStruct[]>("GetModelsByEntityId", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetModelsByEntityId(entityId, partitionId), false, false);
		}

		// Token: 0x06021664 RID: 136804 RVA: 0x00B9ECCC File Offset: 0x00B9CECC
		internal void AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct)
		{
			this.Execute<object>("AddEntityToModel", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.AddEntityToModel(modelStruct, entityStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021665 RID: 136805 RVA: 0x00B9ED2C File Offset: 0x00B9CF2C
		internal void RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct)
		{
			this.Execute<object>("RemoveEntityFromModel", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.RemoveEntityFromModel(modelStruct, entityStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021666 RID: 136806 RVA: 0x00B9ED84 File Offset: 0x00B9CF84
		internal void DeleteNoCascade(MetadataObjectStruct metadataObjectStruct)
		{
			this.Execute<object>("DeleteNoCascade", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.DeleteNoCascade(metadataObjectStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021667 RID: 136807 RVA: 0x00B9EDF8 File Offset: 0x00B9CFF8
		internal ModelStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, bool updateModel)
		{
			string[] tmpErrors = null;
			ModelStruct modelStruct = this.Execute<ModelStruct>("ReadXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ReadXml(xml, out tmpErrors, packageContents, applicationRegistryStruct, CultureInfo.CurrentUICulture.LCID, updateModel), true, true);
			errors = tmpErrors;
			return modelStruct;
		}

		// Token: 0x06021668 RID: 136808 RVA: 0x00B9EE6C File Offset: 0x00B9D06C
		internal List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<List<byte[]>>("GetLobSystemAllAssembliesBytes", 20000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemAllAssembliesBytes(lobSystemStruct), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021669 RID: 136809 RVA: 0x00B9EEC0 File Offset: 0x00B9D0C0
		internal byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<byte[]>("GetLobSystemProxyAssemblyBytesByLobSystemId", 20000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemProxyAssemblyBytesByLobSystemId(lobSystemStruct), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x0602166A RID: 136810 RVA: 0x00B9EF14 File Offset: 0x00B9D114
		internal ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<ProxyGenerationResult>("GetLobSystemDataByLobSystem", 20000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemDataByLobSystem(lobSystemStruct), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x0602166B RID: 136811 RVA: 0x00B9EF74 File Offset: 0x00B9D174
		internal void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId)
		{
			this.Execute<object>("SetLobSystemDataByLobSystemId", 20000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.SetLobSystemDataByLobSystemId(lobSystemId, proxyGenerationResult, partitionId);
				return null;
			}, false, true);
		}

		// Token: 0x0602166C RID: 136812 RVA: 0x00B9EFD8 File Offset: 0x00B9D1D8
		internal LobSystemStruct GetLobSystemByName(string name, Guid partitionId)
		{
			return this.Execute<LobSystemStruct>("GetLobSystemByName", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemByName(name, partitionId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x0602166D RID: 136813 RVA: 0x00B9F040 File Offset: 0x00B9D240
		internal LobSystemStruct[] GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId)
		{
			return this.Execute<LobSystemStruct[]>("GetLobSystemsLikeName", 10000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemsLikeName(searchLikeName, callerCultureLcid, partitionId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x0602166E RID: 136814 RVA: 0x00B9F0AC File Offset: 0x00B9D2AC
		internal LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId)
		{
			return this.Execute<LobSystemStruct[]>("GetLobSystemsReferencedByEntitiesAssociatedWithModel", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelId, queryMode, partitionId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x0602166F RID: 136815 RVA: 0x00B9F118 File Offset: 0x00B9D318
		internal LobSystemStruct GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<LobSystemStruct>("GetLobSystemById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemById(lobSystemId, performErrorCheck, partitionId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021670 RID: 136816 RVA: 0x00B9F180 File Offset: 0x00B9D380
		internal int GetEntityCount(uint lobSystemId, Guid partitionId)
		{
			return this.Execute<int>("GetEntityCount", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityCount(lobSystemId, partitionId), false, false);
		}

		// Token: 0x06021671 RID: 136817 RVA: 0x00B9F1D8 File Offset: 0x00B9D3D8
		internal string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct)
		{
			return this.Execute<string>("GetSystemUtilityTypeNameForLobSystem", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021672 RID: 136818 RVA: 0x00B9F22C File Offset: 0x00B9D42C
		internal void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
		{
			this.Execute<object>("GenerateProxyAssemblyForLobSystem", uint.MaxValue, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.GenerateProxyAssemblyForLobSystem(lobSystemStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021673 RID: 136819 RVA: 0x00B9F278 File Offset: 0x00B9D478
		internal void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
		{
			BdcEventBroker.Instance.NotifyObjectCacheInvalidation(typeof(ILobSystemStruct));
			BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(typeof(IMetadataObject));
			this.Execute<object>("DeleteProxyAssemblyForLobSystem", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.DeleteProxyAssemblyForLobSystem(lobSystemStruct);
				return null;
			}, true, true);
		}

		// Token: 0x06021674 RID: 136820 RVA: 0x00B9F2F8 File Offset: 0x00B9D4F8
		internal LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId)
		{
			return this.Execute<LobSystemInstanceStruct[]>("GetLobSystemInstancesForLobSystem", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemInstancesForLobSystem(lobSystemId, partitionId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021675 RID: 136821 RVA: 0x00B9F360 File Offset: 0x00B9D560
		internal LobSystemInstanceStruct GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<LobSystemInstanceStruct>("GetLobSystemInstanceById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLobSystemInstanceById(lobSystemInstanceId, performErrorCheck, partitionId), false, BdcAccessControlList.CameThroughRemoteAdminService);
		}

		// Token: 0x06021676 RID: 136822 RVA: 0x00B9F3CC File Offset: 0x00B9D5CC
		internal DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
		{
			return this.Execute<DataClassStruct[]>("GetDataClassesForSystem", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetDataClassesForSystem(lobSystemId, activeOnly, partitionId), false, false);
		}

		// Token: 0x06021677 RID: 136823 RVA: 0x00B9F434 File Offset: 0x00B9D634
		internal DataClassStruct GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<DataClassStruct>("GetDataClassById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetDataClassById(dataClassId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021678 RID: 136824 RVA: 0x00B9F4A4 File Offset: 0x00B9D6A4
		internal EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesReferencedByModelId", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesReferencedByModelId(metadataObjectId, mode, activeOnly, partitionId), false, false);
		}

		// Token: 0x06021679 RID: 136825 RVA: 0x00B9F520 File Offset: 0x00B9D720
		internal EntityStruct[] GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesLikeNameAndNamespace", 20000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, callerCultureLcid, activeOnly, partitionId), false, false);
		}

		// Token: 0x0602167A RID: 136826 RVA: 0x00B9F598 File Offset: 0x00B9D798
		internal EntityStruct GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId)
		{
			return this.Execute<EntityStruct>("GetEntityWithNameAndNamespace", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityWithNameAndNamespace(@namespace, name, partitionId), false, false);
		}

		// Token: 0x0602167B RID: 136827 RVA: 0x00B9F608 File Offset: 0x00B9D808
		internal EntityStruct GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId)
		{
			return this.Execute<EntityStruct>("GetEntityWithNameAndNamespaceAndVersion", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, partitionId), false, false);
		}

		// Token: 0x0602167C RID: 136828 RVA: 0x00B9F678 File Offset: 0x00B9D878
		internal EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesForSystem", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId), false, false);
		}

		// Token: 0x0602167D RID: 136829 RVA: 0x00B9F6E8 File Offset: 0x00B9D8E8
		internal EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId)
		{
			return this.Execute<EntityStruct[]>("GetEntitiesForAssociationAndRole", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, partitionId), false, false);
		}

		// Token: 0x0602167E RID: 136830 RVA: 0x00B9F768 File Offset: 0x00B9D968
		internal void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId)
		{
			string[] innerNamespaces = null;
			string[] innerNames = null;
			this.Execute<object>("GetEntityNameAndNamespacesForAssociationAndRole", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.GetEntityNameAndNamespacesForAssociationAndRole(associationId, role, out innerNamespaces, out innerNames, partitionId);
				return null;
			}, false, false);
			namespaces = innerNamespaces;
			names = innerNames;
		}

		// Token: 0x0602167F RID: 136831 RVA: 0x00B9F7F4 File Offset: 0x00B9D9F4
		internal void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId)
		{
			this.Execute<object>("SetDefaultActionForEntity", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.SetDefaultActionForEntity(entityStruct, actionName, partitionId);
				return null;
			}, true, true);
		}

		// Token: 0x06021680 RID: 136832 RVA: 0x00B9F860 File Offset: 0x00B9DA60
		internal EntityStruct GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<EntityStruct>("GetEntityById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetEntityById(entityId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021681 RID: 136833 RVA: 0x00B9F8C8 File Offset: 0x00B9DAC8
		internal EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct)
		{
			return this.Execute<EntityStruct>("Create_" + rawValues.GetType().Name, 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, lobSystemStruct, modelStruct), true, true);
		}

		// Token: 0x06021682 RID: 136834 RVA: 0x00B9F93C File Offset: 0x00B9DB3C
		internal EntityStruct Activate(EntityStruct rawValues)
		{
			return this.Execute<EntityStruct>("Activate", 15000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Activate(rawValues), true, true);
		}

		// Token: 0x06021683 RID: 136835 RVA: 0x00B9F98C File Offset: 0x00B9DB8C
		internal EntityStruct Deactivate(EntityStruct rawValues)
		{
			return this.Execute<EntityStruct>("Deactivate", 10000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Deactivate(rawValues), true, true);
		}

		// Token: 0x06021684 RID: 136836 RVA: 0x00B9F9E8 File Offset: 0x00B9DBE8
		internal ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] rawValues, bool validate, ModelStruct modelStruct)
		{
			EntityStruct[] refRawValues = rawValues;
			ActivationErrorRecordStruct[] array = this.Execute<ActivationErrorRecordStruct[]>("BulkSwitchActiveOrValidate", 60000U, (IBdcServiceApplication serviceApplication) => serviceApplication.BulkSwitchActiveOrValidate(ref refRawValues, validate, modelStruct), true, true);
			rawValues = refRawValues;
			return array;
		}

		// Token: 0x06021685 RID: 136837 RVA: 0x00B9FA5C File Offset: 0x00B9DC5C
		internal ActionStruct GetActionById(uint actionId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ActionStruct>("GetActionById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionById(actionId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021686 RID: 136838 RVA: 0x00B9FAC0 File Offset: 0x00B9DCC0
		internal ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId)
		{
			return this.Execute<ActionStruct[]>("GetActionsForEntity", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionsForEntity(entityId, partitionId), false, false);
		}

		// Token: 0x06021687 RID: 136839 RVA: 0x00B9FB24 File Offset: 0x00B9DD24
		internal ActionParameterStruct GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ActionParameterStruct>("GetActionParameterById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionParameterById(actionParameterId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021688 RID: 136840 RVA: 0x00B9FB88 File Offset: 0x00B9DD88
		internal ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId)
		{
			return this.Execute<ActionParameterStruct[]>("GetActionParametersForAction", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetActionParametersForAction(actionId, partitionId), false, false);
		}

		// Token: 0x06021689 RID: 136841 RVA: 0x00B9FBEC File Offset: 0x00B9DDEC
		internal IdentifierStruct GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<IdentifierStruct>("GetIdentifierById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetIdentifierById(identifierId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x0602168A RID: 136842 RVA: 0x00B9FC50 File Offset: 0x00B9DE50
		internal IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId)
		{
			return this.Execute<IdentifierStruct[]>("GetIdentifiersForEntity", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetIdentifiersForEntity(entityId, partitionId), false, false);
		}

		// Token: 0x0602168B RID: 136843 RVA: 0x00B9FCB4 File Offset: 0x00B9DEB4
		internal MethodStruct GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<MethodStruct>("GetMethodById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodById(methodId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x0602168C RID: 136844 RVA: 0x00B9FD18 File Offset: 0x00B9DF18
		internal MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId)
		{
			return this.Execute<MethodStruct[]>("GetMethodsForDataClass", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodsForDataClass(dataClassId, partitionId), false, false);
		}

		// Token: 0x0602168D RID: 136845 RVA: 0x00B9FD74 File Offset: 0x00B9DF74
		internal bool IsMethodInstantiated(uint methodId, Guid partitionId)
		{
			return this.Execute<bool>("IsMethodInstantiated", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.IsMethodInstantiated(methodId, partitionId), false, false);
		}

		// Token: 0x0602168E RID: 136846 RVA: 0x00B9FDD8 File Offset: 0x00B9DFD8
		internal FilterDescriptorStruct GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<FilterDescriptorStruct>("GetFilterDescriptorById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetFilterDescriptorById(filterDescriptorId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x0602168F RID: 136847 RVA: 0x00B9FE3C File Offset: 0x00B9E03C
		internal FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<FilterDescriptorStruct[]>("GetFilterDescriptorsForMethod", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetFilterDescriptorsForMethod(methodId, partitionId), false, false);
		}

		// Token: 0x06021690 RID: 136848 RVA: 0x00B9FEA0 File Offset: 0x00B9E0A0
		internal MethodInstanceStruct GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<MethodInstanceStruct>("GetMethodInstanceById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodInstanceById(methodInstanceId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021691 RID: 136849 RVA: 0x00B9FF04 File Offset: 0x00B9E104
		internal MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId)
		{
			return this.Execute<MethodInstanceStruct[]>("GetMethodInstancesForDataClass", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodInstancesForDataClass(dataClassId, partitionId), false, false);
		}

		// Token: 0x06021692 RID: 136850 RVA: 0x00B9FF60 File Offset: 0x00B9E160
		internal MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<MethodInstanceStruct[]>("GetMethodInstancesForMethod", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetMethodInstancesForMethod(methodId, partitionId), false, false);
		}

		// Token: 0x06021693 RID: 136851 RVA: 0x00B9FFE0 File Offset: 0x00B9E1E0
		internal bool CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId)
		{
			uint mid = 0U;
			bool flag = this.Execute<bool>("CheckPathInMethodInstances", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				uint num;
				bool flag2 = serviceApplication.CheckPathInMethodInstances(dataClassId, dottedPath, type, partitionId, out num);
				mid = num;
				return flag2;
			}, false, false);
			methodInstanceId = mid;
			return flag;
		}

		// Token: 0x06021694 RID: 136852 RVA: 0x00BA0064 File Offset: 0x00B9E264
		internal ParameterStruct GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<ParameterStruct>("GetParameterById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetParameterById(parameterId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x06021695 RID: 136853 RVA: 0x00BA00C8 File Offset: 0x00B9E2C8
		internal ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<ParameterStruct[]>("GetParametersForMethod", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetParametersForMethod(methodId, partitionId), false, false);
		}

		// Token: 0x06021696 RID: 136854 RVA: 0x00BA0124 File Offset: 0x00B9E324
		internal bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId)
		{
			return this.Execute<bool>("IsParameterReferencedByMethodInstance", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.IsParameterReferencedByMethodInstance(parameterId, partitionId), false, false);
		}

		// Token: 0x06021697 RID: 136855 RVA: 0x00BA017C File Offset: 0x00B9E37C
		internal string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct)
		{
			return this.Execute<string>("GetTypeReflectorTypeNameForParameter", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeReflectorTypeNameForParameter(parameterStruct), false, false);
		}

		// Token: 0x06021698 RID: 136856 RVA: 0x00BA01CC File Offset: 0x00B9E3CC
		internal TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct), false, false);
		}

		// Token: 0x06021699 RID: 136857 RVA: 0x00BA0220 File Offset: 0x00B9E420
		internal TypeDescriptorStruct[] GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetFieldTypeDescriptorsByMethodInstance", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetFieldTypeDescriptorsByMethodInstance(methodInstanceName, entityStruct), false, false);
		}

		// Token: 0x0602169A RID: 136858 RVA: 0x00BA0284 File Offset: 0x00B9E484
		internal TypeDescriptorStruct GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct>("GetTypeDescriptorById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeDescriptorById(typeDescriptorId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x0602169B RID: 136859 RVA: 0x00BA02E8 File Offset: 0x00B9E4E8
		internal TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct>("GetRootTypeDescriptorForParameter", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetRootTypeDescriptorForParameter(parameterId, partitionId), false, false);
		}

		// Token: 0x0602169C RID: 136860 RVA: 0x00BA0350 File Offset: 0x00B9E550
		internal TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetTypeDescriptorsByNameAndLevelForParameter", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeDescriptorsByNameAndLevelForParameter(name, parameterId, level, partitionId), false, false);
		}

		// Token: 0x0602169D RID: 136861 RVA: 0x00BA03BC File Offset: 0x00B9E5BC
		internal TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetChildTypeDescriptorsForTypeDescriptor", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptorId, partitionId), false, false);
		}

		// Token: 0x0602169E RID: 136862 RVA: 0x00BA0418 File Offset: 0x00B9E618
		internal TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId)
		{
			return this.Execute<TypeDescriptorStruct[]>("GetTypeDescriptorsForFilterDescriptor", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetTypeDescriptorsForFilterDescriptor(filterDescriptorId, partitionId), false, false);
		}

		// Token: 0x0602169F RID: 136863 RVA: 0x00BA0474 File Offset: 0x00B9E674
		internal DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId)
		{
			return this.Execute<DefaultValueStruct[]>("GetDefaultValuesForTypeDescriptor", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetDefaultValuesForTypeDescriptor(typeDescriptorId, partitionId), false, false);
		}

		// Token: 0x060216A0 RID: 136864 RVA: 0x00BA04D0 File Offset: 0x00B9E6D0
		internal void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId)
		{
			this.Execute<object>("SetDefaultValuesForTypeDescriptor", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.SetDefaultValuesForTypeDescriptor(defaultValueStruct, partitionId);
				return null;
			}, true, true);
		}

		// Token: 0x060216A1 RID: 136865 RVA: 0x00BA0534 File Offset: 0x00B9E734
		internal void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId)
		{
			this.Execute<DefaultValueStruct[]>("DeleteDefaultValueForTypeDescriptor", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.DeleteDefaultValueForTypeDescriptor(typeDescriptorId, methodInstanceId, partitionId);
				return null;
			}, true, true);
		}

		// Token: 0x060216A2 RID: 136866 RVA: 0x00BA0594 File Offset: 0x00B9E794
		internal uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
		{
			return this.Execute<uint>("GetLevelForTypeDescriptor", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetLevelForTypeDescriptor(typeDescriptorStruct), false, false);
		}

		// Token: 0x060216A3 RID: 136867 RVA: 0x00BA05F0 File Offset: 0x00B9E7F0
		internal TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct)
		{
			return this.Execute<TypeDescriptorStruct>("Create_" + rawValues.GetType().Name, 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.Create(rawValues, parentTypeDescriptorStruct, parameterStruct), true, true);
		}

		// Token: 0x060216A4 RID: 136868 RVA: 0x00BA0684 File Offset: 0x00B9E884
		internal TypeDescriptorStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct)
		{
			string[] tmpErrors = null;
			TypeDescriptorStruct typeDescriptorStruct = this.Execute<TypeDescriptorStruct>("ReadXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.ReadXml(xml, out tmpErrors, packageContents, parameterStruct, parentTypeDescriptorStruct, CultureInfo.CurrentUICulture.LCID), true, true);
			errors = tmpErrors;
			return typeDescriptorStruct;
		}

		// Token: 0x060216A5 RID: 136869 RVA: 0x00BA0720 File Offset: 0x00B9E920
		internal TypeDescriptorStruct MergeXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId)
		{
			string[] tmpErrors = null;
			TypeDescriptorStruct typeDescriptorStruct = this.Execute<TypeDescriptorStruct>("MergeXml", uint.MaxValue, (IBdcServiceApplication serviceApplication) => serviceApplication.MergeXml(xml, out tmpErrors, packageContents, parameterStruct, parentTypeDescriptorStruct, settingId, CultureInfo.CurrentUICulture.LCID), true, true);
			errors = tmpErrors;
			return typeDescriptorStruct;
		}

		// Token: 0x060216A6 RID: 136870 RVA: 0x00BA07A8 File Offset: 0x00B9E9A8
		internal AssociationStruct GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<AssociationStruct>("GetAssociationById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationById(associationId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x060216A7 RID: 136871 RVA: 0x00BA0818 File Offset: 0x00B9EA18
		internal AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId)
		{
			return this.Execute<AssociationStruct[]>("GetAssociationsForEntityAndRole", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationsForEntityAndRole(entityId, role, activeOnly, partitionId), false, false);
		}

		// Token: 0x060216A8 RID: 136872 RVA: 0x00BA0884 File Offset: 0x00B9EA84
		internal AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId)
		{
			return this.Execute<AssociationStruct[]>("GetAssociationsForDataClass", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationsForDataClass(dataClassId, partitionId), false, false);
		}

		// Token: 0x060216A9 RID: 136873 RVA: 0x00BA08E0 File Offset: 0x00B9EAE0
		internal AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId)
		{
			return this.Execute<AssociationStruct[]>("GetAssociationsForMethod", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationsForMethod(methodId, partitionId), false, false);
		}

		// Token: 0x060216AA RID: 136874 RVA: 0x00BA0944 File Offset: 0x00B9EB44
		internal AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId)
		{
			return this.Execute<AssociationMemberStruct[]>("GetAssociationMembersInRole", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationMembersInRole(associationId, role, partitionId), false, false);
		}

		// Token: 0x060216AB RID: 136875 RVA: 0x00BA09AC File Offset: 0x00B9EBAC
		internal AssociationGroupStruct GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId)
		{
			return this.Execute<AssociationGroupStruct>("GetAssociationGroupById", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationGroupById(associationGroupId, performErrorCheck, partitionId), false, false);
		}

		// Token: 0x060216AC RID: 136876 RVA: 0x00BA0A10 File Offset: 0x00B9EC10
		internal AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId)
		{
			return this.Execute<AssociationGroupStruct[]>("GetAssociationGroupsForEntity", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationGroupsForEntity(entityId, partitionId), false, false);
		}

		// Token: 0x060216AD RID: 136877 RVA: 0x00BA0A6C File Offset: 0x00B9EC6C
		internal AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId)
		{
			return this.Execute<AssociationReferenceStruct[]>("GetAssociationReferencesForAssociationGroup", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetAssociationReferencesForAssociationGroup(associationGroupId, partitionId), false, false);
		}

		// Token: 0x060216AE RID: 136878 RVA: 0x00BA0AC8 File Offset: 0x00B9ECC8
		internal AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct)
		{
			AssociationReferenceStruct tmpRefStruct = associationReferenceStruct;
			associationGroupStruct = this.Execute<AssociationGroupStruct>("AddAssociationReferenceToAssociationGroup", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref tmpRefStruct), true, true);
			associationReferenceStruct = tmpRefStruct;
			return associationGroupStruct;
		}

		// Token: 0x060216AF RID: 136879 RVA: 0x00BA0B3C File Offset: 0x00B9ED3C
		internal void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId)
		{
			this.Execute<object>("DeleteAssociationReferenceFromAssociationGroup", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, partitionId);
				return null;
			}, true, true);
		}

		// Token: 0x060216B0 RID: 136880 RVA: 0x00BA0B84 File Offset: 0x00B9ED84
		internal SafetyNetStruct[] GetThrottlingRules()
		{
			return this.Execute<SafetyNetStruct[]>("GetThrottlingRules", 1000U, (IBdcServiceApplication serviceApplication) => serviceApplication.GetThrottlingRules(), false, false);
		}

		// Token: 0x060216B1 RID: 136881 RVA: 0x00BA0BCC File Offset: 0x00B9EDCC
		internal void AddThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			this.Execute<SafetyNetStruct[]>("AddThrottlingRule", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.AddThrottlingRule(safetyNetStruct);
				return null;
			}, true, false);
		}

		// Token: 0x060216B2 RID: 136882 RVA: 0x00BA0C1C File Offset: 0x00B9EE1C
		internal void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			this.Execute<SafetyNetStruct[]>("RemoveThrottlingRule", 1000U, delegate(IBdcServiceApplication serviceApplication)
			{
				serviceApplication.RemoveThrottlingRule(safetyNetStruct);
				return null;
			}, true, false);
		}

		// Token: 0x060216B3 RID: 136883 RVA: 0x00BA0C58 File Offset: 0x00B9EE58
		internal string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct)
		{
			DatabaseBackedMetadataCatalog first = this.GetCatalogPairForPartition(methodInstanceStruct.PartitionId).First;
			AbstractMaterializer.LocalCacheInvalidate(MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache | MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, first);
			Microsoft.SharePoint.BusinessData.MetadataModel.View view = new Microsoft.SharePoint.BusinessData.MetadataModel.View((IMethodInstance)first.GetById(methodInstanceStruct.Id, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.MethodInstance)));
			return view.GetXmlSchema();
		}

		// Token: 0x060216B4 RID: 136884 RVA: 0x00BA0CB0 File Offset: 0x00B9EEB0
		internal void InvalidateCacheNow()
		{
			this.bdcServiceApplicationProxyState.cacheInvalidationStateTracker.CheckStatus(null);
		}

		// Token: 0x060216B5 RID: 136885 RVA: 0x00BA0CC4 File Offset: 0x00B9EEC4
		internal void StopCacheInvalidationStateTracker()
		{
			ULS.SendTraceTag(1717974323U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "StopCacheInvalidationStateTracker called for application proxy {0}", new object[] { base.Id });
			BdcServiceApplicationProxyState bdcServiceApplicationProxyState = this.bdcServiceApplicationProxyState;
			if (bdcServiceApplicationProxyState == null)
			{
				lock (BdcServiceApplicationProxy.syncRoot)
				{
					BdcServiceApplicationProxy.serviceApplicationProxyStateByServiceApplicationProxyId.TryGetValue(base.Id, out bdcServiceApplicationProxyState);
				}
			}
			if (bdcServiceApplicationProxyState != null && bdcServiceApplicationProxyState.cacheInvalidationStateTracker != null)
			{
				ULS.SendTraceTag(1717974324U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Stopping the cache invalidataion state tracker, for application proxy : {0}", new object[] { base.Id });
				bdcServiceApplicationProxyState.cacheInvalidationStateTracker.Stop();
			}
		}

		// Token: 0x060216B6 RID: 136886 RVA: 0x00BA0D8C File Offset: 0x00B9EF8C
		internal void StopLoadContollerRefresher()
		{
			ULS.SendTraceTag(1717974325U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "StopLoadContollerRefresher called for application proxy {0}", new object[] { base.Id });
			LoadController loadController = this.loadController;
			if (loadController == null)
			{
				lock (BdcServiceApplicationProxy.syncRoot)
				{
					BdcServiceApplicationProxy.serviceApplicationProxyLoadControllers.TryGetValue(base.Id, out loadController);
				}
			}
			if (loadController != null)
			{
				ULS.SendTraceTag(1717974326U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Stopping the load controller for refresh, for application proxy : {0}", new object[] { base.Id });
				loadController.Stop();
			}
		}

		// Token: 0x060216B7 RID: 136887 RVA: 0x00BA0E48 File Offset: 0x00B9F048
		private static string GetEndpointConfigurationName(Uri address)
		{
			if (null == address)
			{
				throw new ArgumentNullException("address");
			}
			string text;
			if (address.Scheme == Uri.UriSchemeHttp)
			{
				text = "http";
			}
			else
			{
				if (!(address.Scheme == Uri.UriSchemeHttps))
				{
					throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplicationProxy_UnsupportedEndpoint"));
				}
				text = "https";
			}
			return text;
		}

		// Token: 0x060216B8 RID: 136888 RVA: 0x00BA0EB8 File Offset: 0x00B9F0B8
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private IBdcServiceApplication GetChannel(Uri address, bool isChannelThatDelegatesIdentity)
		{
			EndpointAddress endpointAddress = new EndpointAddress(address, new AddressHeader[0]);
			ChannelFactory<IBdcServiceApplication> channelFactory = null;
			BdcServiceApplicationProxy.rwLock.AcquireReaderLock(100000);
			try
			{
				BdcServiceApplicationProxy.channelFactoriesByEndpoint.TryGetValue(endpointAddress, out channelFactory);
				if (channelFactory == null)
				{
					LockCookie lockCookie = BdcServiceApplicationProxy.rwLock.UpgradeToWriterLock(100000);
					try
					{
						BdcServiceApplicationProxy.channelFactoriesByEndpoint.TryGetValue(endpointAddress, out channelFactory);
						if (channelFactory == null)
						{
							string endpointConfigurationName = BdcServiceApplicationProxy.GetEndpointConfigurationName(address);
							Configuration configuration = this.OpenClientConfiguration(SPUtility.GetCurrentGenericSetupPath("WebClients\\Bdc"));
							channelFactory = new ConfigurationChannelFactory<IBdcServiceApplication>(endpointConfigurationName, configuration, null);
							channelFactory.ConfigureCredentials<IBdcServiceApplication>(SPServiceAuthenticationMode.Claims);
							BdcServiceApplicationProxy.channelFactoriesByEndpoint[endpointAddress] = channelFactory;
						}
					}
					finally
					{
						BdcServiceApplicationProxy.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
			}
			finally
			{
				BdcServiceApplicationProxy.rwLock.ReleaseReaderLock();
			}
			if (isChannelThatDelegatesIdentity)
			{
				return channelFactory.CreateChannelActingAsLoggedOnUser<IBdcServiceApplication>(endpointAddress);
			}
			return channelFactory.CreateChannelAsProcess<IBdcServiceApplication>(endpointAddress);
		}

		// Token: 0x060216B9 RID: 136889 RVA: 0x00BA0F98 File Offset: 0x00B9F198
		private BdcServiceApplicationProxyState GetServiceApplicationProxyState()
		{
			if (this.bdcServiceApplicationProxyState == null)
			{
				lock (BdcServiceApplicationProxy.syncRoot)
				{
					if (this.bdcServiceApplicationProxyState == null)
					{
						ULS.SendTraceTag(1717974327U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Assigning bdcServiceApplicationProxyState for proxy : {0}", new object[] { this.Name });
						BdcServiceApplicationProxy.serviceApplicationProxyStateByServiceApplicationProxyId.TryGetValue(base.Id, out this.bdcServiceApplicationProxyState);
						if (this.bdcServiceApplicationProxyState == null)
						{
							this.bdcServiceApplicationProxyState = new BdcServiceApplicationProxyState(this);
							BdcServiceApplicationProxy.serviceApplicationProxyStateByServiceApplicationProxyId[base.Id] = this.bdcServiceApplicationProxyState;
						}
					}
				}
			}
			return this.bdcServiceApplicationProxyState;
		}

		// Token: 0x060216BA RID: 136890 RVA: 0x00BA1054 File Offset: 0x00B9F254
		private static void PerformWriteSecurityChecks()
		{
			FormDigestWrapper.ValidateFormDigest();
		}

		// Token: 0x060216BB RID: 136891 RVA: 0x00BA105B File Offset: 0x00B9F25B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060216BC RID: 136892 RVA: 0x00BA106A File Offset: 0x00B9F26A
		private void Dispose(bool disposing)
		{
			if (!this.disposed && disposing && this.loadController != null)
			{
				this.loadController.Dispose();
			}
		}

		// Token: 0x060216BD RID: 136893 RVA: 0x00BA108C File Offset: 0x00B9F28C
		private Exception FilteredCommunicationException(CommunicationException ex, string message)
		{
			if (ex is FaultException)
			{
				ULS.SendTraceTag(2425930U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "exception is faultexception");
				return new FaultException(message);
			}
			string name;
			switch (name = ex.GetType().Name)
			{
			case "ActionNotSupportedException":
				return new ActionNotSupportedException(message);
			case "AddressAccessDeniedException":
				return new AddressAccessDeniedException(message);
			case "AddressAlreadyInUseException":
				return new AddressAlreadyInUseException(message);
			case "ChannelTerminatedException":
				return new ChannelTerminatedException(message);
			case "CommunicationObjectAbortedException":
				return new CommunicationObjectAbortedException(message);
			case "CommunicationObjectFaultedException":
				return new CommunicationObjectFaultedException(message);
			case "MessageFilterException":
				return new MessageFilterException(message);
			case "EndpointNotFoundException":
				return new EndpointNotFoundException(message);
			case "FaultException":
				return new FaultException(message);
			case "PoisonMessageException":
				return new PoisonMessageException(message);
			case "ProtocolException":
				return new ProtocolException(message);
			case "MessageSecurityException":
				return new MessageSecurityException(message);
			case "SecurityAccessDeniedException":
				return new SecurityAccessDeniedException(message);
			case "SecurityNegotiationException":
				return new SecurityNegotiationException(message);
			case "ServerTooBusyException":
				return new ServerTooBusyException(message);
			case "ServiceActivationException":
				return new AddressAccessDeniedException(message);
			}
			return new CommunicationException(message);
		}

		// Token: 0x0401AFDD RID: 110557
		private const int LockTimeout = 100000;

		// Token: 0x0401AFDE RID: 110558
		private const int MaxBdcSize = 500000;

		// Token: 0x0401AFDF RID: 110559
		private static IDictionary<Guid, BdcServiceApplicationProxyState> serviceApplicationProxyStateByServiceApplicationProxyId = new Dictionary<Guid, BdcServiceApplicationProxyState>();

		// Token: 0x0401AFE0 RID: 110560
		private static IDictionary<Guid, LoadController> serviceApplicationProxyLoadControllers = new Dictionary<Guid, LoadController>();

		// Token: 0x0401AFE1 RID: 110561
		private static object syncRoot = new object();

		// Token: 0x0401AFE2 RID: 110562
		[Persisted]
		private SPServiceLoadBalancer loadBalancer;

		// Token: 0x0401AFE3 RID: 110563
		private BdcServiceApplicationProxyState bdcServiceApplicationProxyState;

		// Token: 0x0401AFE4 RID: 110564
		private static ReaderWriterLock rwLock = new ReaderWriterLock();

		// Token: 0x0401AFE5 RID: 110565
		private static IDictionary<EndpointAddress, ChannelFactory<IBdcServiceApplication>> channelFactoriesByEndpoint = new Dictionary<EndpointAddress, ChannelFactory<IBdcServiceApplication>>();

		// Token: 0x0401AFE6 RID: 110566
		private LoadController loadController;

		// Token: 0x0401AFE7 RID: 110567
		private static PermissionSet channelPerms = new PermissionSet(null);

		// Token: 0x0401AFE8 RID: 110568
		private static WebPermission webPermission = new WebPermission(NetworkAccess.Connect, new Regex(".*"));

		// Token: 0x0401AFE9 RID: 110569
		[Persisted]
		private Dictionary<SystemType, bool> systemTypesEnabled = new Dictionary<SystemType, bool>();

		// Token: 0x0401AFEA RID: 110570
		private static SPStackTraceLogger<string> _stackLogger = new SPStackTraceLogger<string>(delegate(StackTrace stack, string stackStr, string hash)
		{
			new StackTraceHash(stackStr, hash).WriteLog();
		}, delegate(string hash, string op)
		{
			new StackTraceLog(hash, "BdcServiceApplicationProxy", op, null, null).WriteLog();
		});

		// Token: 0x0401AFEB RID: 110571
		private bool disposed;

		// Token: 0x02003871 RID: 14449
		// (Invoke) Token: 0x060216C5 RID: 136901
		private delegate T ExecuteDelegate<T>(IBdcServiceApplication bdcsa);
	}
}
