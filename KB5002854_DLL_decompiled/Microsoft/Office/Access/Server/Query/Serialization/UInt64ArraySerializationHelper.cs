namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class UInt64ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal UInt64ArraySerializationHelper()
		: base(typeof(ulong[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new ulong[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		ulong[] array = (ulong[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadUInt64();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		ulong[] array = (ulong[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
