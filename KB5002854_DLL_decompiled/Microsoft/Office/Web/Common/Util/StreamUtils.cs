using System;
using System.IO;

namespace Microsoft.Office.Web.Common.Util;

public class StreamUtils
{
	public static Stream CreateStreamCopy(Stream stream, string operation = null)
	{
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNewWithThreshold((PerfMeasurementId)49, "PerfLoggingThresholdCreateStreamCopy", 50L, isSuccessfulDefault: false, operation);
		Stream stream2 = null;
		Stream result = null;
		try
		{
			stream2 = new MemoryStream();
			long position = stream.Position;
			stream.Seek(0L, SeekOrigin.Begin);
			stream.CopyTo(stream2);
			stream.Seek(position, SeekOrigin.Begin);
			stream2.Seek(0L, SeekOrigin.Begin);
			perfMeasurementScoper.SetLogInfo(isSuccessful: true, stream2.Length);
			result = stream2;
			stream2 = null;
		}
		finally
		{
			stream2?.Close();
		}
		return result;
	}

	public static byte[] StreamToBytes(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException();
		}
		if (stream is MemoryStream memoryStream)
		{
			return memoryStream.ToArray();
		}
		return StreamToBytes(stream, 0uL, checked((ulong)stream.Length));
	}

	private static byte[] StreamToBytesInternal(Stream stream, int length)
	{
		checked
		{
			int num = (int)Math.Min(stream.Length - stream.Position, length);
			if (num < 0)
			{
				return null;
			}
			byte[] array = new byte[num];
			int num2;
			for (int i = 0; i != num; i += num2)
			{
				num2 = stream.Read(array, i, num - i);
				if (num2 == 0)
				{
					break;
				}
			}
			return array;
		}
	}

	public static byte[] StreamToBytes(Stream stream, ulong indexInStream, ulong length)
	{
		if (stream == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (indexInStream > (ulong)stream.Length)
			{
				throw new ArgumentOutOfRangeException("Attempting to copy past the end of the stream");
			}
			if (length > int.MaxValue)
			{
				throw new ArgumentOutOfRangeException("Can only allocated int.MaxValue number of bytes in a single allocation. Call this multiple times if you need to read more");
			}
			if (!stream.CanSeek || !stream.CanRead)
			{
				throw new ArgumentException("Must be able to seek and read the stream");
			}
			stream.Seek((long)indexInStream, SeekOrigin.Begin);
			return StreamToBytesInternal(stream, (int)length);
		}
	}
}
