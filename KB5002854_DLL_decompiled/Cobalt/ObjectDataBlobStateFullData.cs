using System;
using Cobalt.Base.IO;

namespace Cobalt;

public class ObjectDataBlobStateFullData : ObjectDataBlobState
{
	private const ulong SizeOverheadOfThis = 10uL;

	public Atom Data { get; private set; }

	public override bool IsCompleteState => true;

	public override ulong DataInThisState => checked((ulong)Data.Length);

	public override bool KnowsSize => true;

	public override ulong StateSize => checked((ulong)Data.Length);

	public override ulong StandardSerializedSize => checked(10 + DataInThisState);

	public ObjectDataBlobStateFullData(Atom data)
	{
		Data = data;
	}

	public override bool IsDescribingSameObject(ObjectState objectState)
	{
		throw new NotImplementedException();
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(Data.Length), seed);
		seedCrc = Crc32.ComputeChecksum(new StreamFromBytes(Data), 1024L, seedCrc);
		return Crc32.ComputeChecksum((byte)0, seedCrc);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(Data.Length), seed);
		seedCrc = Crc64.ComputeChecksum(new StreamFromBytes(Data), 1024L, seedCrc);
		return Crc64.ComputeChecksum((byte)0, seedCrc);
	}
}
