using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class PropertyBasedExpressionHelper
{
	internal static string SerializeExpressionFields(Dictionary<string, string> expressionFields)
	{
		if (expressionFields == null)
		{
			return null;
		}
		DataContractSerializer dataContractSerializer = new DataContractSerializer(expressionFields.GetType());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, expressionFields);
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return Encoding.UTF8.GetString(array);
	}

	internal static Dictionary<string, Type> DeserializeExpressionFields(string serializedFields)
	{
		if (string.IsNullOrEmpty(serializedFields))
		{
			return null;
		}
		Dictionary<string, Type> dictionary = null;
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		using StringReader input = new StringReader(serializedFields);
		XmlReader xmlReader = null;
		try
		{
			xmlReader = XmlReader.Create(input);
			DataContractSerializer dataContractSerializer = new DataContractSerializer(dictionary2.GetType());
			dictionary2 = (Dictionary<string, string>)dataContractSerializer.ReadObject(xmlReader, verifyObjectName: true);
			return dictionary2.ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => Type.GetType(pair.Value));
		}
		finally
		{
			xmlReader?.Close();
		}
	}
}
