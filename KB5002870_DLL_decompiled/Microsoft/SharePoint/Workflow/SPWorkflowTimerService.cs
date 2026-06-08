using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow;

[Guid("1BE2E6DC-5A0D-465D-886D-CAD17D037F24")]
internal sealed class SPWorkflowTimerService : SPService
{
	internal const int SingleWorkflowEpisodeTimeoutDefault = 900000;

	internal static string DefaultName = "spworkflowtimerv4";

	[Persisted]
	private int m_singleWorkflowEpisodeTimeout = 900000;

	public override string TypeName => SPResource.GetString("WorkflowTimerServiceTypeName");

	public override string Description => SPResource.GetString("WorkflowTimerServiceDescription");

	public int DefaultBatchSize
	{
		get
		{
			return SPWebService.ContentService.WorkflowEventDeliveryBatchSize;
		}
		set
		{
			SPWebService.ContentService.WorkflowEventDeliveryBatchSize = value;
		}
	}

	public int SingleWorkflowEpisodeTimeout
	{
		get
		{
			return m_singleWorkflowEpisodeTimeout;
		}
		set
		{
			m_singleWorkflowEpisodeTimeout = value;
		}
	}

	public SPWorkflowTimerService()
	{
	}

	public SPWorkflowTimerService(string name, SPFarm farm)
		: base(name, farm)
	{
		Status = SPObjectStatus.Online;
		AutoProvision = true;
	}

	internal static SPWorkflowTimerService Ensure()
	{
		SPFarm local = SPFarm.Local;
		SPWorkflowTimerService sPWorkflowTimerService = local.Services.GetValue<SPWorkflowTimerService>(DefaultName);
		if (null == sPWorkflowTimerService)
		{
			sPWorkflowTimerService = new SPWorkflowTimerService(DefaultName, local);
			sPWorkflowTimerService.Update();
		}
		if (sPWorkflowTimerService.JobDefinitions.GetValue(typeof(SPWorkflowJobDefinition), "job-workflow") == null)
		{
			SPWorkflowJobDefinition sPWorkflowJobDefinition = new SPWorkflowJobDefinition("job-workflow", sPWorkflowTimerService);
			sPWorkflowJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			sPWorkflowJobDefinition.Update();
		}
		SPWorkflowTimerService value = local.Services.GetValue<SPWorkflowTimerService>(DefaultName);
		value.RegisterUsageTypes();
		return value;
	}

	internal void RegisterUsageTypes()
	{
		ULS.SendTraceTag(542599u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Registering types for workflow telemetry");
		WorkflowUsageTelemetryDefinition.RegisterUsageDefinition();
		ULS.SendTraceTag(542600u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Registered types for workflow telemetry");
	}
}
