using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

public interface IRemoteSharepointComponentConfig
{
	[ConfigProperty(DefaultValue = null)]
	int TestProperty { get; }
}
