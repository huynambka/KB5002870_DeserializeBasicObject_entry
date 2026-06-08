namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class UInt16ArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal UInt16ArraySerializationHelper()
		: base(typeof(ushort[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new ushort[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		ushort[] array = (ushort[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadUInt16();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		ushort[] array = (ushort[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
