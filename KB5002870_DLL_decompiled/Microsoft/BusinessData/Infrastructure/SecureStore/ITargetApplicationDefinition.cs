using System;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface ITargetApplicationDefinition
{
	string Name { get; }

	TargetApplicationType Type { get; }

	string FriendlyName { get; }

	string ContactEmail { get; }

	Uri CredentialManagementUrl { get; }
}
