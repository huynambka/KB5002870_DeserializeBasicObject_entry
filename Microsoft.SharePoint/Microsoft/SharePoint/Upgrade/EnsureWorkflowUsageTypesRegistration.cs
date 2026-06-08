using System;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C6 RID: 12742
	[TargetSchemaVersion("4.0.14.0")]
	internal sealed class EnsureWorkflowUsageTypesRegistration : SPFarmAction
	{
		// Token: 0x17009D32 RID: 40242
		// (get) Token: 0x0601E703 RID: 124675 RVA: 0x00A7C0A8 File Offset: 0x00A7A2A8
		public override string Description
		{
			get
			{
				return "Registers the usage types for workflow telemetry";
			}
		}

		// Token: 0x0601E704 RID: 124676 RVA: 0x00A7C0AF File Offset: 0x00A7A2AF
		public override void Upgrade()
		{
			SPWorkflowTimerService.Ensure();
		}
	}
}
