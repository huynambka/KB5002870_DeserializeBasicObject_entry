namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class DecimalArraySerializationHelper : ContextSensitiveSerializationHelper
{
	internal DecimalArraySerializationHelper()
		: base(typeof(decimal))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		int num = reader.ReadInt32();
		return new decimal[num];
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		decimal[] array = (decimal[])graph;
		for (int i = 0; i < array.Length; i++)
		{
			ref decimal reference = ref array[i];
			reference = reader.ReadDecimal();
		}
		return array;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		decimal[] array = (decimal[])graph;
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			writer.Write(array[i]);
		}
	}
}
