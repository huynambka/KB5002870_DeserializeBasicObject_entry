using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPSyncNotificationEndpointInfo : SyncNotificationEndpointInfo
{
	public override string ServerName
	{
		get
		{
			return base.ServerName;
		}
		set
		{
			base.ServerName = value;
		}
	}

	public override string ServerBuild
	{
		get
		{
			return base.ServerBuild;
		}
		set
		{
			base.ServerBuild = value;
		}
	}

	public override string MasterCorrelationId
	{
		get
		{
			return base.MasterCorrelationId;
		}
		set
		{
			base.MasterCorrelationId = value;
		}
	}

	public override string WorkloadCorrelationId
	{
		get
		{
			return base.WorkloadCorrelationId;
		}
		set
		{
			base.WorkloadCorrelationId = value;
		}
	}

	public override bool IsNotifySuccess
	{
		get
		{
			return base.IsNotifySuccess;
		}
		set
		{
			base.IsNotifySuccess = value;
		}
	}

	public SPSyncNotificationEndpointInfo(string masterCorrelationId, string workloadCorrelationId, bool isNotifySuccess)
		: base(masterCorrelationId, workloadCorrelationId, isNotifySuccess)
	{
	}

	internal SPSyncNotificationEndpointInfo()
	{
	}
}
