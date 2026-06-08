using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("73D7BAE9-80C0-4fa7-996D-4A1A2B99671F")]
public enum PermissionSet
{
	Safe,
	ExternalAccess,
	Unrestricted
}
