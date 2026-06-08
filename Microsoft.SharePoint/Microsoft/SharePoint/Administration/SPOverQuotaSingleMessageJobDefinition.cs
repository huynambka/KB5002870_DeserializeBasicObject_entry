using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006B4 RID: 1716
	internal class SPOverQuotaSingleMessageJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x0600435B RID: 17243 RVA: 0x00215D68 File Offset: 0x00213F68
		public SPOverQuotaSingleMessageJobDefinition()
		{
		}

		// Token: 0x0600435C RID: 17244 RVA: 0x00215D70 File Offset: 0x00213F70
		public SPOverQuotaSingleMessageJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x0600435D RID: 17245 RVA: 0x00215D7B File Offset: 0x00213F7B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleOverQuotaSingleMessage", new object[0]);
			}
		}

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x0600435E RID: 17246 RVA: 0x00215D8D File Offset: 0x00213F8D
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionOverQuotaSingleMessage", new object[0]);
			}
		}

		// Token: 0x0600435F RID: 17247 RVA: 0x00215D9F File Offset: 0x00213F9F
		public override Guid WorkItemType()
		{
			return SPOverQuotaSingleMessageJobDefinition.OverQuotaWorkItemType;
		}

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06004360 RID: 17248 RVA: 0x00215DA6 File Offset: 0x00213FA6
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x00215DAC File Offset: 0x00213FAC
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("OverQuotaNotifyTask", TaggingUtilities.ReserveTag(7341837U), TaggingUtilities.ReserveTag(7341838U), TaggingUtilities.ReserveTag(7341839U), SPLogType.Diagnostic, null))
			{
				if (workItem.TextPayload.Equals(SPOverQuotaSingleMessageJobDefinition.EmailSentTextPayLoad, StringComparison.OrdinalIgnoreCase))
				{
					spreliabilityMonitor.Success(null);
					flag = true;
				}
				else if (DateTime.Compare(DateTime.UtcNow, workItem.DeliveryDate.Add(SPOverQuotaSingleMessageJobDefinition.OverQuotaExpirationSpan)) > 0)
				{
					workItems.DeleteWorkItem(workItem.SiteId, workItem.Id);
					spreliabilityMonitor.Success(null);
					flag = true;
				}
				else
				{
					try
					{
						SPQuotaEmail.SendOverQuotaEmail(workItem.SiteId, false);
						workItems.UpdateWorkItem(workItem.Id, workItem.DeliveryDate, null, SPOverQuotaSingleMessageJobDefinition.EmailSentTextPayLoad);
						ULS.SendTraceTag(5837344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "One time over quota email sent for site: {0}", new object[] { workItem.SiteId });
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7341840U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Could not send initial (one time) over quota email to site {0}. Exception: {1}; Message: {2}; Stack {3}", new object[]
						{
							workItem.SiteId,
							ex.GetType(),
							ex.Message,
							ex.StackTrace
						});
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341841U), ex, null);
					}
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06004362 RID: 17250 RVA: 0x00215F48 File Offset: 0x00214148
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04002B00 RID: 11008
		internal const string DefaultName = "job-quota-singlemessage";

		// Token: 0x04002B01 RID: 11009
		internal static readonly Guid OverQuotaWorkItemType = new Guid("336A6AFF-2DDA-445C-AF32-062B104C512F");

		// Token: 0x04002B02 RID: 11010
		internal static readonly TimeSpan OverQuotaExpirationSpan = new TimeSpan(5, 0, 0, 0, 0);

		// Token: 0x04002B03 RID: 11011
		internal static readonly string EmailSentTextPayLoad = "sent";

		// Token: 0x04002B04 RID: 11012
		internal static readonly char TextPayLoadDelimiter = '#';
	}
}
