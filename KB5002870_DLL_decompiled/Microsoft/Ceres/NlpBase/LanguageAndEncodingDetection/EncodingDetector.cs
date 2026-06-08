using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

public static class EncodingDetector
{
	private const int MaximumRead = 100000;

	private const int BufferCount = 64;

	internal static readonly List<byte[]> AvailableBuffers = new List<byte[]>(64);

	private static bool _initialized;

	private static readonly object LockObject = new object();

	internal static int NewBufferCount;

	public static Encoding IdentifyEncoding(Stream inputText)
	{
		bool fromPool;
		byte[] buffer = GetBuffer(out fromPool);
		try
		{
			int inputLen = inputText?.Read(buffer, 0, 100000) ?? 0;
			int? num = LanguageAndEncodingDetectionService.Instance.IdentifyEncoding(buffer, inputLen);
			return num.HasValue ? Encoding.GetEncoding(num.Value) : null;
		}
		finally
		{
			if (fromPool)
			{
				ReleaseBuffer(buffer);
			}
		}
	}

	private static byte[] GetBuffer(out bool fromPool)
	{
		lock (LockObject)
		{
			if (!_initialized)
			{
				for (int i = 0; i < 64; i++)
				{
					AvailableBuffers.Add(new byte[100000]);
				}
				_initialized = true;
			}
			if (AvailableBuffers.Count == 0)
			{
				NewBufferCount++;
				ULS.SendTraceTag(3981458u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "EncodingDetector.IdentifyEncoding ran out of pooled buffers (for\u00a0{0}\u00a0times in this process)", new object[1] { NewBufferCount }));
				fromPool = false;
				return new byte[100000];
			}
			byte[] result = AvailableBuffers[0];
			AvailableBuffers.RemoveAt(0);
			fromPool = true;
			return result;
		}
	}

	private static void ReleaseBuffer(byte[] buffer)
	{
		lock (LockObject)
		{
			AvailableBuffers.Add(buffer);
		}
	}
}
