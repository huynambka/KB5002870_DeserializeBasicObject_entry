using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB2 RID: 2738
	[Guid("508C28DD-D6A7-4883-B7F7-2BAC2655338A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDeleteJobHistoryJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x170021A2 RID: 8610
		// (get) Token: 0x0600743A RID: 29754 RVA: 0x00357F1C File Offset: 0x0035611C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("DeleteJobHistoryJobTitle", new object[0]);
			}
		}

		// Token: 0x170021A3 RID: 8611
		// (get) Token: 0x0600743B RID: 29755 RVA: 0x00357F2E File Offset: 0x0035612E
		// (set) Token: 0x0600743C RID: 29756 RVA: 0x00357F36 File Offset: 0x00356136
		public double DaysToKeepHistory
		{
			get
			{
				return this.m_daysToKeepHistory;
			}
			set
			{
				this.m_daysToKeepHistory = value;
			}
		}

		// Token: 0x170021A4 RID: 8612
		// (get) Token: 0x0600743D RID: 29757 RVA: 0x00357F3F File Offset: 0x0035613F
		// (set) Token: 0x0600743E RID: 29758 RVA: 0x00357F47 File Offset: 0x00356147
		public long TableRowCountThreshold
		{
			get
			{
				return this.m_tableRowCountThreshold;
			}
			set
			{
				this.m_tableRowCountThreshold = value;
			}
		}

		// Token: 0x170021A5 RID: 8613
		// (get) Token: 0x0600743F RID: 29759 RVA: 0x00357F50 File Offset: 0x00356150
		public override string Description
		{
			get
			{
				return SPResource.GetString("DeleteJobHistoryDescription", new object[0]);
			}
		}

		// Token: 0x06007440 RID: 29760 RVA: 0x00357F62 File Offset: 0x00356162
		public SPDeleteJobHistoryJobDefinition()
		{
		}

		// Token: 0x06007441 RID: 29761 RVA: 0x00357F85 File Offset: 0x00356185
		internal SPDeleteJobHistoryJobDefinition(string name, SPService service)
			: base(name, service)
		{
		}

		// Token: 0x06007442 RID: 29762 RVA: 0x00357FAC File Offset: 0x003561AC
		public override void Execute(SPJobState jobState)
		{
			if (!SPGlobal.IsSPO)
			{
				DateTime dateTime = DateTime.UtcNow.AddDays(this.DaysToKeepHistory * -1.0);
				SPTimerStore.DeleteOldJobHistory(dateTime);
				return;
			}
			SPTimerStore.DeleteOldJobHistoryByRows(this.TableRowCountThreshold);
		}

		// Token: 0x04004334 RID: 17204
		internal const string DefaultName = "job-delete-job-history";

		// Token: 0x04004335 RID: 17205
		[Persisted]
		private double m_daysToKeepHistory = 3.0;

		// Token: 0x04004336 RID: 17206
		[Persisted]
		private long m_tableRowCountThreshold = 2000000L;
	}
}
