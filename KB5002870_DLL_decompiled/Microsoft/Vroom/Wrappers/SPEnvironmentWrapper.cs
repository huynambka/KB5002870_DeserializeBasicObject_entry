using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPEnvironment))]
[SingletonLifetime]
internal class SPEnvironmentWrapper : ISPEnvironment
{
	public bool IsSpo => SPEnvironment.IsSpo;

	public string SubstrateEndpointHost => SPEnvironment.SubstrateEndpointHost;
}
