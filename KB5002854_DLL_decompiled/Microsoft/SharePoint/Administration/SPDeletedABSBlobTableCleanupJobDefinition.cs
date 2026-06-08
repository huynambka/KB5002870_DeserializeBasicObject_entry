using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("D6FA87B5-25A7-4097-948D-2E4EEE5C8D83")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPDeletedABSBlobTableCleanupJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-DeletedABSBlob-cleanup";

	public override string DisplayName => "DeleteUnusedAbs";

	public override string Description => "job to move the abs streams.";

	public override bool EnableBackup => true;

	public SPDeletedABSBlobTableCleanupJobDefinition()
	{
	}

	public SPDeletedABSBlobTableCleanupJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop || !db.DrainingToAbsTimerJobEnabled)
		{
			return;
		}
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(4989859u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Delete job enabled, but we are unable to get an AbsBlobStore.");
			return;
		}
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			return;
		}
		bool moreBlobs = true;
		long num = 0L;
		long fetchLimit = base.FetchLimit;
		DateTime dateTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
		while (moreBlobs && !jobState.ShouldStop && num < fetchLimit && DateTime.Now < dateTime)
		{
			using (new SPMonitoredScope("Delete Expires ABS  for DB : " + db.Name + " Counter :" + num.ToString(CultureInfo.InvariantCulture)))
			{
				DeleteExpiredABS(currentContentAbsStore, db, out moreBlobs);
			}
			num++;
		}
	}

	private void DeleteExpiredABS(BlobStore ABSStore, SPContentDatabase db, out bool moreBlobs)
	{
		moreBlobs = false;
		List<Tuple<Guid, DateTime>> list = new List<Tuple<Guid, DateTime>>();
		int num = 1000;
		int num2 = 31;
		DateTime dateTime = DateTime.UtcNow.AddDays(-num2);
		using (new SPMonitoredScope("Remove  Expired ABS store in db : " + db.Name))
		{
			try
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CleanDeletedABSBlob(dateTime, num);
				SqlSession sqlSession = db.SqlSession;
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
					int num3 = 0;
					while (sqlDataReader.Read())
					{
						num3++;
						object value = sqlDataReader.GetValue(0);
						object value2 = sqlDataReader.GetValue(1);
						sqlDataReader.GetValue(2);
						sqlDataReader.GetDateTime(3);
						if (!(value is DBNull) && value2 is DBNull)
						{
							Guid item = (Guid)value;
							list.Add(new Tuple<Guid, DateTime>(item, dateTime));
						}
					}
					moreBlobs = num3 == num;
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw SPException.FromWin32(sPSqlCommand.ReturnValue);
				}
			}
			catch (SqlException)
			{
				throw;
			}
		}
		RequestInfo requestInfo = new RequestInfo(null, ULS.CorrelationGetVisibleID());
		foreach (Tuple<Guid, DateTime> item2 in list)
		{
			using (new SPMonitoredScope("Delete the whole Partition to ABS in site : " + item2.Item1))
			{
				try
				{
					DeletePartitionResult result = new DeletePartitionResult();
					ABSStore.DeletePartition(item2.Item1.ToString(), result, requestInfo, item2.Item2);
				}
				catch (Exception innerEx)
				{
					throw new SPException($"Delete site {item2.Item1} failed.", innerEx);
				}
			}
		}
	}
}
