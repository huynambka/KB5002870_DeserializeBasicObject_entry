using System;
using System.IO;
using Cobalt.Base.IO;

namespace Cobalt;

public class Zip64ExtendedInformation
{
	public const uint SizeInBytes = 28u;

	public ulong SizeOriginal;

	public ulong SizeCompressed;

	public ulong RelativeHeaderOffset;

	public uint DiskStartNumber;

	public static Zip64ExtendedInformation CreateAndLoad(CobaltRandomAccessBinaryReader binaryReader, bool fLocalHeader, uint extendedInfoSizeInBytes, uint sizeOrignal32, uint sizeCompressed32, uint relativeHeaderOffset32, ushort diskstartNumber16)
	{
		Zip64ExtendedInformation zip64ExtendedInformation = new Zip64ExtendedInformation();
		if (zip64ExtendedInformation.FLoad(binaryReader, fLocalHeader, extendedInfoSizeInBytes, sizeOrignal32, sizeCompressed32, relativeHeaderOffset32, diskstartNumber16))
		{
			return zip64ExtendedInformation;
		}
		return null;
	}

	public bool FLoad(CobaltRandomAccessBinaryReader binaryReader, bool fLocalHeader, uint extendedInfoSizeInBytes, uint sizeOrignal32, uint sizeCompressed32, uint relativeHeaderOffset32, ushort diskstartNumber16)
	{
		return FLoad(binaryReader, fLocalHeader, extendedInfoSizeInBytes, sizeOrignal32, sizeCompressed32, relativeHeaderOffset32, diskstartNumber16, delegate(BinaryReader reader, long amount)
		{
			binaryReader.SeekForward(amount);
		});
	}

	public bool FLoad(BinaryReader binaryReader, bool fLocalHeader, uint extendedInfoSizeInBytes, uint sizeOrignal32, uint sizeCompressed32, uint relativeHeaderOffset32, ushort diskstartNumber16, Action<BinaryReader, long> seekForwardAction)
	{
		checked
		{
			try
			{
				if (fLocalHeader)
				{
					if (extendedInfoSizeInBytes < 16)
					{
						throw new EndOfStreamException();
					}
					SizeOriginal = binaryReader.ReadUInt64();
					SizeCompressed = binaryReader.ReadUInt64();
					extendedInfoSizeInBytes -= 16;
					if (extendedInfoSizeInBytes == 0)
					{
						return true;
					}
				}
				else
				{
					if (sizeOrignal32 == uint.MaxValue)
					{
						if (extendedInfoSizeInBytes < 8)
						{
							throw new EndOfStreamException();
						}
						SizeOriginal = binaryReader.ReadUInt64();
						extendedInfoSizeInBytes -= 8;
					}
					if (sizeCompressed32 == uint.MaxValue)
					{
						if (extendedInfoSizeInBytes < 8)
						{
							throw new EndOfStreamException();
						}
						SizeCompressed = binaryReader.ReadUInt64();
						extendedInfoSizeInBytes -= 8;
					}
				}
				if (relativeHeaderOffset32 == uint.MaxValue)
				{
					if (extendedInfoSizeInBytes < 8)
					{
						throw new EndOfStreamException();
					}
					RelativeHeaderOffset = binaryReader.ReadUInt64();
					extendedInfoSizeInBytes -= 8;
				}
				if (diskstartNumber16 == ushort.MaxValue)
				{
					if (extendedInfoSizeInBytes < 4)
					{
						throw new EndOfStreamException();
					}
					DiskStartNumber = binaryReader.ReadUInt32();
					extendedInfoSizeInBytes -= 4;
				}
				if (extendedInfoSizeInBytes != 0)
				{
					seekForwardAction(binaryReader, extendedInfoSizeInBytes);
				}
				return true;
			}
			catch (Exception e)
			{
				if (HostServices.Current.IsInternalHostException(e))
				{
					throw;
				}
				seekForwardAction(binaryReader, extendedInfoSizeInBytes);
				return false;
			}
		}
	}
}
