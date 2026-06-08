using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRunningJob
{
	private SPRunningJobCollection m_runjobs;

	private Guid m_serviceId;

	private Guid m_webApplicationId;

	private Guid m_jobDefinitionId;

	private string m_jobDefinitionTitle;

	private Guid m_serverId;

	private string m_serverName = string.Empty;

	private DateTime m_startTime;

	private int m_percentageDone;

	private SPRunningJobStatus m_status;

	public SPPersistedObject Parent
	{
		get
		{
			if (WebApplicationId == Guid.Empty)
			{
				return m_runjobs.Parent.Farm.GetObject(ServiceId);
			}
			return m_runjobs.Parent.Farm.GetObject(WebApplicationId);
		}
	}

	public Guid ServiceId => m_serviceId;

	public Guid WebApplicationId => m_webApplicationId;

	public SPJobDefinition JobDefinition
	{
		get
		{
			if (WebApplicationId == Guid.Empty)
			{
				return (Parent as SPService).JobDefinitions[JobDefinitionId];
			}
			return (Parent as SPWebApplication).JobDefinitions[JobDefinitionId];
		}
	}

	public Guid JobDefinitionId => m_jobDefinitionId;

	public string JobDefinitionTitle => m_jobDefinitionTitle;

	public string ServerName => m_serverName;

	public SPRunningJobStatus Status => m_status;

	public DateTime StartTime => m_startTime;

	public int PercentageDone => m_percentageDone;

	public Guid? TargetInstanceId
	{
		get
		{
			Guid? result = null;
			if (SPConfigurationDatabase.Local.SupportsGetTimerTargetInstanceId)
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetTimerTargetInstanceId(m_jobDefinitionId);
				using SqlDataReader sqlDataReader = SPConfigurationDatabase.Local.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
				if (sqlDataReader.Read())
				{
					result = sqlDataReader.GetGuid(0);
					return result;
				}
			}
			return result;
		}
	}

	internal SPRunningJob(SPRunningJobCollection runjobs, Guid serverId, Guid serviceId, Guid webApplicationId, Guid jobDefintionId, string jobDefintionTitle, SPRunningJobStatus status, DateTime startTime, int percentageDone)
	{
		m_runjobs = runjobs;
		m_serverId = serverId;
		m_serviceId = serviceId;
		m_webApplicationId = webApplicationId;
		m_jobDefinitionId = jobDefintionId;
		m_jobDefinitionTitle = jobDefintionTitle;
		m_status = status;
		m_startTime = startTime;
		m_percentageDone = percentageDone;
		if (m_serverId != Guid.Empty)
		{
			SPServer sPServer = SPFarm.Local.Servers[m_serverId];
			if (sPServer != null)
			{
				m_serverName = sPServer.DisplayName;
			}
		}
	}
}
