using System.IO;
using System.IO.Compression;
using System.Text;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class CCompress
{
	public static byte[] CompressString(string s)
	{
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		byte[] bytes = unicodeEncoding.GetBytes(s);
		gZipStream.Write(bytes, 0, bytes.Length);
		gZipStream.Close();
		return memoryStream.ToArray();
	}

	public static string DecompressString(byte[] buffer, int lSize)
	{
		MemoryStream memoryStream = new MemoryStream(buffer);
		memoryStream.Position = 0L;
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		byte[] array = new byte[lSize];
		gZipStream.Read(array, 0, lSize);
		gZipStream.Close();
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		return new string(unicodeEncoding.GetChars(array));
	}
}
