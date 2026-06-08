using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow;

internal class WorkflowUsageTelemetryDefinition : SPUsageProvider
{
	private static SPColumnDefinition[] columns = new SPColumnDefinition[15]
	{
		new SPColumnDefinition("WorkflowID", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("TemplateID", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("ContentDBID", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("ObjectType", SqlDbType.Int),
		new SPColumnDefinition("NextScheduledRun", SqlDbType.DateTime),
		new SPColumnDefinition("WorkflowStartTime", SqlDbType.DateTime),
		new SPColumnDefinition("WorkflowEndTime", SqlDbType.DateTime),
		new SPColumnDefinition("WorkflowCompletionCode", SqlDbType.Int),
		new SPColumnDefinition("WorkflowUser", SqlDbType.Int),
		new SPColumnDefinition("ExecutionTime", SqlDbType.BigInt),
		new SPColumnDefinition("RequestCount", SqlDbType.Int),
		new SPColumnDefinition("QueryCount", SqlDbType.Int),
		new SPColumnDefinition("QueryDuration", SqlDbType.BigInt),
		new SPColumnDefinition("ServiceCallCount", SqlDbType.Int),
		new SPColumnDefinition("ServiceCallDuration", SqlDbType.BigInt)
	};

	public override IList<SPColumnDefinition> Columns => columns.ToList();

	public override string TableName => "WorkflowUsageTelemetry";

	public override bool ProvisionSchema => true;

	public override Type UsageEntryType => typeof(WorkflowTelemetryEntry);

	public override bool Hidden => false;

	public override string Description => "Definition of usage fields for workflow telemetry";

	public static WorkflowUsageTelemetryDefinition Local => SPUsageDefinition.GetLocal<WorkflowUsageTelemetryDefinition>();

	public WorkflowUsageTelemetryDefinition()
	{
	}

	public WorkflowUsageTelemetryDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public static void RegisterUsageDefinition()
	{
		ULS.SendTraceTag(542601u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowUsageTelemetryDefinition RegisterUsageDefinition()");
		WorkflowUsageTelemetryDefinition local = SPUsageDefinition.GetLocal<WorkflowUsageTelemetryDefinition>();
		if (null == local)
		{
			ULS.SendTraceTag(542602u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not get the usage definition for workflow telemetry for registration");
		}
		else if (!local.Enabled)
		{
			local.Enabled = true;
			local.Update();
		}
	}

	public static void UnregisterUsageDefinition()
	{
		ULS.SendTraceTag(542603u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowUsageTelemetryDefinition UnregisterUsageDefinition()");
		WorkflowUsageTelemetryDefinition local = SPUsageDefinition.GetLocal<WorkflowUsageTelemetryDefinition>();
		if (null == local)
		{
			ULS.SendTraceTag(542604u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not get the usage definition for workflow telemetry for unregistration");
		}
		else if (local.Enabled)
		{
			local.Enabled = false;
			local.Update();
		}
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return null;
	}
}
