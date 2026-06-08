using System;

namespace Cobalt;

[Flags]
public enum BlobTag : uint
{
	Nil = 0u,
	General = 1u,
	HashedData = 2u,
	LeafOrOdbData = 4u,
	All = 7u
}
