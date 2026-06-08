using System.Configuration;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class DeploymentConfigurationSettingsOverride
{
	private const string ConfigSection = "SharePoint/DeploymentSettingsOverride";

	private bool blockUntil;

	internal bool BlockUntilNoJobs => blockUntil;

	private DeploymentConfigurationSettingsOverride()
		: this(blockUntil: false)
	{
	}

	internal DeploymentConfigurationSettingsOverride(bool blockUntil)
	{
		this.blockUntil = blockUntil;
	}

	internal static DeploymentConfigurationSettingsOverride GetDeploymentSettings()
	{
		DeploymentConfigurationSettingsOverride deploymentConfigurationSettingsOverride = ConfigurationManager.GetSection("SharePoint/DeploymentSettingsOverride") as DeploymentConfigurationSettingsOverride;
		if (deploymentConfigurationSettingsOverride == null)
		{
			deploymentConfigurationSettingsOverride = new DeploymentConfigurationSettingsOverride();
		}
		return deploymentConfigurationSettingsOverride;
	}
}
