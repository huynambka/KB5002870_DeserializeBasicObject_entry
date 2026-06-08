namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class Int32ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal Int32ArraySerializationHelper()
		: base(typeof(int[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new int[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		int[] array = (int[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadInt32();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		int[] array = (int[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
