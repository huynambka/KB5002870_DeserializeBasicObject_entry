using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F90 RID: 8080
	[Guid("2501FF93-B778-4a81-9D60-F72E978B8B22")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodeExecutionTier : SPUserCodeProvider, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06013EE6 RID: 81638 RVA: 0x007B75A9 File Offset: 0x007B57A9
		public SPUserCodeExecutionTier()
		{
		}

		// Token: 0x06013EE7 RID: 81639 RVA: 0x007B75CF File Offset: 0x007B57CF
		public SPUserCodeExecutionTier(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x17006035 RID: 24629
		// (get) Token: 0x06013EE8 RID: 81640 RVA: 0x007B75F7 File Offset: 0x007B57F7
		// (set) Token: 0x06013EE9 RID: 81641 RVA: 0x007B75FF File Offset: 0x007B57FF
		public double ResourceMaxValue
		{
			get
			{
				return this.resourceMaxValue;
			}
			set
			{
				this.resourceMaxValue = value;
			}
		}

		// Token: 0x17006036 RID: 24630
		// (get) Token: 0x06013EEA RID: 81642 RVA: 0x007B7608 File Offset: 0x007B5808
		// (set) Token: 0x06013EEB RID: 81643 RVA: 0x007B7610 File Offset: 0x007B5810
		public int MaximumWorkerProcesses
		{
			get
			{
				return this.maximumWorkerProcesses;
			}
			set
			{
				this.maximumWorkerProcesses = value;
			}
		}

		// Token: 0x17006037 RID: 24631
		// (get) Token: 0x06013EEC RID: 81644 RVA: 0x007B7619 File Offset: 0x007B5819
		// (set) Token: 0x06013EED RID: 81645 RVA: 0x007B7621 File Offset: 0x007B5821
		public int MaximumAppDomainsPerProcess
		{
			get
			{
				return this.maximumAppDomainsPerProcess;
			}
			set
			{
				Verify.ArgumentWithinRangeTag<int>(1717908837U, ULSCat.msoulscat_WSS_UserCode, value, "value", 1, 100);
				this.maximumAppDomainsPerProcess = value;
				if (this.MaximumAppDomainsPerProcess < this.MaximumConnectionsPerProcess)
				{
					this.MaximumConnectionsPerProcess = this.MaximumAppDomainsPerProcess;
				}
			}
		}

		// Token: 0x17006038 RID: 24632
		// (get) Token: 0x06013EEE RID: 81646 RVA: 0x007B765C File Offset: 0x007B585C
		// (set) Token: 0x06013EEF RID: 81647 RVA: 0x007B7664 File Offset: 0x007B5864
		public int MaximumConnectionsPerProcess
		{
			get
			{
				return this.maximumConnectionsPerProcess;
			}
			set
			{
				if (value < 1 || value > this.MaximumAppDomainsPerProcess)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717974372U, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("value", SPResource.GetString("UserCodeTierMaximumConnectionsPerProcessOutOfRange", new object[] { value, 1, this.MaximumAppDomainsPerProcess })), null, new object[0]);
				}
				this.maximumConnectionsPerProcess = value;
			}
		}

		// Token: 0x17006039 RID: 24633
		// (get) Token: 0x06013EF0 RID: 81648 RVA: 0x007B76D8 File Offset: 0x007B58D8
		// (set) Token: 0x06013EF1 RID: 81649 RVA: 0x007B76E0 File Offset: 0x007B58E0
		public int PriorityPerProcess
		{
			get
			{
				return this.priorityPerProcess;
			}
			set
			{
				if (Enum.GetName(typeof(ProcessPriorityClass), value) == null)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.priorityPerProcess = value;
			}
		}

		// Token: 0x06013EF2 RID: 81650 RVA: 0x007B770C File Offset: 0x007B590C
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908839U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			base.OnRestore(sender, info);
			SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
			if (service != null)
			{
				SPUserCodeExecutionTier child = service.GetChild<SPUserCodeExecutionTier>(this.Name);
				if (null == child)
				{
					info.ChangePersistedObjectParentId(service.Id);
					this.Update();
				}
				else
				{
					info.MergeSPPersistedObjectState(child);
					child.Update();
				}
			}
			return true;
		}

		// Token: 0x06013EF3 RID: 81651 RVA: 0x007B7784 File Offset: 0x007B5984
		protected override void OnAddBackupObjects(SPBackupRestoreObject self)
		{
			Verify.ArgumentNotNullTag(1717908840U, ULSCat.msoulscat_WSS_UserCode, self, "self");
			self.Information.ObjectGroup = SPResource.GetString("ExecutionTiersGroup", new object[0]);
			self.AddSPPersistedChildren();
		}

		// Token: 0x1700603A RID: 24634
		// (get) Token: 0x06013EF4 RID: 81652 RVA: 0x007B77BC File Offset: 0x007B59BC
		protected override bool CanSelectForBackupRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400D11F RID: 53535
		internal const int MAX_APPDOMAINS_PER_PROCESS = 100;

		// Token: 0x0400D120 RID: 53536
		[Persisted]
		private double resourceMaxValue;

		// Token: 0x0400D121 RID: 53537
		[Persisted]
		private int maximumWorkerProcesses = 1;

		// Token: 0x0400D122 RID: 53538
		[Persisted]
		private int maximumAppDomainsPerProcess = 10;

		// Token: 0x0400D123 RID: 53539
		[Persisted]
		private int maximumConnectionsPerProcess = 1;

		// Token: 0x0400D124 RID: 53540
		[Persisted]
		private int priorityPerProcess = 32;
	}
}
