using System;
using Cobalt.Base.IO;

namespace Cobalt;

public class ObjectDataBlobStatePartialData : ObjectDataBlobState
{
	private const ulong SizeOverheadOfThis = 10uL;

	public DataFragment DataFragment { get; private set; }

	public override bool IsCompleteState => DataFragment.FragmentRange.Length == DataFragment.TotalSize;

	public override ulong DataInThisState => DataFragment.FragmentRange.Length;

	public override bool KnowsSize => true;

	public override ulong StateSize => DataFragment.TotalSize;

	public override ulong StandardSerializedSize => checked(10 + DataInThisState);

	public ObjectDataBlobStatePartialData(DataFragment dataFragment)
	{
		DataFragment = dataFragment;
	}

	public override bool IsDescribingSameObject(ObjectState objectState)
	{
		return true;
	}

	public override uint ComputeChecksum(uint seed)
	{
		uint seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(DataFragment.TotalSize), seed);
		if (!DataFragment.FragmentRange.IsNil)
		{
			seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(DataFragment.FragmentRange.First), seedCrc);
			seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(DataFragment.FragmentRange.Length), seedCrc);
		}
		seedCrc = Crc32.ComputeChecksum(new StreamFromBytes(DataFragment.FragmentData), 1024L, seedCrc);
		return Crc32.ComputeChecksum((byte)0, seedCrc);
	}

	public override ulong ComputeChecksum64(ulong seed)
	{
		ulong seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(DataFragment.TotalSize), seed);
		if (!DataFragment.FragmentRange.IsNil)
		{
			seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(DataFragment.FragmentRange.First), seedCrc);
			seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(DataFragment.FragmentRange.Length), seedCrc);
		}
		seedCrc = Crc64.ComputeChecksum(new StreamFromBytes(DataFragment.FragmentData), 1024L, seedCrc);
		return Crc64.ComputeChecksum((byte)0, seedCrc);
	}
}
