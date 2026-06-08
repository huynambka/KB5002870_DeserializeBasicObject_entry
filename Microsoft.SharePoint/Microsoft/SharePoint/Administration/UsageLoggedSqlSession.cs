using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007D6 RID: 2006
	internal class UsageLoggedSqlSession : SqlSession
	{
		// Token: 0x06004F2A RID: 20266 RVA: 0x00265F38 File Offset: 0x00264138
		private void SetupPerfmonInstance()
		{
			if (this.m_PerfmonInstance == null)
			{
				try
				{
					string instanceName = SPPerformanceCounterAgent.GetInstanceName();
					this.m_PerfmonInstance = ULSPerfmonInstanceManager.GetInstance(POID.WSSInstance_Obj, instanceName);
					ULS.SendTraceTag(18428814U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "UsageLoggedSqlSession: Setting up PerfMon Instance with name {0}.", new object[] { instanceName });
				}
				catch
				{
					ULS.SendTraceTag(18428815U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "UsageLoggedSqlSession: Caught exception while getting perfmon instance");
				}
			}
		}

		// Token: 0x06004F2B RID: 20267 RVA: 0x00265FB4 File Offset: 0x002641B4
		public UsageLoggedSqlSession(string name, PCID accessPerfCounter, uint ulsTagToRecordAccess, SafeSqlConnectionStringBuilder connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partKey)
			: base(connectionString, identity, minCmdTimeout, bindReqGuid, isSqlAzure, SPFeatureId.SPDatabase_Config, partKey)
		{
			this.m_name = name;
			this.m_AccessPerfCounter = accessPerfCounter;
			this.m_ulsTagToRecordAccess = ulsTagToRecordAccess;
			this.SetupPerfmonInstance();
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x00265FE8 File Offset: 0x002641E8
		protected override void OnPreExecuteCommand(SqlCommand command)
		{
			try
			{
				if (this.m_PerfmonInstance != null)
				{
					this.m_PerfmonInstance.PerfmonIncrement(this.m_AccessPerfCounter, 1L);
				}
				ULS.SendTraceTag(this.m_ulsTagToRecordAccess, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "UsageLoggedSqlSession: Before executing command against {0}. Command is {1}", new object[]
				{
					this.m_name,
					(!string.IsNullOrEmpty(command.CommandText)) ? command.CommandText : "EMPTY"
				});
			}
			catch
			{
			}
			base.OnPreExecuteCommand(command);
		}

		// Token: 0x04003027 RID: 12327
		private string m_name;

		// Token: 0x04003028 RID: 12328
		private PCID m_AccessPerfCounter;

		// Token: 0x04003029 RID: 12329
		private uint m_ulsTagToRecordAccess;

		// Token: 0x0400302A RID: 12330
		private ULSPerfmonInstance m_PerfmonInstance;
	}
}
