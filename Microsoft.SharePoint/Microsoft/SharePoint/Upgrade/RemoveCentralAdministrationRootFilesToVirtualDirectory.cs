using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003229 RID: 12841
	[TargetSchemaVersion("16.0.26.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveCentralAdministrationRootFilesToVirtualDirectory : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB4 RID: 40372
		// (get) Token: 0x0601E88C RID: 125068 RVA: 0x00A83EA2 File Offset: 0x00A820A2
		public override string Description
		{
			get
			{
				return "Remove virtual directories no longer needed in Central Administration.";
			}
		}

		// Token: 0x0601E88D RID: 125069 RVA: 0x00A83EAC File Offset: 0x00A820AC
		public override void Upgrade()
		{
			if (base.WebApplication is SPAdministrationWebApplication)
			{
				if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					string text = "16\\template\\sitetemplates\\centraladmin";
					Microsoft.SharePoint.Administration.SPProvisioningAssistant.VirtualDirectorySettings[] array = new Microsoft.SharePoint.Administration.SPProvisioningAssistant.VirtualDirectorySettings[]
					{
						new Microsoft.SharePoint.Administration.SPProvisioningAssistant.VirtualDirectorySettings
						{
							VirtualDirectoryPath = "/_adminroot",
							Url = "_adminroot",
							SetupPath = text,
							AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
						}
					};
					using (Microsoft.SharePoint.Administration.SPIisWebSite spiisWebSite = new Microsoft.SharePoint.Administration.SPIisWebSite(base.IisWebSite.InstanceId))
					{
						Microsoft.SharePoint.Administration.SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, array);
						return;
					}
				}
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoDeleteCentralAdministrationVirtualDirectories(base.IisWebSite.InstanceId))
				{
					base.Log.ErrorTag(38839769U, string.Format(CultureInfo.InvariantCulture, "An error occured while deleting Central Administration virtual directories.", new object[0]));
				}
			}
		}
	}
}
