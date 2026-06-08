using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class GuidArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal GuidArraySerializationHelper()
		: base(typeof(Guid[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new Guid[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		Guid[] array = (Guid[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			ref Guid reference = ref array[i];
			reference = reader.ReadGuid();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		Guid[] array = (Guid[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
