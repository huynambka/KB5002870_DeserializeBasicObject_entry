using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class DateTimeArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal DateTimeArraySerializationHelper()
		: base(typeof(DateTime[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new DateTime[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		DateTime[] array = (DateTime[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			ref DateTime reference = ref array[i];
			reference = reader.ReadDateTime();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		DateTime[] array = (DateTime[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
