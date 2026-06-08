using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200075A RID: 1882
	internal static class SPStringCompressionHelper
	{
		// Token: 0x06004955 RID: 18773 RVA: 0x0023F294 File Offset: 0x0023D494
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

		// Token: 0x06004956 RID: 18774 RVA: 0x0023F2E4 File Offset: 0x0023D4E4
		internal static string DecompressString(string strVal)
		{
			if (string.IsNullOrEmpty(strVal))
			{
				return strVal;
			}
			byte[] array = Convert.FromBase64String(strVal);
			MemoryStream memoryStream = new MemoryStream(array);
			MemoryStream memoryStream2 = new MemoryStream();
			DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Decompress);
			deflateStream.CopyTo(memoryStream2);
			deflateStream.Close();
			return Encoding.UTF8.GetString(memoryStream2.ToArray());
		}
	}
}
