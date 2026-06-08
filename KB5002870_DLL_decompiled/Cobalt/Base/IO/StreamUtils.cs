using System;
using System.IO;
using System.Linq;

namespace Cobalt.Base.IO;

public static class StreamUtils
{
	public static bool AreEqualStreams(Stream stream1, Stream stream2, long maxCountOfBytesToCompare = long.MaxValue)
	{
		if (stream1 == null && stream2 == null)
		{
			return true;
		}
		if (stream1 == null || stream2 == null)
		{
			return false;
		}
		if (object.ReferenceEquals(stream1, stream2))
		{
			return true;
		}
		if (stream1.CanSeek && stream2.CanSeek && stream1.Length != stream2.Length && (stream1.Length < maxCountOfBytesToCompare || stream2.Length < maxCountOfBytesToCompare))
		{
			return false;
		}
		BytesReader bytesReader = new BytesReader(stream1, ulong.MaxValue);
		BytesReader bytesReader2 = new BytesReader(stream2, ulong.MaxValue);
		checked
		{
			long val;
			for (long num = 0L; maxCountOfBytesToCompare - num > 0; num += Math.Min(bytesReader.Count, val))
			{
				bool flag = bytesReader.Next(4096);
				bool flag2 = bytesReader2.Next(4096);
				if (flag != flag2)
				{
					return false;
				}
				if (!flag)
				{
					return true;
				}
				val = maxCountOfBytesToCompare - num;
				if (!bytesReader.GetBytes().Take((int)Math.Min(bytesReader.Count, val)).SequenceEqual(bytesReader2.GetBytes().Take((int)Math.Min(bytesReader2.Count, val))))
				{
					return false;
				}
			}
			return true;
		}
	}

	public static long OurCopyTo(this Stream source, Stream dest, long countOfBytesToCopy = long.MaxValue, bool mustCopyExactCountOfBytes = false)
	{
		return StreamCopy.OurCopyTo(source, dest, countOfBytesToCopy, mustCopyExactCountOfBytes);
	}
}
