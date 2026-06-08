using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPJobHistory
{
	private long m_historyId;

	private Guid m_jobDefinitionId;

	private string m_jobDefinitionTitle;

	private Guid m_webApplicationId;

	private string m_webApplicationName;

	private Guid m_serviceId;

	private Guid m_serverId;

	private string m_serverName;

	private SPRunningJobStatus m_status;

	private DateTime m_startTime;

	private DateTime m_endTime;

	private string m_databaseName;

	private string m_errorMessage;

	internal long HistoryId => m_historyId;

	public Guid JobDefinitionId => m_jobDefinitionId;

	public string JobDefinitionTitle => m_jobDefinitionTitle;

	public Guid WebApplicationId => m_webApplicationId;

	public string WebApplicationName => m_webApplicationName;

	public Guid ServiceId => m_serviceId;

	public Guid ServerId => m_serverId;

	public string ServerName => m_serverName;

	public SPRunningJobStatus Status => m_status;

	public DateTime StartTime => m_startTime;

	public DateTime EndTime => m_endTime;

	public string DatabaseName => m_databaseName;

	public string ErrorMessage => m_errorMessage;

	internal SPJobHistory(long historyId, Guid jobDefinitionId, string jobDefinitionTitle, Guid webApplicationId, string webApplicationName, Guid serviceId, Guid serverId, string serverName, SPRunningJobStatus status, DateTime startTime, DateTime endTime, string databaseName, string errorMessage)
	{
		m_historyId = historyId;
		m_jobDefinitionId = jobDefinitionId;
		m_jobDefinitionTitle = jobDefinitionTitle;
		m_webApplicationId = webApplicationId;
		m_webApplicationName = webApplicationName;
		m_serviceId = serviceId;
		m_serverId = serverId;
		m_serverName = serverName;
		m_status = status;
		m_startTime = startTime;
		m_endTime = endTime;
		m_databaseName = databaseName;
		m_errorMessage = errorMessage;
	}
}
