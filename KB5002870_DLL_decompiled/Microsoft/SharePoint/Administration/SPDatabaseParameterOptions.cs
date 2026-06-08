using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
public enum SPDatabaseParameterOptions
{
	None = 0,
	GenerateUniqueName = 1,
	ResolveNameConflict = 2
}
