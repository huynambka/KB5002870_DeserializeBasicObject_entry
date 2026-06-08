using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[Guid("9BCADDEB-328D-4602-9B48-470C2AE301D6")]
internal sealed class SPWorkflowTimerServiceInstance : SPServiceInstance
{
	internal static string DefaultName = "spworkflowtimerv4i";

	[Persisted]
	private int m_batchSize;

	public override string TypeName => SPResource.GetString("WorkflowTimerServiceInstanceTypeName");

	public int BatchSize
	{
		get
		{
			return m_batchSize;
		}
		set
		{
			if (value < 0 || value > 50000)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_batchSize = value;
		}
	}

	public override SPActionLink ManageLink => new SPActionLink(SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/workflowtimer.aspx", "ServerId", base.ParentId.ToString()));

	public SPWorkflowTimerServiceInstance()
	{
	}

	public SPWorkflowTimerServiceInstance(string name, SPServer server, SPWorkflowTimerService service)
		: base(name, server, service)
	{
		Status = SPObjectStatus.Online;
		m_batchSize = service.DefaultBatchSize;
	}

	internal static void Ensure()
	{
		SPServer local = SPServer.Local;
		SPWorkflowTimerService sPWorkflowTimerService = SPWorkflowTimerService.Ensure();
		if (null == sPWorkflowTimerService)
		{
			ULS.SendTraceTag(962946919u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "SPWorkflowTimerService could not be found on this farm.");
			throw new SPException();
		}
		SPWorkflowTimerServiceInstance value = local.ServiceInstances.GetValue<SPWorkflowTimerServiceInstance>(DefaultName);
		if (value == null)
		{
			value = new SPWorkflowTimerServiceInstance(DefaultName, local, sPWorkflowTimerService);
			local.ServiceInstances.Ensure(value);
		}
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole)
		{
			return SPServerRole.Application == serverRole;
		}
		return true;
	}
}
