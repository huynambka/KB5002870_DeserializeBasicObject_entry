using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032EE RID: 13038
	[TargetSchemaVersion("16.0.7.5")]
	internal class AddAppPoolAccountToWSS_WPG : SPServerAction
	{
		// Token: 0x17009E87 RID: 40583
		// (get) Token: 0x0601EAF4 RID: 125684 RVA: 0x00A8B3C2 File Offset: 0x00A895C2
		public override string Description
		{
			get
			{
				return "Add app pool account to WSS_WPG group on all servers";
			}
		}

		// Token: 0x0601EAF5 RID: 125685 RVA: 0x00A8B3CC File Offset: 0x00A895CC
		public override void Upgrade()
		{
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					if (!spwebApplication.IsAdministrationWebApplication)
					{
						SPProvisioningAssistant.AddGroupMember(spwebApplication.ApplicationPool.ManagedAccount.Username, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
					}
				}
			}
		}
	}
}
