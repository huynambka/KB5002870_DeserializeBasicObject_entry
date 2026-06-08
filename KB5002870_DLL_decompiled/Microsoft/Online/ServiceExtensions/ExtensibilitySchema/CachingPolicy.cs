using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum CachingPolicy
{
	None = 0,
	PerCompany = 2,
	PerService = 3,
	PerUser = 1
}
