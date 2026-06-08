using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A9E RID: 2718
	[Guid("C1F1A0FE-BEBB-4d91-9E5D-D63B2A78F7EC")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPWebApplicationProvisioningJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073A8 RID: 29608 RVA: 0x00354421 File Offset: 0x00352621
		public SPWebApplicationProvisioningJobDefinition()
		{
		}

		// Token: 0x060073A9 RID: 29609 RVA: 0x00354429 File Offset: 0x00352629
		public SPWebApplicationProvisioningJobDefinition(SPWebApplication app)
			: base(SPWebApplicationProvisioningJobDefinition.GenerateJobName(app), SPWebService.ContentService, null, SPJobLockType.None)
		{
			this.m_WebApplicationId = app.Id;
			base.SkipOriginatingServer = true;
		}

		// Token: 0x1700217C RID: 8572
		// (get) Token: 0x060073AA RID: 29610 RVA: 0x00354454 File Offset: 0x00352654
		public override string DisplayName
		{
			get
			{
				SPWebApplication spwebApplication = base.ConfigurationDatabase.GetObject(this.m_WebApplicationId) as SPWebApplication;
				return SPResource.GetString("WebApplicationProvisioningJobTitle", new object[] { (spwebApplication != null) ? spwebApplication.Name : string.Empty });
			}
		}

		// Token: 0x1700217D RID: 8573
		// (get) Token: 0x060073AB RID: 29611 RVA: 0x003544A3 File Offset: 0x003526A3
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWebApplicationProvisioningJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x060073AC RID: 29612 RVA: 0x003544B8 File Offset: 0x003526B8
		internal static string GenerateJobName(SPWebApplication app)
		{
			return string.Format(CultureInfo.InvariantCulture, "Provisioning {0} {1}", new object[]
			{
				app.Id.ToString(),
				Guid.NewGuid()
			});
		}

		// Token: 0x060073AD RID: 29613 RVA: 0x00354500 File Offset: 0x00352700
		public override void Execute(Guid targetInstanceId)
		{
			using (SPWebApplicationProvisioningJobDefinition.s_ExecutionLock.AcquireWriterLock())
			{
				SPWebApplication spwebApplication = (SPWebApplication)base.ConfigurationDatabase.GetObject(this.m_WebApplicationId);
				spwebApplication.Provision();
			}
		}

		// Token: 0x040042E2 RID: 17122
		private static SPReaderWriterLock s_ExecutionLock = new SPReaderWriterLock("Web Application Provisioning Lock");

		// Token: 0x040042E3 RID: 17123
		[Persisted]
		private Guid m_WebApplicationId;
	}
}
