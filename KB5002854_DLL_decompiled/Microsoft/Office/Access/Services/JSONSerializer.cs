using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.Office.Access.Services;

internal static class JSONSerializer
{
	internal static string ToJSON<t>(this t obj, IEnumerable<Type> knownTypes)
	{
		return GetJSON(obj, new DataContractJsonSerializer(typeof(t), knownTypes));
	}

	internal static string ToJSON<t>(this t obj)
	{
		return GetJSON(obj, new DataContractJsonSerializer(typeof(t)));
	}

	private static string GetJSON<t>(t obj, DataContractJsonSerializer serializer)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			serializer.WriteObject(memoryStream, obj);
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		finally
		{
			memoryStream.Close();
			memoryStream.Dispose();
		}
	}
}
