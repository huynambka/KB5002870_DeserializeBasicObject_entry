using System;
using System.Collections;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class IDictionarySerializationHelper : ContextSensitiveSerializationHelper
{
	internal IDictionarySerializationHelper(Type type)
		: base(type)
	{
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		int num = reader.ReadInt32();
		IDictionary dictionary = graph as IDictionary;
		for (int i = 0; i < num; i++)
		{
			object key = reader.ReadObject();
			object value = reader.ReadObject();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		IDictionary dictionary = graph as IDictionary;
		writer.Write(dictionary.Count);
		foreach (DictionaryEntry item in dictionary)
		{
			writer.WriteObject(item.Key);
			writer.WriteObject(item.Value);
		}
	}
}
