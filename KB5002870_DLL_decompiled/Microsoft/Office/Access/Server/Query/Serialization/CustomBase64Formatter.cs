using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomBase64Formatter
{
	internal static string ToBase64String(object graph, ICustomSerializationMapper mapper)
	{
		byte[] array = CustomBinaryFormatter.ToByteArray(graph, mapper);
		if (array == null)
		{
			return null;
		}
		return Convert.ToBase64String(array);
	}

	internal static string ToBase64String(object graph)
	{
		return ToBase64String(graph, null);
	}

	internal static object FromBase64String(string base64, ICustomSerializationMapper mapper)
	{
		byte[] array = null;
		if (base64 == null)
		{
			return null;
		}
		try
		{
			array = Convert.FromBase64String(base64);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1903649400u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "CustomBase64Formatter.FromBase64String: Failed to convert from base 64. Stack trace: {0}", ex);
		}
		if (array == null)
		{
			return null;
		}
		return CustomBinaryFormatter.FromByteArray(array, mapper);
	}

	internal static object FromBase64String(string base64)
	{
		return FromBase64String(base64, null);
	}
}
