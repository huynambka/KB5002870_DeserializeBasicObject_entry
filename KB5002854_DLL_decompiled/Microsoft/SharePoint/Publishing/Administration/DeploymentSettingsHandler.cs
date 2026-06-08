using System.Configuration;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.Publishing.Administration;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal sealed class DeploymentSettingsHandler : ConfigurationSection
{
	private const string DefaultJobBlockingAttributeName = "BlockUntilNoJobs";

	[ConfigurationProperty("BlockUntilNoJobs", DefaultValue = false)]
	public bool BlockUntilNoJobs
	{
		get
		{
			return (bool)base["BlockUntilNoJobs"];
		}
		set
		{
			base["BlockUntilNoJobs"] = value;
		}
	}

	protected override object GetRuntimeObject()
	{
		return new DeploymentConfigurationSettingsOverride(BlockUntilNoJobs);
	}
}
