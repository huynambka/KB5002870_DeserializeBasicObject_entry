using System;

namespace Microsoft.OData;

[Flags]
public enum ValidationKinds
{
	None = 0,
	ThrowOnDuplicatePropertyNames = 1,
	ThrowOnUndeclaredPropertyForNonOpenType = 2,
	ThrowIfTypeConflictsWithMetadata = 4,
	All = -1
}
