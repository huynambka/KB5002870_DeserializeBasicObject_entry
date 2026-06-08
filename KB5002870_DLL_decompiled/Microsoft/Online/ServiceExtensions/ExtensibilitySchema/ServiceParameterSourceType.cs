using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum ServiceParameterSourceType
{
	None = 0,
	ServiceInfo = 2,
	ServiceInstanceInfo = 1
}
