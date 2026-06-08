namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class Int64ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal Int64ArraySerializationHelper()
		: base(typeof(long))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new long[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		long[] array = (long[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadInt64();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		long[] array = (long[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
