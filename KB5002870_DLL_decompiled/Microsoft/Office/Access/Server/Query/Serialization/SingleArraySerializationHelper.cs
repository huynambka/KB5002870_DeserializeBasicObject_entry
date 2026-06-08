namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class SingleArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal SingleArraySerializationHelper()
		: base(typeof(float[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new float[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		float[] array = (float[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadSingle();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		float[] array = (float[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
