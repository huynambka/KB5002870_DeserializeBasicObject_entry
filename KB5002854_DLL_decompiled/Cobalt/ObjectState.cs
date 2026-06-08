using System;

namespace Cobalt;

[Serializable]
public abstract class ObjectState
{
	public abstract bool IsCompleteState { get; }

	public abstract ulong DataInThisState { get; }

	public abstract bool KnowsSize { get; }

	public abstract ulong StateSize { get; }

	public abstract ulong StandardSerializedSize { get; }

	public abstract bool IsDescribingSameObject(ObjectState objectState);

	public abstract uint ComputeChecksum(uint seed);

	public abstract ulong ComputeChecksum64(ulong seed);
}
