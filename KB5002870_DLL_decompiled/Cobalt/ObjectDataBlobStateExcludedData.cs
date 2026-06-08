using System;

namespace Cobalt;

public class ObjectDataBlobStateExcludedData : ObjectDataBlobState
{
	private const ulong SizeOverheadOfThis = 10uL;

	private readonly ulong _stateSize;

	public override bool IsCompleteState => false;

	public override ulong DataInThisState => 0uL;

	public override bool KnowsSize => true;

	public override ulong StateSize => _stateSize;

	public override ulong StandardSerializedSize => 10uL;

	public ObjectDataBlobStateExcludedData(ulong stateSize)
	{
		_stateSize = stateSize;
	}

	public override bool IsDescribingSameObject(ObjectState objectState)
	{
		return true;
	}

	public override uint ComputeChecksum(uint seed)
	{
		return Crc32.ComputeChecksum(BitConverter.GetBytes(StateSize), seed);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		return Crc64.ComputeChecksum(BitConverter.GetBytes(StateSize), seed);
	}
}
