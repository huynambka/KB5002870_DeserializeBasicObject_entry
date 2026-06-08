using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000908 RID: 2312
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPIisApplicationPool : SPMetabaseObject
	{
		// Token: 0x17001AE4 RID: 6884
		// (get) Token: 0x06005FF1 RID: 24561 RVA: 0x002D901C File Offset: 0x002D721C
		public override bool Exists
		{
			get
			{
				bool flag;
				using (ServerManager serverManager = new ServerManager())
				{
					flag = this.m_ApplicationPool != null && serverManager.ApplicationPools[this.m_ApplicationPool.Name] != null;
				}
				return flag;
			}
		}

		// Token: 0x17001AE5 RID: 6885
		// (get) Token: 0x06005FF2 RID: 24562 RVA: 0x002D9074 File Offset: 0x002D7274
		public override string Name
		{
			get
			{
				return this.m_ApplicationPool.Name;
			}
		}

		// Token: 0x17001AE6 RID: 6886
		// (get) Token: 0x06005FF3 RID: 24563 RVA: 0x002D9081 File Offset: 0x002D7281
		// (set) Token: 0x06005FF4 RID: 24564 RVA: 0x002D908E File Offset: 0x002D728E
		public PipelineMode ManagedPipelineMode
		{
			get
			{
				return (PipelineMode)this.m_ApplicationPool.ManagedPipelineMode;
			}
			set
			{
				this.m_ApplicationPool.SetAttributeValue("ManagedPipelineMode", (int)value);
			}
		}

		// Token: 0x17001AE7 RID: 6887
		// (get) Token: 0x06005FF5 RID: 24565 RVA: 0x002D90A6 File Offset: 0x002D72A6
		// (set) Token: 0x06005FF6 RID: 24566 RVA: 0x002D90B8 File Offset: 0x002D72B8
		public bool PingingEnabled
		{
			get
			{
				return this.m_ApplicationPool.ProcessModel.PingingEnabled;
			}
			set
			{
				this.m_ApplicationPool.ProcessModel.PingingEnabled = value;
			}
		}

		// Token: 0x17001AE8 RID: 6888
		// (get) Token: 0x06005FF7 RID: 24567 RVA: 0x002D90CB File Offset: 0x002D72CB
		// (set) Token: 0x06005FF8 RID: 24568 RVA: 0x002D90E3 File Offset: 0x002D72E3
		public int PeriodicRestartMemory
		{
			get
			{
				return (int)this.m_ApplicationPool.Recycling.PeriodicRestart.Memory;
			}
			set
			{
				this.m_ApplicationPool.Recycling.PeriodicRestart.Memory = (long)value;
			}
		}

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x06005FF9 RID: 24569 RVA: 0x002D90FC File Offset: 0x002D72FC
		// (set) Token: 0x06005FFA RID: 24570 RVA: 0x002D9114 File Offset: 0x002D7314
		public int PeriodicRestartPrivateMemory
		{
			get
			{
				return (int)this.m_ApplicationPool.Recycling.PeriodicRestart.PrivateMemory;
			}
			set
			{
				this.m_ApplicationPool.Recycling.PeriodicRestart.PrivateMemory = (long)value;
			}
		}

		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x06005FFB RID: 24571 RVA: 0x002D912D File Offset: 0x002D732D
		// (set) Token: 0x06005FFC RID: 24572 RVA: 0x002D9140 File Offset: 0x002D7340
		public int RapidFailProtectionMaxCrashes
		{
			get
			{
				return (int)this.m_ApplicationPool.Failure.RapidFailProtectionMaxCrashes;
			}
			set
			{
				this.m_ApplicationPool.Failure.RapidFailProtectionMaxCrashes = (long)value;
			}
		}

		// Token: 0x17001AEB RID: 6891
		// (get) Token: 0x06005FFD RID: 24573 RVA: 0x002D9154 File Offset: 0x002D7354
		protected override string SchemaClassName
		{
			get
			{
				return SPConstants.IisApplicationPoolSchemaClassName;
			}
		}

		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x06005FFE RID: 24574 RVA: 0x002D915B File Offset: 0x002D735B
		// (set) Token: 0x06005FFF RID: 24575 RVA: 0x002D9170 File Offset: 0x002D7370
		public IdentityType CurrentIdentityType
		{
			get
			{
				return (IdentityType)this.m_ApplicationPool.ProcessModel.IdentityType;
			}
			set
			{
				if (value == IdentityType.LocalSystem)
				{
					throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount", new object[0]));
				}
				this.m_ApplicationPool.ProcessModel.IdentityType = (ProcessModelIdentityType)value;
			}
		}

		// Token: 0x17001AED RID: 6893
		// (get) Token: 0x06006000 RID: 24576 RVA: 0x002D91AC File Offset: 0x002D73AC
		public SPIisApplicationPool.SPIisApplicationPoolState State
		{
			get
			{
				switch (this.m_ApplicationPool.State)
				{
				case ObjectState.Starting:
					return SPIisApplicationPool.SPIisApplicationPoolState.Starting;
				case ObjectState.Started:
					return SPIisApplicationPool.SPIisApplicationPoolState.Started;
				case ObjectState.Stopping:
					return SPIisApplicationPool.SPIisApplicationPoolState.Stopping;
				case ObjectState.Stopped:
					return SPIisApplicationPool.SPIisApplicationPoolState.Stopped;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// Token: 0x17001AEE RID: 6894
		// (get) Token: 0x06006001 RID: 24577 RVA: 0x002D91EA File Offset: 0x002D73EA
		// (set) Token: 0x06006002 RID: 24578 RVA: 0x002D91FC File Offset: 0x002D73FC
		public string Username
		{
			get
			{
				return this.m_ApplicationPool.ProcessModel.UserName;
			}
			set
			{
				this.m_ApplicationPool.ProcessModel.UserName = value;
			}
		}

		// Token: 0x17001AEF RID: 6895
		// (get) Token: 0x06006003 RID: 24579 RVA: 0x002D920F File Offset: 0x002D740F
		// (set) Token: 0x06006004 RID: 24580 RVA: 0x002D9226 File Offset: 0x002D7426
		public SecureString Password
		{
			get
			{
				return SPSecureString.FromString(this.m_ApplicationPool.ProcessModel.Password);
			}
			set
			{
				this.m_ApplicationPool.ProcessModel.Password = SPSecureString.ToString(value);
			}
		}

		// Token: 0x17001AF0 RID: 6896
		// (set) Token: 0x06006005 RID: 24581 RVA: 0x002D923E File Offset: 0x002D743E
		public TimeSpan IdleTimeout
		{
			set
			{
				this.m_ApplicationPool.ProcessModel.IdleTimeout = value;
			}
		}

		// Token: 0x17001AF1 RID: 6897
		// (get) Token: 0x06006006 RID: 24582 RVA: 0x002D9251 File Offset: 0x002D7451
		// (set) Token: 0x06006007 RID: 24583 RVA: 0x002D926A File Offset: 0x002D746A
		public bool LogEventOnRecycle
		{
			get
			{
				return this.m_ApplicationPool.Recycling.LogEventOnRecycle == (RecyclingLogEventOnRecycle.Time | RecyclingLogEventOnRecycle.Requests | RecyclingLogEventOnRecycle.Schedule | RecyclingLogEventOnRecycle.Memory | RecyclingLogEventOnRecycle.IsapiUnhealthy | RecyclingLogEventOnRecycle.OnDemand | RecyclingLogEventOnRecycle.ConfigChange | RecyclingLogEventOnRecycle.PrivateMemory);
			}
			set
			{
				if (value)
				{
					this.m_ApplicationPool.Recycling.SetAttributeValue("LogEventOnRecycle", 255);
					return;
				}
				this.m_ApplicationPool.Recycling.SetAttributeValue("LogEventOnRecycle", 0);
			}
		}

		// Token: 0x17001AF2 RID: 6898
		// (get) Token: 0x06006008 RID: 24584 RVA: 0x002D92AC File Offset: 0x002D74AC
		// (set) Token: 0x06006009 RID: 24585 RVA: 0x002D92D7 File Offset: 0x002D74D7
		public uint PeriodicRestartTime
		{
			get
			{
				return (uint)this.m_ApplicationPool.Recycling.PeriodicRestart.Time.TotalMinutes;
			}
			set
			{
				this.m_ApplicationPool.Recycling.PeriodicRestart.Time = TimeSpan.FromMinutes(value);
			}
		}

		// Token: 0x17001AF3 RID: 6899
		// (get) Token: 0x0600600A RID: 24586 RVA: 0x002D92F8 File Offset: 0x002D74F8
		// (set) Token: 0x0600600B RID: 24587 RVA: 0x002D9344 File Offset: 0x002D7544
		public string PeriodicRestartSchedule
		{
			get
			{
				string text = null;
				ScheduleCollection schedule = this.m_ApplicationPool.Recycling.PeriodicRestart.Schedule;
				if (schedule.Count > 0)
				{
					text = schedule[0].Time.ToString("hh\\:mm");
				}
				return text;
			}
			set
			{
				ConfigurationElement childElement = this.m_ApplicationPool.GetChildElement("recycling");
				ConfigurationElement childElement2 = childElement.GetChildElement("periodicRestart");
				ConfigurationElementCollection collection = childElement2.GetCollection("schedule");
				collection.Clear();
				ConfigurationElement configurationElement = collection.CreateElement("add");
				configurationElement["value"] = TimeSpan.Parse(value);
				collection.Add(configurationElement);
			}
		}

		// Token: 0x17001AF4 RID: 6900
		// (get) Token: 0x0600600C RID: 24588 RVA: 0x002D93AC File Offset: 0x002D75AC
		// (set) Token: 0x0600600D RID: 24589 RVA: 0x002D93C8 File Offset: 0x002D75C8
		public string ManagedRuntimeVersion
		{
			get
			{
				return this.m_ApplicationPool.ManagedRuntimeVersion;
			}
			set
			{
				this.m_ApplicationPool.ManagedRuntimeVersion = value;
			}
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x002D93D8 File Offset: 0x002D75D8
		public SPIisApplicationPool(string name)
			: base(new SPIisService().ApplicationPools, name)
		{
			SPUtilityInternal.ValidateString(name, SPIisApplicationPool.s_IllegalApplicationPoolNameCharacters);
			if (base.CurrentServerManager.ApplicationPools[name] != null)
			{
				this.m_ApplicationPool = base.CurrentServerManager.ApplicationPools[name];
				return;
			}
			this.m_ApplicationPool = base.CurrentServerManager.ApplicationPools.Add(name);
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x002D9444 File Offset: 0x002D7644
		public override void Provision()
		{
			base.Provision();
			string name = this.m_ApplicationPool.Name;
			this.m_ApplicationPool = base.CurrentServerManager.ApplicationPools[name];
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x002D947C File Offset: 0x002D767C
		public void Unprovision()
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the ApplicationPool, {0}", new object[] { this.m_ApplicationPool.Name });
			try
			{
				base.CurrentServerManager.ApplicationPools.Remove(this.m_ApplicationPool);
				base.CurrentServerManager.CommitChanges();
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the ApplicationPool {0}", new object[] { this.m_ApplicationPool.Name });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the ApplicationPool {0}: {1}", new object[]
				{
					this.m_ApplicationPool.Name,
					ex.ToString()
				});
			}
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x002D9540 File Offset: 0x002D7740
		public static bool Recycle(string applicationPoolName)
		{
			bool flag;
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolName))
			{
				flag = spiisApplicationPool.Recycle();
			}
			return flag;
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x002D9578 File Offset: 0x002D7778
		public static bool Stop(string applicationPoolName)
		{
			bool flag;
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolName))
			{
				flag = spiisApplicationPool.Stop(0);
			}
			return flag;
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x002D95B4 File Offset: 0x002D77B4
		public static bool Start(string applicationPoolName, int waitTimeOut = 0)
		{
			bool flag;
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolName))
			{
				flag = spiisApplicationPool.Start(waitTimeOut);
			}
			return flag;
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x002D95F0 File Offset: 0x002D77F0
		public bool Recycle()
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Recycling ApplicationPool {0}.", new object[] { this.m_ApplicationPool.Name });
			bool flag = false;
			try
			{
				this.m_ApplicationPool.Recycle();
				flag = true;
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully recycled ApplicationPool {0}.", new object[] { this.m_ApplicationPool.Name });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to recycle ApplicationPool {0}: {1}", new object[]
				{
					this.m_ApplicationPool.Name,
					ex.ToString()
				});
			}
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisApplicationPool.Recycle()");
			return flag;
		}

		// Token: 0x06006015 RID: 24597 RVA: 0x002D96BC File Offset: 0x002D78BC
		public bool Stop(int waitTimeOut = 0)
		{
			return this.SynchronousStop(waitTimeOut);
		}

		// Token: 0x06006016 RID: 24598 RVA: 0x002D96C8 File Offset: 0x002D78C8
		internal bool SynchronousStop(int waitTimeOut)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping ApplicationPool {0}.", new object[] { this.m_ApplicationPool.Name });
			bool flag = false;
			try
			{
				this.m_ApplicationPool.Stop();
				flag = true;
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully stopped ApplicationPool {0}.", new object[] { this.m_ApplicationPool.Name });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to stop ApplicationPool {0}: {1}", new object[]
				{
					this.m_ApplicationPool.Name,
					ex.ToString()
				});
			}
			bool flag2 = this.SynchronousWait(waitTimeOut, SPIisApplicationPool.SPIisApplicationPoolState.Stopped);
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisApplicationPool.SynchronousStop()");
			return flag && flag2;
		}

		// Token: 0x06006017 RID: 24599 RVA: 0x002D97A4 File Offset: 0x002D79A4
		private bool SynchronousWait(int waitTimeOut, SPIisApplicationPool.SPIisApplicationPoolState targetState)
		{
			if (waitTimeOut == 0)
			{
				return true;
			}
			DateTime dateTime = DateTime.Now.AddMilliseconds((double)waitTimeOut);
			while (DateTime.Now < dateTime)
			{
				if (targetState == this.State)
				{
					return true;
				}
				Thread.Sleep(10000);
			}
			return targetState == this.State;
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x002D97F3 File Offset: 0x002D79F3
		public bool Start(int waitTimeOut = 0)
		{
			return this.SynchronousStart(waitTimeOut);
		}

		// Token: 0x06006019 RID: 24601 RVA: 0x002D97FC File Offset: 0x002D79FC
		internal bool SynchronousStart(int waitTimeOut)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Starting ApplicationPool {0}.", new object[] { this.m_ApplicationPool.Name });
			bool flag = false;
			try
			{
				this.m_ApplicationPool.Start();
				flag = true;
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully started ApplicationPool {0}.", new object[] { this.m_ApplicationPool.Name });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to start ApplicationPool {0}: {1}", new object[]
				{
					this.m_ApplicationPool.Name,
					ex.ToString()
				});
			}
			bool flag2 = this.SynchronousWait(waitTimeOut, SPIisApplicationPool.SPIisApplicationPoolState.Started);
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisApplicationPool.SynchronousStart()");
			return flag && flag2;
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x002D98D8 File Offset: 0x002D7AD8
		private static bool IsSharePointSite(string hardDrive, string ourLocation)
		{
			if (hardDrive.Contains(ourLocation))
			{
				return true;
			}
			FileInfo fileInfo = new FileInfo(hardDrive + "\\_vti_pvt\\service.cnf");
			if (!fileInfo.Exists)
			{
				return false;
			}
			string text = string.Format(CultureInfo.InvariantCulture, SPConstants.vtiMetadictFormat, new object[] { "16" }) + ".";
			using (StreamReader streamReader = fileInfo.OpenText())
			{
				string text2;
				while ((text2 = streamReader.ReadLine()) != null)
				{
					if (text2.Contains(text))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x002D9980 File Offset: 0x002D7B80
		internal static List<string> GetSharePointAppPools()
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath("");
			Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
			using (ServerManager serverManager = new ServerManager())
			{
				foreach (Site site in serverManager.Sites)
				{
					string name = site.Name;
					foreach (Application application in site.Applications)
					{
						bool flag = false;
						foreach (VirtualDirectory virtualDirectory in application.VirtualDirectories)
						{
							string physicalPath = virtualDirectory.PhysicalPath;
							if (SPIisApplicationPool.IsSharePointSite(physicalPath, rootSetupPath))
							{
								dictionary2[name] = true;
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
				foreach (Site site2 in serverManager.Sites)
				{
					if (dictionary2.ContainsKey(site2.Name))
					{
						foreach (Application application2 in site2.Applications)
						{
							string applicationPoolName = application2.ApplicationPoolName;
							if (!dictionary.ContainsKey(applicationPoolName))
							{
								dictionary[applicationPoolName] = true;
							}
						}
					}
				}
			}
			List<string> list = new List<string>();
			foreach (string text in dictionary.Keys)
			{
				list.Add(text);
			}
			return list;
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x002D9BF8 File Offset: 0x002D7DF8
		internal static bool IsRunningSideBySideASP(string appPool)
		{
			Version version = null;
			try
			{
				using (ServerManager serverManager = new ServerManager())
				{
					foreach (Site site in serverManager.Sites)
					{
						Application application = site.Applications[0];
						string applicationPoolName = application.ApplicationPoolName;
						if (SPUtilityInternal.StsCompareStrings(applicationPoolName, appPool))
						{
							ApplicationPool applicationPool = serverManager.ApplicationPools[applicationPoolName];
							Version version2 = new Version(applicationPool.ManagedRuntimeVersion);
							if (version == null)
							{
								version = version2;
							}
							else if (version != version2)
							{
								return true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendMappedEventTag(0U, ULSEvent.eventWSS_CannotFindAspClrVersion, new object[] { string.Format(CultureInfo.InvariantCulture, "Could not determine if application pool {0} uses an incompatible version of ASP. Ensure all sites associated with this application pool are using the same version. Additional information is below.\n\n{1}", new object[] { appPool, ex.Message }) });
			}
			return false;
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x002D9DC8 File Offset: 0x002D7FC8
		internal static void EnableLoadUserProfile(string appPoolName)
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				ApplicationPool applicationPool = manager.ApplicationPools[appPoolName];
				if (applicationPool != null)
				{
					if (!applicationPool.ProcessModel.LoadUserProfile)
					{
						ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting the application pool {0} to load user profile.", new object[] { appPoolName });
						applicationPool.ProcessModel.LoadUserProfile = true;
						return true;
					}
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The application pool {0} is already configured to load user profile.", new object[] { appPoolName });
				}
				else
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The application pool {0} could not be found. Cannot ensure the setting to load the user profile.", new object[] { appPoolName });
				}
				return false;
			});
		}

		// Token: 0x0400399C RID: 14748
		internal static char[] s_IllegalApplicationPoolNameCharacters = new char[]
		{
			'\\', '/', ':', '=', '"', '|', '<', '>', '*', '?',
			']', '[', '+', ';', ',', '@', '&'
		};

		// Token: 0x0400399D RID: 14749
		private ApplicationPool m_ApplicationPool;

		// Token: 0x02000909 RID: 2313
		public enum SPIisApplicationPoolState
		{
			// Token: 0x0400399F RID: 14751
			Starting = 1,
			// Token: 0x040039A0 RID: 14752
			Started,
			// Token: 0x040039A1 RID: 14753
			Stopping,
			// Token: 0x040039A2 RID: 14754
			Stopped
		}
	}
}
