using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConsumerParameter
{
	private string name;

	private ConsumerParameterCapabilities capabilities;

	public string Name => name;

	public ConsumerParameterCapabilities Capabilities => capabilities;

	public ConsumerParameter(string name, ConsumerParameterCapabilities capabilities)
	{
		this.name = name;
		this.capabilities = capabilities;
	}
}
