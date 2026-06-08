using System;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal abstract class QueryThrottlingInputKey : IEquatable<QueryThrottlingInputKey>
{
	public abstract bool Matches(QueryThrottlingInputKey other, out bool wildcardMatch);

	public abstract QueryThrottlingKey GetThrottlingKey(QueryThrottlingAction action);

	public abstract override int GetHashCode();

	public abstract bool Equals(QueryThrottlingInputKey other);

	public override bool Equals(object other)
	{
		QueryThrottlingInputKey other2 = other as QueryThrottlingInputKey;
		return Equals(other2);
	}

	public abstract override string ToString();

	public abstract QueryThrottlingInputKeyDiagnostics ToDiagnosticsCounter(ThrottlingGateType gateType);
}
