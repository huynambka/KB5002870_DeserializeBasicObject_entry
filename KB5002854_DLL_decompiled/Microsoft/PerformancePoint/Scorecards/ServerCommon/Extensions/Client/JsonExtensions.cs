using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Extensions.Client;

public static class JsonExtensions
{
	public static string ToJson(this object objectToSerialize)
	{
		string result = null;
		if (objectToSerialize != null)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(objectToSerialize.GetType());
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, objectToSerialize);
			result = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		return result;
	}

	public static T FromJson<T>(this string json)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
		return (T)dataContractJsonSerializer.ReadObject(stream);
	}
}
