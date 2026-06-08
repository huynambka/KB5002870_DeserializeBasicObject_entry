using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public class SyncNotificationEndpointInfo
{
	public virtual string ServerName { get; set; }

	public virtual string ServerBuild { get; set; }

	public virtual string MasterCorrelationId { get; set; }

	public virtual string WorkloadCorrelationId { get; set; }

	public virtual bool IsNotifySuccess { get; set; }

	internal SyncNotificationEndpointInfo(string masterCorrelationId, string workloadCorrelationId, bool isNotifySuccess, string serverName, string serverBuild)
	{
		ServerName = serverName;
		ServerBuild = serverBuild;
		MasterCorrelationId = masterCorrelationId;
		WorkloadCorrelationId = workloadCorrelationId;
		IsNotifySuccess = isNotifySuccess;
	}

	protected internal SyncNotificationEndpointInfo(string masterCorrelationId, string workloadCorrelationId, bool isNotifySuccess)
	{
		ServerName = Environment.MachineName;
		ServerBuild = CommonUtility.GetAssemblyFileVersion();
		MasterCorrelationId = masterCorrelationId;
		WorkloadCorrelationId = workloadCorrelationId;
		IsNotifySuccess = isNotifySuccess;
	}

	protected internal SyncNotificationEndpointInfo()
	{
	}

	public static SyncNotificationEndpointInfo CreateForWorkload(string masterCorrelationId, string workloadCorrelationId, bool isNotifySuccess)
	{
		return new SyncNotificationEndpointInfo(masterCorrelationId, workloadCorrelationId, isNotifySuccess);
	}

	public static SyncNotificationEndpointInfo CreateForMaster(string masterCorrelationId, string workloadCorrelationId, bool isNotifySuccess, string serverName, string serverBuild)
	{
		return new SyncNotificationEndpointInfo(masterCorrelationId, workloadCorrelationId, isNotifySuccess, serverName, serverBuild);
	}

	public override string ToString()
	{
		return $"ServerName:{ServerName}; ServerBuild:{ServerBuild}; MasterCorrelationId:{MasterCorrelationId}; WorkloadCorrelationId:{WorkloadCorrelationId}; IsNotifySuccess:{IsNotifySuccess};";
	}
}
