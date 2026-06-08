using System;

namespace Microsoft.SharePoint.Security;

[Flags]
public enum WellKnownCapability
{
	InternetClient = 1,
	InternetServer = 2,
	Intranet = 4,
	DomainCreds = 8
}
