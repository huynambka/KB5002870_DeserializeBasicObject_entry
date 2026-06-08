using System;

namespace Microsoft.Ceres.SearchCore.FastServer;

[Flags]
public enum IndexOptions : uint
{
	OptNoPrefix = 1u,
	OptNoPositions = 2u,
	OptSimpleQueryable = 4u,
	OptNotWordBroken = 8u,
	OptNoPermuTerm = 0x10u,
	OptMultiUpdateGroup = 0x20u,
	OptSubOccCatalog = 0x40u
}
