using System;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A46 RID: 2630
	internal class SPUserCodeAppHostWebSolutionPackage : SPUserCodeSolutionPackage
	{
		// Token: 0x06006DD9 RID: 28121 RVA: 0x0033723E File Offset: 0x0033543E
		internal SPUserCodeAppHostWebSolutionPackage(Guid? appInstanceId, string name, string solutionHash, string cabDir, string tempDir, SPUserSolutionWebPartData solutionWebPartData)
			: base(appInstanceId, name, solutionHash, cabDir, tempDir, solutionWebPartData)
		{
		}

		// Token: 0x17001F1E RID: 7966
		// (get) Token: 0x06006DDA RID: 28122 RVA: 0x00337250 File Offset: 0x00335450
		internal override string DefaultFeatureAndElementsManifestXsd
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_validationXsdPath))
				{
					if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
					{
						if (this.IsClientSideSolution)
						{
							this.m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebclientsidefeatures.xsd", 15);
						}
						else
						{
							this.m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
						}
					}
					else
					{
						this.m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
					}
				}
				return this.m_validationXsdPath;
			}
		}

		// Token: 0x17001F1F RID: 7967
		// (get) Token: 0x06006DDB RID: 28123 RVA: 0x003372B9 File Offset: 0x003354B9
		// (set) Token: 0x06006DDC RID: 28124 RVA: 0x003372C1 File Offset: 0x003354C1
		internal bool IsClientSideSolution
		{
			get
			{
				return this.m_isClientSideSolution;
			}
			set
			{
				this.m_isClientSideSolution = value;
			}
		}

		// Token: 0x06006DDD RID: 28125 RVA: 0x003372CA File Offset: 0x003354CA
		protected override void ValidateSolutionManifest()
		{
			base.ValidateSolutionManifest();
		}

		// Token: 0x17001F20 RID: 7968
		// (get) Token: 0x06006DDE RID: 28126 RVA: 0x003372D2 File Offset: 0x003354D2
		internal override bool ValidAtWebScope
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001F21 RID: 7969
		// (get) Token: 0x06006DDF RID: 28127 RVA: 0x003372D5 File Offset: 0x003354D5
		internal override bool ValidAtSiteScope
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400404C RID: 16460
		private string m_validationXsdPath;

		// Token: 0x0400404D RID: 16461
		private bool m_isClientSideSolution;
	}
}
