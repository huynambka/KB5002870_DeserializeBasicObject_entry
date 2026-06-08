using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA2 RID: 2722
	[Guid("7F515158-1BB8-4c20-8CE7-1F72F3A4F869")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPIisWebsiteUnprovisioningJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073C1 RID: 29633 RVA: 0x0035478B File Offset: 0x0035298B
		public SPIisWebsiteUnprovisioningJobDefinition()
		{
		}

		// Token: 0x060073C2 RID: 29634 RVA: 0x00354794 File Offset: 0x00352994
		public SPIisWebsiteUnprovisioningJobDefinition(bool deleteWebSites, string[] serverComments, string applicationPoolId, string[] vdirs, Guid webAppId, bool webAppUnprovisioning)
			: base((serverComments.Length > 0) ? ("Unprovisioning " + ((serverComments[0].Length < 110) ? serverComments[0] : serverComments[0].Substring(0, 110))) : ("Unprovisioning " + applicationPoolId.ToString()), SPWebService.ContentService, null, SPJobLockType.None)
		{
			this.m_DeleteWebSites = deleteWebSites;
			this.m_ServerComments = serverComments;
			this.m_ApplicationPoolId = applicationPoolId;
			this.m_Vdirs = vdirs;
			this.m_WebAppId = webAppId;
			base.SkipOriginatingServer = true;
			this.m_WebAppUnprovisioning = webAppUnprovisioning;
		}

		// Token: 0x17002184 RID: 8580
		// (get) Token: 0x060073C3 RID: 29635 RVA: 0x00354820 File Offset: 0x00352A20
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebApplicationUnprovisioningJobTitle", new object[] { (this.m_ServerComments.Length > 0) ? this.m_ServerComments[0] : this.m_ApplicationPoolId.ToString() });
			}
		}

		// Token: 0x17002185 RID: 8581
		// (get) Token: 0x060073C4 RID: 29636 RVA: 0x00354862 File Offset: 0x00352A62
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPIisWebsiteUnprovisioningJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x060073C5 RID: 29637 RVA: 0x00354874 File Offset: 0x00352A74
		public override void Execute(Guid targetInstanceId)
		{
			SPWebApplication.UnprovisionIisWebSites(this.m_DeleteWebSites, this.m_ServerComments, this.m_ApplicationPoolId);
			SPSolution.RetractSolutions(base.Farm, this.m_WebAppId, this.m_Vdirs, this.m_ServerComments, this.m_WebAppUnprovisioning);
		}

		// Token: 0x040042EB RID: 17131
		[Persisted]
		private string[] m_ServerComments;

		// Token: 0x040042EC RID: 17132
		[Persisted]
		private string m_ApplicationPoolId;

		// Token: 0x040042ED RID: 17133
		[Persisted]
		private bool m_DeleteWebSites;

		// Token: 0x040042EE RID: 17134
		[Persisted]
		private string[] m_Vdirs;

		// Token: 0x040042EF RID: 17135
		[Persisted]
		private Guid m_WebAppId;

		// Token: 0x040042F0 RID: 17136
		[Persisted]
		private bool m_WebAppUnprovisioning;
	}
}
