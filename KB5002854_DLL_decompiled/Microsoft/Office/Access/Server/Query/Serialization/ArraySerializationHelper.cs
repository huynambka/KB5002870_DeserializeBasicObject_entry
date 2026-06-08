using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal ArraySerializationHelper(Type type)
		: base(type)
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int length = reader.ReadInt32();
		return Array.CreateInstance(base.ObjectType.GetElementType(), length);
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		Array array = (Array)graph;
		for (int i = 0; i < array.Length; i++)
		{
			array.SetValue(reader.ReadObject(), i);
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		Array array = (Array)graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.WriteObject(array.GetValue(i));
		}
	}
}
