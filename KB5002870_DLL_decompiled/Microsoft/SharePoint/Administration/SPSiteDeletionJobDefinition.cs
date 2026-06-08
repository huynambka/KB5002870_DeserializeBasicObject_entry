using System;
using System.Collections;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("EAED4039-38AE-47cf-9495-E76281ABBEE4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSiteDeletionJobDefinition : SPContentDatabaseJobDefinition
{
	internal enum SiteDeletionFields
	{
		Min = 0,
		DeletionId = 0,
		SiteId = 1,
		DeletionTime = 2,
		DeleteIsForMigration = 3,
		SubscriptionId = 4,
		FullUrl = 5,
		HostHeader = 6,
		BitFlags = 7,
		Max = 8
	}

	internal const string DefaultName = "job-site-deletion";

	private const long c_ExpiredTimePropertyValueTicks = 599266080000000000L;

	private const int c_secDeleteSiteCoreAsyncTimeOut = 30;

	public override string DisplayName => SPResource.GetString("TimerJobTitleSiteDeletion");

	public override bool EnableBackup => true;

	public SPSiteDeletionJobDefinition()
	{
	}

	public SPSiteDeletionJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState js)
	{
		if (db.IsReadOnly)
		{
			return;
		}
		if (!db.AcquireUnsafeHighActivityLock("SiteDeletionJob"))
		{
			ULS.SendTraceTag(5326933u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SiteDeletion job for database {0} because it was unable to acquire HighActivityLock.", db.Name);
			return;
		}
		try
		{
			DateTime dateTime = (DateTime)SqlDateTime.MinValue;
			long deletionId = 0L;
			bool isSiteRestoreCapable = db.IsSiteRestoreCapable;
			int recycleBinRetentionPeriod = db.WebApplication.RecycleBinRetentionPeriod;
			while (true)
			{
				ULS.SendTraceTag(23373655u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing batch delete of sites. DBName = {0}. ", db.Name);
				ArrayList siteDeletionBatch = GetSiteDeletionBatch(db, dateTime, deletionId);
				if (siteDeletionBatch == null || siteDeletionBatch.Count == 0)
				{
					break;
				}
				for (int i = 0; i < siteDeletionBatch.Count; i++)
				{
					object[] array = (object[])siteDeletionBatch[i];
					deletionId = (long)array[0];
					Guid siteId = (Guid)array[1];
					Guid subscriptionId = Guid.Empty;
					string strHostHeader = null;
					string strWebsFullUrl = null;
					uint siteFlags = 0u;
					if (isSiteRestoreCapable)
					{
						dateTime = (DateTime)array[2];
					}
					bool deleteIsForMigration = false;
					if (db.SupportsReadDeleteIsForMigration)
					{
						deleteIsForMigration = Convert.ToBoolean(array[3], CultureInfo.InvariantCulture);
					}
					if (db.SupportsSiteDeleteBatchExtraCols)
					{
						if (!(array[4] is DBNull))
						{
							subscriptionId = (Guid)array[4];
						}
						if (!(array[6] is DBNull))
						{
							strHostHeader = (string)array[6];
						}
						if (!(array[5] is DBNull))
						{
							strWebsFullUrl = (string)array[5];
						}
						if (!(array[7] is DBNull))
						{
							siteFlags = (uint)(int)array[7];
						}
					}
					if (DateTime.Compare(dateTime.AddDays(recycleBinRetentionPeriod), DateTime.UtcNow) > 0)
					{
						return;
					}
					if (base.Schedule != null && (base.Schedule is SPSecondSchedule || base.Schedule is SPMinuteSchedule || base.Schedule is SPHourlySchedule || base.Schedule is SPDailySchedule) && dateTime.Ticks != 599266080000000000L && DateTime.Compare(dateTime.AddDays(recycleBinRetentionPeriod + 3), DateTime.UtcNow) < 0)
					{
						TimeSpan timeSpan = DateTime.UtcNow.Subtract(dateTime);
						ULS.SendTraceTag(7899357u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Processing gradual delete of site (Id = {0}, DBName = {1}, Age in Days = {2}) at least 3 days after it should already have been deleted. Please investigate.", siteId.ToString(), db.Name, timeSpan.Days.ToString(CultureInfo.InvariantCulture));
					}
					if (SPContentDatabase.ProcessDeleteSiteAsyncRequest(db, js, deletionId, siteId, subscriptionId, strHostHeader, strWebsFullUrl, siteFlags, deleteIsForMigration, 30))
					{
						return;
					}
				}
			}
		}
		finally
		{
			db.ReleaseUnsafeHighActivityLock("SiteDeletionJob");
		}
	}

	private static ArrayList GetSiteDeletionBatch(SPContentDatabase db, DateTime deletionTime, long deletionId)
	{
		ArrayList arrayList = null;
		long? deletionId2 = deletionId;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteDeletionBatch(deletionTime, deletionId2);
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
		arrayList = new ArrayList();
		while (sqlDataReader.Read())
		{
			object[] array = new object[sqlDataReader.FieldCount];
			sqlDataReader.GetValues(array);
			arrayList.Add(array);
		}
		return arrayList;
	}
}
