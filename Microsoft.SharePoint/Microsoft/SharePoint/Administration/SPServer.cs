using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web.Configuration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B6 RID: 2486
	[Upgradable]
	[Guid("E77AAF47-3CAC-4001-BC6B-5BCCB6486318")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServer : SPPersistedUpgradableObject
	{
		// Token: 0x17001D3A RID: 7482
		// (get) Token: 0x060066B1 RID: 26289 RVA: 0x00305C58 File Offset: 0x00303E58
		private Dictionary<string, string> RoleDetails
		{
			get
			{
				return this.m_RoleDetails.Value;
			}
		}

		// Token: 0x17001D3B RID: 7483
		// (get) Token: 0x060066B2 RID: 26290 RVA: 0x00305C65 File Offset: 0x00303E65
		// (set) Token: 0x060066B3 RID: 26291 RVA: 0x00305C6D File Offset: 0x00303E6D
		internal bool AutoUpdateEnabled
		{
			get
			{
				return this.m_autoUpdateEnabled;
			}
			set
			{
				this.m_autoUpdateEnabled = value;
			}
		}

		// Token: 0x17001D3C RID: 7484
		// (get) Token: 0x060066B4 RID: 26292 RVA: 0x00305C76 File Offset: 0x00303E76
		// (set) Token: 0x060066B5 RID: 26293 RVA: 0x00305C80 File Offset: 0x00303E80
		public string Address
		{
			get
			{
				return this.Name;
			}
			set
			{
				SPServer.ValidateAddress(value);
				foreach (SPServiceInstance spserviceInstance in this.ServiceInstances)
				{
					SPDatabaseServiceInstance spdatabaseServiceInstance = spserviceInstance as SPDatabaseServiceInstance;
					if (spdatabaseServiceInstance != null)
					{
						foreach (SPDatabase spdatabase in spdatabaseServiceInstance.Databases)
						{
							spdatabase.InvalidateConnectionString();
						}
					}
				}
				this.Name = value;
			}
		}

		// Token: 0x17001D3D RID: 7485
		// (get) Token: 0x060066B6 RID: 26294 RVA: 0x00305D24 File Offset: 0x00303F24
		// (set) Token: 0x060066B7 RID: 26295 RVA: 0x00305E30 File Offset: 0x00304030
		public bool IsSqlAzure
		{
			get
			{
				if (this.m_IsSqlAzureSet)
				{
					return this.m_IsSqlAzure;
				}
				ULS.SendTraceTag(959657572U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Server {0} don't know if it is SQL Azure server or not, we should set if the server is SQL Azure or not when we are here.", new object[] { this.Name });
				this.m_IsSqlAzure = false;
				foreach (SPServiceInstance spserviceInstance in this.ServiceInstances)
				{
					try
					{
						SPDatabaseServiceInstance spdatabaseServiceInstance = spserviceInstance as SPDatabaseServiceInstance;
						if (spdatabaseServiceInstance != null)
						{
							this.m_IsSqlAzure = true;
							using (IEnumerator<SPDatabase> enumerator2 = spdatabaseServiceInstance.Databases.GetEnumerator())
							{
								if (enumerator2.MoveNext())
								{
									SPDatabase spdatabase = enumerator2.Current;
									this.m_IsSqlAzure = spdatabase.SqlSession.IsSqlAzure;
								}
							}
						}
					}
					catch
					{
					}
				}
				this.m_IsSqlAzureSet = true;
				return this.m_IsSqlAzure;
			}
			set
			{
				if (this.m_IsSqlAzure != value)
				{
					this.m_IsSqlAzure = value;
				}
				if (!this.m_IsSqlAzureSet)
				{
					this.m_IsSqlAzureSet = true;
				}
			}
		}

		// Token: 0x17001D3E RID: 7486
		// (get) Token: 0x060066B8 RID: 26296 RVA: 0x00305E54 File Offset: 0x00304054
		public static SPServer Local
		{
			get
			{
				Guid registryServerId = SPServer.RegistryServerId;
				if (registryServerId == Guid.Empty || SPFarm.Local == null)
				{
					return null;
				}
				return SPFarm.Local.Servers[registryServerId];
			}
		}

		// Token: 0x17001D3F RID: 7487
		// (get) Token: 0x060066B9 RID: 26297 RVA: 0x00305E93 File Offset: 0x00304093
		// (set) Token: 0x060066BA RID: 26298 RVA: 0x00305E9B File Offset: 0x0030409B
		public int EncodedServerId
		{
			get
			{
				return this.m_EncodedServerId;
			}
			internal set
			{
				this.m_EncodedServerId = value;
			}
		}

		// Token: 0x060066BB RID: 26299 RVA: 0x00305EA4 File Offset: 0x003040A4
		internal static void EnsureUniqueEncodedServerIds()
		{
			SPFarm local = SPFarm.Local;
			if (local.InitializationSettings.IsEnabled && local.InitializationSettings.GetValueOrDefault<int>("GridVMachineId", -1) != -1)
			{
				return;
			}
			HashSet<int> hashSet = new HashSet<int>();
			bool flag = false;
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				int encodedServerId = spserver.EncodedServerId;
				if (hashSet.Contains(encodedServerId) || encodedServerId == 2147483647)
				{
					flag = true;
					break;
				}
				hashSet.Add(spserver.EncodedServerId);
			}
			if (flag && (SPSecurity.CurrentProcessIsTimerService() || SPFarm.Local.CurrentUserIsAdministrator()))
			{
				EnsureSPServerEncodedIdIsUniqueJobDefinition ensureSPServerEncodedIdIsUniqueJobDefinition = SPFarm.Local.TimerService.GetChild<EnsureSPServerEncodedIdIsUniqueJobDefinition>("job-Ensure-unique-encodedServerId");
				if (ensureSPServerEncodedIdIsUniqueJobDefinition == null)
				{
					ensureSPServerEncodedIdIsUniqueJobDefinition = new EnsureSPServerEncodedIdIsUniqueJobDefinition("job-Ensure-unique-encodedServerId");
				}
				ensureSPServerEncodedIdIsUniqueJobDefinition.Update();
				ensureSPServerEncodedIdIsUniqueJobDefinition.RunNow();
			}
		}

		// Token: 0x17001D40 RID: 7488
		// (get) Token: 0x060066BC RID: 26300 RVA: 0x00305FA0 File Offset: 0x003041A0
		// (set) Token: 0x060066BD RID: 26301 RVA: 0x00305FA8 File Offset: 0x003041A8
		public uint CacheHostApproachingThrottlingThresholdPercentage
		{
			get
			{
				return this.m_CacheHostApproachingThrottlingThresholdPercentage;
			}
			set
			{
				if (value <= 0U || value >= 100U)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "value should be between 0 and 100", new object[0]));
				}
				this.m_CacheHostApproachingThrottlingThresholdPercentage = value;
			}
		}

		// Token: 0x17001D41 RID: 7489
		// (get) Token: 0x060066BE RID: 26302 RVA: 0x00305FD8 File Offset: 0x003041D8
		internal static SPServer LocalOrThrow
		{
			get
			{
				SPServer local = SPServer.Local;
				if (null == local)
				{
					throw new SPException(SPResource.GetString("FarmNotFoundExceptionMessage", new object[0]));
				}
				return local;
			}
		}

		// Token: 0x17001D42 RID: 7490
		// (get) Token: 0x060066BF RID: 26303 RVA: 0x0030600B File Offset: 0x0030420B
		public SPServiceInstanceCollection ServiceInstances
		{
			get
			{
				return new SPServiceInstanceCollection(this);
			}
		}

		// Token: 0x17001D43 RID: 7491
		// (get) Token: 0x060066C0 RID: 26304 RVA: 0x00306014 File Offset: 0x00304214
		internal static string Domain
		{
			get
			{
				if (SPServer.s_DomainName == null)
				{
					using (DirectoryEntry parent = new DirectoryEntry("WinNT://" + Environment.MachineName).Parent)
					{
						SPServer.s_DomainName = parent.Name;
					}
				}
				return SPServer.s_DomainName;
			}
		}

		// Token: 0x17001D44 RID: 7492
		// (get) Token: 0x060066C1 RID: 26305 RVA: 0x00306070 File Offset: 0x00304270
		internal static string MachineAccount
		{
			get
			{
				return SPServer.GetMachineAccount(Environment.MachineName);
			}
		}

		// Token: 0x060066C2 RID: 26306 RVA: 0x0030607C File Offset: 0x0030427C
		internal static string GetMachineAccount(string machineName)
		{
			if (SPServer.Domain == null)
			{
				return null;
			}
			return SPServer.Domain + "\\" + machineName + "$";
		}

		// Token: 0x17001D45 RID: 7493
		// (get) Token: 0x060066C3 RID: 26307 RVA: 0x0030609C File Offset: 0x0030429C
		internal static NTAccount UserProcessGroup
		{
			get
			{
				return new NTAccount(SPConstants.WorkerProcessGroupName);
			}
		}

		// Token: 0x17001D46 RID: 7494
		// (get) Token: 0x060066C4 RID: 26308 RVA: 0x003060A8 File Offset: 0x003042A8
		internal static NTAccount AdminProcessGroup
		{
			get
			{
				return new NTAccount(SPConstants.AdminWorkerProcessGroupName);
			}
		}

		// Token: 0x17001D47 RID: 7495
		// (get) Token: 0x060066C5 RID: 26309 RVA: 0x003060B4 File Offset: 0x003042B4
		internal static NTAccount FarmAdminGroup
		{
			get
			{
				return new NTAccount(SPConstants.FarmAdminGroupName);
			}
		}

		// Token: 0x17001D48 RID: 7496
		// (get) Token: 0x060066C6 RID: 26310 RVA: 0x003060C0 File Offset: 0x003042C0
		// (set) Token: 0x060066C7 RID: 26311 RVA: 0x003060C8 File Offset: 0x003042C8
		internal int PartitionBucketId
		{
			get
			{
				return this.m_PartitionBucketId;
			}
			set
			{
				this.m_PartitionBucketId = value;
			}
		}

		// Token: 0x17001D49 RID: 7497
		// (get) Token: 0x060066C8 RID: 26312 RVA: 0x003060D4 File Offset: 0x003042D4
		public static SPServerRole LocalServerRole
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				SPServerRole spserverRole;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName + "\\WSS"))
						{
							string text = (string)registryKey.GetValue("ServerRole");
							if (text == null)
							{
								spserverRole = SPServerRole.Invalid;
							}
							else if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings("WFE", text))
							{
								spserverRole = SPServerRole.WebFrontEnd;
							}
							else if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings("APPLICATION", text))
							{
								spserverRole = SPServerRole.Application;
							}
							else
							{
								if (!Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings("SINGLESERVER", text))
								{
									throw new ArgumentException();
								}
								ULS.SendTraceTag(7905491U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
								spserverRole = SPServerRole.SingleServer;
							}
						}
					}
				}
				catch
				{
					throw;
				}
				return spserverRole;
			}
		}

		// Token: 0x17001D4A RID: 7498
		// (get) Token: 0x060066C9 RID: 26313 RVA: 0x003061A8 File Offset: 0x003043A8
		// (set) Token: 0x060066CA RID: 26314 RVA: 0x00306254 File Offset: 0x00304454
		internal static int RegistryEncodedServerId
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				int value;
				try
				{
					if (SPServer.s_RegistryEncodedServerId == null)
					{
						using (SecurityContext.RevertToSelf())
						{
							using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName + "\\WSS"))
							{
								SPServer.s_RegistryEncodedServerId = new int?((int)registryKey.GetValue("EncodedServerId", 0));
							}
						}
					}
					value = SPServer.s_RegistryEncodedServerId.Value;
				}
				catch
				{
					throw;
				}
				return value;
			}
			set
			{
				Microsoft.SharePoint.Utilities.SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName + "\\WSS", "EncodedServerId", value);
				SPServer.s_RegistryEncodedServerId = new int?(value);
			}
		}

		// Token: 0x060066CB RID: 26315 RVA: 0x00306280 File Offset: 0x00304480
		internal static void SetLocalServerRole(SPServerRole role)
		{
			string text;
			switch (role)
			{
			case SPServerRole.WebFrontEnd:
				text = "WFE";
				break;
			case SPServerRole.Application:
				text = "APPLICATION";
				break;
			case SPServerRole.SingleServer:
				ULS.SendTraceTag(7905492U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				text = "SINGLESERVER";
				break;
			default:
				throw new ArgumentException();
			}
			Microsoft.SharePoint.Utilities.SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName + "\\WSS", "ServerRole", text);
		}

		// Token: 0x17001D4B RID: 7499
		// (get) Token: 0x060066CC RID: 26316 RVA: 0x003062F3 File Offset: 0x003044F3
		// (set) Token: 0x060066CD RID: 26317 RVA: 0x003062FB File Offset: 0x003044FB
		public SPServerRole Role
		{
			get
			{
				return this.m_ServerRole;
			}
			set
			{
				this.ValidateServerRole(value);
				this.SetServerRoleInternal(value);
			}
		}

		// Token: 0x17001D4C RID: 7500
		// (get) Token: 0x060066CE RID: 26318 RVA: 0x0030630C File Offset: 0x0030450C
		// (set) Token: 0x060066CF RID: 26319 RVA: 0x003063B8 File Offset: 0x003045B8
		internal static Guid RegistryServerId
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				Guid guid = SPServer.s_RegistryServerId;
				if (guid == Guid.Empty)
				{
					string text = null;
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName))
							{
								if (registryKey != null)
								{
									text = (string)registryKey.GetValue(SPConstants.ServerIdValueName);
								}
							}
						}
					}
					catch
					{
						throw;
					}
					if (text == null)
					{
						return Guid.Empty;
					}
					guid = new Guid(text);
					SPServer.s_RegistryServerId = guid;
				}
				return guid;
			}
			set
			{
				string text = value.ToString();
				Microsoft.SharePoint.Utilities.SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName, SPConstants.ServerIdValueName, text);
				SPServer.s_RegistryServerId = Guid.Empty;
			}
		}

		// Token: 0x17001D4D RID: 7501
		// (get) Token: 0x060066D0 RID: 26320 RVA: 0x003063ED File Offset: 0x003045ED
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("ServerTypeName", new object[0]);
			}
		}

		// Token: 0x17001D4E RID: 7502
		// (get) Token: 0x060066D1 RID: 26321 RVA: 0x00306400 File Offset: 0x00304600
		internal bool AlwaysRouteToSelf
		{
			get
			{
				return this.Status == SPObjectStatus.Patching || this.Status == SPObjectStatus.Upgrading || (base.Properties.ContainsKey(SPConstants.AlwaysRouteToSelf) && base.Properties[SPConstants.AlwaysRouteToSelf].GetType() == typeof(bool) && (bool)base.Properties[SPConstants.AlwaysRouteToSelf]);
			}
		}

		// Token: 0x060066D2 RID: 26322 RVA: 0x00306478 File Offset: 0x00304678
		public SPServer()
		{
		}

		// Token: 0x060066D3 RID: 26323 RVA: 0x003064C6 File Offset: 0x003046C6
		public SPServer(string address)
			: this(address, SPFarm.Local)
		{
		}

		// Token: 0x060066D4 RID: 26324 RVA: 0x003064D4 File Offset: 0x003046D4
		internal SPServer(string address, bool bIsSQlAzure)
			: this(address, SPFarm.Local, Guid.NewGuid(), bIsSQlAzure)
		{
		}

		// Token: 0x060066D5 RID: 26325 RVA: 0x003064E8 File Offset: 0x003046E8
		public SPServer(string address, SPFarm farm)
			: this(address, farm, Guid.NewGuid())
		{
		}

		// Token: 0x060066D6 RID: 26326 RVA: 0x00306500 File Offset: 0x00304700
		internal SPServer(string address, SPFarm farm, Guid id)
			: base(address.Trim(), farm, id)
		{
			SPServer.ValidateAddress(this.Address);
			this.SetEncodedServerId(farm, id);
		}

		// Token: 0x060066D7 RID: 26327 RVA: 0x00306570 File Offset: 0x00304770
		internal SPServer(string address, SPFarm farm, Guid id, bool bIsSQlAzure)
			: base(address.Trim(), farm, id)
		{
			SPServer.ValidateAddress(this.Address);
			this.m_IsSqlAzure = bIsSQlAzure;
			this.m_IsSqlAzureSet = true;
			this.SetEncodedServerId(farm, id);
		}

		// Token: 0x060066D8 RID: 26328 RVA: 0x003065E8 File Offset: 0x003047E8
		public override void Update()
		{
			base.Update();
			if (this.RoleDetails.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.Server.Role.Update", this.DisplayName, this.RoleDetails);
			}
		}

		// Token: 0x060066D9 RID: 26329 RVA: 0x00306614 File Offset: 0x00304814
		public override void Delete()
		{
			try
			{
				if (base.ConfigurationDatabase != null)
				{
					try
					{
						this.DeleteJobDefinitions();
						SPTimerStore.DeleteTargetInstance(base.Id);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(3446290U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error occured while attempting to delete job definitions associated with the SPServer, {0}.  This may prevent the SPServer from being successfully deleted.  {1}.", new object[]
						{
							this.Name,
							ex.ToString()
						});
					}
					SPServerProductInfo.RemoveProductInfoInDatabase(base.Id);
					SPSolution.RemoveServerReference(base.Farm, base.Id);
					if (base.ConfigurationDatabase.Server.Id == base.Id)
					{
						this.m_ServerRole = SPServerRole.Invalid;
						this.Update();
						SPDatabaseServiceInstance serviceInstance = base.ConfigurationDatabase.ServiceInstance;
						using (IEnumerator<SPServiceInstance> enumerator = this.ServiceInstances.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPServiceInstance spserviceInstance = enumerator.Current;
								if (spserviceInstance.Id != serviceInstance.Id)
								{
									SPDistributedCacheServiceInstance spdistributedCacheServiceInstance = spserviceInstance as SPDistributedCacheServiceInstance;
									if (spdistributedCacheServiceInstance != null)
									{
										try
										{
											spdistributedCacheServiceInstance.Unprovision();
											spdistributedCacheServiceInstance.RemoveSPDistributedCacheHost(true);
										}
										catch (Exception ex2)
										{
											ULS.SendTraceTag(19797398U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error was encountered while attempting to cleanup the SPDistributedCacheServiceInstance: {0}", new object[] { ex2.ToString() });
										}
									}
									SPSecurityTokenServiceInstance spsecurityTokenServiceInstance = spserviceInstance as SPSecurityTokenServiceInstance;
									if (null != spsecurityTokenServiceInstance)
									{
										spsecurityTokenServiceInstance.InternalDelete();
									}
									else
									{
										spserviceInstance.Delete();
									}
								}
							}
							goto IL_0234;
						}
					}
					foreach (SPServiceInstance spserviceInstance2 in this.ServiceInstances)
					{
						SPOutboundMailServiceInstance spoutboundMailServiceInstance = spserviceInstance2 as SPOutboundMailServiceInstance;
						if (spoutboundMailServiceInstance != null)
						{
							spoutboundMailServiceInstance.RemoveAllReferences();
						}
						SPDistributedCacheServiceInstance spdistributedCacheServiceInstance2 = spserviceInstance2 as SPDistributedCacheServiceInstance;
						if (spdistributedCacheServiceInstance2 != null)
						{
							try
							{
								spdistributedCacheServiceInstance2.Unprovision();
								spdistributedCacheServiceInstance2.RemoveSPDistributedCacheHost(true);
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(19797399U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error was encountered while attempting to cleanup the SPDistributedCacheServiceInstance: {0}", new object[] { ex3.ToString() });
							}
						}
						SPSecurityTokenServiceInstance spsecurityTokenServiceInstance2 = spserviceInstance2 as SPSecurityTokenServiceInstance;
						if (null != spsecurityTokenServiceInstance2)
						{
							spsecurityTokenServiceInstance2.InternalDelete();
						}
						else
						{
							spserviceInstance2.Delete();
						}
					}
					base.Delete();
				}
				IL_0234:;
			}
			catch (SqlException)
			{
			}
		}

		// Token: 0x060066DA RID: 26330 RVA: 0x003068F0 File Offset: 0x00304AF0
		private void SetEncodedServerId(SPFarm farm, Guid id)
		{
			int num = -1;
			if (farm.InitializationSettings.IsEnabled)
			{
				num = farm.InitializationSettings.GetValueOrDefault<int>("GridVMachineId", -1);
			}
			if (num == -1)
			{
				this.m_EncodedServerId = SPServer.GetIdFromGuid(id);
				return;
			}
			this.m_EncodedServerId = num & 1048575;
		}

		// Token: 0x060066DB RID: 26331 RVA: 0x0030693C File Offset: 0x00304B3C
		private void DeleteJobDefinitions()
		{
			ULS.SendTraceTag(959657573U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Deleting the job definitions associated with the SPServer, {0}.", new object[] { this.Name });
			if (SPTimerServiceInstance.Local != null)
			{
				SPTimerStore.ClearTimerStoreServer(this);
			}
			SPPersistedDependencyCollection<SPJobDefinition> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPJobDefinition>(this);
			foreach (SPJobDefinition spjobDefinition in sppersistedDependencyCollection)
			{
				spjobDefinition.Delete();
			}
		}

		// Token: 0x060066DC RID: 26332 RVA: 0x003069C4 File Offset: 0x00304BC4
		public override void Unprovision()
		{
			using (new SPMonitoredScope("SPServer.Unprovision"))
			{
				foreach (SPServiceInstance spserviceInstance in this.ServiceInstances)
				{
					try
					{
						if (!(spserviceInstance is SPDatabaseServiceInstance) && !(spserviceInstance is SPOutboundMailServiceInstance) && !(spserviceInstance is SPTracingServiceInstance))
						{
							ULS.SendTraceTag(929445754U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to unprovision the {0} instance of the {1} service.", new object[]
							{
								spserviceInstance.Name,
								spserviceInstance.Service.Name
							});
							SPSecurityTokenServiceInstance spsecurityTokenServiceInstance = spserviceInstance as SPSecurityTokenServiceInstance;
							if (null != spsecurityTokenServiceInstance)
							{
								spsecurityTokenServiceInstance.InternalUnprovision();
							}
							else
							{
								spserviceInstance.Unprovision();
							}
							ULS.SendTraceTag(929445936U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The {0} instance of the {1} service was unprovisioned successfully.", new object[]
							{
								spserviceInstance.Name,
								spserviceInstance.Service.Name
							});
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(929445937U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to unprovision the {0} instance of the {1} service: {2}", new object[]
						{
							spserviceInstance.Name,
							spserviceInstance.Service.Name,
							ex.ToString()
						});
					}
				}
				try
				{
					SPIisWebServiceSettings.Default.UnprovisionLocal();
					ULS.SendTraceTag(1731343226U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SharePoint Web Service settings have been unprovisioned successfully.");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1731343408U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while unprovisioning SharePoint Web Service settings: {0}", new object[] { ex2.ToString() });
				}
				base.Unprovision();
			}
		}

		// Token: 0x060066DD RID: 26333 RVA: 0x00306BD0 File Offset: 0x00304DD0
		public static void GrantVssAccess(string account)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", true);
				if (registryKey == null)
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl");
					registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl", true);
					if (registryKey == null)
					{
						throw new InvalidOperationException(SPResource.GetString("GrantVssAccess_FailedToCreateKey", new object[0]));
					}
				}
				registryKey.SetValue(account, 1);
				return;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoGrantVssAccess(account))
				{
					throw new InvalidOperationException(SPResource.GetString("GrantVssAccess_SPAdminOperationFailed", new object[0]));
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060066DE RID: 26334 RVA: 0x00306C90 File Offset: 0x00304E90
		internal static void ProvisionFarmCreationPrerequisites()
		{
			SPServer.EnsureLocalSecurityGroups();
			using (SPServer.CreateRegistryKey(Registry.LocalMachine, Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVerSecureGlobal))
			{
			}
		}

		// Token: 0x060066DF RID: 26335 RVA: 0x00306CD0 File Offset: 0x00304ED0
		internal static void StaticProvision(SPConfigurationDatabase configurationDatabase)
		{
			ULS.SendTraceTag(846082915U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Securing local server resources.");
			SPServer.SetThreadPoolSettings();
			try
			{
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					foreach (KeyValuePair<string, UserLicenseInfo> keyValuePair in configurationDatabase.Farm.UserLicensableEntityMappingManager.UserLicenseInformation)
					{
						ULS.SendTraceTag(1386591U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Registering {0} ({1}) license with UAL", new object[] { keyValuePair.Key, keyValuePair.Value });
						if (!requestAny.Request.RegisterUALRole("SharePoint", keyValuePair.Key, keyValuePair.Value.Id))
						{
							ULS.SendTraceTag(1386592U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "UAL reporting not enabled");
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1386593U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error while enabling UAL reporting: {0}", new object[] { ex.Message });
			}
			SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(configurationDatabase.Farm);
			SPServer.EnsureLocalSecurityGroups();
			SPServer.EnsureReadAccessToSCManagerAndCryptSvc();
			SPServer.CreateDirectory(configurationDatabase.CachePath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			SPSiteCache.FSCache.InvalidateCache(true);
			DirectoryInfo directoryInfo = SPServer.CreateDirectory(SPUserCodeService.RootDirectory, SPAclGroupAccessLevel.WSSWPG_Full);
			SPServer.GivePermissions(directoryInfo, WellKnownSidType.WorldSid, FileSystemRights.ReadData | FileSystemRights.ReadExtendedAttributes | FileSystemRights.ExecuteFile | FileSystemRights.ReadAttributes | FileSystemRights.ReadPermissions | FileSystemRights.Synchronize);
			SPServer.ResetAcl(new DirectoryInfo(SPServer.GetWindowsTempDirectory()), SPAclGroupAccessLevel.WSSWPG_ReadExecute, true);
			SPServer.EnsureRegistryKey(Registry.LocalMachine, Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer + "\\WSS");
			string text = Microsoft.SharePoint.Utilities.SPUtilityInternal.GetLocalMachineRegistryValue(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
			text = Environment.ExpandEnvironmentVariables(text);
			SPServer.CreateDirectory(text, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			SPServer.ResetAcl(new DirectoryInfo(text), SPAclGroupAccessLevel.WSSWPG_ReadExecute, true);
			try
			{
				Microsoft.SharePoint.Utilities.SPUtilityInternal.SetLocalMachineRegistryValue(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, (instanceLocalToFarm.GetResponseUri(SPUrlZone.Default) == null) ? string.Empty : instanceLocalToFarm.GetResponseUri(SPUrlZone.Default).ToString());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(959935024U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error updating registry key {0}\\{1}={2}. {3}.", new object[]
				{
					Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer + "\\WSS",
					SPConstants.CentralAdministrationURLValueName,
					(instanceLocalToFarm.GetResponseUri(SPUrlZone.Default) == null) ? string.Empty : instanceLocalToFarm.GetResponseUri(SPUrlZone.Default).ToString(),
					ex2.Message
				});
			}
			string[] array = new string[]
			{
				Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH),
				Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH),
				Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH),
				Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SOAP_PATH)
			};
			foreach (string text2 in array)
			{
				ULS.SendTraceTag(19257349U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "provisioning dir read/execute permissions: " + text2);
				SPServer.ResetAcl(new DirectoryInfo(text2), SPAclGroupAccessLevel.WSSWPG_ReadExecute, true);
			}
			string rootSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath(SPWebApplication.COMPMGR_PATH);
			directoryInfo = SPServer.CreateDirectory(rootSetupPath, SPAclGroupAccessLevel.AppBinFolder);
			SPServer.ResetAcl(directoryInfo, SPAclGroupAccessLevel.WSSWPG_Full, true);
			SPServer.GivePermissions(directoryInfo, WellKnownSidType.LocalServiceSid, FileSystemRights.Modify);
			directoryInfo = new DirectoryInfo(text);
			SPServer.GivePermissions(directoryInfo, WellKnownSidType.LocalServiceSid, FileSystemRights.Modify);
			directoryInfo = new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath("14"));
			SPServer.GivePermissions(directoryInfo, (SecurityIdentifier)SPServer.AdminProcessGroup.Translate(typeof(SecurityIdentifier)), FileSystemRights.Modify, false);
			directoryInfo = new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetRootSetupPath("16"));
			SPServer.GivePermissions(directoryInfo, (SecurityIdentifier)SPServer.AdminProcessGroup.Translate(typeof(SecurityIdentifier)), FileSystemRights.Modify, false);
			if (configurationDatabase.Farm.InitializationSettings.ContainsKey("ULSMaxLoggingGapInMilliseconds"))
			{
				Environment.SetEnvironmentVariable("_ULS_MAX_LOGGING_GAP_IN_MILLISECONDS_", configurationDatabase.Farm.InitializationSettings.GetValueOrDefault<int>("ULSMaxLoggingGapInMilliseconds", 50).ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Machine);
			}
			if (configurationDatabase.Farm.InitializationSettings.ContainsKey("ULSExpandForcedMessages"))
			{
				Environment.SetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_MESSAGES_", configurationDatabase.Farm.InitializationSettings.GetValue<bool>("ULSExpandForcedMessages").ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Machine);
			}
			if (configurationDatabase.Farm.InitializationSettings.ContainsKey("ULSExpandCachedMessages"))
			{
				Environment.SetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_CACHED_MESSAGES_", configurationDatabase.Farm.InitializationSettings.GetValue<bool>("ULSExpandCachedMessages").ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Machine);
			}
		}

		// Token: 0x060066E0 RID: 26336 RVA: 0x00307188 File Offset: 0x00305388
		internal static void EnsureLocalSecurityGroups()
		{
			ULS.SendTraceTag(943219565U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring local security groups.");
			SPNetApi32.NetLocalGroupAdd(SPServer.AdminProcessGroup.Value, SPResource.GetString("AdminProcessGroupDescription", new object[0]));
			SPNetApi32.NetLocalGroupAdd(SPServer.FarmAdminGroup.Value, SPResource.GetString("FarmAdminGroupDescription", new object[0]));
			SPNetApi32.NetLocalGroupAdd(SPServer.UserProcessGroup.Value, SPResource.GetString("UserProcessGroupDescription", new object[0]));
		}

		// Token: 0x060066E1 RID: 26337 RVA: 0x00307208 File Offset: 0x00305408
		internal static void EnsureReadAccessToSCManagerAndCryptSvc()
		{
			ULS.SendTraceTag(1651652205U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring WSS_WPG read access to cryptsvc service.");
			SPServer.GrantRevokeReadAccessToSCManagerAndCryptSvc(true);
		}

		// Token: 0x060066E2 RID: 26338 RVA: 0x00307226 File Offset: 0x00305426
		internal static void RevokeReadAccessToSCManagerAndCryptSvc()
		{
			ULS.SendTraceTag(1664561202U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Revoking WSS_WPG read access to cryptsvc service.");
			SPServer.GrantRevokeReadAccessToSCManagerAndCryptSvc(false);
		}

		// Token: 0x060066E3 RID: 26339 RVA: 0x00307244 File Offset: 0x00305444
		internal static void GrantRevokeReadAccessToSCManagerAndCryptSvc(bool bGrant)
		{
			using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
			{
				if (spserviceSafeHandle.IsInvalid)
				{
					ULS.SendTraceTag(1664561203U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open SCManager.");
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				SPServer.GrantRevokeReadAccessToSvc(bGrant, spserviceSafeHandle);
				using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, "CRYPTSVC", 393216U))
				{
					if (spserviceSafeHandle2.IsInvalid)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(1651652207U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open cryptsvc service: {0}.", new object[] { lastWin32Error });
						throw new Win32Exception(lastWin32Error);
					}
					SPServer.GrantRevokeReadAccessToSvc(bGrant, spserviceSafeHandle2);
				}
			}
		}

		// Token: 0x060066E4 RID: 26340 RVA: 0x00307318 File Offset: 0x00305518
		internal static void GrantRevokeReadAccessToSvc(bool bGrant, SPAdvApi32.SPServiceSafeHandle sch)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			try
			{
				intPtr = Marshal.AllocHGlobal(1);
				uint num = 0U;
				if (SPAdvApi32.UnsafeNativeMethods.QueryServiceObjectSecurity(sch, SPAdvApi32.SECURITY_INFORMATION.DACL_SECURITY_INFORMATION, intPtr, 0U, out num) == 0U)
				{
					int num2 = Marshal.GetLastWin32Error();
					if (num2 != 122)
					{
						ULS.SendTraceTag(1651652208U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected error calling QueryServiceObjectSecurity: {0}.", new object[] { num2 });
						throw new Win32Exception(num2);
					}
					uint num3 = num;
					intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr((long)((ulong)num)));
					if (SPAdvApi32.UnsafeNativeMethods.QueryServiceObjectSecurity(sch, SPAdvApi32.SECURITY_INFORMATION.DACL_SECURITY_INFORMATION, intPtr, num3, out num) == 0U)
					{
						num2 = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(1651652209U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to QueryServiceObjectSecurity with required buffer size: {0}.", new object[] { num2 });
						throw new Win32Exception(num2);
					}
				}
				IntPtr zero2 = IntPtr.Zero;
				int num4;
				int num5;
				if (SPAdvApi32.UnsafeNativeMethods.GetSecurityDescriptorDacl(intPtr, out num4, ref zero2, out num5) == 0U)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1651652210U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to GetSecurityDescriptorDacl: {0}.", new object[] { lastWin32Error });
					throw new Win32Exception(lastWin32Error);
				}
				IntPtr intPtr3 = Marshal.AllocHGlobal(SPAdvApi32.EXPLICIT_ACCESS.SizeOf);
				if (bGrant)
				{
					SPAdvApi32.UnsafeNativeMethods.BuildExplicitAccessWithName(intPtr3, SPConstants.WorkerProcessGroupName, 2147483648U, SPAdvApi32.ACCESS_MODE.GRANT_ACCESS, SPAdvApi32.INHERITANCE_MODE.NO_INHERITANCE);
				}
				else
				{
					SPAdvApi32.UnsafeNativeMethods.BuildExplicitAccessWithName(intPtr3, SPConstants.WorkerProcessGroupName, 2147483648U, SPAdvApi32.ACCESS_MODE.REVOKE_ACCESS, SPAdvApi32.INHERITANCE_MODE.NO_INHERITANCE);
				}
				SPAdvApi32.EXPLICIT_ACCESS explicit_ACCESS = new SPAdvApi32.EXPLICIT_ACCESS();
				Marshal.PtrToStructure(intPtr3, explicit_ACCESS);
				uint num6 = SPAdvApi32.UnsafeNativeMethods.SetEntriesInAcl(1U, intPtr3, zero2, out zero);
				if (num6 != 0U)
				{
					int lastWin32Error2 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1651652211U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to SetEntriesInAcl: {0}.", new object[] { lastWin32Error2 });
					throw new Win32Exception(lastWin32Error2);
				}
				intPtr2 = Marshal.AllocHGlobal(SPAdvApi32.SECURITY_DESCRIPTOR.SizeOf);
				if (SPAdvApi32.UnsafeNativeMethods.InitializeSecurityDescriptor(intPtr2, SPAdvApi32.SecurityDescriptorRevision.SECURITY_DESCRIPTOR_REVISION) == 0U)
				{
					int lastWin32Error3 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1651652212U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to InitializeSecurityDescriptor: {0}.", new object[] { lastWin32Error3 });
					throw new Win32Exception(lastWin32Error3);
				}
				if (SPAdvApi32.UnsafeNativeMethods.SetSecurityDescriptorDacl(intPtr2, 1, zero, 0) == 0U)
				{
					int lastWin32Error4 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1651652213U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to SetSecurityDescriptorDacl: {0}.", new object[] { lastWin32Error4 });
					throw new Win32Exception(lastWin32Error4);
				}
				if (SPAdvApi32.UnsafeNativeMethods.SetServiceObjectSecurity(sch, SPAdvApi32.SECURITY_INFORMATION.DACL_SECURITY_INFORMATION, intPtr2) == 0U)
				{
					int lastWin32Error5 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1651652214U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to SetServiceObjectSecurity: {0}.", new object[] { lastWin32Error5 });
					throw new Win32Exception(lastWin32Error5);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.LocalFree(zero);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
			}
		}

		// Token: 0x060066E5 RID: 26341 RVA: 0x003075FC File Offset: 0x003057FC
		private static string GetWindowsDirectory()
		{
			return SPAdministrationServiceUtilities.GetWindowsDirectory();
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x00307603 File Offset: 0x00305803
		internal static string GetWindowsTempDirectory()
		{
			return SPAdministrationServiceUtilities.GetWindowsTempDirectory();
		}

		// Token: 0x060066E7 RID: 26343 RVA: 0x0030760C File Offset: 0x0030580C
		public static void StaticUnprovision()
		{
			using (new SPMonitoredScope("SPServer.StaticUnprovision"))
			{
				ULS.SendTraceTag(929445938U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cleaning up additional server resources.");
				SPConfigurationDatabase.CleanRegistryKey();
				try
				{
					if (SPServerRole.SingleServer != SPServer.LocalServerRole)
					{
						try
						{
							Registry.LocalMachine.DeleteSubKey(SPConstants.FarmAdminKeyName, false);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(929445939U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the FarmAdminKey: {0}", new object[] { ex.ToString() });
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17946081U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to lookup the LocalServerRole: {0}", new object[] { ex2.ToString() });
				}
				bool flag = SPServer.OtherVersionsAreInstalled();
				SPServer.CleanupFileSystem(!flag);
				SPServer.RevokeReadAccessToSCManagerAndCryptSvc();
				SPServer.DeleteLocalSecurityGroups(flag);
				SPServer.CleanRegistryValue();
				SPDistributedCacheClusterConfigHelper.CleanUpRegistry();
				SPDistributedCacheClusterConfigHelper.RemoveCustomProviderSettingsFromRegistry();
				try
				{
					ULS.SendTraceTag(929445940U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing isapi extension restrictions.");
					SPProvisioningAssistant.RemoveIsapiExtensionRestriction();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(929445941U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to remove isapi extension restrictions: {0}", new object[] { ex3.ToString() });
				}
				try
				{
					if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						SPApplicationHostConfiguration.RemoveGlobalConfiguration();
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(963016759U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to remove the owssvr global module entry from the applicationHost.config file: {0}", new object[] { ex4.ToString() });
				}
			}
		}

		// Token: 0x060066E8 RID: 26344 RVA: 0x003078DC File Offset: 0x00305ADC
		internal static void EnsureRegistryKey(RegistryKey parentKey, string subKeyName)
		{
			SecurityContext.RunAsProcess(delegate
			{
				using (RegistryKey registryKey = parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.Default))
				{
					RegistrySecurity registrySecurity = registryKey.GetAccessControl();
					if (!registrySecurity.AreAccessRulesCanonical)
					{
						registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
					}
					registrySecurity.AddAccessRule(new RegistryAccessRule(SPServer.AdminProcessGroup, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					registrySecurity.AddAccessRule(new RegistryAccessRule(SPServer.UserProcessGroup, RegistryRights.ExecuteKey, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					if (!SPNetApi32.CanAddMembersToLocalGroups)
					{
						registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					}
					registryKey.SetAccessControl(registrySecurity);
				}
			});
		}

		// Token: 0x060066E9 RID: 26345 RVA: 0x00307910 File Offset: 0x00305B10
		internal static RegistryKey CreateRegistryKey(RegistryKey parentKey, string subKeyName)
		{
			RegistrySecurity registrySecurity = new RegistrySecurity();
			if (!registrySecurity.AreAccessRulesCanonical)
			{
				registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
			}
			registrySecurity.AddAccessRule(new RegistryAccessRule(SPServer.AdminProcessGroup, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(SPServer.UserProcessGroup, RegistryRights.ExecuteKey, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			if (!SPNetApi32.CanAddMembersToLocalGroups)
			{
				registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			}
			return parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.Default, registrySecurity);
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x003079C8 File Offset: 0x00305BC8
		internal static RegistryKey CreateFarmAdminRegistryKey(RegistryKey parentKey, string subKeyName)
		{
			RegistrySecurity registrySecurity = new RegistrySecurity();
			if (!registrySecurity.AreAccessRulesCanonical)
			{
				registrySecurity = SPProvisioningAssistant.CreateDuplicateAcl<RegistrySecurity>(registrySecurity);
			}
			SPNetApi32.NetLocalGroupAdd(SPServer.FarmAdminGroup.Value, SPResource.GetString("FarmAdminGroupDescription", new object[0]));
			registrySecurity.AddAccessRule(new RegistryAccessRule(SPServer.FarmAdminGroup, RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			if (!SPNetApi32.CanAddMembersToLocalGroups)
			{
				registrySecurity.AddAccessRule(new RegistryAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), RegistryRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			}
			return parentKey.CreateSubKey(subKeyName, RegistryKeyPermissionCheck.Default, registrySecurity);
		}

		// Token: 0x060066EB RID: 26347 RVA: 0x00307A84 File Offset: 0x00305C84
		internal static bool IsLocalAddress(string address, bool tryDnsLookup = true)
		{
			string text = address.Trim(new char[] { '"' });
			if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(text, Environment.MachineName))
			{
				return true;
			}
			UriBuilder uriBuilder = new UriBuilder("http", text);
			Uri uri = uriBuilder.Uri;
			if (uri.IsLoopback)
			{
				return true;
			}
			if (uri.HostNameType == UriHostNameType.IPv4 || uri.HostNameType == UriHostNameType.IPv6)
			{
				foreach (IPAddress ipaddress in Dns.GetHostAddresses(Dns.GetHostName()))
				{
					if (Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(text, ipaddress.ToString()))
					{
						return true;
					}
				}
			}
			if (tryDnsLookup)
			{
				try
				{
					if (Dns.GetHostEntry(address).HostName.Equals(Dns.GetHostEntry(Environment.MachineName).HostName, StringComparison.Ordinal))
					{
						return true;
					}
				}
				catch
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x060066EC RID: 26348 RVA: 0x00307B68 File Offset: 0x00305D68
		internal void RequireLocal()
		{
			if (this != SPServer.Local)
			{
				throw new SPException(SPResource.GetString("MustBeLocalServer", new object[0]));
			}
		}

		// Token: 0x060066ED RID: 26349 RVA: 0x00307B90 File Offset: 0x00305D90
		internal void SetServerRoleInternal(SPServerRole serverRole)
		{
			if (this.m_ServerRole != SPServerRole.Invalid && serverRole == SPServerRole.Invalid)
			{
				throw new ArgumentException("ServerRole cannot be Invalid", "serverRole");
			}
			if (this.m_ServerRole != serverRole)
			{
				this.RoleDetails["Role"] = Convert.ToString(serverRole);
				this.m_ServerRole = serverRole;
			}
		}

		// Token: 0x060066EE RID: 26350 RVA: 0x00307BE4 File Offset: 0x00305DE4
		public static bool OtherVersionsAreInstalled()
		{
			using (RegistryKey localMachine = Registry.LocalMachine)
			{
				using (RegistryKey registryKey = localMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions"))
				{
					foreach (string text in registryKey.GetSubKeyNames())
					{
						int num = text.IndexOf('.');
						int num2;
						if (num != -1 && int.TryParse(text.Substring(0, num), out num2) && num2 != 16)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060066EF RID: 26351 RVA: 0x00307C88 File Offset: 0x00305E88
		private static void DeleteLocalSecurityGroups(bool otherVersionsAreInstalled)
		{
			try
			{
				ULS.SendTraceTag(929445942U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Cleaning up worker process groups.");
				if (!otherVersionsAreInstalled)
				{
					SPNetApi32.NetLocalGroupDelete(SPServer.AdminProcessGroup.Value);
					SPNetApi32.NetLocalGroupDelete(SPServer.UserProcessGroup.Value);
				}
				SPNetApi32.NetLocalGroupDelete(SPServer.FarmAdminGroup.Value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929445943U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered when cleaning up worker process groups: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060066F0 RID: 26352 RVA: 0x00307D18 File Offset: 0x00305F18
		internal static void AddMemberToLocalWorkerProcessGroup(string userName)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPNetApi32.NetLocalGroupAddMember(SPConstants.WorkerProcessGroupName, userName);
				SPNetApi32.NetLocalGroupAddMember(SPNetApi32.IisWorkerProcessGroupName, userName);
				return;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoUpdateGroupMembers(new List<string> { userName }.ToArray(), null, 0);
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060066F1 RID: 26353 RVA: 0x00307D90 File Offset: 0x00305F90
		public static void EnsureWebServiceApplicationPoolAcountIsMemberOfLocalWorkerProcessGroup(SPIisWebServiceApplicationPool appPool)
		{
			SPServer.AddMemberToLocalWorkerProcessGroup(appPool.ProcessAccount.LookupName());
		}

		// Token: 0x060066F2 RID: 26354 RVA: 0x00307DA4 File Offset: 0x00305FA4
		internal static void AddMemberToLocalAdministrationWorkerProcessGroup(string userName)
		{
			ULS.SendTraceTag(913584178U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Adding {0} to the local {1} group.", new object[]
			{
				userName,
				SPConstants.AdminWorkerProcessGroupName
			}) });
			SPNetApi32.NetLocalGroupAddMember(SPConstants.AdminWorkerProcessGroupName, userName);
		}

		// Token: 0x060066F3 RID: 26355 RVA: 0x00307E00 File Offset: 0x00306000
		internal static void RemoveMemberFromLocalWorkerProcessGroup(string userName)
		{
			SPServer.RemoveMemberFromLocalAdministrationWorkerProcessGroup(userName);
			SPNetApi32.NetLocalGroupDelMember(SPConstants.WorkerProcessGroupName, userName);
		}

		// Token: 0x060066F4 RID: 26356 RVA: 0x00307E13 File Offset: 0x00306013
		internal static void RemoveMemberFromLocalAdministrationWorkerProcessGroup(string userName)
		{
			SPNetApi32.NetLocalGroupDelMember(SPConstants.AdminWorkerProcessGroupName, userName);
		}

		// Token: 0x060066F5 RID: 26357 RVA: 0x00307E20 File Offset: 0x00306020
		internal static void SetMemberInLocalFarmAdministrationGroup(string userName)
		{
			SPNetApi32.NetLocalGroupSetMember(SPConstants.FarmAdminGroupName, userName);
		}

		// Token: 0x060066F6 RID: 26358 RVA: 0x00307E30 File Offset: 0x00306030
		internal static void ValidateAddress(string address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			UriHostNameType uriHostNameType = Uri.CheckHostName(address);
			if (uriHostNameType == UriHostNameType.Unknown)
			{
				throw new ArgumentException(SPResource.GetString("InvalidServerAddress", new object[] { address }));
			}
			Uri uri;
			if (uriHostNameType == UriHostNameType.IPv6 && address.Length > 0 && address[0] != '[' && address[address.Length - 1] != ']')
			{
				uri = new Uri("http://[" + address + "]");
			}
			else
			{
				uri = new Uri("http://" + address);
			}
			if (uri.IsLoopback)
			{
				throw new ArgumentException(SPResource.GetString("InvalidServerAddress", new object[] { address }));
			}
		}

		// Token: 0x060066F7 RID: 26359 RVA: 0x00307EE8 File Offset: 0x003060E8
		internal static int GetIdFromGuid(Guid guid)
		{
			byte[] array = guid.ToByteArray();
			return (Convert.ToInt32((int)(array[13] & 15)) << 16) + (Convert.ToInt32(array[14]) << 8) + Convert.ToInt32(array[15]);
		}

		// Token: 0x060066F8 RID: 26360 RVA: 0x00307F24 File Offset: 0x00306124
		internal static bool IsValidAbsolutePath(string path)
		{
			bool flag;
			try
			{
				flag = Path.IsPathRooted(path);
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060066F9 RID: 26361 RVA: 0x00307F50 File Offset: 0x00306150
		private static void CleanRegistryValue()
		{
			try
			{
				ULS.SendTraceTag(929445944U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Cleaning up registry values.");
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName, true))
				{
					registryKey.DeleteValue(SPConstants.ServerIdValueName, false);
					registryKey.DeleteValue(SPConstants.AdminServerLocationName, false);
					registryKey.DeleteValue(SPConstants.VersionName, false);
					registryKey.DeleteSubKey(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_Secure.Substring(1), false);
				}
				using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer + "\\WSS", true))
				{
					registryKey2.DeleteValue(SPConstants.CentralAdministrationURLValueName, false);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929445945U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered when cleaning up registry values: {0}", new object[] { ex.ToString() });
			}
			finally
			{
				SPServer.s_RegistryServerId = Guid.Empty;
			}
		}

		// Token: 0x060066FA RID: 26362 RVA: 0x00308068 File Offset: 0x00306268
		private static void CleanupFileSystem(bool cleanupCrossVersionSharedFiles)
		{
			ULS.SendTraceTag(7611035U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cleaning up SPServer file system.");
			if (cleanupCrossVersionSharedFiles)
			{
				try
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Microsoft\\SharePoint\\");
					SPServer.DeleteFileOrDirectory(directoryInfo);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946824804U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the configuration cache: {0}", new object[] { ex.ToString() });
				}
			}
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				try
				{
					if (cleanupCrossVersionSharedFiles)
					{
						DirectoryInfo directoryInfo2 = new DirectoryInfo(SPAdministrationServiceUtilities.LocalSettingsPath);
						SPServer.DeleteFileOrDirectory(directoryInfo2);
					}
					FileInfo fileInfo = new FileInfo(SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH) + "\\" + SPWebApplication.WEB_CONFIG_NAME);
					SPServer.DeleteFileOrDirectory(fileInfo);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(929445985U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the filesystem: {0}", new object[] { ex2.ToString() });
				}
				try
				{
					FileInfo fileInfo2 = new FileInfo(SPAdministrationServiceUtilities.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH) + "\\" + SPWebApplication.WEB_CONFIG_NAME);
					SPServer.DeleteFileOrDirectory(fileInfo2);
					goto IL_0147;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(946824805U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the filesystem: {0}", new object[] { ex3.ToString() });
					goto IL_0147;
				}
			}
			ULS.SendTraceTag(7611036U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping removal of local settings path and web.config files since IISBlast is enabled.");
			try
			{
				IL_0147:
				FileInfo fileInfo3 = new FileInfo(SPAdministrationServiceUtilities.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH) + "\\" + SPWebApplication.WEB_CONFIG_NAME);
				SPServer.DeleteFileOrDirectory(fileInfo3);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(7611037U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while attempting to cleanup the filesystem: {0}", new object[] { ex4.ToString() });
			}
		}

		// Token: 0x17001D4F RID: 7503
		// (get) Token: 0x060066FB RID: 26363 RVA: 0x00308248 File Offset: 0x00306448
		public bool? CompliantWithMinRole
		{
			get
			{
				return SPServerRoleManager.IsServerCompliantWithRole(this);
			}
		}

		// Token: 0x060066FC RID: 26364 RVA: 0x00308250 File Offset: 0x00306450
		private static void SetThreadPoolSettings()
		{
			try
			{
				Configuration configuration = WebConfigurationManager.OpenMachineConfiguration();
				ProcessModelSection processModelSection = configuration.GetSection("system.web/processModel") as ProcessModelSection;
				if (processModelSection != null)
				{
					processModelSection.AutoConfig = false;
					processModelSection.MinIOThreads = 50;
					processModelSection.MinWorkerThreads = 50;
					processModelSection.MaxIOThreads = 100;
					processModelSection.MaxWorkerThreads = 100;
					configuration.Save();
				}
				else
				{
					ULS.SendTraceTag(4740120U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error while setting thread pool settings: couldn't find ProcessModel section of machine.config");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4740121U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error while setting thread pool settings: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x060066FD RID: 26365 RVA: 0x00308308 File Offset: 0x00306508
		private void ValidateServerRole(SPServerRole proposedServerRole)
		{
			if (this.m_ServerRole == SPServerRole.Invalid && proposedServerRole != SPServerRole.Invalid)
			{
				ULS.SendTraceTag(8701662U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change server role from Invalid to others.");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleFromInvalid", new object[0]));
			}
			if (this.m_ServerRole == SPServerRole.SingleServer && proposedServerRole != SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(8701663U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change server role from SingleServer to others.");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleFromSingleServer", new object[0]));
			}
			if (proposedServerRole == SPServerRole.Invalid)
			{
				ULS.SendTraceTag(8701664U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change any server role to Invalid");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleToInvalid", new object[0]));
			}
			if (proposedServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(8701665U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change any server role to SingleServer");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleToSingleServer", new object[0]));
			}
			if (proposedServerRole == SPServerRole.SingleServerFarm)
			{
				int num = base.Farm.Servers.Count<SPServer>((SPServer s) => s.Role != SPServerRole.Invalid);
				if (num > 1)
				{
					ULS.SendTraceTag(8701666U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "It is not allowed to change server role to SingleServerFarm because there is more than one SharePoint servers in the farm.");
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotAllowToChangeServerRoleToSingleServerFarm", new object[0]));
				}
			}
		}

		// Token: 0x060066FE RID: 26366 RVA: 0x0030845F File Offset: 0x0030665F
		internal static int GetDelay(int attempt)
		{
			return SPProvisioningAssistant.GetDelay(attempt);
		}

		// Token: 0x060066FF RID: 26367 RVA: 0x00308468 File Offset: 0x00306668
		internal static FileStream OpenFile(FileInfo fi, bool forWriting)
		{
			FileStream fileStream = null;
			int num = 0;
			for (;;)
			{
				try
				{
					if (forWriting)
					{
						fileStream = fi.OpenWrite();
					}
					else
					{
						try
						{
							fi.Refresh();
							if (!fi.Exists)
							{
								return null;
							}
							using (SecurityContext.RevertToSelf())
							{
								fileStream = fi.Open(FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete);
							}
						}
						catch (Exception)
						{
							throw;
						}
					}
					break;
				}
				catch (DirectoryNotFoundException)
				{
					throw;
				}
				catch (IOException)
				{
					if (num > SPConstants.MaxFileAccessAttempts)
					{
						throw;
					}
					Thread.Sleep(SPServer.GetDelay(num));
				}
				num++;
			}
			return fileStream;
		}

		// Token: 0x06006700 RID: 26368 RVA: 0x00308514 File Offset: 0x00306714
		internal static void DeleteFileOrDirectory(FileSystemInfo fi)
		{
			SPProvisioningAssistant.DeleteFileOrDirectory(fi);
		}

		// Token: 0x06006701 RID: 26369 RVA: 0x0030851C File Offset: 0x0030671C
		internal static void EmptyFileOrDirectory(FileSystemInfo fi)
		{
			SPProvisioningAssistant.EmptyFileOrDirectory(fi);
		}

		// Token: 0x06006702 RID: 26370 RVA: 0x00308524 File Offset: 0x00306724
		internal static void MoveFileOrDirectory(FileSystemInfo fi, string newPath)
		{
			SPProvisioningAssistant.MoveFileOrDirectory(fi, newPath, false);
		}

		// Token: 0x06006703 RID: 26371 RVA: 0x0030852E File Offset: 0x0030672E
		internal static void ReplaceFile(FileInfo fi, string newPath)
		{
			SPServer.ReplaceFile(fi, newPath, newPath + ".bak", true);
		}

		// Token: 0x06006704 RID: 26372 RVA: 0x00308543 File Offset: 0x00306743
		internal static void ReplaceFile(FileInfo fi, string newPath, string newPathBackup, bool ignoreMetadataErrors)
		{
			SPProvisioningAssistant.ReplaceFile(fi, newPath, newPathBackup, ignoreMetadataErrors);
		}

		// Token: 0x06006705 RID: 26373 RVA: 0x0030854E File Offset: 0x0030674E
		internal static void CopyFile(FileInfo fi, string newPath, bool overwrite)
		{
			SPProvisioningAssistant.CopyFile(fi, newPath, overwrite);
		}

		// Token: 0x06006706 RID: 26374 RVA: 0x00308558 File Offset: 0x00306758
		internal static void CopyDirectory(DirectoryInfo di, string newPath, SPAclGroupAccessLevel accessLevel, bool recursive, SPProvisioningAssistant.OverwriteSetting over)
		{
			SPProvisioningAssistant.CopyDirectory(di, newPath, accessLevel, recursive, over);
		}

		// Token: 0x06006707 RID: 26375 RVA: 0x00308565 File Offset: 0x00306765
		internal static void ResetAcl(FileSystemInfo fi, SPAclGroupAccessLevel accessLevel, bool append)
		{
			SPProvisioningAssistant.ResetAcl(fi, accessLevel, append);
		}

		// Token: 0x06006708 RID: 26376 RVA: 0x0030856F File Offset: 0x0030676F
		internal static DirectoryInfo CreateApplicationDirectory(string path)
		{
			return SPServer.CreateDirectory(path, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		}

		// Token: 0x06006709 RID: 26377 RVA: 0x00308578 File Offset: 0x00306778
		internal static DirectoryInfo CreateDirectory(string path, SPAclGroupAccessLevel userGroupAccessLevel)
		{
			ULS.SendTraceTag(913584179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPServer.CreateDirectory({0})", new object[] { path }) });
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				ULS.SendTraceTag(2020369519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The current user is a machine administrator.  Creating the directory in-proc.");
				return SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(path), userGroupAccessLevel);
			}
			ULS.SendTraceTag(2020369520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The current user is not machine administrator.  Creating the directory in the admin service.");
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoDirectoryCreate(path, false, (int)userGroupAccessLevel))
				{
					throw new IOException();
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			ULS.SendTraceTag(2020369521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Directory creation succeeded.");
			return new DirectoryInfo(path);
		}

		// Token: 0x0600670A RID: 26378 RVA: 0x00308660 File Offset: 0x00306860
		internal static void GivePermissions(DirectoryInfo di, WellKnownSidType sid, FileSystemRights rights)
		{
			SPServer.GivePermissions(di, new SecurityIdentifier(sid, null), rights, false);
		}

		// Token: 0x0600670B RID: 26379 RVA: 0x00308674 File Offset: 0x00306874
		internal static void GivePermissions(DirectoryInfo di, SecurityIdentifier si, FileSystemRights rights, bool blockParent = false)
		{
			DirectorySecurity directorySecurity = di.GetAccessControl();
			FileSystemAccessRule fileSystemAccessRule = new FileSystemAccessRule(si, rights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
			}
			directorySecurity.AddAccessRule(fileSystemAccessRule);
			if (blockParent)
			{
				directorySecurity.SetAccessRuleProtection(true, false);
			}
			di.SetAccessControl(directorySecurity);
		}

		// Token: 0x0600670C RID: 26380 RVA: 0x003086BB File Offset: 0x003068BB
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public static DirectoryInfo CreateSecureDirectory(string path)
		{
			return SPServer.CreateDirectory(path, SPAclGroupAccessLevel.None);
		}

		// Token: 0x0600670D RID: 26381 RVA: 0x003086C4 File Offset: 0x003068C4
		public static void CreateFileShare(string name, string description, string path)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPServer.CreateDirectory(path, SPAclGroupAccessLevel.None);
				SPNetApi32.CreateFileShare(name, description, path);
				return;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoCreateFileShare(name, description, path))
				{
					throw new IOException();
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x0600670E RID: 26382 RVA: 0x0030872C File Offset: 0x0030692C
		public static void DeleteFileShare(string name)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPNetApi32.DeleteFileShare(name);
				return;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoDeleteFileShare(name))
				{
					throw new IOException();
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x04003D52 RID: 15698
		private const string c_strVssAccessControlPath = "SYSTEM\\CurrentControlSet\\Services\\VSS\\VssAccessControl";

		// Token: 0x04003D53 RID: 15699
		private static Guid s_RegistryServerId;

		// Token: 0x04003D54 RID: 15700
		private static int? s_RegistryEncodedServerId;

		// Token: 0x04003D55 RID: 15701
		private static string s_DomainName;

		// Token: 0x04003D56 RID: 15702
		private int m_PartitionBucketId;

		// Token: 0x04003D57 RID: 15703
		[Persisted]
		private SPServerRole m_ServerRole;

		// Token: 0x04003D58 RID: 15704
		[Persisted]
		private bool m_autoUpdateEnabled;

		// Token: 0x04003D59 RID: 15705
		[Persisted]
		private int m_EncodedServerId = int.MaxValue;

		// Token: 0x04003D5A RID: 15706
		[Persisted]
		private uint m_CacheHostApproachingThrottlingThresholdPercentage = 85U;

		// Token: 0x04003D5B RID: 15707
		[Persisted]
		private bool m_IsSqlAzureSet;

		// Token: 0x04003D5C RID: 15708
		[Persisted]
		private bool m_IsSqlAzure;

		// Token: 0x04003D5D RID: 15709
		private Lazy<Dictionary<string, string>> m_RoleDetails = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());
	}
}
