namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class Int16ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal Int16ArraySerializationHelper()
		: base(typeof(short[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new short[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		short[] array = (short[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadInt16();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		short[] array = (short[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
