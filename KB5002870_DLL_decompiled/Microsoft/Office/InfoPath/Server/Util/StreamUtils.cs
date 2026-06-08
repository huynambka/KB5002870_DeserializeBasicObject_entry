using System;
using System.IO;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class StreamUtils
{
	internal const int DefaultCopyBufferSize = 4096;

	internal static void CopyBinaryStream(Stream input, Stream output)
	{
		byte[] array = new byte[4096];
		int num = 0;
		for (num = input.Read(array, 0, array.Length); num != 0; num = input.Read(array, 0, array.Length))
		{
			output.Write(array, 0, num);
		}
	}

	internal static void CopyBinaryStream(Stream input, BinaryWriter output)
	{
		byte[] array = new byte[4096];
		int num = 0;
		for (num = input.Read(array, 0, array.Length); num != 0; num = input.Read(array, 0, array.Length))
		{
			output.Write(array, 0, num);
		}
	}

	internal static void CopyTextStream(Stream inputStream, Stream outputStream)
	{
		CopyTextStream(inputStream, new StreamWriter(outputStream));
	}

	internal static void CopyTextStream(Stream inputStream, TextWriter writer)
	{
		int num = 0;
		int num2 = 4096;
		StreamReader streamReader = new StreamReader(inputStream);
		char[] buffer = new char[num2];
		do
		{
			num = streamReader.Read(buffer, 0, num2);
			writer.Write(buffer, 0, num);
		}
		while (num > 0);
	}

	internal static void ReadToStream(Stream source, Stream destination, int fileLength)
	{
		byte[] buffer = new byte[4096];
		while (fileLength > 0)
		{
			int count = Math.Min(fileLength, 4096);
			int num = source.Read(buffer, 0, count);
			if (num == 0)
			{
				throw new InfoPathException("Corrupted solution cache. Please investigate.");
			}
			destination.Write(buffer, 0, num);
			fileLength -= num;
		}
	}

	internal static string SerializeObjectsToString(Action<EnhancedBinaryWriter> writerMethod)
	{
		using SPChunkedStream sPChunkedStream = new SPChunkedStream();
		byte[] inArray = null;
		using (EnhancedBinaryWriter enhancedBinaryWriter = new EnhancedBinaryWriter(sPChunkedStream))
		{
			writerMethod(enhancedBinaryWriter);
			enhancedBinaryWriter.Flush();
			inArray = sPChunkedStream.ToArray();
		}
		return Convert.ToBase64String(inArray);
	}

	internal static void DeserializeObjectsFromString(string value, Action<EnhancedBinaryReader> readerMethod)
	{
		using Base64Stream input = new Base64Stream(value);
		using EnhancedBinaryReader obj = new EnhancedBinaryReader(input);
		readerMethod(obj);
	}

	internal static string SerializeObjectsToBase32String(Action<EnhancedBinaryWriter> writerMethod)
	{
		using SPChunkedStream sPChunkedStream = new SPChunkedStream();
		byte[] data = null;
		using (EnhancedBinaryWriter enhancedBinaryWriter = new EnhancedBinaryWriter(sPChunkedStream))
		{
			writerMethod(enhancedBinaryWriter);
			enhancedBinaryWriter.Flush();
			data = sPChunkedStream.ToArray();
		}
		return Base32Encoding.ConvertToBase32(data);
	}

	internal static void DeserializeObjectsFromBase32String(string value, Action<EnhancedBinaryReader> readerMethod)
	{
		using Stream input = new StreamOnEnumerable(Base32Encoding.ConvertFromBase32(value));
		using EnhancedBinaryReader obj = new EnhancedBinaryReader(input);
		readerMethod(obj);
	}

	internal static byte[] ToArray(this Stream stream)
	{
		stream.Flush();
		byte[] array = new byte[stream.Length];
		long position = stream.Position;
		stream.Seek(0L, SeekOrigin.Begin);
		int num = stream.Read(array, 0, (int)stream.Length);
		stream.Seek(position, SeekOrigin.Begin);
		if (num != stream.Length)
		{
			ULS.SendTraceTag(267863u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Can not retrive data from stream. Failing with exception. Expected bytes:{0}, read bytes:{1}", stream.Length, num);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return array;
	}
}
