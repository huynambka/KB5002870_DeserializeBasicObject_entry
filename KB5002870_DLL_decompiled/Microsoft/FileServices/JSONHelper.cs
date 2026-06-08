using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.FileServices;

internal class JSONHelper
{
	public static string ConvertObjectToJSon<T>(T obj)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		string text = null;
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, obj);
		text = Encoding.UTF8.GetString(memoryStream.ToArray());
		memoryStream.Close();
		return text;
	}
}
