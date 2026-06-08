using System.Collections.Generic;
using System.Collections.Immutable;

namespace Cobalt.Base.Collections;

public static class CollectionUtils<T>
{
	public static readonly IReadOnlyList<T> EmptyReadOnlyList = (IReadOnlyList<T>)ImmutableList<T>.Empty;
}
