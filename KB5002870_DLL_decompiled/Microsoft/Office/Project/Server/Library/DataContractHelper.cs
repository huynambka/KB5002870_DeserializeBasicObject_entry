using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Project.Server.Library;

internal static class DataContractHelper
{
	public static string SerializeToString<T>(T obj, IEnumerable<Type> knownTypes = null)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T), knownTypes);
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter writer = XmlWriter.Create(stringBuilder))
		{
			dataContractSerializer.WriteObject(writer, obj);
		}
		return stringBuilder.ToString();
	}

	public static T DeserializeFromString<T>(string serialized, IEnumerable<Type> knownTypes = null) where T : class
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T), knownTypes);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = false;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		XmlReaderSettings settings = xmlReaderSettings;
		using StringReader input = new StringReader(serialized);
		using XmlReader reader = XmlReader.Create(input, settings);
		return dataContractSerializer.ReadObject(reader) as T;
	}
}
