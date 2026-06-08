using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class PngUtil
{
	private const ulong pngSignature = 9894494448401390090uL;

	private const uint pngChunkIEND = 1229278788u;

	private Stream mInputStream;

	private Stream mOutputStream;

	public static void RemoveChunks(Stream input, Stream output, PngChunkType[] chunks)
	{
		PngUtil pngUtil = new PngUtil(input, output);
		List<uint> intChunks = new List<uint>(chunks.Length);
		Array.ForEach(chunks, delegate(PngChunkType value)
		{
			intChunks.Add((uint)value);
		});
		pngUtil.RemoveChunks(intChunks);
		intChunks = null;
		pngUtil = null;
	}

	private PngUtil(Stream input, Stream output)
	{
		mInputStream = input;
		mOutputStream = output;
	}

	private void RemoveChunks(List<uint> chunks)
	{
		BinaryReader binaryReader = new BinaryReader(mInputStream);
		if (-8552249625308161526L != (long)ReadNetwork64(binaryReader))
		{
			binaryReader = null;
			return;
		}
		BinaryWriter binaryWriter = new BinaryWriter(mOutputStream);
		WriteNetwork64(binaryWriter, 9894494448401390090uL);
		try
		{
			uint num2;
			do
			{
				uint num = ReadNetwork32(binaryReader);
				num2 = ReadNetwork32(binaryReader);
				byte[] buffer = binaryReader.ReadBytes((int)num);
				uint number = ReadNetwork32(binaryReader);
				if (!chunks.Contains(num2))
				{
					WriteNetwork32(binaryWriter, num);
					WriteNetwork32(binaryWriter, num2);
					binaryWriter.Write(buffer);
					WriteNetwork32(binaryWriter, number);
				}
			}
			while (1229278788 != num2);
		}
		catch (EndOfStreamException)
		{
		}
		binaryReader = null;
		binaryWriter = null;
	}

	private static uint ReadNetwork32(BinaryReader reader)
	{
		return NetworkOrder(reader.ReadUInt32());
	}

	private static void WriteNetwork32(BinaryWriter writer, uint number)
	{
		writer.Write(NetworkOrder(number));
	}

	private static ulong ReadNetwork64(BinaryReader reader)
	{
		return NetworkOrder(reader.ReadUInt64());
	}

	private static void WriteNetwork64(BinaryWriter writer, ulong number)
	{
		writer.Write(NetworkOrder(number));
	}

	private static ulong NetworkOrder(ulong number)
	{
		return ((number >> 56) & 0xFF) | ((number >> 40) & 0xFF00) | ((number >> 24) & 0xFF0000) | ((number >> 8) & 0xFF000000u) | ((number << 8) & 0xFF00000000L) | ((number << 24) & 0xFF0000000000L) | ((number << 40) & 0xFF000000000000L) | ((number << 56) & 0xFF00000000000000uL);
	}

	private static uint NetworkOrder(uint number)
	{
		return ((number >> 24) & 0xFF) | ((number >> 8) & 0xFF00) | ((number << 8) & 0xFF0000) | ((number << 24) & 0xFF000000u);
	}
}
