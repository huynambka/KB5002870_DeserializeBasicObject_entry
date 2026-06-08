using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB1 RID: 2737
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("93219B9C-8515-443C-BB97-5E79D8894713")]
	internal class SPAuditLogTrimmingJobDefinition : SPAllSitesJobDefinition
	{
		// Token: 0x06007431 RID: 29745 RVA: 0x00357DAB File Offset: 0x00355FAB
		public SPAuditLogTrimmingJobDefinition()
		{
		}

		// Token: 0x06007432 RID: 29746 RVA: 0x00357DB3 File Offset: 0x00355FB3
		public SPAuditLogTrimmingJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700219F RID: 8607
		// (get) Token: 0x06007433 RID: 29747 RVA: 0x00357DBD File Offset: 0x00355FBD
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleAuditLogTrimming", new object[0]);
			}
		}

		// Token: 0x170021A0 RID: 8608
		// (get) Token: 0x06007434 RID: 29748 RVA: 0x00357DCF File Offset: 0x00355FCF
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAuditLogTrimmingJobDescription", new object[0]);
			}
		}

		// Token: 0x06007435 RID: 29749 RVA: 0x00357DE1 File Offset: 0x00355FE1
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			this.m_deleteEndDate = DateTime.MinValue;
			base.Execute(contentDatabase, jobState);
		}

		// Token: 0x06007436 RID: 29750 RVA: 0x00357DF8 File Offset: 0x00355FF8
		public override void ProcessSite(SPSite site, SPJobState jobState)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			try
			{
				if (site.TrimAuditLog)
				{
					site.Audit.TrimAuditLog(this.GetDeleteEndDate(site));
				}
				else
				{
					site.Audit.CheckAuditLogSize();
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSFailedTrimAuditLog_ss.Send(site.Url, ex.ToString());
			}
		}

		// Token: 0x06007437 RID: 29751 RVA: 0x00357E68 File Offset: 0x00356068
		private DateTime GetDeleteEndDate(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			int auditLogTrimmingRetention = site.AuditLogTrimmingRetention;
			if (auditLogTrimmingRetention <= 0)
			{
				if (this.m_deleteEndDate == DateTime.MinValue)
				{
					DateTime now = DateTime.Now;
					DateTime dateTime = base.Schedule.NextOccurrence(now);
					DateTime dateTime2 = base.Schedule.NextOccurrence(dateTime);
					this.m_deleteEndDate = this.GetDeleteEndDateCore(now, dateTime2 - dateTime);
				}
				return this.m_deleteEndDate;
			}
			return this.GetDeleteEndDateCore(DateTime.Now, TimeSpan.FromDays((double)auditLogTrimmingRetention));
		}

		// Token: 0x06007438 RID: 29752 RVA: 0x00357EF0 File Offset: 0x003560F0
		private DateTime GetDeleteEndDateCore(DateTime startTime, TimeSpan lookBack)
		{
			DateTime dateTime = startTime.Subtract(lookBack);
			if (dateTime.Kind == DateTimeKind.Local)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			return dateTime;
		}

		// Token: 0x170021A1 RID: 8609
		// (get) Token: 0x06007439 RID: 29753 RVA: 0x00357F19 File Offset: 0x00356119
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004332 RID: 17202
		internal const string DefaultName = "job-audit-log-trimming";

		// Token: 0x04004333 RID: 17203
		private DateTime m_deleteEndDate;
	}
}
