using System;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

[Flags]
public enum HybridTaxonomyStatus : ulong
{
	Successful = 0uL,
	IDMappingFailure = 1uL,
	ItemOperationFailure = 2uL,
	InvalidPrincipalFailure = 4uL,
	ChangeLogTimespanTooLongFailure = 8uL,
	FullReplicationFailure = 0x10uL,
	IncrementalReplicationFailure = 0x20uL
}
