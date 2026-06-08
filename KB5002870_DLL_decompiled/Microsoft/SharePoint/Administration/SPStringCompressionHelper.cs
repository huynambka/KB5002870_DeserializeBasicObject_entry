using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Microsoft.SharePoint.Administration;

internal static class SPStringCompressionHelper
{
	internal static string CompressString(string strVal)
	{
		if (string.IsNullOrEmpty(strVal))
		{
			return strVal;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(strVal);
		MemoryStream memoryStream = new MemoryStream(bytes);
		MemoryStream memoryStream2 = new MemoryStream();
		DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Compress);
		memoryStream.CopyTo(deflateStream);
		deflateStream.Close();
		return Convert.ToBase64String(memoryStream2.ToArray());
	}

	internal static string DecompressString(string strVal)
	{
		if (string.IsNullOrEmpty(strVal))
		{
			return strVal;
		}
		byte[] buffer = Convert.FromBase64String(strVal);
		MemoryStream stream = new MemoryStream(buffer);
		MemoryStream memoryStream = new MemoryStream();
		DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress);
		deflateStream.CopyTo(memoryStream);
		deflateStream.Close();
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}
