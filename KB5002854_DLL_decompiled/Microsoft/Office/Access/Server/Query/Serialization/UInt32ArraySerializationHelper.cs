namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class UInt32ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal UInt32ArraySerializationHelper()
		: base(typeof(uint[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new uint[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		uint[] array = (uint[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadUInt32();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		uint[] array = (uint[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
