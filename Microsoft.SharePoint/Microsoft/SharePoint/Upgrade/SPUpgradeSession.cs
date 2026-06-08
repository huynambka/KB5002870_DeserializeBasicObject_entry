using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A9 RID: 12457
	[Guid("BBAF045F-9B04-42CB-BD2A-7CFDEA63E093")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUpgradeSession : SPPersistedObject
	{
		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x0601E27B RID: 123515 RVA: 0x00A6D354 File Offset: 0x00A6B554
		// (remove) Token: 0x0601E27C RID: 123516 RVA: 0x00A6D38C File Offset: 0x00A6B58C
		internal event EventHandler<EventArgs> StopEvent;

		// Token: 0x140000DA RID: 218
		// (add) Token: 0x0601E27D RID: 123517 RVA: 0x00A6D3C4 File Offset: 0x00A6B5C4
		// (remove) Token: 0x0601E27E RID: 123518 RVA: 0x00A6D3FC File Offset: 0x00A6B5FC
		internal event EventHandler<SPProgressUpdateEventArgs> ProgressUpdateEvent;

		// Token: 0x17009AFB RID: 39675
		// (get) Token: 0x0601E27F RID: 123519 RVA: 0x00A6D431 File Offset: 0x00A6B631
		// (set) Token: 0x0601E280 RID: 123520 RVA: 0x00A6D438 File Offset: 0x00A6B638
		internal static SPUpgradeSession ThreadLocalInstance
		{
			get
			{
				return SPThreadContext.GetWithoutCreating<SPUpgradeSession>();
			}
			set
			{
				SPThreadContext.Set<SPUpgradeSession>(value);
			}
		}

		// Token: 0x17009AFC RID: 39676
		// (get) Token: 0x0601E281 RID: 123521 RVA: 0x00A6D440 File Offset: 0x00A6B640
		internal string Server
		{
			get
			{
				return this.m_server;
			}
		}

		// Token: 0x17009AFD RID: 39677
		// (get) Token: 0x0601E282 RID: 123522 RVA: 0x00A6D448 File Offset: 0x00A6B648
		internal string ProcessName
		{
			get
			{
				return this.m_process;
			}
		}

		// Token: 0x17009AFE RID: 39678
		// (get) Token: 0x0601E283 RID: 123523 RVA: 0x00A6D450 File Offset: 0x00A6B650
		internal int ProcessId
		{
			get
			{
				return this.m_pid;
			}
		}

		// Token: 0x17009AFF RID: 39679
		// (get) Token: 0x0601E284 RID: 123524 RVA: 0x00A6D458 File Offset: 0x00A6B658
		internal int ThreadId
		{
			get
			{
				return this.m_tid;
			}
		}

		// Token: 0x17009B00 RID: 39680
		// (get) Token: 0x0601E285 RID: 123525 RVA: 0x00A6D460 File Offset: 0x00A6B660
		// (set) Token: 0x0601E286 RID: 123526 RVA: 0x00A6D468 File Offset: 0x00A6B668
		internal int TotalPercentage
		{
			get
			{
				return this.m_totalPercentage;
			}
			set
			{
				this.m_totalPercentage = value;
			}
		}

		// Token: 0x17009B01 RID: 39681
		// (get) Token: 0x0601E287 RID: 123527 RVA: 0x00A6D471 File Offset: 0x00A6B671
		// (set) Token: 0x0601E288 RID: 123528 RVA: 0x00A6D479 File Offset: 0x00A6B679
		internal double SiteRatio
		{
			get
			{
				return this.m_siteRatio;
			}
			set
			{
				this.m_siteRatio = value;
			}
		}

		// Token: 0x17009B02 RID: 39682
		// (get) Token: 0x0601E289 RID: 123529 RVA: 0x00A6D482 File Offset: 0x00A6B682
		// (set) Token: 0x0601E28A RID: 123530 RVA: 0x00A6D48A File Offset: 0x00A6B68A
		internal bool DataSourceMigrated
		{
			get
			{
				return this.m_dataSourceMigrated;
			}
			set
			{
				this.m_dataSourceMigrated = value;
			}
		}

		// Token: 0x17009B03 RID: 39683
		// (get) Token: 0x0601E28B RID: 123531 RVA: 0x00A6D493 File Offset: 0x00A6B693
		internal List<string> ErrorList
		{
			get
			{
				if (this.m_errorsList == null)
				{
					this.m_errorsList = new List<string>();
				}
				return this.m_errorsList;
			}
		}

		// Token: 0x17009B04 RID: 39684
		// (get) Token: 0x0601E28C RID: 123532 RVA: 0x00A6D4AE File Offset: 0x00A6B6AE
		// (set) Token: 0x0601E28D RID: 123533 RVA: 0x00A6D4B6 File Offset: 0x00A6B6B6
		internal DateTime StartTime
		{
			get
			{
				return this.m_dtStart;
			}
			set
			{
				this.m_dtStart = value;
			}
		}

		// Token: 0x17009B05 RID: 39685
		// (get) Token: 0x0601E28E RID: 123534 RVA: 0x00A6D4BF File Offset: 0x00A6B6BF
		// (set) Token: 0x0601E28F RID: 123535 RVA: 0x00A6D4C7 File Offset: 0x00A6B6C7
		internal DateTime LastUpdateTime
		{
			get
			{
				return this.m_dtLastUpdate;
			}
			set
			{
				this.m_dtLastUpdate = value;
			}
		}

		// Token: 0x17009B06 RID: 39686
		// (get) Token: 0x0601E290 RID: 123536 RVA: 0x00A6D4D0 File Offset: 0x00A6B6D0
		// (set) Token: 0x0601E291 RID: 123537 RVA: 0x00A6D4D8 File Offset: 0x00A6B6D8
		internal string LogFilePath
		{
			get
			{
				return this.m_logfile;
			}
			set
			{
				this.m_logfile = value;
			}
		}

		// Token: 0x17009B07 RID: 39687
		// (get) Token: 0x0601E292 RID: 123538 RVA: 0x00A6D4E1 File Offset: 0x00A6B6E1
		// (set) Token: 0x0601E293 RID: 123539 RVA: 0x00A6D4E9 File Offset: 0x00A6B6E9
		internal string ErrorFilePath
		{
			get
			{
				return this.m_errorfile;
			}
			set
			{
				this.m_errorfile = value;
			}
		}

		// Token: 0x17009B08 RID: 39688
		// (get) Token: 0x0601E294 RID: 123540 RVA: 0x00A6D4F2 File Offset: 0x00A6B6F2
		// (set) Token: 0x0601E295 RID: 123541 RVA: 0x00A6D4FA File Offset: 0x00A6B6FA
		internal bool AutoStopped
		{
			get
			{
				return this.m_autoStopped;
			}
			set
			{
				this.m_autoStopped = value;
			}
		}

		// Token: 0x17009B09 RID: 39689
		// (get) Token: 0x0601E296 RID: 123542 RVA: 0x00A6D503 File Offset: 0x00A6B703
		// (set) Token: 0x0601E297 RID: 123543 RVA: 0x00A6D50B File Offset: 0x00A6B70B
		internal int ErrorCount
		{
			get
			{
				return this.m_errors;
			}
			set
			{
				this.m_errors = value;
			}
		}

		// Token: 0x17009B0A RID: 39690
		// (get) Token: 0x0601E298 RID: 123544 RVA: 0x00A6D514 File Offset: 0x00A6B714
		// (set) Token: 0x0601E299 RID: 123545 RVA: 0x00A6D51C File Offset: 0x00A6B71C
		internal int WarningCount
		{
			get
			{
				return this.m_warnings;
			}
			set
			{
				this.m_warnings = value;
			}
		}

		// Token: 0x17009B0B RID: 39691
		// (get) Token: 0x0601E29A RID: 123546 RVA: 0x00A6D528 File Offset: 0x00A6B728
		internal string Remedy
		{
			get
			{
				if (this.AutoStopped)
				{
					return SPResource.GetString("UpgradeAutoStopped", new object[0]);
				}
				if (this.ErrorCount > 0 || this.WarningCount > 0)
				{
					return SPResource.GetString("GenericRunUpgradeRemedy", new object[] { "https://go.microsoft.com/fwlink/?LinkId=866803" });
				}
				return string.Empty;
			}
		}

		// Token: 0x17009B0C RID: 39692
		// (get) Token: 0x0601E29B RID: 123547 RVA: 0x00A6D580 File Offset: 0x00A6B780
		// (set) Token: 0x0601E29C RID: 123548 RVA: 0x00A6D588 File Offset: 0x00A6B788
		internal SPUpgradeOperationFlags OperationFlags
		{
			get
			{
				return this.m_operationFlags;
			}
			set
			{
				this.m_operationFlags = value;
			}
		}

		// Token: 0x17009B0D RID: 39693
		// (get) Token: 0x0601E29D RID: 123549 RVA: 0x00A6D594 File Offset: 0x00A6B794
		internal string OperationFlagsAsString
		{
			get
			{
				if (this.m_operationFlags == SPUpgradeOperationFlags.None)
				{
					return "None";
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < 32; i++)
				{
					int num = 1 << i;
					if ((this.m_operationFlags & (SPUpgradeOperationFlags)num) != SPUpgradeOperationFlags.None)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(' ');
						}
						stringBuilder.Append((SPUpgradeOperationFlags)num);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17009B0E RID: 39694
		// (get) Token: 0x0601E29E RID: 123550 RVA: 0x00A6D5F8 File Offset: 0x00A6B7F8
		internal bool ConsoleOutput
		{
			get
			{
				return (this.m_operationFlags & SPUpgradeOperationFlags.ConsoleOutput) != SPUpgradeOperationFlags.None;
			}
		}

		// Token: 0x17009B0F RID: 39695
		// (get) Token: 0x0601E29F RID: 123551 RVA: 0x00A6D608 File Offset: 0x00A6B808
		internal bool NeedToVisualUpgradeWebs
		{
			get
			{
				return (this.m_operationFlags & SPUpgradeOperationFlags.VisualUpgrade) != SPUpgradeOperationFlags.None;
			}
		}

		// Token: 0x17009B10 RID: 39696
		// (get) Token: 0x0601E2A0 RID: 123552 RVA: 0x00A6D618 File Offset: 0x00A6B818
		internal bool ReghostPages
		{
			get
			{
				return (this.m_operationFlags & SPUpgradeOperationFlags.ReghostPages) != SPUpgradeOperationFlags.None;
			}
		}

		// Token: 0x17009B11 RID: 39697
		// (get) Token: 0x0601E2A1 RID: 123553 RVA: 0x00A6D629 File Offset: 0x00A6B829
		internal bool SingleClickInstall
		{
			get
			{
				return (this.m_operationFlags & SPUpgradeOperationFlags.SingleClickInstall) != SPUpgradeOperationFlags.None;
			}
		}

		// Token: 0x17009B12 RID: 39698
		// (get) Token: 0x0601E2A2 RID: 123554 RVA: 0x00A6D63A File Offset: 0x00A6B83A
		public bool MajorVersionUpgrade
		{
			get
			{
				return (this.m_operationFlags & SPUpgradeOperationFlags.MajorVersionUpgrade) != SPUpgradeOperationFlags.None;
			}
		}

		// Token: 0x17009B13 RID: 39699
		// (get) Token: 0x0601E2A3 RID: 123555 RVA: 0x00A6D64B File Offset: 0x00A6B84B
		public bool V2VSiteUpgrade
		{
			get
			{
				return (this.m_operationFlags & SPUpgradeOperationFlags.V2VSiteUpgrade) != SPUpgradeOperationFlags.None;
			}
		}

		// Token: 0x17009B14 RID: 39700
		// (get) Token: 0x0601E2A4 RID: 123556 RVA: 0x00A6D65F File Offset: 0x00A6B85F
		// (set) Token: 0x0601E2A5 RID: 123557 RVA: 0x00A6D667 File Offset: 0x00A6B867
		internal bool NoAcquiredLock
		{
			get
			{
				return this.m_noAcquiredLock;
			}
			set
			{
				this.m_noAcquiredLock = value;
			}
		}

		// Token: 0x17009B15 RID: 39701
		// (get) Token: 0x0601E2A6 RID: 123558 RVA: 0x00A6D670 File Offset: 0x00A6B870
		// (set) Token: 0x0601E2A7 RID: 123559 RVA: 0x00A6D678 File Offset: 0x00A6B878
		private object RootObject
		{
			get
			{
				return this.m_rootObject;
			}
			set
			{
				this.m_rootObject = value;
			}
		}

		// Token: 0x17009B16 RID: 39702
		// (get) Token: 0x0601E2A8 RID: 123560 RVA: 0x00A6D681 File Offset: 0x00A6B881
		// (set) Token: 0x0601E2A9 RID: 123561 RVA: 0x00A6D689 File Offset: 0x00A6B889
		public Guid RootObjectId
		{
			get
			{
				return this.m_rootObjectId;
			}
			set
			{
				this.m_rootObjectId = value;
			}
		}

		// Token: 0x17009B17 RID: 39703
		// (get) Token: 0x0601E2AA RID: 123562 RVA: 0x00A6D692 File Offset: 0x00A6B892
		// (set) Token: 0x0601E2AB RID: 123563 RVA: 0x00A6D69A File Offset: 0x00A6B89A
		internal string RootObjectName
		{
			get
			{
				return this.m_strRootObject;
			}
			set
			{
				this.m_strRootObject = value;
			}
		}

		// Token: 0x17009B18 RID: 39704
		// (get) Token: 0x0601E2AC RID: 123564 RVA: 0x00A6D6A3 File Offset: 0x00A6B8A3
		// (set) Token: 0x0601E2AD RID: 123565 RVA: 0x00A6D6AB File Offset: 0x00A6B8AB
		internal string RootObjectTitle
		{
			get
			{
				return this.m_strRootObjectTitle;
			}
			set
			{
				this.m_strRootObjectTitle = value;
			}
		}

		// Token: 0x17009B19 RID: 39705
		// (get) Token: 0x0601E2AE RID: 123566 RVA: 0x00A6D6B4 File Offset: 0x00A6B8B4
		internal string ContextObjectName
		{
			get
			{
				string text = null;
				try
				{
					text = this.ContextObjectStack.Peek();
				}
				catch (InvalidOperationException)
				{
					text = null;
				}
				return text;
			}
		}

		// Token: 0x17009B1A RID: 39706
		// (get) Token: 0x0601E2AF RID: 123567 RVA: 0x00A6D6E8 File Offset: 0x00A6B8E8
		private Stack<string> ContextObjectStack
		{
			get
			{
				if (this.m_stkContextObject == null)
				{
					this.m_stkContextObject = new Stack<string>();
				}
				return this.m_stkContextObject;
			}
		}

		// Token: 0x17009B1B RID: 39707
		// (get) Token: 0x0601E2B0 RID: 123568 RVA: 0x00A6D703 File Offset: 0x00A6B903
		// (set) Token: 0x0601E2B1 RID: 123569 RVA: 0x00A6D70B File Offset: 0x00A6B90B
		internal string CurrentObject
		{
			get
			{
				return this.m_strCurrentObject;
			}
			set
			{
				this.m_strCurrentObject = value;
			}
		}

		// Token: 0x17009B1C RID: 39708
		// (get) Token: 0x0601E2B2 RID: 123570 RVA: 0x00A6D714 File Offset: 0x00A6B914
		// (set) Token: 0x0601E2B3 RID: 123571 RVA: 0x00A6D71C File Offset: 0x00A6B91C
		internal virtual string CurrentDelegate
		{
			get
			{
				return this.m_strCurrentDelegate;
			}
			set
			{
				this.m_strCurrentDelegate = value;
			}
		}

		// Token: 0x17009B1D RID: 39709
		// (get) Token: 0x0601E2B4 RID: 123572 RVA: 0x00A6D725 File Offset: 0x00A6B925
		// (set) Token: 0x0601E2B5 RID: 123573 RVA: 0x00A6D72D File Offset: 0x00A6B92D
		internal uint CurrentStep
		{
			get
			{
				return this.m_nCurrentStep;
			}
			set
			{
				this.m_nCurrentStep = value;
			}
		}

		// Token: 0x17009B1E RID: 39710
		// (get) Token: 0x0601E2B6 RID: 123574 RVA: 0x00A6D736 File Offset: 0x00A6B936
		// (set) Token: 0x0601E2B7 RID: 123575 RVA: 0x00A6D73E File Offset: 0x00A6B93E
		internal uint TotalSteps
		{
			get
			{
				return this.m_nTotalSteps;
			}
			set
			{
				this.m_nTotalSteps = value;
			}
		}

		// Token: 0x17009B1F RID: 39711
		// (get) Token: 0x0601E2B8 RID: 123576 RVA: 0x00A6D748 File Offset: 0x00A6B948
		internal string ElapsedTime
		{
			get
			{
				TimeSpan timeSpan;
				if (this.Status == SPObjectStatus.Online)
				{
					timeSpan = DateTime.Now.Subtract(this.StartTime);
				}
				else
				{
					timeSpan = this.LastUpdateTime.Subtract(this.StartTime);
				}
				return timeSpan.ToString();
			}
		}

		// Token: 0x17009B20 RID: 39712
		// (get) Token: 0x0601E2B9 RID: 123577 RVA: 0x00A6D795 File Offset: 0x00A6B995
		// (set) Token: 0x0601E2BA RID: 123578 RVA: 0x00A6D79D File Offset: 0x00A6B99D
		internal string CommandLine
		{
			get
			{
				return this.m_commandline;
			}
			set
			{
				this.m_commandline = value;
			}
		}

		// Token: 0x17009B21 RID: 39713
		// (get) Token: 0x0601E2BB RID: 123579 RVA: 0x00A6D7A6 File Offset: 0x00A6B9A6
		// (set) Token: 0x0601E2BC RID: 123580 RVA: 0x00A6D7AE File Offset: 0x00A6B9AE
		internal virtual double Percentage
		{
			get
			{
				return this.m_Percentage;
			}
			set
			{
				this.m_Percentage = value;
			}
		}

		// Token: 0x17009B22 RID: 39714
		// (get) Token: 0x0601E2BD RID: 123581 RVA: 0x00A6D7B8 File Offset: 0x00A6B9B8
		internal SPChronoMeter RefreshChronoMeter
		{
			get
			{
				if (this.m_chronoMeterRefresh == null)
				{
					SPChronoMeter spchronoMeter = new SPChronoMeter();
					Interlocked.CompareExchange<SPChronoMeter>(ref this.m_chronoMeterRefresh, spchronoMeter, null);
				}
				return this.m_chronoMeterRefresh;
			}
		}

		// Token: 0x17009B23 RID: 39715
		// (get) Token: 0x0601E2BE RID: 123582 RVA: 0x00A6D7E7 File Offset: 0x00A6B9E7
		// (set) Token: 0x0601E2BF RID: 123583 RVA: 0x00A6D7EF File Offset: 0x00A6B9EF
		internal Mode Mode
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

		// Token: 0x17009B24 RID: 39716
		// (get) Token: 0x0601E2C0 RID: 123584 RVA: 0x00A6D7F8 File Offset: 0x00A6B9F8
		internal SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType().Name);
				}
				return this.m_log;
			}
		}

		// Token: 0x17009B25 RID: 39717
		// (get) Token: 0x0601E2C1 RID: 123585 RVA: 0x00A6D81E File Offset: 0x00A6BA1E
		internal SPManager Manager
		{
			get
			{
				if (this.m_manager == null)
				{
					this.m_manager = SPManager.Instance;
				}
				return this.m_manager;
			}
		}

		// Token: 0x17009B26 RID: 39718
		// (get) Token: 0x0601E2C2 RID: 123586 RVA: 0x00A6D83C File Offset: 0x00A6BA3C
		internal SPHierarchyManager HierarchyManager
		{
			get
			{
				if (this.m_hierarchyManager == null)
				{
					SPHierarchyManager sphierarchyManager = new SPHierarchyManager();
					Interlocked.CompareExchange<SPHierarchyManager>(ref this.m_hierarchyManager, sphierarchyManager, null);
				}
				return this.m_hierarchyManager;
			}
		}

		// Token: 0x17009B27 RID: 39719
		// (get) Token: 0x0601E2C3 RID: 123587 RVA: 0x00A6D86C File Offset: 0x00A6BA6C
		internal SPDelegateManager DelegateManager
		{
			get
			{
				if (this.m_delegateManager == null)
				{
					SPDelegateManager spdelegateManager = new SPDelegateManager();
					Interlocked.CompareExchange<SPDelegateManager>(ref this.m_delegateManager, spdelegateManager, null);
				}
				return this.m_delegateManager;
			}
		}

		// Token: 0x17009B28 RID: 39720
		// (get) Token: 0x0601E2C4 RID: 123588 RVA: 0x00A6D89B File Offset: 0x00A6BA9B
		// (set) Token: 0x0601E2C5 RID: 123589 RVA: 0x00A6D8A3 File Offset: 0x00A6BAA3
		internal bool InActionExecution { get; set; }

		// Token: 0x17009B29 RID: 39721
		// (get) Token: 0x0601E2C6 RID: 123590 RVA: 0x00A6D8AC File Offset: 0x00A6BAAC
		// (set) Token: 0x0601E2C7 RID: 123591 RVA: 0x00A6D8B4 File Offset: 0x00A6BAB4
		internal double CurrentPhasePercentage { get; set; }

		// Token: 0x17009B2A RID: 39722
		// (get) Token: 0x0601E2C8 RID: 123592 RVA: 0x00A6D8BD File Offset: 0x00A6BABD
		// (set) Token: 0x0601E2C9 RID: 123593 RVA: 0x00A6D8C5 File Offset: 0x00A6BAC5
		internal double PreviousPercentage { get; set; }

		// Token: 0x17009B2B RID: 39723
		// (get) Token: 0x0601E2CA RID: 123594 RVA: 0x00A6D8CE File Offset: 0x00A6BACE
		// (set) Token: 0x0601E2CB RID: 123595 RVA: 0x00A6D8D6 File Offset: 0x00A6BAD6
		internal bool InBootStrap { get; set; }

		// Token: 0x0601E2CC RID: 123596 RVA: 0x00A6D8DF File Offset: 0x00A6BADF
		internal string GetDelegateProperty(Guid guid, string name)
		{
			return this.DelegateManager.GetProperty(guid, name);
		}

		// Token: 0x0601E2CD RID: 123597 RVA: 0x00A6D8F0 File Offset: 0x00A6BAF0
		public SPUpgradeSession()
		{
		}

		// Token: 0x0601E2CE RID: 123598 RVA: 0x00A6D948 File Offset: 0x00A6BB48
		internal SPUpgradeSession(SPManager manager, Guid id, bool hasServerLock, bool globalSession)
		{
			this.Initialize(id, hasServerLock, globalSession);
			this.m_manager = manager;
			this.m_mode = manager.Mode;
		}

		// Token: 0x0601E2CF RID: 123599 RVA: 0x00A6D9BC File Offset: 0x00A6BBBC
		internal SPUpgradeSession(SPFarm farm, SPManager manager, Guid id, bool hasServerLock, bool globalSession, Mode mode)
			: base(string.Empty, farm, id)
		{
			this.Initialize(id, hasServerLock, globalSession);
			this.m_manager = manager;
			this.m_mode = mode;
		}

		// Token: 0x0601E2D0 RID: 123600 RVA: 0x00A6DA32 File Offset: 0x00A6BC32
		protected virtual void OverridePersistedStoreProvider()
		{
		}

		// Token: 0x0601E2D1 RID: 123601 RVA: 0x00A6DA34 File Offset: 0x00A6BC34
		private void Initialize(Guid id, bool hasServerLock, bool globalSession)
		{
			string text = string.Empty;
			this.OverridePersistedStoreProvider();
			base.Id = id;
			this.m_global = globalSession;
			this.m_hasServerLock = hasServerLock;
			this.m_server = Environment.MachineName;
			this.m_commandline = SPUpgradeSession.SanitizeCommandLine(Environment.CommandLine);
			this.m_process = Process.GetCurrentProcess().ProcessName;
			this.m_pid = SPKernel32.GetCurrentProcessId();
			this.m_tid = SPKernel32.GetCurrentThreadId();
			this.StartTime = DateTime.Now;
			this.LastUpdateTime = DateTime.Now;
			if (!this.m_global)
			{
				DateTime now = DateTime.Now;
				text = string.Format(CultureInfo.InvariantCulture, "Upgrade-{0:D4}{1:D2}{2:D2}-{3:D2}{4:D2}{5:D2}-{6:D3}-{7}", new object[]
				{
					now.Year,
					now.Month,
					now.Day,
					now.Hour,
					now.Minute,
					now.Second,
					now.Millisecond,
					id.ToString("N")
				});
				this.m_logfile = string.Format(CultureInfo.InvariantCulture, "{0}.log", new object[] { text });
				this.m_errorfile = string.Format(CultureInfo.InvariantCulture, "{0}-error.log", new object[] { text });
				string text2 = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
				text2 = Environment.ExpandEnvironmentVariables(text2);
				this.m_logfile = Path.Combine(text2, this.m_logfile);
				this.m_errorfile = Path.Combine(text2, this.m_errorfile);
			}
			this.Name = text;
			this.RefreshChronoMeter.Start();
		}

		// Token: 0x0601E2D2 RID: 123602 RVA: 0x00A6DBFC File Offset: 0x00A6BDFC
		internal static SPUpgradeSession StartOnLocalThread(SPFarm farm, SPManager manager, Guid id, object root, bool hasServerLock, bool globalSession, Mode mode, SPUpgradeOperationFlags operationFlags)
		{
			return SPUpgradeSession.StartOnLocalThread(farm, manager, id, root, hasServerLock, globalSession, mode, operationFlags, null);
		}

		// Token: 0x0601E2D3 RID: 123603 RVA: 0x00A6DC1C File Offset: 0x00A6BE1C
		internal static SPUpgradeSession StartOnLocalThread(SPFarm farm, SPManager manager, Guid id, object root, bool hasServerLock, bool globalSession, Mode mode, SPUpgradeOperationFlags operationFlags, SPUpgradeSession rootSession)
		{
			if (SPUpgradeSession.ThreadLocalInstance != null)
			{
				throw new SPUpgradeException("There is only one upgrade session allowed per thread");
			}
			SPPersistedObject sppersistedObject = root as SPPersistedObject;
			SPSite spsite = root as SPSite;
			SPUpgradeSession spupgradeSession;
			if (spsite != null)
			{
				SPUpgradeSiteSession spupgradeSiteSession = new SPUpgradeSiteSession(farm, manager, id, hasServerLock, globalSession, mode);
				spupgradeSiteSession.SiteUpgradeStatus = SPSiteUpgradeStatus.InProgress;
				if (rootSession != null)
				{
					spupgradeSiteSession.RootUpgradeSession = rootSession;
					spupgradeSiteSession.RootUpgradeSessionId = rootSession.Id;
					spupgradeSiteSession.RootSessionObjectRatio = rootSession.SiteRatio;
				}
				spupgradeSession = spupgradeSiteSession;
			}
			else
			{
				spupgradeSession = new SPUpgradeSession(farm, manager, id, hasServerLock, globalSession, mode);
			}
			SPUpgradeSession.ThreadLocalInstance = spupgradeSession;
			spupgradeSession.Status = SPObjectStatus.Online;
			spupgradeSession.RootObjectName = root.ToString();
			spupgradeSession.RootObjectTitle = SPUpgradeSession.ObjectTitle(root);
			spupgradeSession.RootObject = root;
			if (sppersistedObject != null)
			{
				spupgradeSession.RootObjectId = sppersistedObject.Id;
			}
			else
			{
				if (spsite == null)
				{
					throw new SPUpgradeException("Can only upgrade SPPersistedObject or SPSite");
				}
				spupgradeSession.RootObjectId = spsite.ID;
			}
			spupgradeSession.OperationFlags = operationFlags;
			spupgradeSession.EnsureLogFiles();
			spupgradeSession.LogStart();
			if (spupgradeSession.ConsoleOutput && !spupgradeSession.m_global)
			{
				spupgradeSession.ProgressUpdateEvent += spupgradeSession.ConsoleProgressUpdate;
			}
			return spupgradeSession;
		}

		// Token: 0x0601E2D4 RID: 123604 RVA: 0x00A6DD40 File Offset: 0x00A6BF40
		internal static void YieldSessionOnLocalThread()
		{
			SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
			if (threadLocalInstance != null)
			{
				threadLocalInstance.Log.InfoTag(3536962U, "Yielding upgrade session on current thread,");
				SPUpgradeLogFileManager.Instance.ClearSession(threadLocalInstance.Id);
				SPLock.StopSessionMaintenanceThread(false);
				if (threadLocalInstance.ConsoleOutput && !threadLocalInstance.m_global)
				{
					threadLocalInstance.ProgressUpdateEvent -= threadLocalInstance.ConsoleProgressUpdate;
				}
				SPUpgradeSession.ThreadLocalInstance = null;
				return;
			}
			ULS.SendTraceTag(3536963U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Yielding a null upgrade session on current thread.");
		}

		// Token: 0x0601E2D5 RID: 123605 RVA: 0x00A6DDC8 File Offset: 0x00A6BFC8
		internal static SPUpgradeSession ContinueOnLocalThread(Guid id, bool consoleOutput)
		{
			if (id != Guid.Empty)
			{
				SPFarm local = SPFarm.Local;
				SPUpgradeSession spupgradeSession = (SPUpgradeSession)local.GetObject(id);
				if (spupgradeSession == null)
				{
					throw new InvalidOperationException("There is an upgrade session already running on this thread.");
				}
				if (spupgradeSession.Status != SPObjectStatus.Online)
				{
					throw new InvalidOperationException("Cannot continue from a closed session.");
				}
				SPUpgradeSession.ThreadLocalInstance = spupgradeSession;
				spupgradeSession.m_process = Process.GetCurrentProcess().ProcessName;
				spupgradeSession.m_pid = SPKernel32.GetCurrentProcessId();
				spupgradeSession.m_tid = SPKernel32.GetCurrentThreadId();
				if (consoleOutput)
				{
					spupgradeSession.m_operationFlags |= SPUpgradeOperationFlags.ConsoleOutput;
				}
				else
				{
					spupgradeSession.m_operationFlags &= (SPUpgradeOperationFlags)(-3);
				}
				spupgradeSession.Update();
				SPLock.ChangeLockProcessId(SPManager.GetUpgradeLockSqlSession(), spupgradeSession.Id, spupgradeSession.ProcessId, spupgradeSession.ThreadId);
				SPLock.EnsureSessionMaintenanceThread();
				if (spupgradeSession.ConsoleOutput && !spupgradeSession.m_global)
				{
					spupgradeSession.ProgressUpdateEvent += spupgradeSession.ConsoleProgressUpdate;
				}
				spupgradeSession.Log.InfoTag(3536964U, string.Format(CultureInfo.InvariantCulture, "Continuing upgrade session [{0}].", new object[] { id }));
			}
			else
			{
				SPUpgradeSession.ThreadLocalInstance = null;
			}
			return SPUpgradeSession.ThreadLocalInstance;
		}

		// Token: 0x0601E2D6 RID: 123606 RVA: 0x00A6DEF4 File Offset: 0x00A6C0F4
		private void OnStart()
		{
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS");
				if (registryKey != null)
				{
					object value = registryKey.GetValue(SPConstant.RegValueUpgradeDebuggerConnect);
					if (value != null)
					{
						if ((int)value != 0)
						{
							this.Log.InfoTag(3536965U, string.Format(CultureInfo.InvariantCulture, "Waiting for user to attach a debugger", new object[0]));
							MessageBox.Show(string.Format(CultureInfo.InvariantCulture, "Upgrade Session is paused so that a debugger could be attached.", new object[0]), string.Format(CultureInfo.InvariantCulture, "Upgrade Session Paused", new object[0]), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.Log.InfoTag(3536966U, string.Format(CultureInfo.InvariantCulture, "Error occured when trying to display a dialog box and wait for a debuggger to be attached. {0}", new object[] { ex }));
			}
		}

		// Token: 0x0601E2D7 RID: 123607 RVA: 0x00A6DFE0 File Offset: 0x00A6C1E0
		internal void LogStart()
		{
			this.OnStart();
			this.Log.InfoTag(3536967U, string.Format(CultureInfo.InvariantCulture, "======================================================================================", new object[0]));
			this.Log.InfoTag(3536968U, string.Format(CultureInfo.InvariantCulture, "Upgrade session starts", new object[0]));
			this.Log.InfoTag(3536969U, string.Format(CultureInfo.InvariantCulture, "Command line: {0}", new object[] { this.m_commandline }));
			this.Log.DebugTag(3536970U, string.Format(CultureInfo.InvariantCulture, "User: {0}", new object[] { WindowsIdentity.GetCurrent().Name }));
			this.Log.DebugTag(3536971U, string.Format(CultureInfo.InvariantCulture, "Current Machine: {0}", new object[] { Environment.MachineName }));
			this.Log.InfoTag(3536972U, string.Format(CultureInfo.InvariantCulture, "Mode: {0}", new object[] { this.Mode }));
			this.Log.InfoTag(3536973U, string.Format(CultureInfo.InvariantCulture, "Current SharePoint Build: {0}", new object[] { SPUtility.CurrentBuildVersion }));
			if (this.Mode == Mode.SideBySide)
			{
				this.Log.ErrorTag(3536974U, string.Format(CultureInfo.InvariantCulture, "Gradual upgrade is not supported in the current version of SharePoint.", new object[0]));
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Gradual upgrade is not supported in the current version of SharePoint.", new object[0]));
			}
			if (this.RootObject == null)
			{
				if (this.NoAcquiredLock)
				{
					this.Log.InfoTag(3536975U, string.Format(CultureInfo.InvariantCulture, "Upgrade Single Click Install with Windows Internal Database. The previous major version will be determined after database migration from Windows Internal Database to Sql Express is finished.", new object[0]));
				}
				else
				{
					this.Log.InfoTag(3536976U, string.Format(CultureInfo.InvariantCulture, "Upgrade Entire Farm from Build [{0}]", new object[] { SPManager.ConfigurationDatabaseUpgradeFromBuildVersion }));
				}
			}
			else if (this.RootObject is SPContentDatabase)
			{
				SPContentDatabase spcontentDatabase = this.RootObject as SPContentDatabase;
				Version version = SPDatabaseSequence.GetVersion(spcontentDatabase, SPConstant.BuildVersionId, null, spcontentDatabase.SqlSession, null);
				this.Log.InfoTag(3536977U, string.Format(CultureInfo.InvariantCulture, "Upgrade Content Database [{0}] from Build [{1}]", new object[] { spcontentDatabase, version }));
			}
			else
			{
				if (this.RootObject is SPSite)
				{
					SPSite spsite = this.RootObject as SPSite;
					this.Log.InfoTag(3536978U, string.Format(CultureInfo.InvariantCulture, "Upgrade SPSite ID: [{0}]", new object[] { spsite.ID }));
					this.Log.InfoTag(3536979U, string.Format(CultureInfo.InvariantCulture, "Upgrade SPSite Subscription ID: [{0}]", new object[] { (spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id }));
					this.Log.DebugTag(3536980U, string.Format(CultureInfo.InvariantCulture, "Upgrade SPSite Content Database: [{0}]", new object[] { SPUpgradeSession.ObjectTitle(spsite.ContentDatabase) }));
				}
				this.Log.InfoTag(3536981U, string.Format(CultureInfo.InvariantCulture, "Upgrade Object: {0}", new object[] { this.RootObject }));
			}
			this.Log.InfoTag(3536982U, string.Format(CultureInfo.InvariantCulture, "Upgrade Operation Flags: {0}", new object[] { this.OperationFlagsAsString }));
			if (this.Log.ShouldLog(LogLevel.Verbose))
			{
				string text = SPUtility.StackTraceString(1);
				this.Log.VerboseTag(3536983U, string.Format(CultureInfo.InvariantCulture, "Call Stack: {0}", new object[] { text }));
			}
			this.Log.InfoTag(3536984U, string.Format(CultureInfo.InvariantCulture, "======================================================================================", new object[0]));
		}

		// Token: 0x0601E2D8 RID: 123608 RVA: 0x00A6E410 File Offset: 0x00A6C610
		internal virtual void CheckPoint()
		{
			if (this.ErrorCount > 0)
			{
				throw new SPUpgradeException(SPResource.GetString("UpgradeFinishedButHasError", new object[] { this.LogFilePath }));
			}
		}

		// Token: 0x0601E2D9 RID: 123609 RVA: 0x00A6E448 File Offset: 0x00A6C648
		internal void LogEnd()
		{
			if (this.ErrorCount == 0)
			{
				this.Log.InfoTag(3536985U, string.Format(CultureInfo.InvariantCulture, "======================================================================================", new object[0]));
				this.Log.InfoTag(3536986U, string.Format(CultureInfo.InvariantCulture, "Upgrade session finished successfully! {0} errors and {1} warnings encountered.", new object[] { this.ErrorCount, this.WarningCount }));
				this.Log.InfoTag(3536987U, string.Format(CultureInfo.InvariantCulture, "======================================================================================", new object[0]));
			}
			this.CheckPoint();
		}

		// Token: 0x0601E2DA RID: 123610 RVA: 0x00A6E4F4 File Offset: 0x00A6C6F4
		internal void FinishOnLocalThread()
		{
			try
			{
				if (this.ErrorCount > 0)
				{
					this.Log.InfoTag(3536988U, string.Format(CultureInfo.InvariantCulture, "======================================================================================", new object[0]));
					this.Log.InfoTag(3536989U, string.Format(CultureInfo.InvariantCulture, "Upgrade session failed. {0} errors and {1} warnings encountered.", new object[] { this.ErrorCount, this.WarningCount }));
					this.Log.InfoTag(3536990U, SPResource.GetString("GenericRunUpgradeRemedy", new object[] { "https://go.microsoft.com/fwlink/?LinkId=866803" }));
					this.Log.InfoTag(3536991U, string.Format(CultureInfo.InvariantCulture, "======================================================================================", new object[0]));
				}
				this.Log.DebugTag(3536992U, "Setting upgrade session object to offline");
				this.PercentageFinished();
				base.Status = SPObjectStatus.Offline;
				if (base.ConfigurationDatabase != null)
				{
					this.Update();
				}
				SPSite spsite = this.RootObject as SPSite;
				SPUpgradeSiteSession spupgradeSiteSession = null;
				if (spsite != null)
				{
					spupgradeSiteSession = this as SPUpgradeSiteSession;
				}
				bool flag = false;
				this.Log.DebugTag(3536993U, "Releasing upgrade lock");
				if (!this.NoAcquiredLock)
				{
					if (spupgradeSiteSession != null)
					{
						flag = spupgradeSiteSession.HasRootUpgradeSession;
						spupgradeSiteSession.SiteUpgradeStatus = ((this.ErrorCount > 0) ? SPSiteUpgradeStatus.Failed : SPSiteUpgradeStatus.Completed);
						SPUpgradeSiteSession.ReleaseSiteUpgradeLock(spsite.ID, base.Id, (int)spupgradeSiteSession.SiteUpgradeStatus);
					}
					else
					{
						SPManager.ReleaseUpgradeLock(base.Id);
					}
				}
				if (!flag)
				{
					this.Log.DebugTag(3536994U, "Stop the session maintenance thread.");
					SPLock.StopSessionMaintenanceThread(false);
				}
				if (this.ConsoleOutput && !this.m_global)
				{
					this.ProgressUpdateEvent -= this.ConsoleProgressUpdate;
				}
				if (spupgradeSiteSession != null)
				{
					this.Log.FlushSiteLogs();
					spupgradeSiteSession.SiteLogFile.Dispose();
					spupgradeSiteSession.SiteErrorFile.Dispose();
					spupgradeSiteSession.SiteLogFile = null;
					spupgradeSiteSession.SiteErrorFile = null;
				}
				SPUpgradeLogFileManager.Instance.ClearSession(base.Id);
				this.RemoveErrorFileIfEmpty();
			}
			finally
			{
				SPUpgradeSession.ThreadLocalInstance = null;
				this.Log.DebugTag(3536995U, "Upgrade session closed");
			}
		}

		// Token: 0x0601E2DB RID: 123611 RVA: 0x00A6E744 File Offset: 0x00A6C944
		internal void UpdateIfStale()
		{
			if (DateTime.Now.Subtract(this.LastUpdateTime).Seconds >= 5)
			{
				this.Update();
			}
		}

		// Token: 0x0601E2DC RID: 123612 RVA: 0x00A6E775 File Offset: 0x00A6C975
		internal virtual void EnsureLogFiles()
		{
			if (string.IsNullOrEmpty(this.LogFilePath))
			{
				this.EnsureFile(this.LogFilePath);
			}
			if (string.IsNullOrEmpty(this.ErrorFilePath))
			{
				this.EnsureFile(this.ErrorFilePath);
			}
		}

		// Token: 0x0601E2DD RID: 123613 RVA: 0x00A6E7AC File Offset: 0x00A6C9AC
		internal void RemoveErrorFileIfEmpty()
		{
			if (this.ErrorFilePath != null)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(this.ErrorFilePath);
					if (fileInfo.Exists && fileInfo.Length == 0L)
					{
						fileInfo.Delete();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0601E2DE RID: 123614 RVA: 0x00A6E7FC File Offset: 0x00A6C9FC
		private void AddPermission(FileInfo fi)
		{
			FileSecurity accessControl = fi.GetAccessControl();
			accessControl.SetAccessRuleProtection(true, false);
			accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			accessControl.AddAccessRule(new FileSystemAccessRule(new NTAccount(SPConstants.AdminWorkerProcessGroupName), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			if (!SPNetApi32.CanAddMembersToLocalGroups)
			{
				accessControl.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			}
			fi.SetAccessControl(accessControl);
		}

		// Token: 0x0601E2DF RID: 123615 RVA: 0x00A6E87C File Offset: 0x00A6CA7C
		internal void EnsureFile(string s)
		{
			StreamWriter streamWriter = null;
			try
			{
				FileInfo fileInfo = new FileInfo(s);
				if (!fileInfo.Exists)
				{
					DirectoryInfo directory = fileInfo.Directory;
					if (!directory.Exists)
					{
						directory.Create();
					}
					streamWriter = fileInfo.CreateText();
					this.AddPermission(fileInfo);
				}
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
				}
			}
		}

		// Token: 0x0601E2E0 RID: 123616 RVA: 0x00A6E8DC File Offset: 0x00A6CADC
		public override void Update()
		{
			if (base.ConfigurationDatabase != null)
			{
				base.Update();
			}
		}

		// Token: 0x0601E2E1 RID: 123617 RVA: 0x00A6E8F2 File Offset: 0x00A6CAF2
		internal void Invalidate()
		{
			this.HierarchyManager.Invalidate();
			this.DelegateManager.Invalidate();
			SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381536U), ULSCat.msoulscat_WSS_Upgrade, GC.MaxGeneration, GCCollectionMode.Forced);
		}

		// Token: 0x0601E2E2 RID: 123618 RVA: 0x00A6E924 File Offset: 0x00A6CB24
		internal void CommitToFarm(SPManager manager, SPFarm farm)
		{
			if (base.Farm != null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "This SPUpgradeSession object is already commited.", new object[0]));
			}
			if (farm.GetObject(base.Id) as SPUpgradeSession != null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is already another SPUpgradeSession object using the same id.", new object[0]));
			}
			if (this.m_global)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The global upgrade session should never be commited.", new object[0]));
			}
			SPUpgradeSession spupgradeSession = new SPUpgradeSession(farm, manager, base.Id, this.m_hasServerLock, this.m_global, this.Mode);
			spupgradeSession.Update();
			spupgradeSession.Name = this.Name;
			spupgradeSession.CommandLine = this.CommandLine;
			spupgradeSession.StartTime = this.StartTime;
			spupgradeSession.LastUpdateTime = this.LastUpdateTime;
			spupgradeSession.LogFilePath = this.LogFilePath;
			spupgradeSession.ErrorFilePath = this.ErrorFilePath;
			spupgradeSession.RootObject = this.RootObject;
			spupgradeSession.CurrentObject = this.CurrentObject;
			spupgradeSession.CurrentDelegate = this.CurrentDelegate;
			spupgradeSession.CurrentStep = this.CurrentStep;
			spupgradeSession.TotalSteps = this.TotalSteps;
			spupgradeSession.Percentage = this.Percentage;
			spupgradeSession.TotalPercentage = this.TotalPercentage;
			spupgradeSession.OperationFlags = this.OperationFlags;
			spupgradeSession.ErrorCount = this.ErrorCount;
			spupgradeSession.WarningCount = this.WarningCount;
			spupgradeSession.NoAcquiredLock = this.NoAcquiredLock;
			spupgradeSession.DataSourceMigrated = this.DataSourceMigrated;
			spupgradeSession.Update();
			spupgradeSession.Uncache();
			SPUpgradeSession.ThreadLocalInstance = spupgradeSession;
			this.Log.DebugTag(3537024U, string.Format(CultureInfo.InvariantCulture, "Upgrade session is committed to the farm {0}", new object[] { farm }));
		}

		// Token: 0x0601E2E3 RID: 123619 RVA: 0x00A6EAF0 File Offset: 0x00A6CCF0
		internal static string ObjectTitle(object o)
		{
			SPWeb spweb = o as SPWeb;
			string text;
			if (spweb != null)
			{
				text = spweb.UpgradeString();
			}
			else
			{
				text = o.ToString();
			}
			int num = 64;
			try
			{
				int num2 = text.IndexOf('\n');
				if (num2 > 0)
				{
					text = text.Substring(0, num2);
				}
				if (text.Length > num)
				{
					text = text.Substring(0, num);
					text += "...";
				}
			}
			catch
			{
				text = o.ToString();
			}
			return text;
		}

		// Token: 0x0601E2E4 RID: 123620 RVA: 0x00A6EB6C File Offset: 0x00A6CD6C
		internal bool CanUpgrade(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtility.IsMarkedUpgradable(o))
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			bool flag = true;
			if (flag)
			{
				try
				{
					List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
					foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
					{
						foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
						{
							foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
							{
								foreach (IUpgrader upgrader in keyValuePair2.Value)
								{
									if (!upgrader.CanUpgrade)
									{
										if (this.Log.ShouldLog(LogLevel.Debug))
										{
											this.Log.DebugTag(3537025U, string.Format(CultureInfo.InvariantCulture, "CanUpgrade [{0}] false because of upgrader [{1}]", new object[]
											{
												SPUpgradeSession.ObjectTitle(o),
												upgrader.GetType()
											}));
										}
										flag = false;
										break;
									}
								}
								if (!flag)
								{
									break;
								}
							}
							if (!flag)
							{
								break;
							}
						}
						if (!flag)
						{
							break;
						}
					}
				}
				catch (Exception ex)
				{
					this.Log.ErrorTag(3537026U, string.Format(CultureInfo.InvariantCulture, "CanUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
					return false;
				}
			}
			this.Log.DebugTag(3537027U, string.Format(CultureInfo.InvariantCulture, "CanUpgrade [{0}] returned: {1}.", new object[]
			{
				SPUpgradeSession.ObjectTitle(o),
				flag
			}));
			return flag;
		}

		// Token: 0x0601E2E5 RID: 123621 RVA: 0x00A6EDDC File Offset: 0x00A6CFDC
		internal void GetObjectSchemaVersions(object o, List<Type> lstSequence, List<Version> lstSchemaVersion, List<Version> lstTargetSchemaVersion)
		{
			try
			{
				Version version = null;
				Version version2 = null;
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								SPSequence spsequence = (SPSequence)upgrader;
								if (spsequence != null)
								{
									if (spsequence.ISchemaVersioned != null && spsequence.ISchemaVersioned.TargetSchemaVersion != null)
									{
										lstSequence.Add(spsequence.GetType());
										lstSchemaVersion.Add(spsequence.ISchemaVersioned.SchemaVersion);
										lstTargetSchemaVersion.Add(spsequence.ISchemaVersioned.TargetSchemaVersion);
									}
									if (spsequence.IBuildVersioned != null)
									{
										version = spsequence.IBuildVersioned.BuildVersion;
										version2 = spsequence.IBuildVersioned.TargetBuildVersion;
									}
								}
							}
						}
					}
				}
				if (version != null)
				{
					lstSequence.Add(o.GetType());
					lstSchemaVersion.Add(version);
					lstTargetSchemaVersion.Add(version2);
				}
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(3537028U, string.Format(CultureInfo.InvariantCulture, "GetObjectSchemaVersions [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
				throw;
			}
		}

		// Token: 0x0601E2E6 RID: 123622 RVA: 0x00A6F024 File Offset: 0x00A6D224
		internal TriState IsBackwardsCompatible(object o, bool bRecurse)
		{
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtility.IsMarkedUpgradable(o))
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			TriState triState = TriState.True;
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								IVersionCompatibleUpgrader versionCompatibleUpgrader = upgrader as IVersionCompatibleUpgrader;
								if (versionCompatibleUpgrader != null)
								{
									TriState isBackwardsCompatible = versionCompatibleUpgrader.IsBackwardsCompatible;
									if (isBackwardsCompatible == TriState.NA)
									{
										if (this.Log.ShouldLog(LogLevel.Debug))
										{
											this.Log.DebugTag(3537029U, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] N/A because of upgrader [{1}]", new object[]
											{
												SPUpgradeSession.ObjectTitle(o),
												versionCompatibleUpgrader.GetType()
											}));
										}
										triState = TriState.NA;
										break;
									}
									if (isBackwardsCompatible == TriState.False)
									{
										if (this.Log.ShouldLog(LogLevel.Debug))
										{
											this.Log.DebugTag(3537030U, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] false because of upgrader [{1}]", new object[]
											{
												SPUpgradeSession.ObjectTitle(o),
												versionCompatibleUpgrader.GetType()
											}));
										}
										triState = TriState.False;
									}
								}
							}
							if (triState == TriState.NA)
							{
								break;
							}
						}
						if (triState == TriState.NA)
						{
							break;
						}
					}
					if (triState == TriState.NA)
					{
						break;
					}
				}
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(3537031U, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
				throw;
			}
			if (triState != TriState.NA && bRecurse)
			{
				SPTree<object> sptree = this.HierarchyManager.Lookup(o);
				if (!sptree.IsGrown)
				{
					this.HierarchyManager.Grow(sptree, this.DelegateManager);
				}
				foreach (SPTree<object> sptree2 in sptree.Branches)
				{
					TriState triState2 = this.ReflexiveIsBackwardsCompatible(sptree2.Value, bRecurse);
					if (triState2 == TriState.NA)
					{
						triState = TriState.NA;
						break;
					}
					if (triState2 == TriState.False)
					{
						triState = TriState.False;
					}
				}
			}
			this.Log.DebugTag(3537032U, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] returned: {1}.", new object[]
			{
				SPUpgradeSession.ObjectTitle(o),
				triState
			}));
			return triState;
		}

		// Token: 0x0601E2E7 RID: 123623 RVA: 0x00A6F390 File Offset: 0x00A6D590
		internal static long ConvertVersionToNumber(Version v)
		{
			return (((long)v.Major * 10000L + (long)v.Minor) * 10000L + (long)v.Build) * 10000L + (long)v.Revision;
		}

		// Token: 0x0601E2E8 RID: 123624 RVA: 0x00A6F3C8 File Offset: 0x00A6D5C8
		internal string ConstructSiteNeedsUpgradeQuery(Guid siteId)
		{
			StringBuilder stringBuilder = new StringBuilder("EXEC sp_executesql N'\r\n                SET NOCOUNT ON\r\n                DECLARE @SiteSequenceVersions TABLE (Id uniqueidentifier PRIMARY KEY, ApplicableWebTemplate int, TargetVersionNumber bigint, PreviousTargetVersionNumber bigint, SiteSequence bit)\r\n                DECLARE @FeatureVersions TABLE (Id uniqueidentifier PRIMARY KEY, TargetVersionNumber bigint, PreviousTargetVersionNumber bigint)\r\n                DECLARE @TemplateVersions TABLE (Id int, LocaleId int NULL, FromProductVersion int, BeginFromSchemaVersion int, EndFromSchemaVersion int, CompatibilityLevel int)\r\n                ");
			this.PopulateSequencesTable(stringBuilder, true);
			this.PopulateSequencesTable(stringBuilder, false);
			this.PopulateFeaturesTable(stringBuilder);
			this.PopulateTemplatesTable(stringBuilder);
			long num = SPUpgradeSession.ConvertVersionToNumber(new Version(15, 0, 0, 0));
			if (siteId == Guid.Empty)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT\r\n                        DISTINCT SV.SiteId\r\n                    FROM\r\n                    (\r\n                        SELECT SiteId, WebId, VersionId, Version, RANK() OVER (PARTITION BY SiteId, WebId, VersionId ORDER BY Id DESC) AS Rank\r\n                        FROM SiteVersions\r\n                    ) AS SV\r\n                    JOIN\r\n                        TVF_Webs_NoLock_ALL() AS W\r\n                    ON\r\n                        W.SiteId = SV.SiteId\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        W.SiteId = S.Id\r\n                    JOIN\r\n                        @SiteSequenceVersions AS SSV\r\n                    ON\r\n                        SV.VersionId = SSV.Id\r\n                    WHERE\r\n                        SV.Rank = 1 AND\r\n                        (((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) < {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.PreviousTargetVersionNumber)) OR\r\n                         ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) >= {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.TargetVersionNumber))) AND\r\n                        (SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate)\r\n                ", new object[] { num }));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    DECLARE @PlatformVersion as nvarchar(64)\r\n                    DECLARE @PlatformVersionInt as bigint\r\n                    SELECT TOP 1\r\n                        @PlatformVersion = S.PlatformVersion,\r\n                        @PlatformVersionInt = dbo.fn_ConvertVersionToNumber(S.PlatformVersion)\r\n                    FROM\r\n                        TVF_Sites_Id(@SiteId) AS S\r\n\r\n                    SELECT\r\n                        DISTINCT SV.WebId\r\n                    FROM\r\n                    (\r\n                        SELECT WebId, VersionId, Version, RANK() OVER (PARTITION BY SiteId, WebId, VersionId ORDER BY Id DESC) AS Rank\r\n                        FROM TVF_SiteVersions_Site(@SiteId)\r\n                    ) AS SV\r\n                    CROSS APPLY\r\n                        TVF_Webs_Id(@SiteId, SV.WebId) AS W\r\n                    JOIN\r\n                        @SiteSequenceVersions AS SSV\r\n                    ON\r\n                        SV.VersionId = SSV.Id\r\n                    WHERE\r\n                        SV.Rank = 1 AND\r\n                        (((@PlatformVersionInt < {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.PreviousTargetVersionNumber)) OR\r\n                         ((@VersionUpgrade = 1 OR @PlatformVersionInt >= {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.TargetVersionNumber))) AND\r\n                        (SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate)\r\n\r\n                    UNION\r\n\r\n                    SELECT TOP 1\r\n                        SV.WebId\r\n                    FROM TVF_SiteVersions_Site(@SiteId) AS SV\r\n                    JOIN\r\n                        @SiteSequenceVersions AS SSV\r\n                    ON\r\n                        SV.VersionId = SSV.Id\r\n                    WHERE\r\n                        SV.WebId = N''00000000-0000-0000-0000-000000000000'' AND\r\n                        (((@PlatformVersionInt < {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.PreviousTargetVersionNumber)) OR\r\n                         ((@VersionUpgrade = 1 OR @PlatformVersionInt >= {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.TargetVersionNumber))) AND\r\n                        (SSV.ApplicableWebTemplate = 0)\r\n                ", new object[] { num }));
			}
			if (siteId == Guid.Empty)
			{
				stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT S_X_SSV.SiteId\r\n                    FROM\r\n                        (SELECT DISTINCT S.Id AS SiteId, W.Id as WebId, SSV.Id FROM Sites AS S WITH (NOLOCK)\r\n                            JOIN TVF_Webs_NoLock_ALL() AS W ON W.SiteId = S.Id\r\n                            CROSS JOIN @SiteSequenceVersions AS SSV\r\n                            WHERE SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate) AS S_X_SSV\r\n                    LEFT OUTER JOIN\r\n                        SiteVersions AS SV\r\n                    ON\r\n                        S_X_SSV.SiteId = SV.SiteId AND\r\n                        S_X_SSV.Id = SV.VersionId AND\r\n                        (S_X_SSV.WebId = SV.WebId OR SV.WebId=''00000000-0000-0000-0000-000000000000'')\r\n                    WHERE\r\n                        SV.SiteId IS NULL OR SV.WebId IS NULL\r\n                ");
			}
			else
			{
				stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT S_X_SSV.WebId\r\n                    FROM\r\n                        (SELECT DISTINCT W.Id as WebId, SSV.Id FROM TVF_Webs_SiteId(@SiteId) AS W\r\n                            CROSS JOIN @SiteSequenceVersions AS SSV\r\n                            WHERE SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate) AS S_X_SSV\r\n                    LEFT OUTER JOIN\r\n                        TVF_SiteVersions_Site(@SiteId) AS SV\r\n                    ON\r\n                        S_X_SSV.Id = SV.VersionId AND\r\n                        (S_X_SSV.WebId = SV.WebId OR SV.WebId=''00000000-0000-0000-0000-000000000000'')\r\n                    WHERE\r\n                        SV.WebId IS NULL\r\n                ");
			}
			if (siteId == Guid.Empty)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT\r\n                        DISTINCT F.SiteId\r\n                    FROM\r\n                        Features AS F WITH (NOLOCK)\r\n                    JOIN\r\n                        @FeatureVersions AS FV\r\n                    ON\r\n                        F.FeatureId = FV.Id\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        F.SiteId = S.Id AND\r\n                        F.WebId = ''00000000-0000-0000-0000-000000000000''\r\n                    WHERE\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) < {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.PreviousTargetVersionNumber)) OR\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) >= {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.TargetVersionNumber))\r\n                    UNION\r\n                    SELECT\r\n                        DISTINCT F.SiteId\r\n                    FROM\r\n                        Features AS F WITH (NOLOCK)\r\n                    JOIN\r\n                        @FeatureVersions AS FV\r\n                    ON\r\n                        F.FeatureId = FV.Id\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        F.SiteId = S.Id\r\n                    JOIN\r\n                        Webs AS W WITH (NOLOCK)\r\n                    ON\r\n                        W.SiteId = S.Id AND\r\n                        W.Id = F.WebId\r\n                    WHERE\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) < {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.PreviousTargetVersionNumber)) OR\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) >= {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.TargetVersionNumber))\r\n                    ", new object[] { num }));
			}
			else
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT\r\n                        DISTINCT F.WebId\r\n                    FROM\r\n                        TVF_Features_SiteId(@SiteId) AS F\r\n                    JOIN\r\n                        @FeatureVersions AS FV\r\n                    ON\r\n                        F.FeatureId = FV.Id\r\n                    CROSS APPLY\r\n                        TVF_Webs_Id(@SiteId, F.WebId) AS W\r\n                    WHERE\r\n                        ((@PlatformVersionInt < {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.PreviousTargetVersionNumber)) OR\r\n                        ((@VersionUpgrade = 1 OR @PlatformVersionInt >= {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.TargetVersionNumber))\r\n                    ", new object[] { num }));
			}
			if (siteId == Guid.Empty)
			{
				stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT S.Id\r\n                    FROM\r\n                        Sites AS S WITH (NOLOCK)\r\n                    JOIN\r\n                        Webs AS W WITH (NOLOCK)\r\n                    ON\r\n                        S.Id = W.SiteId\r\n                    JOIN\r\n                        @TemplateVersions AS TV\r\n                    ON\r\n                        TV.Id = W.WebTemplate AND\r\n                        (TV.LocaleId IS NULL OR TV.LocaleId = W.Language) AND\r\n                        TV.FromProductVersion = W.ProductVersion AND\r\n                        TV.BeginFromSchemaVersion <= W.TemplateVersion AND\r\n                        TV.EndFromSchemaVersion >= W.TemplateVersion AND\r\n                        TV.CompatibilityLevel = CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX(''.'', S.PlatformVersion)) as int)\r\n                    ");
			}
			else
			{
				stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT W.Id AS WebId\r\n                    FROM\r\n                        TVF_Webs_SiteId(@SiteId) AS W\r\n                    JOIN\r\n                        @TemplateVersions AS TV\r\n                    ON\r\n                        TV.Id = W.WebTemplate AND\r\n                        (TV.LocaleId IS NULL OR TV.LocaleId = W.Language) AND\r\n                        TV.FromProductVersion = W.ProductVersion AND\r\n                        TV.BeginFromSchemaVersion <= W.TemplateVersion AND\r\n                        TV.EndFromSchemaVersion >= W.TemplateVersion AND\r\n                        (@VersionUpgrade = 1 OR TV.CompatibilityLevel = CAST(SUBSTRING(@PlatformVersion, 0, CHARINDEX(''.'', @PlatformVersion)) as int))\r\n                    ");
			}
			stringBuilder.Append("'");
			if (siteId != Guid.Empty)
			{
				stringBuilder.Append(", N'@SiteId uniqueidentifier, @VersionUpgrade bit'");
				stringBuilder.Append(", @SiteId='");
				stringBuilder.Append(siteId.ToString());
				stringBuilder.Append("', @VersionUpgrade=");
				if (this.V2VSiteUpgrade)
				{
					stringBuilder.Append("1");
				}
				else
				{
					stringBuilder.Append("0");
				}
			}
			this.Log.VerboseTag(3551779U, stringBuilder.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x0601E2E9 RID: 123625 RVA: 0x00A6F5AC File Offset: 0x00A6D7AC
		private void PopulateFeaturesTable(StringBuilder sqlstr)
		{
			SPFarm local = SPFarm.Local;
			List<SPFeatureDefinition> featureDefintionList = local.FeatureDefinitions.GetFeatureDefintionList(15);
			foreach (SPFeatureDefinition spfeatureDefinition in featureDefintionList)
			{
				SPFeatureDefinition spfeatureDefinition2 = null;
				try
				{
					SPFeatureScope scope = spfeatureDefinition.Scope;
					if (scope != SPFeatureScope.Site && scope != SPFeatureScope.Web)
					{
						continue;
					}
					Version version = spfeatureDefinition.Version;
				}
				catch (SPException ex)
				{
					this.Log.WarningTag(3537034U, string.Format(CultureInfo.InvariantCulture, "Exception occured when querying feature with id [{0}], skipping. {1}", new object[] { spfeatureDefinition.FeatureId, ex }));
					continue;
				}
				try
				{
					spfeatureDefinition2 = local.FeatureDefinitions.GetFeatureDefinition(spfeatureDefinition.Id, 14);
					if (spfeatureDefinition2 != null)
					{
						SPFeatureScope scope2 = spfeatureDefinition2.Scope;
						if (scope2 != SPFeatureScope.Site && scope2 != SPFeatureScope.Web)
						{
							continue;
						}
						Version version2 = spfeatureDefinition2.Version;
					}
				}
				catch (SPException ex2)
				{
					this.Log.WarningTag(3537035U, string.Format(CultureInfo.InvariantCulture, "Exception occured when querying old feature with id [{0}], skipping. {1}", new object[] { spfeatureDefinition.FeatureId, ex2 }));
					spfeatureDefinition2 = null;
				}
				if (spfeatureDefinition != null || spfeatureDefinition2 != null)
				{
					sqlstr.Append(string.Format(CultureInfo.InvariantCulture, "INSERT INTO @FeatureVersions VALUES (''{0}'', {1}, {2});", new object[]
					{
						(spfeatureDefinition != null) ? spfeatureDefinition.Id : spfeatureDefinition2.Id,
						(spfeatureDefinition != null) ? SPUpgradeSession.ConvertVersionToNumber(spfeatureDefinition.Version) : 0L,
						(spfeatureDefinition2 != null) ? SPUpgradeSession.ConvertVersionToNumber(spfeatureDefinition2.Version) : 0L
					}));
				}
			}
		}

		// Token: 0x0601E2EA RID: 123626 RVA: 0x00A6F7CC File Offset: 0x00A6D9CC
		private void PopulateSequencesTable(StringBuilder sqlstr, bool siteSequence)
		{
			Type type;
			if (siteSequence)
			{
				type = typeof(SPSite);
			}
			else
			{
				type = typeof(SPWeb);
			}
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgradersFromType = this.DelegateManager.GetUpgradersFromType(type);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgradersFromType)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (IUpgrader upgrader in keyValuePair2.Value)
						{
							Version version;
							int num;
							Guid guid;
							if (siteSequence)
							{
								SPSiteSequence spsiteSequence = upgrader as SPSiteSequence;
								if (spsiteSequence == null)
								{
									this.Log.VerboseTag(3537036U, string.Format(CultureInfo.InvariantCulture, "This delegate [{0}] is not derived from SPSiteSequence, skipping", new object[] { upgrader }));
									continue;
								}
								version = spsiteSequence.PreviousTargetSchemaVersion;
								num = spsiteSequence.ApplicableRootWebTemplate;
								guid = spsiteSequence.Id;
							}
							else
							{
								SPWebSequence spwebSequence = upgrader as SPWebSequence;
								if (spwebSequence == null)
								{
									this.Log.VerboseTag(3537037U, string.Format(CultureInfo.InvariantCulture, "This delegate [{0}] is not derived from SPWebSequence, skipping", new object[] { upgrader }));
									continue;
								}
								version = spwebSequence.PreviousTargetSchemaVersion;
								num = spwebSequence.ApplicableWebTemplate;
								guid = spwebSequence.Id;
							}
							ISchemaVersioned schemaVersioned = upgrader as ISchemaVersioned;
							if (schemaVersioned == null)
							{
								this.Log.VerboseTag(3537038U, string.Format(CultureInfo.InvariantCulture, "This sequence [{0}] does not support Target Schema version, skipping", new object[] { upgrader }));
							}
							else
							{
								Version targetSchemaVersion = schemaVersioned.TargetSchemaVersion;
								if (targetSchemaVersion == null)
								{
									this.Log.VerboseTag(3537039U, string.Format(CultureInfo.InvariantCulture, "This sequence [{0}] does not support Target Schema version, skipping", new object[] { upgrader }));
								}
								else
								{
									sqlstr.Append(string.Format(CultureInfo.InvariantCulture, "INSERT INTO @SiteSequenceVersions VALUES (''{0}'', {1}, {2}, {3}, {4});", new object[]
									{
										guid,
										num,
										SPUpgradeSession.ConvertVersionToNumber(targetSchemaVersion),
										(version != null) ? SPUpgradeSession.ConvertVersionToNumber(version) : 0L,
										siteSequence ? 1 : 0
									}));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601E2EB RID: 123627 RVA: 0x00A6FAEC File Offset: 0x00A6DCEC
		private void PopulateTemplatesTable(StringBuilder sqlstr)
		{
			foreach (int num in SPUpgradeSession.s_CompatibilityLevels)
			{
				SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(num);
				List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
				foreach (SPXmlConfiguration spxmlConfiguration in list)
				{
					XmlNodeList xmlNodeList = spxmlConfiguration.DocumentElement.SelectNodes(SPXmlConfiguration.WebTemplateUpgradeXPath, SPXmlConfiguration.XmlNamespaceManager);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						SPXmlWebTemplateConfiguration spxmlWebTemplateConfiguration = new SPXmlWebTemplateConfiguration(spxmlConfiguration, xmlNode);
						sqlstr.Append(string.Format(CultureInfo.InvariantCulture, "INSERT INTO @TemplateVersions VALUES ({0}, {1}, {2}, {3}, {4}, {5}); ", new object[]
						{
							spxmlWebTemplateConfiguration.ID.ToString(CultureInfo.InvariantCulture),
							(spxmlWebTemplateConfiguration.LocaleId == "*") ? "NULL" : spxmlWebTemplateConfiguration.LocaleId.ToString(CultureInfo.InvariantCulture),
							spxmlWebTemplateConfiguration.FromProductVersion.ToString(CultureInfo.InvariantCulture),
							spxmlWebTemplateConfiguration.BeginFromSchemaVersion.ToString(CultureInfo.InvariantCulture),
							spxmlWebTemplateConfiguration.EndFromSchemaVersion.ToString(CultureInfo.InvariantCulture),
							num
						}));
					}
				}
			}
		}

		// Token: 0x0601E2EC RID: 123628 RVA: 0x00A6FCB4 File Offset: 0x00A6DEB4
		internal bool NeedsUpgrade(object o, bool bRecurse)
		{
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtility.IsMarkedUpgradable(o))
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			if (this.Manager.ShouldSkipSiteUpgrade(o))
			{
				bRecurse = false;
			}
			bool flag;
			try
			{
				flag = this.ReflexiveCanUpgrade(o);
			}
			catch (SPUpgradeException ex)
			{
				this.Log.ErrorTag(3537040U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): ReflexiveCanUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
				flag = false;
				if (!bRecurse)
				{
					throw;
				}
			}
			if (!flag)
			{
				this.Log.DebugTag(3537041U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Cannot upgrade [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
				this.Log.DebugTag(3537042U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Skip [{0}] NeedsUpgrade.", new object[] { SPUpgradeSession.ObjectTitle(o) }));
				return true;
			}
			bool flag2 = false;
			if (this.Log.ShouldLog(LogLevel.Debug))
			{
				this.Log.DebugTag(21304150U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Getting NeedsUpgrade recursively for [{0}] and its children", new object[] { SPUpgradeSession.ObjectTitle(o) }));
			}
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								if (upgrader.NeedsUpgrade)
								{
									if (this.Log.ShouldLog(LogLevel.Debug))
									{
										this.Log.DebugTag(3537043U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade = true for [{0}] because of upgrader [{1}]", new object[]
										{
											SPUpgradeSession.ObjectTitle(o),
											upgrader.GetType()
										}));
									}
									flag2 = true;
									break;
								}
							}
							if (flag2)
							{
								break;
							}
						}
						if (flag2)
						{
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
			}
			catch (Exception ex2)
			{
				this.Log.ErrorTag(3537044U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex2);
				throw;
			}
			this.Log.DebugTag(3537045U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade [{0}] returned: {1}.", new object[]
			{
				SPUpgradeSession.ObjectTitle(o),
				flag2
			}));
			if (!flag2 && bRecurse)
			{
				SPTree<object> sptree = this.HierarchyManager.Lookup(o);
				if (!sptree.IsGrown)
				{
					this.HierarchyManager.Grow(sptree, this.DelegateManager);
				}
				foreach (SPTree<object> sptree2 in sptree.Branches)
				{
					if (this.ReflexiveNeedsUpgrade(sptree2.Value, bRecurse))
					{
						flag2 = true;
						break;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0601E2ED RID: 123629 RVA: 0x00A700C4 File Offset: 0x00A6E2C4
		internal void NeedsUpgradeFalse(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtility.IsMarkedUpgradable(o))
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			if (this.Log.ShouldLog(LogLevel.Debug))
			{
				this.Log.DebugTag(21304151U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Setting NeedsUpgrade to false recursively for [{0}] and its children", new object[] { SPUpgradeSession.ObjectTitle(o) }));
			}
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								if (this.Log.ShouldLog(LogLevel.Debug))
								{
									this.Log.DebugTag(21304152U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Setting NeedsUpgrade to false for [{0}], Upgrader type {1}", new object[]
									{
										SPUpgradeSession.ObjectTitle(o),
										upgrader.GetType()
									}));
								}
								upgrader.NeedsUpgrade = false;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(3537046U, string.Format(CultureInfo.InvariantCulture, "NeedsUpgradeFalse [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
				throw;
			}
		}

		// Token: 0x0601E2EE RID: 123630 RVA: 0x00A70318 File Offset: 0x00A6E518
		internal void NeedsUpgradeFalsePreviousVersion(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								ISchemaVersioned schemaVersioned = upgrader as ISchemaVersioned;
								if (schemaVersioned != null)
								{
									Version latestTargetSchemaVersionBeforeMajorVersion = SPUtility.GetLatestTargetSchemaVersionBeforeMajorVersion(schemaVersioned.GetType(), 15);
									if (latestTargetSchemaVersionBeforeMajorVersion != null)
									{
										schemaVersioned.SchemaVersion = latestTargetSchemaVersionBeforeMajorVersion;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Exception trying to mark Object [{0}], Type [{1}] for upgrade backwards compatibility mode\n{2}\n", new object[]
				{
					SPUpgradeSession.ObjectTitle(o),
					o.GetType().Name,
					ex.ToString()
				});
				ULS.SendTraceTag(3537047U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
				if (this.Log != null)
				{
					this.Log.ErrorTag(3537048U, text);
				}
				throw;
			}
		}

		// Token: 0x0601E2EF RID: 123631 RVA: 0x00A70520 File Offset: 0x00A6E720
		internal bool NeedsSiteUpgradePreviousVersion(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			bool flag = false;
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(site);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								SPSiteSequence spsiteSequence = upgrader as SPSiteSequence;
								SPMondoSequence spmondoSequence = upgrader as SPMondoSequence;
								if (spsiteSequence != null)
								{
									Version latestTargetSchemaVersionBeforeMajorVersion = SPUtility.GetLatestTargetSchemaVersionBeforeMajorVersion(spsiteSequence.GetType(), 15);
									if (latestTargetSchemaVersionBeforeMajorVersion != null && spsiteSequence.SchemaVersion < latestTargetSchemaVersionBeforeMajorVersion)
									{
										if (this.Log.ShouldLog(LogLevel.Debug))
										{
											this.Log.DebugTag(3537049U, string.Format(CultureInfo.InvariantCulture, "NeedsSiteUpgradePreviousVersion [{0}] true because of upgrader [{1}] sequence version [{2}] < [{3}].", new object[]
											{
												SPUpgradeSession.ObjectTitle(site),
												upgrader.GetType(),
												spsiteSequence.SchemaVersion,
												latestTargetSchemaVersionBeforeMajorVersion
											}));
										}
										flag = true;
										break;
									}
								}
								else if (spmondoSequence != null && spmondoSequence.NeedsUpgrade)
								{
									if (this.Log.ShouldLog(LogLevel.Debug))
									{
										this.Log.DebugTag(3537050U, string.Format(CultureInfo.InvariantCulture, "NeedsSiteUpgradePreviousVersion [{0}] true because of mondo upgrader [{1}].", new object[]
										{
											SPUpgradeSession.ObjectTitle(site),
											upgrader.GetType()
										}));
									}
									flag = true;
									break;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Exception trying to check SPSite {0} for needing upgrade in backwards compatibility mode\n{1}\n", new object[]
				{
					site.DefaultPageUrl,
					ex.ToString()
				});
				ULS.SendTraceTag(3537051U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
				if (this.Log != null)
				{
					this.Log.ErrorTag(3537052U, text);
				}
				throw;
			}
			this.Log.DebugTag(3537053U, string.Format(CultureInfo.InvariantCulture, "NeedsSiteUpgradePreviousVersion [{0}] returned: {1}.", new object[]
			{
				SPUpgradeSession.ObjectTitle(site),
				flag
			}));
			return flag;
		}

		// Token: 0x0601E2F0 RID: 123632 RVA: 0x00A7083C File Offset: 0x00A6EA3C
		internal Dictionary<SPSequence, List<SPAction>> GetKnownUpgradeActionsDict()
		{
			Dictionary<SPSequence, List<SPAction>> dictionary = new Dictionary<SPSequence, List<SPAction>>();
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> allUpgraders = this.DelegateManager.GetAllUpgraders();
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in allUpgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (IUpgrader upgrader in keyValuePair2.Value)
						{
							SPSequence spsequence = (SPSequence)upgrader;
							if (spsequence != null)
							{
								SPActionSequence spactionSequence = spsequence as SPActionSequence;
								if (spactionSequence != null)
								{
									dictionary[spsequence] = spactionSequence.ActionsInternal;
								}
								else
								{
									dictionary[spsequence] = null;
								}
							}
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601E2F1 RID: 123633 RVA: 0x00A70988 File Offset: 0x00A6EB88
		internal string PreviewUpgrade()
		{
			Dictionary<SPSequence, List<SPAction>> knownUpgradeActionsDict = this.GetKnownUpgradeActionsDict();
			StringBuilder stringBuilder = new StringBuilder();
			string text = "UpgradeSequence";
			string text2 = "UpgradeAction";
			string text3 = "Type";
			string text4 = "ActionCount";
			string text5 = "Name";
			string text6 = "DevOwner";
			string text7 = "TestOwner";
			string text8 = "Description";
			string text9 = "TargetSchema";
			string text10 = "FromBuild";
			string text11 = "ToBuild";
			this.EmitTag(stringBuilder, text, false, true, true);
			foreach (KeyValuePair<SPSequence, List<SPAction>> keyValuePair in knownUpgradeActionsDict)
			{
				SPSequence key = keyValuePair.Key;
				List<SPAction> value = keyValuePair.Value;
				this.EmitTag(stringBuilder, text, false, true, false);
				this.EmitElement(stringBuilder, text3, key.Type.ToString());
				this.EmitElement(stringBuilder, text4, ((value == null) ? 0 : value.Count).ToString(CultureInfo.InvariantCulture));
				if (value != null)
				{
					this.EmitTag(stringBuilder, text2, false, true, true);
					foreach (SPAction spaction in value)
					{
						string text12 = "Not Available";
						string text13 = text12;
						string text14 = text12;
						this.EmitTag(stringBuilder, text2, false, true, false);
						this.EmitElement(stringBuilder, text5, spaction.Type.ToString());
						this.EmitElement(stringBuilder, text6, text13);
						this.EmitElement(stringBuilder, text7, text14);
						this.EmitElement(stringBuilder, text8, spaction.Description);
						this.EmitElement(stringBuilder, text9, spaction.TargetSchemaVersion.ToString());
						this.EmitElement(stringBuilder, text10, (spaction.FromBuildVersion == null) ? string.Empty : spaction.FromBuildVersion.ToString());
						this.EmitElement(stringBuilder, text11, (spaction.ToBuildVersion == null) ? string.Empty : spaction.ToBuildVersion.ToString());
						this.EmitTag(stringBuilder, text2, false, false, false);
					}
					this.EmitTag(stringBuilder, text2, false, false, true);
				}
				else
				{
					this.EmitTag(stringBuilder, text2, true, false, true);
				}
				this.EmitTag(stringBuilder, text, false, false, false);
			}
			this.EmitTag(stringBuilder, text, false, false, true);
			return stringBuilder.ToString();
		}

		// Token: 0x0601E2F2 RID: 123634 RVA: 0x00A70BFC File Offset: 0x00A6EDFC
		private void EmitElement(StringBuilder sb, string tag, string content)
		{
			this.EmitTag(sb, tag, false, true, false);
			sb.Append(SPHttpUtility.XmlValueEncode(content));
			this.EmitTag(sb, tag, false, false, false);
		}

		// Token: 0x0601E2F3 RID: 123635 RVA: 0x00A70C24 File Offset: 0x00A6EE24
		private void EmitTag(StringBuilder sb, string tag, bool singleElement, bool openElement, bool collection)
		{
			if (collection)
			{
				tag += "s";
			}
			if (singleElement)
			{
				sb.Append(string.Format(CultureInfo.InvariantCulture, "<{0}/>", new object[] { tag }));
				return;
			}
			if (openElement)
			{
				sb.Append(string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[] { tag }));
				return;
			}
			sb.Append(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[] { tag }));
		}

		// Token: 0x0601E2F4 RID: 123636 RVA: 0x00A70CB4 File Offset: 0x00A6EEB4
		private void BeginPercentageUpdate(double ratio)
		{
			if (this.InActionExecution || this.TotalPercentage == 0)
			{
				return;
			}
			this.Log.VerboseTag(3537054U, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: Begin Percentage Update [{0}], InActionExecution = [{1}]", new object[] { ratio, this.InActionExecution }));
			this.PreviousPercentage = this.Percentage;
			this.CurrentPhasePercentage = ratio * (double)this.TotalPercentage;
			this.CurrentStep = 0U;
			this.TotalSteps = 1U;
		}

		// Token: 0x0601E2F5 RID: 123637 RVA: 0x00A70D3C File Offset: 0x00A6EF3C
		private void EndPercentageUpdate(double ratio)
		{
			this.Log.VerboseTag(3537055U, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: End Percentage Update [{0}], InActionExecution = [{1}]", new object[] { ratio, this.InActionExecution }));
			if (this.InActionExecution || this.TotalPercentage == 0)
			{
				return;
			}
			if (this.Percentage > this.PreviousPercentage + ratio * (double)this.TotalPercentage)
			{
				this.Log.VerboseTag(3537056U, string.Format(CultureInfo.InvariantCulture, "Total Percentage mismatch [{0}], [{1}], [{2}]", new object[] { this.Percentage, this.PreviousPercentage, ratio }));
			}
			if (this.CurrentPhasePercentage != ratio * (double)this.TotalPercentage)
			{
				this.Log.VerboseTag(3537057U, string.Format(CultureInfo.InvariantCulture, "Current phase Percentage mismatch [{0}], [{1}]", new object[] { this.CurrentPhasePercentage, ratio }));
			}
			this.Percentage = this.PreviousPercentage + ratio * (double)this.TotalPercentage;
			if (this.Percentage > 100.0000001)
			{
				this.Log.VerboseTag(3537058U, string.Format(CultureInfo.InvariantCulture, "Overall percentage [{0}] is larger than 100", new object[] { this.Percentage }));
				this.Percentage = 100.0;
			}
			this.ProgressUpdateEventHandlerMethod(this, new SPProgressUpdateEventArgs(this.ToString(), this.Percentage));
		}

		// Token: 0x0601E2F6 RID: 123638 RVA: 0x00A70ECE File Offset: 0x00A6F0CE
		internal void SetOverallProgressPercentage(double percentage)
		{
			this.Percentage = percentage;
			this.ProgressUpdateEventHandlerMethod(this, new SPProgressUpdateEventArgs(this.ToString(), this.Percentage));
		}

		// Token: 0x0601E2F7 RID: 123639 RVA: 0x00A70EF0 File Offset: 0x00A6F0F0
		internal void MainUpgradeStartsNow(bool farmInplaceUpgrade)
		{
			if (this.TotalPercentage != 0)
			{
				this.Log.VerboseTag(3537059U, string.Format(CultureInfo.InvariantCulture, "Main upgrade phase has already been started. Log a bug", new object[0]));
			}
			if (farmInplaceUpgrade)
			{
				this.TotalPercentage = this.m_percentageMainUpgrade;
				return;
			}
			this.TotalPercentage = 100;
		}

		// Token: 0x0601E2F8 RID: 123640 RVA: 0x00A70F44 File Offset: 0x00A6F144
		private void PercentageFinished()
		{
			this.LastUpdateTime = DateTime.Now;
			this.CurrentObject = null;
			this.CurrentDelegate = null;
			this.CurrentStep = 0U;
			this.TotalSteps = 0U;
			this.CurrentPhasePercentage = 0.0;
			this.PreviousPercentage = this.Percentage;
			this.SetOverallProgressPercentage(100.0);
		}

		// Token: 0x0601E2F9 RID: 123641 RVA: 0x00A70FA4 File Offset: 0x00A6F1A4
		private void SetRootObjectRatio(SPTree<object> root)
		{
			double ratio = root.Ratio;
			if (root.Value is SPContentDatabase)
			{
				root.Ratio *= 0.3;
			}
			else
			{
				root.Ratio *= 0.05;
			}
			this.Log.VerboseTag(3537088U, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Root Object [{2}], Type = [{3}]", new object[]
			{
				root.Ratio,
				ratio,
				root.Value,
				root.Value.GetType()
			}));
		}

		// Token: 0x0601E2FA RID: 123642 RVA: 0x00A71048 File Offset: 0x00A6F248
		private void SetBranchObjectRatio(SPTree<object> root, double original)
		{
			Type[] array = new Type[]
			{
				typeof(SPServer),
				typeof(SPWebServiceInstance),
				typeof(SPWebService),
				typeof(SPWebApplication),
				typeof(SPContentDatabase),
				typeof(SPSite),
				typeof(SPWeb)
			};
			int num = 0;
			int num2 = 0;
			Type type = null;
			foreach (SPTree<object> sptree in root.Branches)
			{
				Type type2 = sptree.Value.GetType();
				if (type == null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (type2 == array[i])
						{
							type = type2;
							break;
						}
					}
				}
				if (type != null && type2 == type)
				{
					num2++;
				}
				ISPTreeGraft isptreeGraft = sptree.Value as ISPTreeGraft;
				if (isptreeGraft != null)
				{
					num += isptreeGraft.Count;
					num2 += isptreeGraft.Count;
				}
				num++;
			}
			foreach (SPTree<object> sptree2 in root.Branches)
			{
				Type type3 = sptree2.Value.GetType();
				if (type != null && num2 != num)
				{
					if (array.Contains(type3))
					{
						sptree2.Ratio = (original - root.Ratio) * 0.95 / (double)num2;
						this.Log.VerboseTag(3537089U, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Branch Object [{2}], Type [{3}] as one of the {4} favored objects.", new object[]
						{
							sptree2.Ratio,
							original - root.Ratio,
							sptree2.Value,
							type3,
							num2
						}));
					}
					else
					{
						sptree2.Ratio = (original - root.Ratio) * 0.05 / (double)(num - num2);
						this.Log.VerboseTag(3537090U, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Branch Object [{2}], Type [{3}] as one of the {4} non favored objects.", new object[]
						{
							sptree2.Ratio,
							original - root.Ratio,
							sptree2.Value,
							type3,
							num - num2
						}));
					}
				}
				else
				{
					sptree2.Ratio = (original - root.Ratio) / (double)num;
					this.Log.VerboseTag(3537091U, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Branch Object [{2}], Type [{3}] as one of the {4} objects.", new object[]
					{
						sptree2.Ratio,
						original - root.Ratio,
						sptree2.Value,
						type3,
						num
					}));
				}
			}
		}

		// Token: 0x0601E2FB RID: 123643 RVA: 0x00A71394 File Offset: 0x00A6F594
		internal void Upgrade(object o, bool bRecurse)
		{
			if (this.m_global)
			{
				throw new InvalidOperationException("The global session cannot be used to perform an upgrade operation.");
			}
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtility.IsMarkedUpgradable(o))
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			this.Log.DebugTag(3537092U, "Entering upgrade for [{0}]", new object[] { SPUpgradeSession.ObjectTitle(o) });
			SPChronoMeter spchronoMeter = new SPChronoMeter(SPChronoMeter.Resolution.Seconds);
			try
			{
				if (this.Manager.ShouldObjectBeExcluded(o))
				{
					this.Log.DebugTag(8439616U, "Skipping calling CanUpgrade as Object is excluded from this upgrade session: [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) });
					bool flag = false;
				}
				else
				{
					bool flag;
					try
					{
						flag = this.ReflexiveCanUpgrade(o);
					}
					catch (SPUpgradeException ex)
					{
						this.Log.ErrorTag(3537093U, string.Format(CultureInfo.InvariantCulture, "ReflexiveCanUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
						flag = false;
						if (!bRecurse)
						{
							throw;
						}
					}
					if (!flag)
					{
						this.Log.ErrorTag(3537094U, string.Format(CultureInfo.InvariantCulture, "Cannot upgrade [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
						this.Log.DebugTag(3537095U, string.Format(CultureInfo.InvariantCulture, "Skip upgrading [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
						return;
					}
				}
				SPTree<object> sptree = this.HierarchyManager.Lookup(o);
				this.Log.DebugTag(3537096U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsGrown={1} IsRoot={2} IsLeaf={3}.", new object[]
				{
					SPUpgradeSession.ObjectTitle(o),
					sptree.IsGrown,
					sptree.IsRoot,
					sptree.IsLeaf
				}));
				try
				{
					this.ContextObjectStack.Push(SPUpgradeSession.ObjectTitle(o));
					double ratio = sptree.Ratio;
					if (bRecurse)
					{
						this.SetRootObjectRatio(sptree);
					}
					this.BeginPercentageUpdate(sptree.Ratio);
					bool flag2 = false;
					if (this.Manager.ShouldObjectBeExcluded(o))
					{
						this.Log.DebugTag(6821513U, "Skipping calling NeedsUpgrade as Object is excluded from this upgrade session: [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) });
					}
					else
					{
						flag2 = this.ReflexiveNeedsUpgrade(o, false);
					}
					if (this.Manager.ShouldSkipSiteUpgrade(o))
					{
						this.Log.DebugTag(7382106U, "Object is of type Database [{0}] with SkipSiteUpgrade flag passed. Marking Recurse as False as Site Upgrade needs to be skipped.", new object[] { SPUpgradeSession.ObjectTitle(o) });
						bRecurse = false;
					}
					if (flag2)
					{
						this.Log.DebugTag(3537097U, string.Format(CultureInfo.InvariantCulture, "Upgrading [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
						try
						{
							try
							{
								this.UpdateSPObjectStatus(o);
								List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
								if (!this.RunPreUpgraders(o, upgraders))
								{
									return;
								}
								if (!this.RunUpgraders(o, upgraders))
								{
									return;
								}
								if (!this.RunPostUpgraders(o, upgraders))
								{
									return;
								}
								this.ReflexiveNeedsUpgradeFalse(o);
								if (bRecurse)
								{
									this.HierarchyManager.Grow(sptree, this.DelegateManager);
								}
							}
							catch (Exception ex2)
							{
								this.Log.ErrorTag(3537107U, string.Format(CultureInfo.InvariantCulture, "Upgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex2);
								throw;
							}
							goto IL_03C8;
						}
						finally
						{
							this.Log.DebugTag(3537108U, string.Format(CultureInfo.InvariantCulture, "Elapsed time upgrading [{0}]: {1}.", new object[]
							{
								SPUpgradeSession.ObjectTitle(o),
								spchronoMeter.Elapsed
							}));
						}
					}
					this.Log.DebugTag(3537109U, string.Format(CultureInfo.InvariantCulture, "Skip upgrading as object [{0}] does not need upgrade.", new object[] { SPUpgradeSession.ObjectTitle(o) }));
					IL_03C8:
					this.Invalidate(o);
					if (bRecurse)
					{
						this.RunRecursiveUpgrade(o, flag2, sptree, ratio, spchronoMeter);
					}
					else
					{
						this.EndPercentageUpdate(sptree.Ratio);
						if (ratio > sptree.Ratio)
						{
							this.BeginPercentageUpdate(ratio - sptree.Ratio);
							this.EndPercentageUpdate(ratio - sptree.Ratio);
						}
					}
				}
				finally
				{
					this.ContextObjectStack.Pop();
				}
			}
			finally
			{
				this.Log.DebugTag(3537115U, "Exiting upgrade for [{0}].  Elapsed Time=[{1}]", new object[]
				{
					SPUpgradeSession.ObjectTitle(o),
					spchronoMeter.Elapsed
				});
			}
		}

		// Token: 0x0601E2FC RID: 123644 RVA: 0x00A718B8 File Offset: 0x00A6FAB8
		private void UpdateSPObjectStatus(object o)
		{
			SPPersistedObject obj = o as SPPersistedObject;
			if (obj == null)
			{
				return;
			}
			try
			{
				if (SPGlobal.IsSPO && (obj is SPWebApplication || obj is SPWebService))
				{
					this.Log.InfoTag(17052436U, string.Format(CultureInfo.InvariantCulture, "Skipping updating SPStatus for PersistedUpgradableObject: {0}. Upgrade will continue without SPStatus change to Upgrading.", new object[] { obj.ToString() }));
				}
				else
				{
					SPObjectStatus status = obj.Status;
					this.Log.InfoTag(17052437U, string.Format(CultureInfo.InvariantCulture, "Updating state for PersistedUpgradableObject: {0}.  This object's current status is {1}. Setting it to Upgrading.", new object[]
					{
						obj.ToString(),
						status
					}));
					obj.RunWithConcurrencyRetries(delegate
					{
						obj.Status = SPObjectStatus.Upgrading;
						obj.Update();
					});
				}
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				this.Log.InfoTag(17052438U, string.Format(CultureInfo.InvariantCulture, "An attempt to mark the object, {0}, as upgrading has failed with a concurrency exception.  One attempt will be made to retry the operation. Exception info: {1}", new object[]
				{
					obj.ToString(),
					ex
				}));
				obj = obj.Farm.GetObject(obj.Id);
				obj.RunWithConcurrencyRetries(delegate
				{
					obj.Status = SPObjectStatus.Upgrading;
					obj.Update();
				});
			}
		}

		// Token: 0x0601E2FD RID: 123645 RVA: 0x00A71A54 File Offset: 0x00A6FC54
		private bool RunPreUpgraders(object o, List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass)
		{
			uint num = 0U;
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in lstClass)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (IUpgrader upgrader in keyValuePair2.Value)
						{
							try
							{
								this.Log.DebugTag(3537098U, "Entering IUpgrader.PreUpgrade() for upgrader [{0}] on object [{1}]", new object[]
								{
									upgrader,
									SPUpgradeSession.ObjectTitle(o)
								});
								upgrader.PreUpgrade();
								SPActionSequence spactionSequence = upgrader as SPActionSequence;
								if (spactionSequence != null)
								{
									num += (uint)spactionSequence.TotalSteps;
								}
							}
							catch (Exception ex)
							{
								if (upgrader.ContinueOnFailure)
								{
									this.Log.ErrorTag(3537099U, string.Format(CultureInfo.InvariantCulture, "Pre-Upgrade [{0}] failed. {1} has the ContinueOnFailure bit set. Moving on to the next object in sequence. Exception: {2}", new object[]
									{
										SPUpgradeSession.ObjectTitle(o),
										upgrader,
										ex
									}), ex);
									return false;
								}
								throw;
							}
							finally
							{
								this.Log.DebugTag(3537100U, "Exiting IUpgrader.PreUpgrade() for upgrader [{0}] on object [{1}]", new object[]
								{
									upgrader,
									SPUpgradeSession.ObjectTitle(o)
								});
							}
						}
					}
				}
			}
			if (num > 0U)
			{
				this.TotalSteps = num;
				this.Update();
			}
			return true;
		}

		// Token: 0x0601E2FE RID: 123646 RVA: 0x00A71CB0 File Offset: 0x00A6FEB0
		private bool RunUpgraders(object o, List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass)
		{
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in lstClass)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (IUpgrader upgrader in keyValuePair2.Value)
						{
							try
							{
								this.Log.DebugTag(3537101U, "Entering IUpgrader.Upgrade() for upgrader [{0}] on object [{1}]", new object[]
								{
									upgrader,
									SPUpgradeSession.ObjectTitle(o)
								});
								SPDelegate.Current = (SPDelegate)upgrader;
								upgrader.Upgrade();
							}
							catch (Exception ex)
							{
								if (upgrader.ContinueOnFailure)
								{
									this.Log.ErrorTag(3537102U, string.Format(CultureInfo.InvariantCulture, "Upgrade [{0}] failed. {1} has the ContinueOnFailure bit set. Moving on to the next object in sequence. Exception {2}.", new object[]
									{
										SPUpgradeSession.ObjectTitle(o),
										upgrader,
										ex
									}), ex);
									return false;
								}
								throw;
							}
							finally
							{
								SPDelegate.Current = null;
								this.Log.DebugTag(3537103U, "Exiting IUpgrader.Upgrade() for upgrader [{0}] on object [{1}]", new object[]
								{
									upgrader,
									SPUpgradeSession.ObjectTitle(o)
								});
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0601E2FF RID: 123647 RVA: 0x00A71EF0 File Offset: 0x00A700F0
		private bool RunPostUpgraders(object o, List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass)
		{
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in lstClass)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (IUpgrader upgrader in keyValuePair2.Value)
						{
							try
							{
								this.Log.DebugTag(3537104U, "Entering IUpgrader.PostUpgrade() for upgrader [{0}] on object [{1}]", new object[]
								{
									upgrader,
									SPUpgradeSession.ObjectTitle(o)
								});
								upgrader.PostUpgrade();
							}
							catch (Exception ex)
							{
								if (upgrader.ContinueOnFailure)
								{
									this.Log.ErrorTag(3537105U, string.Format(CultureInfo.InvariantCulture, "Post-Upgrade [{0}] failed. {1} has the ContinueOnFailure bit set. Moving on to the next object in sequence. Exception: {2}", new object[]
									{
										SPUpgradeSession.ObjectTitle(o),
										upgrader,
										ex
									}), ex);
									return false;
								}
								throw;
							}
							finally
							{
								this.Log.DebugTag(3537106U, "Exiting IUpgrader.PostUpgrade() for upgrader [{0}] on object [{1}]", new object[]
								{
									upgrader,
									SPUpgradeSession.ObjectTitle(o)
								});
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0601E300 RID: 123648 RVA: 0x00A7211C File Offset: 0x00A7031C
		private void RunRecursiveUpgrade(object o, bool bNeedsUpgrade, SPTree<object> root, double rootRatioOrg, SPChronoMeter chronoMeter)
		{
			if (root == null)
			{
				throw new ArgumentNullException("root");
			}
			try
			{
				this.Log.DebugTag(3537110U, "Begin processing children of [{0}] for upgrade.", new object[] { SPUpgradeSession.ObjectTitle(o) });
				int num = 0;
				do
				{
					try
					{
						if (num == 0 && !root.IsGrown)
						{
							this.HierarchyManager.Grow(root, this.DelegateManager);
						}
						else if (num > 0)
						{
							this.Log.DebugTag(9261072U, "Begin grafting tree for children of [{0}] for upgrade [Iteration={1}].", new object[]
							{
								SPUpgradeSession.ObjectTitle(o),
								num
							});
							this.HierarchyManager.GraftTree(root, this.DelegateManager);
						}
					}
					catch (Exception ex)
					{
						this.Log.ErrorTag(3537111U, string.Format(CultureInfo.InvariantCulture, "Grow [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(root) }), ex);
						throw;
					}
					this.HierarchyManager.PrintBranchValues(root);
					if (num == 0 || (num == 0 && root.Graft != null) || (num == 0 && root.Value is ISPTreeGraft))
					{
						this.EndPercentageUpdate(root.Ratio);
					}
					int count = root.Branches.Count;
					int num2 = 0;
					if (count > 0)
					{
						this.SetBranchObjectRatio(root, rootRatioOrg);
						foreach (SPTree<object> sptree in root.Branches)
						{
							num2++;
							this.Log.VerboseTag(3537112U, string.Format(CultureInfo.InvariantCulture, "Upgrading object {0} [{1}] of {2} under [{3}].", new object[]
							{
								num2,
								SPUpgradeSession.ObjectTitle(sptree.Value),
								count,
								SPUpgradeSession.ObjectTitle(o)
							}));
							if (sptree.Value is SPSite)
							{
								this.SiteRatio = sptree.Ratio;
								this.BeginPercentageUpdate(this.SiteRatio);
							}
							this.ReflexiveUpgrade(sptree.Value, true);
							if (sptree.Value is SPSite)
							{
								this.EndPercentageUpdate(this.SiteRatio);
							}
						}
						if (!root.IsLeaf && bNeedsUpgrade)
						{
							this.Log.DebugTag(3537113U, string.Format(CultureInfo.InvariantCulture, "Elapsed time upgrading all objects under [{0}]: {1}.", new object[]
							{
								SPUpgradeSession.ObjectTitle(o),
								chronoMeter.Elapsed
							}));
						}
					}
					else if (rootRatioOrg > root.Ratio)
					{
						this.BeginPercentageUpdate(rootRatioOrg - root.Ratio);
						this.EndPercentageUpdate(rootRatioOrg - root.Ratio);
					}
					num++;
				}
				while (root.Graft != null && root.Graft.CanGraft);
			}
			finally
			{
				this.Log.DebugTag(3537114U, "End processing children of [{0}] for upgrade.", new object[] { SPUpgradeSession.ObjectTitle(o) });
			}
		}

		// Token: 0x0601E301 RID: 123649 RVA: 0x00A72444 File Offset: 0x00A70644
		internal void FinalizeUpgrade(object o, bool bRecurse)
		{
			if (this.m_global)
			{
				throw new InvalidOperationException("The global session cannot be used to perform an upgrade operation.");
			}
			if (o == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtility.IsMarkedUpgradable(o))
			{
				throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute", new object[0]));
			}
			SPChronoMeter spchronoMeter = new SPChronoMeter(SPChronoMeter.Resolution.Seconds);
			if (this.Manager.ShouldObjectBeExcluded(o))
			{
				this.Log.DebugTag(8439617U, "Skipping calling CanUpgrade as Object is excluded from this upgrade session: [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) });
				bool flag = false;
			}
			else
			{
				bool flag;
				try
				{
					flag = this.ReflexiveCanUpgrade(o);
				}
				catch (SPUpgradeException ex)
				{
					this.Log.ErrorTag(3537116U, string.Format(CultureInfo.InvariantCulture, "ReflexiveCanUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
					flag = false;
					if (!bRecurse)
					{
						throw;
					}
				}
				if (!flag)
				{
					this.Log.DebugTag(3537117U, string.Format(CultureInfo.InvariantCulture, "Cannot upgrade [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
					this.Log.DebugTag(3537118U, string.Format(CultureInfo.InvariantCulture, "Skip upgrading [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
					return;
				}
			}
			SPTree<object> sptree = this.HierarchyManager.Lookup(o);
			this.Log.DebugTag(3537119U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsGrown={1} IsRoot={2} IsLeaf={3}.", new object[]
			{
				SPUpgradeSession.ObjectTitle(o),
				sptree.IsGrown,
				sptree.IsRoot,
				sptree.IsLeaf
			}));
			this.Log.DebugTag(3537120U, string.Format(CultureInfo.InvariantCulture, "Finalize Upgrading [{0}].", new object[] { SPUpgradeSession.ObjectTitle(o) }));
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = this.DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								upgrader.FinalizeUpgrade();
							}
						}
					}
				}
				if (!sptree.IsGrown)
				{
					this.HierarchyManager.Grow(sptree, this.DelegateManager);
				}
				this.Invalidate(o);
			}
			catch (Exception ex2)
			{
				this.Log.ErrorTag(3537121U, string.Format(CultureInfo.InvariantCulture, "FinalizeUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex2);
				throw;
			}
			finally
			{
				this.Log.DebugTag(3537122U, string.Format(CultureInfo.InvariantCulture, "Elapsed time finalize upgrading [{0}]: {1}.", new object[]
				{
					SPUpgradeSession.ObjectTitle(o),
					spchronoMeter.Elapsed
				}));
			}
			if (bRecurse)
			{
				try
				{
					if (!sptree.IsGrown)
					{
						this.HierarchyManager.Grow(sptree, this.DelegateManager);
					}
				}
				catch (Exception ex3)
				{
					this.Log.ErrorTag(3537123U, string.Format(CultureInfo.InvariantCulture, "Grow [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(sptree) }), ex3);
					throw;
				}
				this.HierarchyManager.PrintBranchValues(sptree);
				foreach (SPTree<object> sptree2 in sptree.Branches)
				{
					this.ReflexiveFinalizeUpgrade(sptree2.Value, bRecurse);
				}
			}
		}

		// Token: 0x0601E302 RID: 123650 RVA: 0x00A72918 File Offset: 0x00A70B18
		public void Invalidate(object o)
		{
			this.DelegateManager.Invalidate(o);
			this.HierarchyManager.Invalidate(o);
		}

		// Token: 0x0601E303 RID: 123651 RVA: 0x00A72932 File Offset: 0x00A70B32
		internal void StopEventHandlerMethod(object sender, EventArgs args)
		{
			if (this.StopEvent != null)
			{
				this.StopEvent(this, args);
			}
		}

		// Token: 0x0601E304 RID: 123652 RVA: 0x00A7294C File Offset: 0x00A70B4C
		internal void ProgressUpdateEventHandlerMethod(object sender, SPProgressUpdateEventArgs args)
		{
			if (args.TotalSteps > 0U)
			{
				this.Log.VerboseTag(3538944U, string.Concat(new object[] { "[", args.Feature, "] Running ", args.CurrentStep, " of ", args.TotalSteps, " steps" }));
				this.LastUpdateTime = DateTime.Now;
				this.CurrentObject = args.Feature;
				this.CurrentDelegate = sender.GetType().Name;
				this.CurrentStep += 1U;
				SPUpgradeSiteSession spupgradeSiteSession = this as SPUpgradeSiteSession;
				if (spupgradeSiteSession != null && spupgradeSiteSession.HasRootUpgradeSession)
				{
					spupgradeSiteSession.RootUpgradeSession.CurrentObject = this.CurrentObject;
					spupgradeSiteSession.RootUpgradeSession.CurrentDelegate = this.CurrentDelegate;
				}
				this.Log.DebugTag(3538945U, string.Format(CultureInfo.InvariantCulture, "UPGRADE PROGRESS: current object = [{0}], current sequence = [{1}], action {2} out of total {3}", new object[] { this.CurrentObject, this.CurrentDelegate, this.CurrentStep, this.TotalSteps }));
				this.Percentage = this.PreviousPercentage + this.CurrentStep / this.TotalSteps * this.CurrentPhasePercentage;
				if (this.Percentage > 100.0)
				{
					this.Log.VerboseTag(20533838U, string.Format(CultureInfo.InvariantCulture, "Overall percentage [{0}] is larger than 100", new object[] { this.Percentage }));
					this.Percentage = 100.0;
				}
			}
			this.Log.DebugTag(3538946U, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: {0:F8}% done, Total Elapsed Time {1}.", new object[] { this.Percentage, this.ElapsedTime }));
			this.Update();
			this.RefreshChronoMeter.Start();
			if (this.ProgressUpdateEvent != null)
			{
				this.ProgressUpdateEvent(sender, args);
			}
		}

		// Token: 0x0601E305 RID: 123653 RVA: 0x00A72B70 File Offset: 0x00A70D70
		internal bool ReflexiveCanUpgrade(object o)
		{
			IUpgradable upgradable = o as IUpgradable;
			if (upgradable != null)
			{
				try
				{
					return upgradable.CanUpgrade;
				}
				catch (Exception ex)
				{
					this.Log.ErrorTag(3538947U, string.Format(CultureInfo.InvariantCulture, "IUpgradable.CanUpgrade [{0}] failed.", new object[] { SPUpgradeSession.ObjectTitle(o) }), ex);
					return false;
				}
			}
			return this.CanUpgrade(o);
		}

		// Token: 0x0601E306 RID: 123654 RVA: 0x00A72BE0 File Offset: 0x00A70DE0
		internal TriState ReflexiveIsBackwardsCompatible(object o, bool bRecurse)
		{
			IUpgradable2 upgradable = o as IUpgradable2;
			IEnumerable enumerable = o as IEnumerable;
			bool flag = true;
			bool flag2 = enumerable != null;
			TriState triState = TriState.True;
			if (flag2)
			{
				flag = SPUtility.IsMarkedUpgradable(o);
			}
			if (flag)
			{
				try
				{
					if (upgradable != null)
					{
						triState = upgradable.IsBackwardsCompatible;
					}
					else
					{
						triState = this.IsBackwardsCompatible(o, bRecurse);
					}
					return triState;
				}
				finally
				{
					this.DisposeObject(o);
				}
			}
			if (flag2)
			{
				foreach (object obj in enumerable)
				{
					if (obj != null)
					{
						TriState triState2 = this.ReflexiveIsBackwardsCompatible(obj, bRecurse);
						if (triState2 == TriState.NA)
						{
							triState = TriState.NA;
							break;
						}
						if (triState2 == TriState.False)
						{
							triState = TriState.False;
						}
					}
				}
			}
			return triState;
		}

		// Token: 0x0601E307 RID: 123655 RVA: 0x00A72CAC File Offset: 0x00A70EAC
		internal bool ReflexiveNeedsUpgrade(object o, bool bRecurse)
		{
			IUpgradable upgradable = o as IUpgradable;
			IEnumerable enumerable = o as IEnumerable;
			bool flag = true;
			bool flag2 = enumerable != null;
			bool flag3 = false;
			if (flag2)
			{
				flag = SPUtility.IsMarkedUpgradable(o);
			}
			if (flag)
			{
				try
				{
					if (upgradable != null && !bRecurse)
					{
						flag3 = upgradable.NeedsUpgrade;
					}
					else
					{
						flag3 = this.NeedsUpgrade(o, bRecurse);
					}
					return flag3;
				}
				finally
				{
					this.DisposeObject(o);
				}
			}
			if (flag2)
			{
				foreach (object obj in enumerable)
				{
					if (obj != null && this.ReflexiveNeedsUpgrade(obj, bRecurse))
					{
						flag3 = true;
						break;
					}
				}
			}
			return flag3;
		}

		// Token: 0x0601E308 RID: 123656 RVA: 0x00A72D70 File Offset: 0x00A70F70
		private void ReflexiveNeedsUpgradeFalse(object o)
		{
			IUpgradable upgradable = o as IUpgradable;
			IUpgradable2 upgradable2 = o as IUpgradable2;
			if (upgradable != null)
			{
				upgradable.NeedsUpgrade = false;
				if (upgradable2 != null)
				{
					upgradable2.IsBackwardsCompatible = TriState.True;
				}
				this.Log.DebugTag(3538954U, string.Format(CultureInfo.InvariantCulture, "[{0}] NeedsUpgrade = FALSE.", new object[] { SPUpgradeSession.ObjectTitle(o) }));
				SPPersistedObject sppersistedObject = o as SPPersistedObject;
				if (sppersistedObject != null && sppersistedObject.PersistedStoreProvider != null)
				{
					sppersistedObject.Uncache();
					return;
				}
			}
			else
			{
				this.NeedsUpgradeFalse(o);
			}
		}

		// Token: 0x0601E309 RID: 123657 RVA: 0x00A72DF8 File Offset: 0x00A70FF8
		private void ReflexiveUpgrade(object o, bool bRecurse)
		{
			IUpgradable upgradable = o as IUpgradable;
			IEnumerable enumerable = o as IEnumerable;
			ICollection collection = o as ICollection;
			bool flag = true;
			bool flag2 = enumerable != null;
			bool flag3 = collection != null;
			if (flag2)
			{
				flag = SPUtility.IsMarkedUpgradable(o);
			}
			if (flag)
			{
				try
				{
					if (upgradable != null)
					{
						upgradable.Upgrade(bRecurse);
					}
					else
					{
						this.Upgrade(o, bRecurse);
					}
					return;
				}
				finally
				{
					this.DisposeObject(o);
				}
			}
			if (flag2)
			{
				if (!flag3)
				{
					throw new InvalidOperationException("upgrade framework does not support an enumerable object that is not a collection.");
				}
				int num = 0;
				int count = collection.Count;
				double num2 = 0.0;
				SPTree<object> sptree = this.HierarchyManager.Lookup(o);
				if (count > 0)
				{
					num2 = sptree.Ratio / (double)count;
					sptree.Ratio = num2;
					this.Log.VerboseTag(3538957U, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: Adjusting ratio on tree nodes collection, root = [{0}], Count = [{1}], Root ratio = [{2}], Ratio Adjustment = [{3}]", new object[] { sptree, count, sptree.Ratio, num2 }));
				}
				else
				{
					this.Log.VerboseTag(3538958U, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: Empty collection encountered. No further upgrade needed for [{0}]. Update the percentage raio [{1}].", new object[] { sptree, sptree.Ratio }));
					this.BeginPercentageUpdate(sptree.Ratio);
					this.EndPercentageUpdate(sptree.Ratio);
				}
				foreach (object obj in enumerable)
				{
					num++;
					if (obj != null)
					{
						this.Log.DebugTag(3538959U, string.Format(CultureInfo.InvariantCulture, "Upgrading collection of {2}, no.{0} out of {1}.", new object[]
						{
							num,
							count,
							obj.GetType()
						}));
						this.HierarchyManager.AddNextLevelObject(o, obj);
						SPTree<object> sptree2 = this.HierarchyManager.Lookup(obj);
						sptree2.Ratio = num2;
						this.ReflexiveUpgrade(obj, bRecurse);
					}
				}
			}
		}

		// Token: 0x0601E30A RID: 123658 RVA: 0x00A73040 File Offset: 0x00A71240
		private void ReflexiveFinalizeUpgrade(object o, bool bRecurse)
		{
			IEnumerable enumerable = o as IEnumerable;
			bool flag = true;
			bool flag2 = enumerable != null;
			if (flag2)
			{
				flag = SPUtility.IsMarkedUpgradable(o);
			}
			if (flag)
			{
				try
				{
					this.FinalizeUpgrade(o, bRecurse);
					return;
				}
				finally
				{
					this.DisposeObject(o);
				}
			}
			if (flag2)
			{
				foreach (object obj in enumerable)
				{
					if (obj != null)
					{
						this.ReflexiveFinalizeUpgrade(obj, bRecurse);
					}
				}
			}
		}

		// Token: 0x0601E30B RID: 123659 RVA: 0x00A730DC File Offset: 0x00A712DC
		internal void ConsoleProgressUpdate(object sender, SPProgressUpdateEventArgs args)
		{
			try
			{
				if (this._originalRow == -1)
				{
					this._originalRow = Console.CursorTop;
				}
				Console.SetCursorPosition(0, this._originalRow);
				string text = string.Format(CultureInfo.InvariantCulture, "{0:F2}% : {1}", new object[] { this.Percentage, this.RootObjectTitle });
				Console.Write(text);
				Console.OpenStandardOutput().Flush();
				Thread.Sleep(50);
				if (this.Percentage == 100.0)
				{
					Console.WriteLine();
					Console.WriteLine(SPResource.GetString("FinalizeUpgradeTaskDisplayLabel", new object[0]));
					Console.WriteLine();
				}
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x0601E30C RID: 123660 RVA: 0x00A731A0 File Offset: 0x00A713A0
		private static string SanitizeCommandLine(string input)
		{
			string[] array = input.Split(new char[] { ' ', '"', '\'', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			foreach (string text in array)
			{
				if (flag)
				{
					stringBuilder.Append("******");
					flag = false;
				}
				else
				{
					stringBuilder.Append(text);
				}
				if (string.Compare("-password", text, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("-pwd", text, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("-apidpwd", text, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("-passphrase", text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
				}
				stringBuilder.Append(" ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601E30D RID: 123661 RVA: 0x00A73251 File Offset: 0x00A71451
		internal virtual void IncrementErrorCount()
		{
			this.m_errors++;
		}

		// Token: 0x0601E30E RID: 123662 RVA: 0x00A73261 File Offset: 0x00A71461
		internal virtual void IncrementWarningCount()
		{
			this.m_warnings++;
		}

		// Token: 0x0601E30F RID: 123663 RVA: 0x00A73271 File Offset: 0x00A71471
		internal virtual void AddToErrorsList(string error)
		{
			if (this.ErrorList.Count <= 30)
			{
				if (this.ErrorList.Count == 30)
				{
					this.ErrorList.Add(null);
					return;
				}
				this.ErrorList.Add(this.TrimStackTrace(error));
			}
		}

		// Token: 0x0601E310 RID: 123664 RVA: 0x00A732B0 File Offset: 0x00A714B0
		internal string TrimStackTrace(string message)
		{
			string text = "(\\r\\n)?\\s+at\\s(.*?)(\\.)(.*?)\\((.*?)\\)";
			message = Regex.Replace(message, text, "");
			message = Regex.Replace(message, "(\\r\\n)", "");
			return message;
		}

		// Token: 0x0601E311 RID: 123665 RVA: 0x00A732E4 File Offset: 0x00A714E4
		private void DisposeObject(object o)
		{
			IDisposable disposable = o as IDisposable;
			if (disposable != null)
			{
				this.Log.DebugTag(3538961U, string.Format(CultureInfo.InvariantCulture, "Disposing [{0}].", new object[] { SPUpgradeSession.ObjectTitle(disposable) }));
				try
				{
					if (!(o is SPConfigurationDatabase))
					{
						disposable.Dispose();
					}
				}
				catch (Exception ex)
				{
					this.Log.WarningTag(3538962U, ex.ToString());
				}
			}
		}

		// Token: 0x0401925F RID: 103007
		private const int MaxUpdateFrequency = 5;

		// Token: 0x04019260 RID: 103008
		[Persisted]
		private string m_server;

		// Token: 0x04019261 RID: 103009
		[Persisted]
		private string m_process;

		// Token: 0x04019262 RID: 103010
		[Persisted]
		private int m_pid;

		// Token: 0x04019263 RID: 103011
		[Persisted]
		private int m_tid;

		// Token: 0x04019264 RID: 103012
		[Persisted]
		private DateTime m_dtStart;

		// Token: 0x04019265 RID: 103013
		[Persisted]
		private DateTime m_dtLastUpdate;

		// Token: 0x04019266 RID: 103014
		[Persisted]
		private string m_commandline;

		// Token: 0x04019267 RID: 103015
		[Persisted]
		private string m_logfile;

		// Token: 0x04019268 RID: 103016
		[Persisted]
		private string m_errorfile;

		// Token: 0x04019269 RID: 103017
		[Persisted]
		private bool m_hasServerLock;

		// Token: 0x0401926A RID: 103018
		[Persisted]
		private bool m_global;

		// Token: 0x0401926B RID: 103019
		[Persisted]
		private Mode m_mode;

		// Token: 0x0401926C RID: 103020
		[Persisted]
		private int m_warnings;

		// Token: 0x0401926D RID: 103021
		[Persisted]
		private int m_errors;

		// Token: 0x0401926E RID: 103022
		[Persisted]
		private bool m_autoStopped;

		// Token: 0x0401926F RID: 103023
		[Persisted]
		private string m_strCurrentObject = string.Empty;

		// Token: 0x04019270 RID: 103024
		[Persisted]
		internal string m_strCurrentDelegate = string.Empty;

		// Token: 0x04019271 RID: 103025
		[Persisted]
		private uint m_nCurrentStep;

		// Token: 0x04019272 RID: 103026
		[Persisted]
		private uint m_nTotalSteps;

		// Token: 0x04019273 RID: 103027
		[Persisted]
		private double m_Percentage;

		// Token: 0x04019274 RID: 103028
		[Persisted]
		private string m_strRootObject;

		// Token: 0x04019275 RID: 103029
		[Persisted]
		private string m_strRootObjectTitle;

		// Token: 0x04019276 RID: 103030
		[Persisted]
		private SPUpgradeOperationFlags m_operationFlags;

		// Token: 0x04019277 RID: 103031
		[Persisted]
		private Guid m_rootObjectId;

		// Token: 0x04019278 RID: 103032
		[Persisted]
		private int m_totalPercentage;

		// Token: 0x04019279 RID: 103033
		[Persisted]
		private bool m_noAcquiredLock;

		// Token: 0x0401927A RID: 103034
		[Persisted]
		private bool m_dataSourceMigrated;

		// Token: 0x0401927B RID: 103035
		[Persisted]
		private List<string> m_errorsList;

		// Token: 0x0401927C RID: 103036
		private object m_rootObject;

		// Token: 0x0401927D RID: 103037
		private double m_siteRatio = 1.0;

		// Token: 0x0401927E RID: 103038
		private SPLog m_log;

		// Token: 0x0401927F RID: 103039
		private SPChronoMeter m_chronoMeterRefresh;

		// Token: 0x04019280 RID: 103040
		private SPHierarchyManager m_hierarchyManager;

		// Token: 0x04019281 RID: 103041
		private SPDelegateManager m_delegateManager;

		// Token: 0x04019284 RID: 103044
		private SPManager m_manager;

		// Token: 0x04019285 RID: 103045
		internal int m_percentageBootStrap = 5;

		// Token: 0x04019286 RID: 103046
		internal int m_percentageCentralAdmin = 5;

		// Token: 0x04019287 RID: 103047
		internal int m_percentageMainUpgrade = 90;

		// Token: 0x04019288 RID: 103048
		private Stack<string> m_stkContextObject;

		// Token: 0x04019289 RID: 103049
		private static int[] s_CompatibilityLevels = new int[] { 14, 15 };

		// Token: 0x0401928A RID: 103050
		private int _originalRow = -1;
	}
}
