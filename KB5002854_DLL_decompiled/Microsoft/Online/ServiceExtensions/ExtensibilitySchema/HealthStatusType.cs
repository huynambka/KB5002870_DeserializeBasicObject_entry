using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum HealthStatusType
{
	Full,
	Limited,
	Nonfunctional,
	Provisioning,
	Unavailable
}
