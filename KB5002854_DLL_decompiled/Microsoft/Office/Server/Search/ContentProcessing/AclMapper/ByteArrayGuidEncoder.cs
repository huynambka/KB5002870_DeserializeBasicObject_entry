using System;
using System.Text;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class ByteArrayGuidEncoder : ISidEncoder
{
	public string EncodeSid(string guidString)
	{
		byte[] array = new Guid(guidString).ToByteArray();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.AppendFormat("\\{0:x2}", b);
		}
		return stringBuilder.ToString();
	}
}
