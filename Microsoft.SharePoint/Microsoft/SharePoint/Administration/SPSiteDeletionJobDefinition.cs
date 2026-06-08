using System;
using System.Collections;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA7 RID: 2727
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("EAED4039-38AE-47cf-9495-E76281ABBEE4")]
	internal class SPSiteDeletionJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060073DE RID: 29662 RVA: 0x00354F14 File Offset: 0x00353114
		public SPSiteDeletionJobDefinition()
		{
		}

		// Token: 0x060073DF RID: 29663 RVA: 0x00354F1C File Offset: 0x0035311C
		public SPSiteDeletionJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700218E RID: 8590
		// (get) Token: 0x060073E0 RID: 29664 RVA: 0x00354F26 File Offset: 0x00353126
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSiteDeletion", new object[0]);
			}
		}

		// Token: 0x060073E1 RID: 29665 RVA: 0x00354F38 File Offset: 0x00353138
		public override void Execute(SPContentDatabase db, SPJobState js)
		{
			if (db.IsReadOnly)
			{
				return;
			}
			if (!db.AcquireUnsafeHighActivityLock("SiteDeletionJob", "HighActivityLock"))
			{
				ULS.SendTraceTag(5326933U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SiteDeletion job for database {0} because it was unable to acquire HighActivityLock.", new object[] { db.Name });
				return;
			}
			try
			{
				DateTime dateTime = (DateTime)SqlDateTime.MinValue;
				long num = 0L;
				bool isSiteRestoreCapable = db.IsSiteRestoreCapable;
				int recycleBinRetentionPeriod = db.WebApplication.RecycleBinRetentionPeriod;
				for (;;)
				{
					ULS.SendTraceTag(23373655U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing batch delete of sites. DBName = {0}. ", new object[] { db.Name });
					ArrayList siteDeletionBatch = SPSiteDeletionJobDefinition.GetSiteDeletionBatch(db, dateTime, num);
					if (siteDeletionBatch == null || siteDeletionBatch.Count == 0)
					{
						break;
					}
					for (int i = 0; i < siteDeletionBatch.Count; i++)
					{
						object[] array = (object[])siteDeletionBatch[i];
						num = (long)array[(int)((UIntPtr)0)];
						Guid guid = (Guid)array[(int)((UIntPtr)1)];
						Guid guid2 = Guid.Empty;
						string text = null;
						string text2 = null;
						uint num2 = 0U;
						if (isSiteRestoreCapable)
						{
							dateTime = (DateTime)array[(int)((UIntPtr)2)];
						}
						bool flag = false;
						if (db.SupportsReadDeleteIsForMigration)
						{
							flag = Convert.ToBoolean(array[(int)((UIntPtr)3)], CultureInfo.InvariantCulture);
						}
						if (db.SupportsSiteDeleteBatchExtraCols)
						{
							if (!(array[(int)((UIntPtr)4)] is DBNull))
							{
								guid2 = (Guid)array[(int)((UIntPtr)4)];
							}
							if (!(array[(int)((UIntPtr)6)] is DBNull))
							{
								text = (string)array[(int)((UIntPtr)6)];
							}
							if (!(array[(int)((UIntPtr)5)] is DBNull))
							{
								text2 = (string)array[(int)((UIntPtr)5)];
							}
							if (!(array[(int)((UIntPtr)7)] is DBNull))
							{
								num2 = (uint)((int)array[(int)((UIntPtr)7)]);
							}
						}
						if (DateTime.Compare(dateTime.AddDays((double)recycleBinRetentionPeriod), DateTime.UtcNow) > 0)
						{
							goto Block_13;
						}
						if (base.Schedule != null && (base.Schedule is SPSecondSchedule || base.Schedule is SPMinuteSchedule || base.Schedule is SPHourlySchedule || base.Schedule is SPDailySchedule) && dateTime.Ticks != 599266080000000000L && DateTime.Compare(dateTime.AddDays((double)(recycleBinRetentionPeriod + 3)), DateTime.UtcNow) < 0)
						{
							TimeSpan timeSpan = DateTime.UtcNow.Subtract(dateTime);
							ULS.SendTraceTag(7899357U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Processing gradual delete of site (Id = {0}, DBName = {1}, Age in Days = {2}) at least 3 days after it should already have been deleted. Please investigate.", new object[]
							{
								guid.ToString(),
								db.Name,
								timeSpan.Days.ToString(CultureInfo.InvariantCulture)
							});
						}
						if (SPContentDatabase.ProcessDeleteSiteAsyncRequest(db, js, num, guid, guid2, text, text2, num2, flag, 30))
						{
							goto Block_20;
						}
					}
				}
				Block_13:
				Block_20:;
			}
			finally
			{
				db.ReleaseUnsafeHighActivityLock("SiteDeletionJob", "HighActivityLock");
			}
		}

		// Token: 0x060073E2 RID: 29666 RVA: 0x00355214 File Offset: 0x00353414
		private static ArrayList GetSiteDeletionBatch(SPContentDatabase db, DateTime deletionTime, long deletionId)
		{
			ArrayList arrayList = null;
			long? num = new long?(deletionId);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteDeletionBatch(new DateTime?(deletionTime), num))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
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
			return arrayList;
		}

		// Token: 0x1700218F RID: 8591
		// (get) Token: 0x060073E3 RID: 29667 RVA: 0x003552AC File Offset: 0x003534AC
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040042FF RID: 17151
		internal const string DefaultName = "job-site-deletion";

		// Token: 0x04004300 RID: 17152
		private const long c_ExpiredTimePropertyValueTicks = 599266080000000000L;

		// Token: 0x04004301 RID: 17153
		private const int c_secDeleteSiteCoreAsyncTimeOut = 30;

		// Token: 0x02000AA8 RID: 2728
		internal enum SiteDeletionFields
		{
			// Token: 0x04004303 RID: 17155
			Min,
			// Token: 0x04004304 RID: 17156
			DeletionId = 0,
			// Token: 0x04004305 RID: 17157
			SiteId,
			// Token: 0x04004306 RID: 17158
			DeletionTime,
			// Token: 0x04004307 RID: 17159
			DeleteIsForMigration,
			// Token: 0x04004308 RID: 17160
			SubscriptionId,
			// Token: 0x04004309 RID: 17161
			FullUrl,
			// Token: 0x0400430A RID: 17162
			HostHeader,
			// Token: 0x0400430B RID: 17163
			BitFlags,
			// Token: 0x0400430C RID: 17164
			Max
		}
	}
}
