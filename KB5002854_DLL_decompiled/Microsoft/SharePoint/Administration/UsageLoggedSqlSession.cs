using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class UsageLoggedSqlSession : SqlSession
{
	private string m_name;

	private PCID m_AccessPerfCounter;

	private uint m_ulsTagToRecordAccess;

	private ULSPerfmonInstance m_PerfmonInstance;

	private void SetupPerfmonInstance()
	{
		if (m_PerfmonInstance == null)
		{
			try
			{
				string instanceName = SPPerformanceCounterAgent.GetInstanceName();
				m_PerfmonInstance = ULSPerfmonInstanceManager.GetInstance(POID.WSSInstance_Obj, instanceName);
				ULS.SendTraceTag(18428814u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "UsageLoggedSqlSession: Setting up PerfMon Instance with name {0}.", instanceName);
			}
			catch
			{
				ULS.SendTraceTag(18428815u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "UsageLoggedSqlSession: Caught exception while getting perfmon instance");
			}
		}
	}

	public UsageLoggedSqlSession(string name, PCID accessPerfCounter, uint ulsTagToRecordAccess, SafeSqlConnectionStringBuilder connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partKey)
		: base(connectionString, identity, minCmdTimeout, bindReqGuid, isSqlAzure, SPFeatureId.SPDatabase_Config, partKey)
	{
		m_name = name;
		m_AccessPerfCounter = accessPerfCounter;
		m_ulsTagToRecordAccess = ulsTagToRecordAccess;
		SetupPerfmonInstance();
	}

	protected override void OnPreExecuteCommand(SqlCommand command)
	{
		try
		{
			if (m_PerfmonInstance != null)
			{
				m_PerfmonInstance.PerfmonIncrement(m_AccessPerfCounter, 1L);
			}
			ULS.SendTraceTag(m_ulsTagToRecordAccess, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "UsageLoggedSqlSession: Before executing command against {0}. Command is {1}", m_name, (!string.IsNullOrEmpty(command.CommandText)) ? command.CommandText : "EMPTY");
		}
		catch
		{
		}
		base.OnPreExecuteCommand(command);
	}
}
