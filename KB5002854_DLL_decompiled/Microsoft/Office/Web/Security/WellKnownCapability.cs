using System;

namespace Microsoft.Office.Web.Security;

[Flags]
public enum WellKnownCapability
{
	InternetClient = 1,
	InternetServer = 2,
	Intranet = 4,
	DomainCreds = 8
}
