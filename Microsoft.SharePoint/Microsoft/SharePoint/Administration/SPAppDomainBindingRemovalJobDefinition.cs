using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA0 RID: 2720
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("637DC17E-7C46-4018-A313-A16CA05F8BEA")]
	internal class SPAppDomainBindingRemovalJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073B5 RID: 29621 RVA: 0x0035462F File Offset: 0x0035282F
		public SPAppDomainBindingRemovalJobDefinition()
		{
		}

		// Token: 0x060073B6 RID: 29622 RVA: 0x00354637 File Offset: 0x00352837
		public SPAppDomainBindingRemovalJobDefinition(string serverComment, int port, bool isSSL)
			: base(SPAppDomainBindingRemovalJobDefinition.GenerateJobName(serverComment), SPWebService.ContentService, null, SPJobLockType.None)
		{
			this.m_ServerComment = serverComment;
			this.m_Port = port;
			this.m_IsSSL = isSSL;
			base.SkipOriginatingServer = false;
		}

		// Token: 0x17002180 RID: 8576
		// (get) Token: 0x060073B7 RID: 29623 RVA: 0x00354668 File Offset: 0x00352868
		public override string DisplayName
		{
			get
			{
				return SPAppDomainBindingRemovalJobDefinition.GenerateJobName(this.m_ServerComment);
			}
		}

		// Token: 0x17002181 RID: 8577
		// (get) Token: 0x060073B8 RID: 29624 RVA: 0x00354675 File Offset: 0x00352875
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebApplicationRemoveBindingJobDescription", new object[0]);
			}
		}

		// Token: 0x060073B9 RID: 29625 RVA: 0x00354688 File Offset: 0x00352888
		public override void Execute(Guid targetInstanceId)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationServiceUtilities.RemoveBindingFromIIS(this.m_ServerComment, this.m_Port, this.m_IsSSL);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoRemoveBindingFromIIS(this.m_ServerComment, this.m_Port, this.m_IsSSL);
		}

		// Token: 0x060073BA RID: 29626 RVA: 0x003546D4 File Offset: 0x003528D4
		private static string GenerateJobName(string serverComment)
		{
			return SPResource.GetString("WebApplicationRemoveBindingJobTitle", new object[] { serverComment });
		}

		// Token: 0x040042E7 RID: 17127
		[Persisted]
		private string m_ServerComment;

		// Token: 0x040042E8 RID: 17128
		[Persisted]
		private int m_Port;

		// Token: 0x040042E9 RID: 17129
		[Persisted]
		private bool m_IsSSL;
	}
}
