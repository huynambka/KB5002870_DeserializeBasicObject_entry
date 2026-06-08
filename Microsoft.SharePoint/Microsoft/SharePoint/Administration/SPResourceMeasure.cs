using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F76 RID: 8054
	[Guid("266F0EE3-922F-440f-9447-BBA8342FA279")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPResourceMeasure : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06013E0A RID: 81418 RVA: 0x007B2A3C File Offset: 0x007B0C3C
		public SPResourceMeasure()
		{
		}

		// Token: 0x06013E0B RID: 81419 RVA: 0x007B2A44 File Offset: 0x007B0C44
		internal SPResourceMeasure(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x06013E0C RID: 81420 RVA: 0x007B2A4E File Offset: 0x007B0C4E
		public override void Update()
		{
			if (this.MinimumThreshold > this.AbsoluteLimit)
			{
				throw new InvalidOperationException(SPResource.GetString("ResourceMinimumThresholdGreaterThanAbsoluteLimit", new object[0]));
			}
			base.Update();
		}

		// Token: 0x17005FE5 RID: 24549
		// (get) Token: 0x06013E0D RID: 81421 RVA: 0x007B2A7A File Offset: 0x007B0C7A
		// (set) Token: 0x06013E0E RID: 81422 RVA: 0x007B2A82 File Offset: 0x007B0C82
		public double MinimumThreshold
		{
			get
			{
				return this.minimumThreshold;
			}
			set
			{
				this.minimumThreshold = value;
			}
		}

		// Token: 0x17005FE6 RID: 24550
		// (get) Token: 0x06013E0F RID: 81423 RVA: 0x007B2A8B File Offset: 0x007B0C8B
		// (set) Token: 0x06013E10 RID: 81424 RVA: 0x007B2A93 File Offset: 0x007B0C93
		public double ResourcesPerPoint
		{
			get
			{
				return this.resourcesPerPoint;
			}
			set
			{
				this.resourcesPerPoint = value;
			}
		}

		// Token: 0x17005FE7 RID: 24551
		// (get) Token: 0x06013E11 RID: 81425 RVA: 0x007B2A9C File Offset: 0x007B0C9C
		// (set) Token: 0x06013E12 RID: 81426 RVA: 0x007B2AA4 File Offset: 0x007B0CA4
		public double AbsoluteLimit
		{
			get
			{
				return this.resourceAbsoluteLimit;
			}
			set
			{
				this.resourceAbsoluteLimit = value;
			}
		}

		// Token: 0x06013E13 RID: 81427 RVA: 0x007B2AAD File Offset: 0x007B0CAD
		public SPSolutionResourceUsageAggregator CreateAggregator()
		{
			return Activator.CreateInstance(this.aggregatorType) as SPSolutionResourceUsageAggregator;
		}

		// Token: 0x06013E14 RID: 81428 RVA: 0x007B2ABF File Offset: 0x007B0CBF
		public void SetAggregatorType(SPSolutionResourceUsageAggregator prototypeAggregator)
		{
			this.aggregatorType = prototypeAggregator.GetType();
		}

		// Token: 0x17005FE8 RID: 24552
		// (get) Token: 0x06013E15 RID: 81429 RVA: 0x007B2ACD File Offset: 0x007B0CCD
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17005FE9 RID: 24553
		// (get) Token: 0x06013E16 RID: 81430 RVA: 0x007B2AD1 File Offset: 0x007B0CD1
		// (set) Token: 0x06013E17 RID: 81431 RVA: 0x007B2AD4 File Offset: 0x007B0CD4
		public bool CanSelectForBackup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17005FEA RID: 24554
		// (get) Token: 0x06013E18 RID: 81432 RVA: 0x007B2AD6 File Offset: 0x007B0CD6
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005FEB RID: 24555
		// (get) Token: 0x06013E19 RID: 81433 RVA: 0x007B2AD9 File Offset: 0x007B0CD9
		// (set) Token: 0x06013E1A RID: 81434 RVA: 0x007B2ADC File Offset: 0x007B0CDC
		public bool CanSelectForRestore
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x06013E1B RID: 81435 RVA: 0x007B2ADE File Offset: 0x007B0CDE
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06013E1C RID: 81436 RVA: 0x007B2AE1 File Offset: 0x007B0CE1
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908787U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			return true;
		}

		// Token: 0x06013E1D RID: 81437 RVA: 0x007B2AF9 File Offset: 0x007B0CF9
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908788U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06013E1E RID: 81438 RVA: 0x007B2B19 File Offset: 0x007B0D19
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908789U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06013E1F RID: 81439 RVA: 0x007B2B39 File Offset: 0x007B0D39
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06013E20 RID: 81440 RVA: 0x007B2B3C File Offset: 0x007B0D3C
		public bool OnRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908790U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 50;
			SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
			if (service != null)
			{
				SPResourceMeasure child = service.GetChild<SPResourceMeasure>(this.Name);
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

		// Token: 0x06013E21 RID: 81441 RVA: 0x007B2BB3 File Offset: 0x007B0DB3
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908791U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06013E22 RID: 81442 RVA: 0x007B2BD4 File Offset: 0x007B0DD4
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			Verify.ArgumentNotNullTag(1717908792U, ULSCat.msoulscat_WSS_UserCode, parent, "parent");
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.ObjectGroup = SPResource.GetString("ResourceMeasuresGroup", new object[0]);
			spbackupRestoreObject.AddSPPersistedChildren();
		}

		// Token: 0x17005FEC RID: 24556
		// (get) Token: 0x06013E23 RID: 81443 RVA: 0x007B2C1F File Offset: 0x007B0E1F
		public bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400D03A RID: 53306
		[Persisted]
		private double minimumThreshold;

		// Token: 0x0400D03B RID: 53307
		[Persisted]
		private double resourcesPerPoint;

		// Token: 0x0400D03C RID: 53308
		[Persisted]
		private double resourceAbsoluteLimit;

		// Token: 0x0400D03D RID: 53309
		[Persisted]
		private Type aggregatorType;
	}
}
