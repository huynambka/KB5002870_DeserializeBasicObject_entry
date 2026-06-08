namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class DoubleArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal DoubleArraySerializationHelper()
		: base(typeof(double[]))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new double[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		double[] array = (double[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = reader.ReadDouble();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		double[] array = (double[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
