using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class JsonSerializer
{
	public static string ToJson<T>(this T data) where T : class
	{
		return data.ToJson(null);
	}

	public static string ToJson<T>(this T data, IEnumerable<Type> knownTypes) where T : class
	{
		string text;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			DataContractJsonSerializer dataContractJsonSerializer = ((knownTypes != null) ? new DataContractJsonSerializer(typeof(T), knownTypes) : new DataContractJsonSerializer(typeof(T)));
			dataContractJsonSerializer.WriteObject(memoryStream, data);
			text = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		if (!text.Equals("null"))
		{
			return text;
		}
		return string.Empty;
	}

	public static T FromJson<T>(string toDeserialize) where T : class
	{
		return FromJson<T>(toDeserialize, null);
	}

	public static T FromJson<T>(string toDeserialize, IEnumerable<Type> knownTypes) where T : class
	{
		T result = null;
		if (!string.IsNullOrWhiteSpace(toDeserialize))
		{
			using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(toDeserialize)))
			{
				DataContractJsonSerializer dataContractJsonSerializer = null;
				dataContractJsonSerializer = ((knownTypes != null) ? new DataContractJsonSerializer(typeof(T), knownTypes) : new DataContractJsonSerializer(typeof(T)));
				return (T)dataContractJsonSerializer.ReadObject(stream);
			}
		}
		return result;
	}
}
