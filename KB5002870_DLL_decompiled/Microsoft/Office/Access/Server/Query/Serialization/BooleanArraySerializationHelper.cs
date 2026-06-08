namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class BooleanArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal BooleanArraySerializationHelper()
		: base(typeof(bool[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new bool[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		bool[] array = (bool[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadBoolean();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		bool[] array = (bool[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
