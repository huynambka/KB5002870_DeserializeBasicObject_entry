using System;
using System.IO;
using System.Runtime.Serialization.Json;

namespace Microsoft.Office.Server.Search.Query.Http;

public class QueryJsonSerializer : IQuerySerializer
{
	public string DefaultContentType => "application/json";

	public T Deserialize<T>(byte[] data) where T : class
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(data, 0, data.Length);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
			return (T)dataContractJsonSerializer.ReadObject(memoryStream);
		}
		catch (Exception inner)
		{
			throw new BadRequestException("Invalid JSON content", inner);
		}
	}

	public byte[] Serialize<T>(T objectToSerialize) where T : class
	{
		if (objectToSerialize == null)
		{
			return new byte[0];
		}
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, objectToSerialize);
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return array;
	}
}
