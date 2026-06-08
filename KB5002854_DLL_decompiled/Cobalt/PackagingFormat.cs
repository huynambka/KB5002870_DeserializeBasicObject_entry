using System;
using System.IO;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public static class PackagingFormat
{
	internal const ulong HeaderOverheadSize = 100uL;

	private const int FakeTocHeaderSize = 1216;

	internal static readonly ArrayGuid FileFormatId = StaticGuids.PackagingFileFormatId;

	internal static readonly ArrayGuid FileFormatTypeGuid = StaticGuids.PackagingFileFormatType;

	private static readonly ArrayGuid O14CompatibleOneNoteTocHeaderGuid = StaticGuids.O14CompatibleOneNoteTocHeaderGuid;

	private static readonly ArrayGuid FakeTocFileVersionGuid = StaticGuids.FakeTocFileVersionGuid;

	public static bool IsPackage(ByteData data)
	{
		using CobaltStream cobaltStream = data.GetAsStream();
		SkipHybridHeader(cobaltStream);
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(cobaltStream);
		try
		{
			if (48 == cobaltBinaryReader.SeekForward(48L))
			{
				return cobaltBinaryReader.IsMoreDataAvailable(Math.Min(16, 16)) && cobaltBinaryReader.ReadGuid() == FileFormatId;
			}
			return false;
		}
		catch (EndOfStreamException)
		{
			return false;
		}
	}

	internal static void SkipHybridHeader(CobaltStream data)
	{
		using CobaltStream stream = data.Fork();
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(stream);
		long logicalPosition = cobaltBinaryReader.LogicalPosition;
		bool flag = false;
		try
		{
			if (cobaltBinaryReader.IsMoreDataAvailable(Math.Min(16, 16)) && cobaltBinaryReader.ReadGuid() == O14CompatibleOneNoteTocHeaderGuid)
			{
				cobaltBinaryReader.SeekForward(checked(212 - (cobaltBinaryReader.LogicalPosition - logicalPosition)));
				if (cobaltBinaryReader.ReadGuid() == FakeTocFileVersionGuid)
				{
					flag = true;
				}
			}
		}
		catch (EndOfStreamException)
		{
			flag = false;
		}
		if (flag)
		{
			data.SeekForward(1216L);
		}
	}
}
