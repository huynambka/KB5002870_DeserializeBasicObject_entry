using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006B2 RID: 1714
	internal class SPOverQuotaNotificationJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06004354 RID: 17236 RVA: 0x00215A06 File Offset: 0x00213C06
		public SPOverQuotaNotificationJobDefinition()
		{
		}

		// Token: 0x06004355 RID: 17237 RVA: 0x00215A0E File Offset: 0x00213C0E
		public SPOverQuotaNotificationJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06004356 RID: 17238 RVA: 0x00215A18 File Offset: 0x00213C18
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleOverQuotaNotification", new object[0]);
			}
		}

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06004357 RID: 17239 RVA: 0x00215A2A File Offset: 0x00213C2A
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPOverQuotaNotificationJobDescription", new object[0]);
			}
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x00215A3C File Offset: 0x00213C3C
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			Guid guid = Guid.Empty;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("StorageRecalcForContentDb", TaggingUtilities.ReserveTag(6666068U), TaggingUtilities.ReserveTag(6666069U), TaggingUtilities.ReserveTag(6666070U), SPLogType.Diagnostic, null))
			{
				ArrayList arrayList = SPOverQuotaNotificationJobDefinition.GetOverQuotaSites(db, guid);
				while (arrayList != null && arrayList.Count > 0)
				{
					Guid guid2 = Guid.Empty;
					for (int i = 0; i < arrayList.Count; i++)
					{
						object[] array = arrayList[i] as object[];
						if (array != null)
						{
							guid2 = (Guid)array[(int)((UIntPtr)0)];
							using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("SingleSiteNotify", TaggingUtilities.ReserveTag(6850648U), TaggingUtilities.ReserveTag(6850649U), TaggingUtilities.ReserveTag(6850650U), SPLogType.Diagnostic, null))
							{
								try
								{
									SPQuotaEmail.SendOverQuotaEmail(guid2, false);
									ULS.SendTraceTag(5837343U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Daily over quota email sent for site: {0}", new object[] { guid2 });
									spreliabilityMonitor2.Success(null);
								}
								catch (Exception ex)
								{
									string text = string.Format("Cannot send daily over quota notification email to site {0}.", guid2);
									ULS.SendTraceTag(5837342U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, text);
									spreliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(6850651U), ex, null);
								}
							}
							guid = guid2;
							if (jobState.ShouldStop)
							{
								return;
							}
						}
						else
						{
							ULS.SendTraceTag(3503635U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot send daily over quota notification email for site: {0}. DB result is null", new object[] { guid2 });
						}
					}
					arrayList = SPOverQuotaNotificationJobDefinition.GetOverQuotaSites(db, guid);
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x00215C2C File Offset: 0x00213E2C
		private static ArrayList GetOverQuotaSites(SPContentDatabase db, Guid lastSiteId)
		{
			if (db == null)
			{
				return null;
			}
			ArrayList arrayList = null;
			string text = SPOverQuotaNotificationJobDefinition.sqlOverQuotaQuery;
			try
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
				{
					sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier);
					sqlCommand.Parameters["@SiteId"].Value = lastSiteId;
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
					{
						arrayList = new ArrayList();
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							arrayList.Add(array);
						}
					}
				}
			}
			catch (DbException ex)
			{
				ULS.SendTraceTag(3503636U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get sites that are over quota for database: {0} after site id: {1} in over quota daily timer job. Error message:{2}", new object[] { db.Id, lastSiteId, ex.Message });
			}
			return arrayList;
		}

		// Token: 0x04002AFB RID: 11003
		internal const string DefaultName = "job-quota-dailymessage";

		// Token: 0x04002AFC RID: 11004
		internal const int PageSize = 500;

		// Token: 0x04002AFD RID: 11005
		private static string sqlOverQuotaQuery = "\r\n                SELECT TOP " + 500 + " \r\n                    S.Id\r\n                FROM\r\n\t                TVF_Sites_NoLock_ALL() AS S\r\n                WHERE\r\n                    S.DiskQuota > 0 AND\r\n                    S.DiskUsed > S.DiskQuota AND\r\n                    S.ID > @SiteId AND\r\n                    DELETED = 0\r\n                ORDER BY\r\n\t                S.Id\r\n                OPTION (FORCE ORDER)\r\n            ";

		// Token: 0x020006B3 RID: 1715
		private enum OverQuotaSiteFields : uint
		{
			// Token: 0x04002AFF RID: 11007
			SiteId
		}
	}
}
