using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB4 RID: 2740
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("9B0E9993-D086-4ce2-ABA9-B634E78A9E31")]
	internal class SPFileFragmentsTableCleanupJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x0600744B RID: 29771 RVA: 0x003581F6 File Offset: 0x003563F6
		public SPFileFragmentsTableCleanupJobDefinition()
		{
		}

		// Token: 0x0600744C RID: 29772 RVA: 0x003581FE File Offset: 0x003563FE
		public SPFileFragmentsTableCleanupJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021A9 RID: 8617
		// (get) Token: 0x0600744D RID: 29773 RVA: 0x00358208 File Offset: 0x00356408
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleCellStorageDataCleanup", new object[0]);
			}
		}

		// Token: 0x0600744E RID: 29774 RVA: 0x0035821C File Offset: 0x0035641C
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
			{
				return;
			}
			DateTime? dateTime = null;
			int num = 0;
			while ((long)num < base.FetchLimit && !jobState.ShouldStop)
			{
				bool flag = true;
				DateTime? dateTime2;
				SPFileFragmentsTableCleanupJobDefinition.ExecuteProcCleanupExpiredStreams(db, out dateTime2, out flag);
				if (!flag)
				{
					break;
				}
				if (dateTime2 != null)
				{
					ULS.SendTraceTag(8214750U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "SPFileFragmentsTableCleanupJobDefinition : DatabaseId : {0}, Database Name : {1} Last Expire Time (UTC): {2}", new object[]
					{
						db.Id,
						db.Name ?? "Unknown",
						dateTime2.ToString()
					});
					if (dateTime == null || dateTime > dateTime2.Value)
					{
						dateTime = new DateTime?(dateTime2.Value);
					}
				}
				num++;
			}
			ULS.SendTraceTag(8214751U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SPFileFragmentsTableCleanupJobDefinition : DatabaseId : {0}, Database Name : {1} Oldest Expire Time (UTC): {2}", new object[]
			{
				db.Id,
				db.Name ?? "Unknown",
				(dateTime != null) ? dateTime.Value.ToString(CultureInfo.InvariantCulture) : "None"
			});
			if (dateTime != null)
			{
				int days = (DateTime.UtcNow - dateTime.Value).Days;
				int fileFragmentsCleanupJobDelayThreshold = SPFileFragmentsTableCleanupJobDefinition.GetFileFragmentsCleanupJobDelayThreshold(db.WebApplication);
				if (days > fileFragmentsCleanupJobDelayThreshold)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPFileFragmentsTableCleanupJobDefinition : Oldest unexpired streams are too old. This database needs attention. DatabaseId : {0}, Database Name : {1} Oldest Expire Time (UTC): {2}  Difference in Days : {3} Threshold : {4}", new object[]
					{
						db.Id,
						db.Name ?? "Unknown",
						dateTime.Value.ToString(CultureInfo.InvariantCulture),
						days,
						fileFragmentsCleanupJobDelayThreshold
					});
					ULS.SendTraceTag(8693599U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, text);
				}
			}
		}

		// Token: 0x0600744F RID: 29775 RVA: 0x00358438 File Offset: 0x00356638
		private static int GetFileFragmentsCleanupJobDelayThreshold(SPWebApplication wa)
		{
			int num;
			if (!SPUtility.GetPropertyValueFromWebApplicationPropertyBag<int>(wa, "FileFragmentsCleanupJobDelayThreshold", out num))
			{
				num = 2;
			}
			return num;
		}

		// Token: 0x06007450 RID: 29776 RVA: 0x00358458 File Offset: 0x00356658
		private static void ExecuteProcCleanupExpiredStreams(SPContentDatabase db, out DateTime? lastExpireTime, out bool moreFilesToProcess)
		{
			SqlParameter sqlParameter = null;
			lastExpireTime = null;
			moreFilesToProcess = true;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CleanupExpiredStreams(new DateTime?(DateTime.UtcNow), new long?(1L), new bool?(true), out sqlParameter))
			{
				SqlSession sqlSession = db.SqlSession;
				bool bindRequestGuid = sqlSession.BindRequestGuid;
				if (!db.SupportsBITSStubFileCleanUp)
				{
					spsqlCommand.Parameters.RemoveAt("@EnableBITSStubFileCleanup");
				}
				if (!db.SupportsCleanupExpiredStreamsLastExpireTime)
				{
					spsqlCommand.Parameters.RemoveAt("@LastExpireTime");
				}
				try
				{
					sqlSession.BindRequestGuid = db.SupportsABSForDocStreams;
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
				finally
				{
					sqlSession.BindRequestGuid = bindRequestGuid;
				}
				if (sqlParameter != null)
				{
					lastExpireTime = sqlParameter.Value as DateTime?;
				}
				if (spsqlCommand.ReturnValue == 18)
				{
					moreFilesToProcess = false;
				}
				else if (spsqlCommand.ReturnValue != 0)
				{
					throw new Win32Exception(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x170021AA RID: 8618
		// (get) Token: 0x06007451 RID: 29777 RVA: 0x00358558 File Offset: 0x00356758
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPCellStorageDataCleanupJobDescription", new object[0]);
			}
		}

		// Token: 0x170021AB RID: 8619
		// (get) Token: 0x06007452 RID: 29778 RVA: 0x0035856A File Offset: 0x0035676A
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004339 RID: 17209
		internal const string DefaultName = "job-filefragments-cleanup";
	}
}
