using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A0 RID: 1696
	[Guid("0434F18C-6164-4162-BC04-F7B2F0D298C2")]
	internal class SPDiskQuotaWarningJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060042DD RID: 17117 RVA: 0x002125A1 File Offset: 0x002107A1
		public SPDiskQuotaWarningJobDefinition()
		{
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x002125A9 File Offset: 0x002107A9
		public SPDiskQuotaWarningJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x060042DF RID: 17119 RVA: 0x002125B3 File Offset: 0x002107B3
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleDiskQuotaWarning", new object[0]);
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x060042E0 RID: 17120 RVA: 0x002125C5 File Offset: 0x002107C5
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x060042E1 RID: 17121 RVA: 0x002125C8 File Offset: 0x002107C8
		public override string Description
		{
			get
			{
				return SPResource.GetString("DiskQuotaWarningJobDescription", new object[0]);
			}
		}

		// Token: 0x060042E2 RID: 17122 RVA: 0x002125E4 File Offset: 0x002107E4
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			DateTime dateTime;
			DateTime dateTime2;
			List<SPDiskQuotaWarningJobDefinition.DiskWarningForSite> sitesInWarning = this.GetSitesInWarning(db, out dateTime, out dateTime2);
			foreach (Guid guid in sitesInWarning.Select<SPDiskQuotaWarningJobDefinition.DiskWarningForSite, Guid>((SPDiskQuotaWarningJobDefinition.DiskWarningForSite s) => s.SiteId).Distinct<Guid>())
			{
				SPQuotaEmail.SentWarningQuotaEmail(guid);
			}
			this.MarkSitesAsProcessed(db, dateTime, dateTime2);
		}

		// Token: 0x060042E3 RID: 17123 RVA: 0x0021266C File Offset: 0x0021086C
		private List<SPDiskQuotaWarningJobDefinition.DiskWarningForSite> GetSitesInWarning(SPContentDatabase db, out DateTime lastUpdate, out DateTime currentDate)
		{
			List<SPDiskQuotaWarningJobDefinition.DiskWarningForSite> list = new List<SPDiskQuotaWarningJobDefinition.DiskWarningForSite>();
			lastUpdate = DateTime.MinValue;
			currentDate = DateTime.MinValue;
			List<SPDiskQuotaWarningJobDefinition.DiskWarningForSite> list2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitesInWarning", TaggingUtilities.ReserveTag(17581345U), TaggingUtilities.ReserveTag(17581346U), TaggingUtilities.ReserveTag(17581347U), SPLogType.Diagnostic, null))
			{
				try
				{
					using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("EXEC proc_QMGetDiskWarning @dtLast = @dtLastOut OUTPUT, @dtCur = @dtCurOut OUTPUT"))
					{
						sqlCommand.Parameters.Add("@dtLastOut", SqlDbType.Date);
						sqlCommand.Parameters["@dtLastOut"].Direction = ParameterDirection.Output;
						sqlCommand.Parameters.Add("@dtCurOut", SqlDbType.Date);
						sqlCommand.Parameters["@dtCurOut"].Direction = ParameterDirection.Output;
						using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								object[] array = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array);
								list.Add(new SPDiskQuotaWarningJobDefinition.DiskWarningForSite
								{
									FullUrl = (string)array[0],
									SiteId = (Guid)array[1],
									EmailAddress = (string)array[2],
									Language = (int)array[3]
								});
							}
							sqlDataReader.Close();
						}
						lastUpdate = (DateTime)sqlCommand.Parameters["@dtLastOut"].Value;
						currentDate = (DateTime)sqlCommand.Parameters["@dtCurOut"].Value;
					}
				}
				catch (DbException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17581376U), ex, null);
					ULS.SendTraceTag(17581377U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get sites that are at their quota warning for database: {0}. Error message:{2}", new object[] { db.Id, ex.Message });
				}
				spreliabilityMonitor.Success(null);
				list2 = list;
			}
			return list2;
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x002128C8 File Offset: 0x00210AC8
		private void MarkSitesAsProcessed(SPContentDatabase db, DateTime lastUpdate, DateTime currentDate)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("MarkQuotaWarningSitesAsProcessed", TaggingUtilities.ReserveTag(17581378U), TaggingUtilities.ReserveTag(17581379U), TaggingUtilities.ReserveTag(17581380U), SPLogType.Diagnostic, null))
			{
				try
				{
					using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("EXEC proc_QMMarkDiskWarning @dtLast, @dtCur"))
					{
						sqlCommand.Parameters.Add("@dtLast", SqlDbType.Date);
						sqlCommand.Parameters["@dtLast"].Value = lastUpdate;
						sqlCommand.Parameters.Add("@dtCur", SqlDbType.Date);
						sqlCommand.Parameters["@dtCur"].Value = currentDate;
						int num = db.SqlSession.ExecuteNonQuery(sqlCommand);
						ULS.SendTraceTag(17581381U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updated {0} sites warning time in database {1}:", new object[] { num, db.Id });
					}
				}
				catch (DbException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17581382U), ex, null);
					ULS.SendTraceTag(17581383U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot update site last quota warning time for database: {0}. Error message:{2}", new object[] { db.Id, ex.Message });
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x04002AB0 RID: 10928
		internal const string DefaultName = "job-diskquota-warning";

		// Token: 0x04002AB1 RID: 10929
		private const string SqlWarningQuotaQuery = "EXEC proc_QMGetDiskWarning @dtLast = @dtLastOut OUTPUT, @dtCur = @dtCurOut OUTPUT";

		// Token: 0x04002AB2 RID: 10930
		private const string SqlSetWarningSitesAsProcessed = "EXEC proc_QMMarkDiskWarning @dtLast, @dtCur";

		// Token: 0x020006A1 RID: 1697
		protected internal enum DiskWarningForSiteColumns
		{
			// Token: 0x04002AB5 RID: 10933
			FullUrl,
			// Token: 0x04002AB6 RID: 10934
			Id,
			// Token: 0x04002AB7 RID: 10935
			Email,
			// Token: 0x04002AB8 RID: 10936
			Language
		}

		// Token: 0x020006A2 RID: 1698
		protected internal struct DiskWarningForSite
		{
			// Token: 0x1700126D RID: 4717
			// (get) Token: 0x060042E6 RID: 17126 RVA: 0x00212A68 File Offset: 0x00210C68
			// (set) Token: 0x060042E7 RID: 17127 RVA: 0x00212A70 File Offset: 0x00210C70
			public string FullUrl { get; set; }

			// Token: 0x1700126E RID: 4718
			// (get) Token: 0x060042E8 RID: 17128 RVA: 0x00212A79 File Offset: 0x00210C79
			// (set) Token: 0x060042E9 RID: 17129 RVA: 0x00212A81 File Offset: 0x00210C81
			public Guid SiteId { get; set; }

			// Token: 0x1700126F RID: 4719
			// (get) Token: 0x060042EA RID: 17130 RVA: 0x00212A8A File Offset: 0x00210C8A
			// (set) Token: 0x060042EB RID: 17131 RVA: 0x00212A92 File Offset: 0x00210C92
			public string EmailAddress { get; set; }

			// Token: 0x17001270 RID: 4720
			// (get) Token: 0x060042EC RID: 17132 RVA: 0x00212A9B File Offset: 0x00210C9B
			// (set) Token: 0x060042ED RID: 17133 RVA: 0x00212AA3 File Offset: 0x00210CA3
			public int Language { get; set; }
		}
	}
}
