namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class ObjectArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal ObjectArraySerializationHelper()
		: base(typeof(object[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new object[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		object[] array = (object[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadObject();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		object[] array = (object[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.WriteObject(array[i]);
		}
	}
}
