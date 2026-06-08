using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class EncodeUtil
{
	public static string Base64FromMemoryStream(MemoryStream memoryStream)
	{
		byte[] array = memoryStream.ToArray();
		ULS.SendTraceTag(1632337u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessServerSession.EncodeDacFromStream: Encoded dac stream. Size: ", array.Length);
		return Convert.ToBase64String(array, 0, array.Length);
	}

	public static string Base64FromStream(Stream stream)
	{
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return Base64FromMemoryStream(memoryStream);
	}

	public static MemoryStream StreamFromBase64(string data)
	{
		return new MemoryStream(Convert.FromBase64String(data));
	}
}
