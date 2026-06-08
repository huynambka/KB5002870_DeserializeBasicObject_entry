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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006FC RID: 1788
	[Guid("D6FA87B5-25A7-4097-948D-2E4EEE5C8D83")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPDeletedABSBlobTableCleanupJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060045B0 RID: 17840 RVA: 0x0022A0FF File Offset: 0x002282FF
		public SPDeletedABSBlobTableCleanupJobDefinition()
		{
		}

		// Token: 0x060045B1 RID: 17841 RVA: 0x0022A107 File Offset: 0x00228307
		public SPDeletedABSBlobTableCleanupJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x060045B2 RID: 17842 RVA: 0x0022A111 File Offset: 0x00228311
		public override string DisplayName
		{
			get
			{
				return "DeleteUnusedAbs";
			}
		}

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x060045B3 RID: 17843 RVA: 0x0022A118 File Offset: 0x00228318
		public override string Description
		{
			get
			{
				return "job to move the abs streams.";
			}
		}

		// Token: 0x060045B4 RID: 17844 RVA: 0x0022A120 File Offset: 0x00228320
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
			{
				return;
			}
			if (!db.DrainingToAbsTimerJobEnabled)
			{
				return;
			}
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(4989859U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Delete job enabled, but we are unable to get an AbsBlobStore.");
				return;
			}
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				return;
			}
			bool flag = true;
			long num = 0L;
			long fetchLimit = base.FetchLimit;
			DateTime dateTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			while (flag && !jobState.ShouldStop && num < fetchLimit && DateTime.Now < dateTime)
			{
				using (new SPMonitoredScope("Delete Expires ABS  for DB : " + db.Name + " Counter :" + num.ToString(CultureInfo.InvariantCulture)))
				{
					this.DeleteExpiredABS(currentContentAbsStore, db, out flag);
				}
				num += 1L;
			}
		}

		// Token: 0x060045B5 RID: 17845 RVA: 0x0022A208 File Offset: 0x00228408
		private void DeleteExpiredABS(BlobStore ABSStore, SPContentDatabase db, out bool moreBlobs)
		{
			moreBlobs = false;
			List<Tuple<Guid, DateTime>> list = new List<Tuple<Guid, DateTime>>();
			int num = 1000;
			int num2 = 31;
			DateTime dateTime = DateTime.UtcNow.AddDays((double)(-(double)num2));
			using (new SPMonitoredScope("Remove  Expired ABS store in db : " + db.Name))
			{
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CleanDeletedABSBlob(new DateTime?(dateTime), new int?(num)))
					{
						SqlSession sqlSession = db.SqlSession;
						using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
						{
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
							{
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
										Guid guid = (Guid)value;
										list.Add(new Tuple<Guid, DateTime>(guid, dateTime));
									}
								}
								moreBlobs = num3 == num;
							}
						}
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
				}
				catch (SqlException)
				{
					throw;
				}
			}
			RequestInfo requestInfo = new RequestInfo(null, ULS.CorrelationGetVisibleID());
			foreach (Tuple<Guid, DateTime> tuple in list)
			{
				using (new SPMonitoredScope("Delete the whole Partition to ABS in site : " + tuple.Item1))
				{
					try
					{
						DeletePartitionResult deletePartitionResult = new DeletePartitionResult();
						ABSStore.DeletePartition(tuple.Item1.ToString(), deletePartitionResult, requestInfo, tuple.Item2);
					}
					catch (Exception ex)
					{
						throw new SPException(string.Format("Delete site {0} failed.", tuple.Item1), ex);
					}
				}
			}
		}

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x060045B6 RID: 17846 RVA: 0x0022A468 File Offset: 0x00228668
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04002C3E RID: 11326
		internal const string DefaultName = "job-DeletedABSBlob-cleanup";
	}
}
