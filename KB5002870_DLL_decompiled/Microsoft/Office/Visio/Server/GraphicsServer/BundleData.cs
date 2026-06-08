using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal struct BundleData
{
	public static readonly BundleData Empty = default(BundleData);

	private byte[][] parts;

	public bool IsEmpty => parts == null;

	public long ByteCount
	{
		get
		{
			long num = BundleHeader.GetHeaderByteCount(PartCount);
			checked
			{
				for (int i = 0; i < PartCount; i++)
				{
					num += GetPart(i).Length;
				}
				return num;
			}
		}
	}

	public int PartCount => parts.Length;

	private BundleData(byte[][] parts)
	{
		this.parts = parts;
	}

	public byte[] GetPart(int index)
	{
		return parts[index];
	}

	public void SetPart(int index, byte[] part)
	{
		parts[index] = ((part != null) ? part : new byte[0]);
	}

	public static BundleData FromParts(byte[][] parts)
	{
		return new BundleData(parts);
	}

	public static BundleData ReadFile(string path)
	{
		byte[][] array;
		try
		{
			using FileStream fileStream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			BundleHeader bundleHeader = BundleHeader.ReadStream(fileStream);
			array = new byte[bundleHeader.PartCount][];
			for (int i = 0; i < bundleHeader.PartCount; i = checked(i + 1))
			{
				long partOffset = bundleHeader.GetPartOffset(i);
				long partLength = bundleHeader.GetPartLength(i);
				if (partOffset != fileStream.Position)
				{
					throw new FileFormatException();
				}
				array[i] = ReadPart(fileStream, i, partLength);
			}
		}
		catch (FileNotFoundException ex)
		{
			ULSEvent.eventVsrvCacheNotFound.Send();
			ULS.SendTraceTag(1443530u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "BundleData.ReadFile(Path={0}): Exception={1}", path, ex.ToString());
			throw;
		}
		catch (IOException ex2)
		{
			ULS.SendTraceTag(1443531u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "BundleData.ReadFile(Path={0}): Exception={1}", path, ex2.ToString());
			throw;
		}
		return FromParts(array);
	}

	public void WriteFile(string path)
	{
		using FileStream stream = File.Open(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
		BundleHeader.FromBundleData(this).WriteStream(stream);
		for (int i = 0; i < parts.Length; i = checked(i + 1))
		{
			WritePart(i, stream);
		}
	}

	public static byte[] ReadPart(string path, int index)
	{
		using FileStream fileStream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		BundleHeader bundleHeader = BundleHeader.ReadStream(fileStream);
		if (index < 0 || index >= bundleHeader.PartCount)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		long partOffset = bundleHeader.GetPartOffset(index);
		long partLength = bundleHeader.GetPartLength(index);
		fileStream.Seek(partOffset, SeekOrigin.Begin);
		return ReadPart(fileStream, index, partLength);
	}

	private static byte[] ReadPart(Stream stream, int index, long length)
	{
		ULS.SendTraceTag(1443532u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "BundleData.ReadPart(Index={0})", index);
		byte[] array = new byte[length];
		if (stream.Read(array, 0, array.Length) != array.Length)
		{
			throw new FileFormatException();
		}
		return array;
	}

	private void WritePart(int index, Stream stream)
	{
		ULS.SendTraceTag(1443533u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "BundleData.WritePart(Index={0})", index);
		byte[] array = parts[index];
		stream.Write(array, 0, array.Length);
	}
}
