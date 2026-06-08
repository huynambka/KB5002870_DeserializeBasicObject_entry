using System;

namespace Microsoft.Office.OpenWebApplication;

[Flags]
internal enum DiscoveryDataTypes
{
	None = 0,
	Actions = 1,
	ProofKeys = 2,
	All = 3
}
