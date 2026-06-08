using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class SerializationHelper
{
	internal static string Serialize<T>(T toSerialize) where T : class
	{
		if (toSerialize == null)
		{
			return null;
		}
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, toSerialize);
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return Encoding.UTF8.GetString(array);
	}

	internal static T Deserialize<T>(string toDeserialize) where T : class
	{
		T result = null;
		if (string.IsNullOrEmpty(toDeserialize))
		{
			return result;
		}
		using StringReader input = new StringReader(toDeserialize);
		XmlReader xmlReader = null;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = false;
		XmlReaderSettings settings = xmlReaderSettings;
		try
		{
			xmlReader = XmlReader.Create(input, settings);
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T));
			return (T)dataContractSerializer.ReadObject(xmlReader, verifyObjectName: true);
		}
		finally
		{
			xmlReader?.Close();
		}
	}
}
