using System.Configuration;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPServiceApplicationConfigurationSectionGroup : ConfigurationSectionGroup
{
	internal const string DefaultName = "microsoft.sharepoint";

	[ConfigurationProperty("serviceApplications")]
	public SPServiceApplicationConfigurationSection ServiceApplications => (SPServiceApplicationConfigurationSection)base.Sections["serviceApplications"];
}
