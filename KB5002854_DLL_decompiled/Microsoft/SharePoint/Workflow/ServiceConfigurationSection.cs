using System.Configuration;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.Workflow;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal sealed class ServiceConfigurationSection : ConfigurationSection
{
	[ConfigurationProperty("", IsDefaultCollection = true)]
	public ServiceConfigurationElements PluggedServices => (ServiceConfigurationElements)base[""];
}
