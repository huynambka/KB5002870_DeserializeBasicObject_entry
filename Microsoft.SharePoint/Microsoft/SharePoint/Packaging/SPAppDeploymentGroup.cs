using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D80 RID: 7552
	internal abstract class SPAppDeploymentGroup : Task
	{
		// Token: 0x06012A5B RID: 76379 RVA: 0x007249F8 File Offset: 0x00722BF8
		internal SPAppDeploymentGroup(IEnumerable<SPAppPart> appParts, SPAppDeploymentGroupTaskData taskState)
		{
			if (appParts == null)
			{
				throw new ArgumentNullException("appParts");
			}
			if (taskState == null)
			{
				throw new ArgumentNullException("taskState");
			}
			this.taskState = taskState;
			this.appParts = new List<SPAppPart>(4);
			this.appParts.AddRange(appParts);
			this.Init();
		}

		// Token: 0x06012A5C RID: 76380 RVA: 0x00724A57 File Offset: 0x00722C57
		public SPAppDeploymentGroup()
		{
		}

		// Token: 0x06012A5D RID: 76381 RVA: 0x00724A6C File Offset: 0x00722C6C
		private void Init()
		{
			foreach (SPAppPart spappPart in this.appParts)
			{
				this.taskState.AppParts.Add(spappPart.PathUri, spappPart.ManifestRelationshipType);
				spappPart.DeploymentGroup = this;
			}
		}

		// Token: 0x17005A6D RID: 23149
		// (get) Token: 0x06012A5E RID: 76382 RVA: 0x00724ADC File Offset: 0x00722CDC
		internal IEnumerable<SPAppPart> AppParts
		{
			get
			{
				if (this.appParts == null)
				{
					this.appParts = new List<SPAppPart>(4);
				}
				return this.appParts.AsReadOnly();
			}
		}

		// Token: 0x06012A5F RID: 76383
		public abstract override int GetEstimatedDurationMinutes();

		// Token: 0x06012A60 RID: 76384
		public abstract override TaskSuccess Deploy();

		// Token: 0x06012A61 RID: 76385
		public abstract override TaskSuccess Rollback();

		// Token: 0x06012A62 RID: 76386
		public abstract TaskSuccess SetReadOnly();

		// Token: 0x06012A63 RID: 76387
		public abstract TaskSuccess UnSetReadOnly();

		// Token: 0x06012A64 RID: 76388
		public abstract TaskSuccess Restore();

		// Token: 0x06012A65 RID: 76389
		public abstract TaskSuccess RollbackRestore();

		// Token: 0x17005A6E RID: 23150
		// (get) Token: 0x06012A66 RID: 76390 RVA: 0x00724AFD File Offset: 0x00722CFD
		internal virtual Guid DeploymentId
		{
			get
			{
				if (this.deploymentId == Guid.Empty)
				{
					this.GenerateDeploymentId();
				}
				return this.deploymentId;
			}
		}

		// Token: 0x17005A6F RID: 23151
		// (get) Token: 0x06012A67 RID: 76391 RVA: 0x00724B1D File Offset: 0x00722D1D
		// (set) Token: 0x06012A68 RID: 76392 RVA: 0x00724B28 File Offset: 0x00722D28
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				SPAppDeploymentGroupTaskData spappDeploymentGroupTaskData = value as SPAppDeploymentGroupTaskData;
				this.taskState = spappDeploymentGroupTaskData;
			}
		}

		// Token: 0x06012A69 RID: 76393 RVA: 0x00724B44 File Offset: 0x00722D44
		private void GenerateDeploymentId()
		{
			Guid guid = Guid.Empty;
			foreach (SPAppPart spappPart in this.AppParts)
			{
				guid = SPPackageUtility.XorGuids(guid, spappPart.AppPartId);
			}
			this.deploymentId = guid;
		}

		// Token: 0x06012A6A RID: 76394 RVA: 0x00724BA4 File Offset: 0x00722DA4
		internal void CalculateAndStoreFingerprint()
		{
			using (new SPMonitoredScope("SPAppDeploymentGroup: CalculateFingerprint"))
			{
				this.fingerprint = this.CalculateFingerprint();
			}
		}

		// Token: 0x17005A70 RID: 23152
		// (get) Token: 0x06012A6B RID: 76395 RVA: 0x00724BE4 File Offset: 0x00722DE4
		internal virtual byte[] Fingerprint
		{
			get
			{
				return (byte[])this.fingerprint.Clone();
			}
		}

		// Token: 0x06012A6C RID: 76396 RVA: 0x00724BF8 File Offset: 0x00722DF8
		private byte[] CalculateFingerprint()
		{
			byte[] array = new byte[64];
			foreach (SPAppPart spappPart in this.AppParts)
			{
				byte[] partFingerprint = spappPart.GetPartFingerprint();
				for (int i = 0; i < array.Length; i++)
				{
					array[i] ^= partFingerprint[i];
				}
			}
			return array;
		}

		// Token: 0x06012A6D RID: 76397 RVA: 0x00724C6C File Offset: 0x00722E6C
		internal override Guid GenerateIsolationKey()
		{
			return this.DeploymentId;
		}

		// Token: 0x17005A71 RID: 23153
		// (get) Token: 0x06012A6E RID: 76398 RVA: 0x00724C74 File Offset: 0x00722E74
		internal virtual bool RunUpgradeWhenBytesIdentical
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005A72 RID: 23154
		// (get) Token: 0x06012A6F RID: 76399 RVA: 0x00724C78 File Offset: 0x00722E78
		protected bool IsSiteRecycled
		{
			get
			{
				SPContentDatabase contentDatabase = TaskContext.Current.ContentDatabase;
				bool flag;
				try
				{
					flag = contentDatabase.GetDeletedSite(base.SiteId) != null;
				}
				catch (FileNotFoundException)
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x06012A70 RID: 76400 RVA: 0x00724CBC File Offset: 0x00722EBC
		protected void SetRollbackRestoreSkippedFlag(bool skipped)
		{
			base.SetAppInstallationProperty("RollbackRestoreSkipped", skipped ? "true" : "false");
		}

		// Token: 0x0400C4F7 RID: 50423
		private const string PropertyKeyRollbackRestoreSkipped = "RollbackRestoreSkipped";

		// Token: 0x0400C4F8 RID: 50424
		private List<SPAppPart> appParts;

		// Token: 0x0400C4F9 RID: 50425
		protected SPAppDeploymentGroupTaskData taskState;

		// Token: 0x0400C4FA RID: 50426
		private Guid deploymentId = Guid.Empty;

		// Token: 0x0400C4FB RID: 50427
		private byte[] fingerprint;
	}
}
