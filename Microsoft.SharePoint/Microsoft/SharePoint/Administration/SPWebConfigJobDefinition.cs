using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000753 RID: 1875
	[Guid("8646DD79-4BA5-43d1-A5F8-FA6B134B7EE4")]
	internal sealed class SPWebConfigJobDefinition : SPJobDefinition
	{
		// Token: 0x06004918 RID: 18712 RVA: 0x0023DD8C File Offset: 0x0023BF8C
		public SPWebConfigJobDefinition()
		{
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x0023DD94 File Offset: 0x0023BF94
		public SPWebConfigJobDefinition(SPService service)
			: base("job-webconfig-modification", service, null, SPJobLockType.None)
		{
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x0600491A RID: 18714 RVA: 0x0023DDA4 File Offset: 0x0023BFA4
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebConfigModificationJobDescription", new object[0]);
			}
		}

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x0600491B RID: 18715 RVA: 0x0023DDB6 File Offset: 0x0023BFB6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebConfigModifyTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x0023DDC8 File Offset: 0x0023BFC8
		public override void Execute(Guid targetInstanceId)
		{
			SPWebService spwebService = (SPWebService)base.Service;
			foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
			{
				try
				{
					spwebApplication.ApplyWebConfigModifications();
				}
				catch (Exception ex)
				{
					ULSEvent.eventULS6870.Send(SPResource.GetString("JobExecuteException", new object[]
					{
						"SPWebConfigJobDefinition",
						base.Id.ToString()
					}), ex.Message);
					ULS.SendTraceTag(946303073U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", new object[] { ex.StackTrace });
				}
			}
		}

		// Token: 0x04002DB1 RID: 11697
		private const string JobName = "job-webconfig-modification";
	}
}
