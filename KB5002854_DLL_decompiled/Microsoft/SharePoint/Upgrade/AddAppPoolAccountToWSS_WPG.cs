using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.5")]
internal class AddAppPoolAccountToWSS_WPG : SPServerAction
{
	public override string Description => "Add app pool account to WSS_WPG group on all servers";

	public override void Upgrade()
	{
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				if (!webApplication.IsAdministrationWebApplication)
				{
					SPProvisioningAssistant.AddGroupMember(webApplication.ApplicationPool.ManagedAccount.Username, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
				}
			}
		}
	}
}
