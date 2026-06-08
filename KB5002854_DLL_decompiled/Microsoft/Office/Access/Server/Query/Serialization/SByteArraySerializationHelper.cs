namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class SByteArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal SByteArraySerializationHelper()
		: base(typeof(sbyte[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new sbyte[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		sbyte[] array = (sbyte[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadSByte();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		sbyte[] array = (sbyte[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
