using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006C2 RID: 1730
	internal class SPRequestMoreQuotaJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x060043D7 RID: 17367 RVA: 0x00219A50 File Offset: 0x00217C50
		public SPRequestMoreQuotaJobDefinition()
		{
		}

		// Token: 0x060043D8 RID: 17368 RVA: 0x00219A58 File Offset: 0x00217C58
		public SPRequestMoreQuotaJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x060043D9 RID: 17369 RVA: 0x00219A63 File Offset: 0x00217C63
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleRequestMoreQuota", new object[0]);
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x060043DA RID: 17370 RVA: 0x00219A75 File Offset: 0x00217C75
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionRequestMoreQuota", new object[0]);
			}
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x00219A87 File Offset: 0x00217C87
		public override Guid WorkItemType()
		{
			return SPRequestMoreQuotaJobDefinition.RequestMoreQuotaWorkItemType;
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x060043DC RID: 17372 RVA: 0x00219A8E File Offset: 0x00217C8E
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060043DD RID: 17373 RVA: 0x00219A94 File Offset: 0x00217C94
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			workItems.DeleteWorkItem(workItem.SiteId, workItem.Id);
			string textPayload = workItem.TextPayload;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SendQuotaRequest", TaggingUtilities.ReserveTag(6387803U), TaggingUtilities.ReserveTag(6387804U), TaggingUtilities.ReserveTag(6387805U), SPLogType.Diagnostic, null))
			{
				using (SPSite spsite = new SPSite(workItem.SiteId))
				{
					try
					{
						SPQuotaEmail.SendQuotaRequestToSPOAdmin(spsite, textPayload);
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6387806U), ex, null);
					}
				}
			}
			return true;
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x060043DE RID: 17374 RVA: 0x00219B58 File Offset: 0x00217D58
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04002B42 RID: 11074
		internal const string DefaultName = "job-quota-requestmore";

		// Token: 0x04002B43 RID: 11075
		internal static readonly Guid RequestMoreQuotaWorkItemType = new Guid("CC68E6AF-6BD4-43AA-8B41-874A95C009DE");
	}
}
