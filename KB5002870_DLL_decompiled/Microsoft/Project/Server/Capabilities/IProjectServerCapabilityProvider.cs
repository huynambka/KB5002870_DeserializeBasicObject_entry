using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Project.Server.Capabilities;

internal interface IProjectServerCapabilityProvider
{
	ProjectServerCapability Capability { get; }

	bool IsCapabilityEnabled(IPlatformContext context);
}
