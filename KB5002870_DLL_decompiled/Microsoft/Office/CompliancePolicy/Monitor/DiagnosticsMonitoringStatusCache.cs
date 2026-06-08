using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.Monitor;

public sealed class DiagnosticsMonitoringStatusCache
{
	internal Action<IEnumerable<PublishMonitoringStatus>> PublishStatusDelegate { get; set; }

	internal Dictionary<Guid, PublishMonitoringStatus> Statuses { get; set; }

	internal string CorrelationId { get; set; }

	internal Guid TenantId { get; set; }

	public DiagnosticsMonitoringStatusCache(Guid tenantId, string correlationId, Action<IEnumerable<PublishMonitoringStatus>> publishStatusDelegate)
	{
		ArgumentValidator.ThrowIfNull("publishStatusDelegate", publishStatusDelegate);
		TenantId = tenantId;
		CorrelationId = correlationId;
		PublishStatusDelegate = publishStatusDelegate;
		Statuses = new Dictionary<Guid, PublishMonitoringStatus>();
	}

	public void UpdateCache(Guid objectId, ConfigurationObjectType objectType, PolicyVersion objectVersion, Workload workload, UnifiedPolicyMonitoringStage stage, string status)
	{
		UpdateCache(objectId, objectType, objectVersion, workload, stage, status, null);
	}

	public void DropCache(Guid objectId)
	{
		if (Statuses.ContainsKey(objectId))
		{
			Statuses.Remove(objectId);
		}
	}

	public void UpdateCache(Guid objectId, ConfigurationObjectType objectType, PolicyVersion objectVersion, Workload workload, UnifiedPolicyMonitoringStage stage, string status, string message)
	{
		if (!Statuses.ContainsKey(objectId))
		{
			Statuses[objectId] = new PublishMonitoringStatus
			{
				ObjectId = objectId,
				ObjectType = objectType
			};
		}
		Statuses[objectId].Version = objectVersion;
		Statuses[objectId].Workload = workload;
		Statuses[objectId].Stage = stage;
		Statuses[objectId].Status = status;
		Statuses[objectId].Message = message;
	}

	public void PublishStatus()
	{
		PublishStatus(null);
	}

	public void PublishStatus(Exception defaultException)
	{
		if (!Statuses.Any())
		{
			return;
		}
		string text = defaultException?.ToString();
		foreach (PublishMonitoringStatus value in Statuses.Values)
		{
			value.CorrelationId = CorrelationId;
			value.TenantId = TenantId;
			if (IsStatusIncomplete(value) && !string.IsNullOrEmpty(text))
			{
				value.Status = "Error";
				value.Message = text;
			}
		}
		PublishStatusDelegate(Statuses.Values);
		Statuses.Clear();
	}

	internal static bool IsStatusIncomplete(PublishMonitoringStatus status)
	{
		return status.Status == "Started";
	}
}
