using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.ServiceProcess;
using System.Threading;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ACC RID: 2764
	[Guid("3144ED38-69E9-46ec-B89F-3037F8FFD1A8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUpgradeJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x170021E3 RID: 8675
		// (get) Token: 0x060074EF RID: 29935 RVA: 0x0035E9C5 File Offset: 0x0035CBC5
		internal SPManager Manager
		{
			get
			{
				if (this.m_Manager == null)
				{
					this.m_Manager = SPManager.Instance;
				}
				return this.m_Manager;
			}
		}

		// Token: 0x170021E4 RID: 8676
		// (get) Token: 0x060074F0 RID: 29936 RVA: 0x0035E9E0 File Offset: 0x0035CBE0
		internal SPUpgradeSession Session
		{
			get
			{
				return this.m_Session;
			}
		}

		// Token: 0x170021E5 RID: 8677
		// (get) Token: 0x060074F1 RID: 29937 RVA: 0x0035E9E8 File Offset: 0x0035CBE8
		internal SPChronoMeter TotalChronoMeter
		{
			get
			{
				if (this.m_chronoMeterTotal == null)
				{
					this.m_chronoMeterTotal = new SPChronoMeter();
				}
				return this.m_chronoMeterTotal;
			}
		}

		// Token: 0x170021E6 RID: 8678
		// (get) Token: 0x060074F2 RID: 29938 RVA: 0x0035EA03 File Offset: 0x0035CC03
		internal SPChronoMeter RefreshChronoMeter
		{
			get
			{
				if (this.m_chronoMeterRefresh == null)
				{
					this.m_chronoMeterRefresh = new SPChronoMeter();
				}
				return this.m_chronoMeterRefresh;
			}
		}

		// Token: 0x170021E7 RID: 8679
		// (get) Token: 0x060074F3 RID: 29939 RVA: 0x0035EA1E File Offset: 0x0035CC1E
		public new SPRunningJobStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x170021E8 RID: 8680
		// (get) Token: 0x060074F4 RID: 29940 RVA: 0x0035EA26 File Offset: 0x0035CC26
		public bool IsRunning
		{
			get
			{
				return this.m_bIsRunning;
			}
		}

		// Token: 0x170021E9 RID: 8681
		// (get) Token: 0x060074F5 RID: 29941 RVA: 0x0035EA2E File Offset: 0x0035CC2E
		// (set) Token: 0x060074F6 RID: 29942 RVA: 0x0035EA36 File Offset: 0x0035CC36
		public Mode Mode
		{
			get
			{
				return this.m_mode;
			}
			set
			{
				this.m_mode = value;
			}
		}

		// Token: 0x170021EA RID: 8682
		// (get) Token: 0x060074F7 RID: 29943 RVA: 0x0035EA3F File Offset: 0x0035CC3F
		// (set) Token: 0x060074F8 RID: 29944 RVA: 0x0035EA47 File Offset: 0x0035CC47
		public bool SkipSiteUpgrade
		{
			get
			{
				return this.m_skipSiteUpgrade;
			}
			set
			{
				this.m_skipSiteUpgrade = value;
			}
		}

		// Token: 0x170021EB RID: 8683
		// (get) Token: 0x060074F9 RID: 29945 RVA: 0x0035EA50 File Offset: 0x0035CC50
		// (set) Token: 0x060074FA RID: 29946 RVA: 0x0035EA58 File Offset: 0x0035CC58
		[Obsolete("SPWssUpgradeJobDefinition will use Session.LogFilePath instead")]
		public string LogFilePath
		{
			get
			{
				return this.m_strLogFilePath;
			}
			set
			{
				this.m_strLogFilePath = value;
			}
		}

		// Token: 0x170021EC RID: 8684
		// (get) Token: 0x060074FB RID: 29947 RVA: 0x0035EA64 File Offset: 0x0035CC64
		public string ElapsedTime
		{
			get
			{
				DateTime dateTime = DateTime.FromBinary(this.m_dtStarted);
				return (DateTime.Now - dateTime).ToString();
			}
		}

		// Token: 0x170021ED RID: 8685
		// (get) Token: 0x060074FC RID: 29948 RVA: 0x0035EA96 File Offset: 0x0035CC96
		// (set) Token: 0x060074FD RID: 29949 RVA: 0x0035EA9E File Offset: 0x0035CC9E
		internal int ExecuteWaitInterval
		{
			get
			{
				return this.m_ExecuteWaitInterval;
			}
			set
			{
				this.m_ExecuteWaitInterval = value;
			}
		}

		// Token: 0x170021EE RID: 8686
		// (get) Token: 0x060074FE RID: 29950 RVA: 0x0035EAA7 File Offset: 0x0035CCA7
		public override string Description
		{
			get
			{
				return SPResource.GetString("UpgradeTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x170021EF RID: 8687
		// (get) Token: 0x060074FF RID: 29951 RVA: 0x0035EAB9 File Offset: 0x0035CCB9
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("UpgradeJobTitle", new object[0]);
			}
		}

		// Token: 0x06007500 RID: 29952 RVA: 0x0035EACB File Offset: 0x0035CCCB
		public SPUpgradeJobDefinition()
		{
		}

		// Token: 0x06007501 RID: 29953 RVA: 0x0035EADA File Offset: 0x0035CCDA
		[Obsolete("Use the simplified SPUpgradeJobDefinition constructor", false)]
		public SPUpgradeJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
			: this(name, service, server)
		{
		}

		// Token: 0x06007502 RID: 29954 RVA: 0x0035EAE5 File Offset: 0x0035CCE5
		public SPUpgradeJobDefinition(string name, SPService service, SPServer server)
			: base(name, service, server, SPJobLockType.None)
		{
		}

		// Token: 0x06007503 RID: 29955 RVA: 0x0035EAF8 File Offset: 0x0035CCF8
		internal static SPUpgradeJobDefinition Create()
		{
			return new SPUpgradeJobDefinition("job-upgrade", SPFarm.Local.TimerService, SPServer.Local);
		}

		// Token: 0x06007504 RID: 29956 RVA: 0x0035EB13 File Offset: 0x0035CD13
		internal void Initialize(SPUpgradeJobDefinition clone)
		{
			base.Initialize(clone);
			base.Id = Guid.NewGuid();
			base.InvalidateRowVersion();
			this.ResetStatus();
		}

		// Token: 0x06007505 RID: 29957 RVA: 0x0035EB33 File Offset: 0x0035CD33
		private void ResetStatus()
		{
			this.m_status = SPRunningJobStatus.Initialized;
			this.m_bIsRunning = false;
		}

		// Token: 0x170021F0 RID: 8688
		// (get) Token: 0x06007506 RID: 29958 RVA: 0x0035EB43 File Offset: 0x0035CD43
		// (set) Token: 0x06007507 RID: 29959 RVA: 0x0035EB4C File Offset: 0x0035CD4C
		public SPPersistedObject Object
		{
			get
			{
				return this.m_Object;
			}
			set
			{
				Mode mode = this.Mode;
				if (mode != Mode.InPlace)
				{
					throw new InvalidOperationException();
				}
				if (!(value is IUpgradable))
				{
					throw new InvalidOperationException();
				}
				this.m_Object = value;
			}
		}

		// Token: 0x170021F1 RID: 8689
		// (get) Token: 0x06007508 RID: 29960 RVA: 0x0035EB81 File Offset: 0x0035CD81
		// (set) Token: 0x06007509 RID: 29961 RVA: 0x0035EB89 File Offset: 0x0035CD89
		public Guid SessionId
		{
			get
			{
				return this.m_SessionId;
			}
			set
			{
				this.m_SessionId = value;
			}
		}

		// Token: 0x0600750A RID: 29962 RVA: 0x0035EB94 File Offset: 0x0035CD94
		public override void Execute(Guid targetInstanceId)
		{
			if (this.m_ExecuteWaitInterval > 0)
			{
				Thread.Sleep(this.m_ExecuteWaitInterval * 1000);
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			this.m_bIsRunning = true;
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (Thread.CurrentThread.CurrentCulture.DisplayName != SPGlobalAdmin.ServerCulture.DisplayName)
			{
				Thread.CurrentThread.CurrentCulture = SPGlobalAdmin.ServerCulture;
			}
			if (Thread.CurrentThread.CurrentUICulture.DisplayName != SPGlobalAdmin.ServerCulture.DisplayName)
			{
				Thread.CurrentThread.CurrentUICulture = SPGlobalAdmin.ServerCulture;
			}
			try
			{
				this.m_dtStarted = DateTime.Now.ToBinary();
				this.Update();
				this.TotalChronoMeter.Start();
				this.RefreshChronoMeter.Start();
				this.Manager.Mode = this.Mode;
				if (this.m_Session == null && this.m_SessionId != Guid.Empty)
				{
					this.m_Session = SPManager.ContinueSessionOnLocalThread(this.m_SessionId, false);
				}
				this.Session.ProgressUpdateEvent += this.ProgressUpdateEventHandlerMethod;
				flag2 = true;
				Mode mode = this.Mode;
				if (mode != Mode.InPlace)
				{
					throw new InvalidOperationException();
				}
				IUpgradable upgradable = this.Object as IUpgradable;
				if (upgradable != null)
				{
					this.Manager.SkipSiteUpgrade = this.SkipSiteUpgrade;
					this.Session.MainUpgradeStartsNow(true);
					this.Session.Upgrade(upgradable, true);
					SPServerProductInfo.UpdateProductInfoInDatabase(SPServer.Local.Id);
				}
				this.Manager.ClearUpgradeSetupTypeRegkey();
				try
				{
					this.Session.LogEnd();
				}
				catch
				{
					flag3 = true;
					throw;
				}
			}
			catch (Exception ex)
			{
				flag = true;
				this.Session.Log.ErrorTag(2467089U, flag3 ? ex.Message : SPResource.GetString("UpgradeTimerJobFailed", new object[] { ex }));
				ULS.SendTraceTag(1668904247U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade Timer job is exiting due to exception: {0}", new object[] { ex });
				if (this.Mode == Mode.InPlace)
				{
					this.Manager.SetUpgradeTimerJobFailed(true);
				}
				throw;
			}
			finally
			{
				if (flag2)
				{
					this.Session.ProgressUpdateEvent -= this.ProgressUpdateEventHandlerMethod;
				}
				this.m_bIsRunning = false;
				DateTime minValue = DateTime.MinValue;
				if (flag)
				{
					this.m_status = SPRunningJobStatus.Failed;
				}
				else
				{
					this.m_status = SPRunningJobStatus.Succeeded;
					DateTime utcNow = DateTime.UtcNow;
				}
				if (this.Session.ErrorCount > 0)
				{
					this.Manager.SetUpgradeTimerJobFailed(true);
				}
				this.Manager.RemoveUpgradeTimerJobRegKey(false);
				if (this.Session != null)
				{
					this.Session.FinishOnLocalThread();
				}
				this.Update();
				bool flag4 = 3 == SPAdvApi32.GetServiceStartupType(SPConstants.AdminServiceName);
				if (flag4 && SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
				{
					string text = "Turning off the administration service since upgrade " + ((this.m_status == SPRunningJobStatus.Succeeded) ? "is finished." : "has failed. Restart it before resuming upgrade.");
					ULS.SendTraceTag(959657575U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "{0}", new object[] { text });
					this.Manager.Log.InfoTag(2467090U, string.Format(CultureInfo.InvariantCulture, text, new object[0]));
					try
					{
						SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
						administrationOperation.DoStopWindowsService(SPConstants.AdminServiceName);
					}
					catch (RemotingException)
					{
					}
					using (ServiceController serviceController = new ServiceController(SPConstants.AdminServiceName))
					{
						try
						{
							serviceController.WaitForStatus(ServiceControllerStatus.Stopped, new TimeSpan(0, 0, 30));
						}
						catch (global::System.ServiceProcess.TimeoutException)
						{
						}
					}
					if (SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
					{
						string text2 = "Error shutting down the administration service after upgrade. Service must be shut down manually.";
						ULS.SendTraceTag(959657576U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "{0}", new object[] { text2 });
						this.Manager.Log.ErrorTag(2467091U, string.Format(CultureInfo.InvariantCulture, text2, new object[0]));
					}
				}
				Thread.CurrentThread.CurrentCulture = currentCulture;
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
		}

		// Token: 0x0600750B RID: 29963 RVA: 0x0035F038 File Offset: 0x0035D238
		internal void ProgressUpdateEventHandlerMethod(object sender, SPProgressUpdateEventArgs args)
		{
			this.Update();
			int num = (int)args.Percentage;
			if (num > 100)
			{
				ULS.SendTraceTag(2487506U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade timer job progress {0} > 100.", new object[] { num });
				num = 100;
			}
			else if (num < 0)
			{
				ULS.SendTraceTag(2487507U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade timer job progress {0} < 0.", new object[] { num });
				num = 0;
			}
			base.UpdateProgress(num);
			this.RefreshChronoMeter.Start();
		}

		// Token: 0x0400437E RID: 17278
		private const int MaxUpdateFrequency = 15;

		// Token: 0x0400437F RID: 17279
		private SPManager m_Manager;

		// Token: 0x04004380 RID: 17280
		private SPUpgradeSession m_Session;

		// Token: 0x04004381 RID: 17281
		private SPChronoMeter m_chronoMeterTotal;

		// Token: 0x04004382 RID: 17282
		private SPChronoMeter m_chronoMeterRefresh;

		// Token: 0x04004383 RID: 17283
		[Persisted]
		private SPRunningJobStatus m_status = SPRunningJobStatus.Initialized;

		// Token: 0x04004384 RID: 17284
		[Persisted]
		private bool m_bIsRunning;

		// Token: 0x04004385 RID: 17285
		[Persisted]
		private Mode m_mode;

		// Token: 0x04004386 RID: 17286
		[Persisted]
		private bool m_skipSiteUpgrade;

		// Token: 0x04004387 RID: 17287
		[Persisted]
		private SPPersistedObject m_Object;

		// Token: 0x04004388 RID: 17288
		[Persisted]
		private Guid m_SessionId;

		// Token: 0x04004389 RID: 17289
		[Persisted]
		private int m_ExecuteWaitInterval;

		// Token: 0x0400438A RID: 17290
		[Persisted]
		private long m_dtStarted;

		// Token: 0x0400438B RID: 17291
		private string m_strLogFilePath;
	}
}
