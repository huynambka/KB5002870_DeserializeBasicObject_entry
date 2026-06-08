namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class StringArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal StringArraySerializationHelper()
		: base(typeof(string[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new string[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		string[] array = (string[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadString();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		string[] array = (string[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
