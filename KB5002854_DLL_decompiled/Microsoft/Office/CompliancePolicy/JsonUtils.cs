using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.Office.CompliancePolicy;

public static class JsonUtils
{
	public static string ToJson<T>(this T obj)
	{
		return Serialize(obj);
	}

	public static string Serialize<T>(T obj)
	{
		using MemoryStream memoryStream = new MemoryStream();
		GetSerializer<T>().WriteObject(memoryStream, obj);
		byte[] array = memoryStream.ToArray();
		return Encoding.UTF8.GetString(array, 0, array.Length);
	}

	public static T Deserialize<T>(string json)
	{
		using MemoryStream stream = new MemoryStream(Encoding.Unicode.GetBytes(json));
		return (T)GetSerializer<T>().ReadObject(stream);
	}

	private static DataContractJsonSerializer GetSerializer<T>()
	{
		return new DataContractJsonSerializer(typeof(T), new DataContractJsonSerializerSettings
		{
			UseSimpleDictionaryFormat = true
		});
	}
}
