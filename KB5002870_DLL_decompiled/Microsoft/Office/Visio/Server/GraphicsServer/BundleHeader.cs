using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal struct BundleHeader
{
	public const byte PartCountByteCount = 1;

	public const byte PartOffsetByteCount = 8;

	public const byte PartLengthByteCount = 8;

	public const byte PartInfoByteCount = 16;

	private byte[] byteArray;

	public int ByteCount => byteArray.Length;

	public int PartCount => byteArray[0];

	private BundleHeader(int partCount)
	{
		byteArray = new byte[GetHeaderByteCount(partCount)];
		byteArray[0] = checked((byte)partCount);
	}

	public static int GetHeaderByteCount(int partCount)
	{
		return checked(1 + 16 * partCount);
	}

	public static int GetPartInfoOffset(int index)
	{
		return checked(1 + 16 * index);
	}

	public static BundleHeader FromBundleData(BundleData bundleData)
	{
		int partCount = bundleData.PartCount;
		BundleHeader result = new BundleHeader(partCount);
		long num = GetHeaderByteCount(partCount);
		checked
		{
			for (int i = 0; i < partCount; i++)
			{
				int partInfoOffset = GetPartInfoOffset(i);
				long num2 = bundleData.GetPart(i).Length;
				Buffer.BlockCopy(BitConverter.GetBytes(num), 0, result.byteArray, partInfoOffset, 8);
				Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, result.byteArray, partInfoOffset + 8, 8);
				num += num2;
			}
			return result;
		}
	}

	public static BundleHeader ReadStream(Stream stream)
	{
		ULS.SendTraceTag(1443534u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "BundleHeader.ReadStream");
		if (stream.Position != 0)
		{
			throw new InvalidOperationException();
		}
		int num = stream.ReadByte();
		if (num <= 0)
		{
			throw new FileFormatException();
		}
		BundleHeader result = new BundleHeader(num);
		int num2 = checked(GetHeaderByteCount(num) - 1);
		int num3 = stream.Read(result.byteArray, 1, num2);
		if (num3 != num2)
		{
			throw new FileFormatException();
		}
		return result;
	}

	public long GetPartOffset(int index)
	{
		return BitConverter.ToInt64(byteArray, GetHeaderByteCount(index));
	}

	public long GetPartLength(int index)
	{
		return BitConverter.ToInt64(byteArray, checked(GetHeaderByteCount(index) + 8));
	}

	public void WriteStream(Stream stream)
	{
		ULS.SendTraceTag(1443535u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "BundleHeader.WriteStream");
		if (stream.Position != 0)
		{
			throw new InvalidOperationException();
		}
		stream.Write(byteArray, 0, ByteCount);
	}
}
