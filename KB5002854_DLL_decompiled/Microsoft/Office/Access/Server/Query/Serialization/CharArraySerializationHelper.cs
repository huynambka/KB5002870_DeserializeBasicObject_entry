namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CharArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal CharArraySerializationHelper()
		: base(typeof(char[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int count = reader.ReadInt32();
		return reader.ReadChars(count);
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		return graph;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		char[] array = (char[])graph;
		writer.Write(array.Length);
		writer.Write(array);
	}
}
