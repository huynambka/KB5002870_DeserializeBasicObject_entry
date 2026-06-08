using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000754 RID: 1876
	[Guid("C975D4E8-741C-4EC0-80B4-EBABB429C879")]
	internal sealed class SPWebApplicationWebConfigJobDefinition : SPJobDefinition
	{
		// Token: 0x0600491D RID: 18717 RVA: 0x0023DEA8 File Offset: 0x0023C0A8
		public SPWebApplicationWebConfigJobDefinition()
		{
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x0023DEB0 File Offset: 0x0023C0B0
		public SPWebApplicationWebConfigJobDefinition(SPWebApplication webApp)
			: base("job-webapp-webconfig-modification", webApp, null, SPJobLockType.None)
		{
		}

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x0600491F RID: 18719 RVA: 0x0023DEC0 File Offset: 0x0023C0C0
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebConfigModificationJobDescription", new object[0]);
			}
		}

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06004920 RID: 18720 RVA: 0x0023DED2 File Offset: 0x0023C0D2
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebConfigModifyTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x0023DEE4 File Offset: 0x0023C0E4
		public override void Execute(Guid targetInstanceId)
		{
			SPWebApplication webApplication = base.WebApplication;
			try
			{
				webApplication.ApplyWebConfigModifications();
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS6870.Send(SPResource.GetString("JobExecuteException", new object[]
				{
					"SPWebApplicationWebConfigJobDefinition",
					base.Id.ToString()
				}), ex.Message);
				ULS.SendTraceTag(509223580U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", new object[] { ex.StackTrace });
			}
		}

		// Token: 0x04002DB2 RID: 11698
		private const string JobName = "job-webapp-webconfig-modification";
	}
}
