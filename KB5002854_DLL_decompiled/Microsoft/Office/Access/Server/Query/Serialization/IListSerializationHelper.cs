using System;
using System.Collections;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class IListSerializationHelper : ContextSensitiveSerializationHelper
{
	internal IListSerializationHelper(Type type)
		: base(type)
	{
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		int num = reader.ReadInt32();
		IList list = graph as IList;
		for (int i = 0; i < num; i++)
		{
			list.Add(reader.ReadObject());
		}
		return list;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		IList list = graph as IList;
		writer.Write(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			writer.WriteObject(list[i]);
		}
	}
}
