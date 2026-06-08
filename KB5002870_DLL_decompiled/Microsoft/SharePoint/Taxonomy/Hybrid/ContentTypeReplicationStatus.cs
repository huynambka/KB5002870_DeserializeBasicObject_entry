using System;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

[Flags]
public enum ContentTypeReplicationStatus : ulong
{
	Successful = 0uL,
	IdMappingFailure = 1uL,
	FullReplicationFailure = 2uL,
	IncrementalReplicationFailure = 4uL
}
