using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A9F RID: 2719
	[Guid("A0CC67E5-E249-4f6b-BDC2-ADED1D9B808C")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPAppDomainBindingCreationJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073AF RID: 29615 RVA: 0x00354565 File Offset: 0x00352765
		public SPAppDomainBindingCreationJobDefinition()
		{
		}

		// Token: 0x060073B0 RID: 29616 RVA: 0x0035456D File Offset: 0x0035276D
		public SPAppDomainBindingCreationJobDefinition(string serverComment, int port, bool isSSL)
			: base(SPAppDomainBindingCreationJobDefinition.GenerateJobName(serverComment), SPWebService.ContentService, null, SPJobLockType.None)
		{
			this.m_ServerComment = serverComment;
			this.m_Port = port;
			this.m_IsSSL = isSSL;
			base.SkipOriginatingServer = false;
		}

		// Token: 0x1700217E RID: 8574
		// (get) Token: 0x060073B1 RID: 29617 RVA: 0x0035459E File Offset: 0x0035279E
		public override string DisplayName
		{
			get
			{
				return SPAppDomainBindingCreationJobDefinition.GenerateJobName(this.m_ServerComment);
			}
		}

		// Token: 0x1700217F RID: 8575
		// (get) Token: 0x060073B2 RID: 29618 RVA: 0x003545AB File Offset: 0x003527AB
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebApplicationAddBindingJobDescription", new object[0]);
			}
		}

		// Token: 0x060073B3 RID: 29619 RVA: 0x003545C0 File Offset: 0x003527C0
		public override void Execute(Guid targetInstanceId)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationServiceUtilities.AddBindingInIIS(this.m_ServerComment, this.m_Port, this.m_IsSSL);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoAddBindingInIIS(this.m_ServerComment, this.m_Port, this.m_IsSSL);
		}

		// Token: 0x060073B4 RID: 29620 RVA: 0x0035460C File Offset: 0x0035280C
		private static string GenerateJobName(string serverComment)
		{
			return SPResource.GetString("WebApplicationAddBindingJobTitle", new object[] { serverComment });
		}

		// Token: 0x040042E4 RID: 17124
		[Persisted]
		private string m_ServerComment;

		// Token: 0x040042E5 RID: 17125
		[Persisted]
		private int m_Port;

		// Token: 0x040042E6 RID: 17126
		[Persisted]
		private bool m_IsSSL;
	}
}
