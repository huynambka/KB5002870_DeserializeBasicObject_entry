namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class ByteArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal ByteArraySerializationHelper()
		: base(typeof(byte[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int count = reader.ReadInt32();
		return reader.ReadBytes(count);
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		return graph;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		byte[] array = (byte[])graph;
		writer.Write(array.Length);
		writer.Write(array);
	}
}
