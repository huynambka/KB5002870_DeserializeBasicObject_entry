using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

[Flags]
public enum StsAuthenticationMethod
{
	None = 0,
	Password = 1,
	X509 = 2,
	WindowsIntegrated = 4,
	MultiFactor = 8,
	WindowsIntegratedOrMultiFactor = 0x10,
	Unspecified = 0x20,
	ProtectedTransport = 0x40,
	NgcMfa = 0x80
}
