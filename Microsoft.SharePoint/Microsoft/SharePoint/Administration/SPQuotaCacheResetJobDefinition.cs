using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006AE RID: 1710
	internal class SPQuotaCacheResetJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x0600433C RID: 17212 RVA: 0x00213A93 File Offset: 0x00211C93
		public SPQuotaCacheResetJobDefinition()
		{
		}

		// Token: 0x0600433D RID: 17213 RVA: 0x00213A9B File Offset: 0x00211C9B
		public SPQuotaCacheResetJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x00213AA6 File Offset: 0x00211CA6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleQuotaCacheReset", new object[0]);
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x0600433F RID: 17215 RVA: 0x00213AB8 File Offset: 0x00211CB8
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionQuotaCacheReset", new object[0]);
			}
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x00213ACA File Offset: 0x00211CCA
		public override Guid WorkItemType()
		{
			return SPQuotaCacheResetJobDefinition.QuotaCacheResetWorkItemType;
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06004341 RID: 17217 RVA: 0x00213AD1 File Offset: 0x00211CD1
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004342 RID: 17218 RVA: 0x00213AD4 File Offset: 0x00211CD4
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ResetStorageCacheAutoMode", TaggingUtilities.ReserveTag(7434882U), TaggingUtilities.ReserveTag(7434883U), TaggingUtilities.ReserveTag(7434884U), SPLogType.Diagnostic, null))
			{
				using (SPSite spsite = new SPSite(workItem.SiteId))
				{
					if (spsite.SiteSubscription == null || !SPGlobal.IsSPO)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9302144U), "Site subscription is missing or job is not running in SPO", null);
						return true;
					}
					using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(spsite.SiteSubscription.Id, true))
					{
						if (sptenantStore != null)
						{
							SPQuotaJobHelper.SetBulkAutoStorageStatus(sptenantStore, false);
						}
					}
					spreliabilityMonitor.Success(null);
				}
			}
			return true;
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06004343 RID: 17219 RVA: 0x00213BB8 File Offset: 0x00211DB8
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04002ADB RID: 10971
		internal const string DefaultName = "job-quota-cachereset";

		// Token: 0x04002ADC RID: 10972
		internal static readonly Guid QuotaCacheResetWorkItemType = new Guid("307A4324-B357-4205-87CC-499D859D75F3");
	}
}
