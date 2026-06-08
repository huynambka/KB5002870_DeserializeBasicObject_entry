using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002520 RID: 9504
	[Guid("9BCADDEB-328D-4602-9B48-470C2AE301D6")]
	internal sealed class SPWorkflowTimerServiceInstance : SPServiceInstance
	{
		// Token: 0x06017547 RID: 95559 RVA: 0x008E8A6E File Offset: 0x008E6C6E
		public SPWorkflowTimerServiceInstance()
		{
		}

		// Token: 0x06017548 RID: 95560 RVA: 0x008E8A76 File Offset: 0x008E6C76
		public SPWorkflowTimerServiceInstance(string name, SPServer server, SPWorkflowTimerService service)
			: base(name, server, service)
		{
			this.Status = SPObjectStatus.Online;
			this.m_batchSize = service.DefaultBatchSize;
		}

		// Token: 0x17006F86 RID: 28550
		// (get) Token: 0x06017549 RID: 95561 RVA: 0x008E8A94 File Offset: 0x008E6C94
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("WorkflowTimerServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17006F87 RID: 28551
		// (get) Token: 0x0601754A RID: 95562 RVA: 0x008E8AA6 File Offset: 0x008E6CA6
		// (set) Token: 0x0601754B RID: 95563 RVA: 0x008E8AAE File Offset: 0x008E6CAE
		public int BatchSize
		{
			get
			{
				return this.m_batchSize;
			}
			set
			{
				if (value < 0 || value > 50000)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_batchSize = value;
			}
		}

		// Token: 0x17006F88 RID: 28552
		// (get) Token: 0x0601754C RID: 95564 RVA: 0x008E8ACC File Offset: 0x008E6CCC
		public override SPActionLink ManageLink
		{
			get
			{
				return new SPActionLink(SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/workflowtimer.aspx", "ServerId", base.ParentId.ToString()));
			}
		}

		// Token: 0x0601754D RID: 95565 RVA: 0x008E8B04 File Offset: 0x008E6D04
		internal static void Ensure()
		{
			SPServer local = SPServer.Local;
			SPWorkflowTimerService spworkflowTimerService = SPWorkflowTimerService.Ensure();
			if (null == spworkflowTimerService)
			{
				ULS.SendTraceTag(962946919U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "SPWorkflowTimerService could not be found on this farm.");
				throw new SPException();
			}
			SPWorkflowTimerServiceInstance spworkflowTimerServiceInstance = local.ServiceInstances.GetValue<SPWorkflowTimerServiceInstance>(SPWorkflowTimerServiceInstance.DefaultName);
			if (spworkflowTimerServiceInstance == null)
			{
				spworkflowTimerServiceInstance = new SPWorkflowTimerServiceInstance(SPWorkflowTimerServiceInstance.DefaultName, local, spworkflowTimerService);
				local.ServiceInstances.Ensure(spworkflowTimerServiceInstance);
			}
		}

		// Token: 0x0601754E RID: 95566 RVA: 0x008E8B76 File Offset: 0x008E6D76
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole;
		}

		// Token: 0x0400F14B RID: 61771
		internal static string DefaultName = "spworkflowtimerv4i";

		// Token: 0x0400F14C RID: 61772
		[Persisted]
		private int m_batchSize;
	}
}
