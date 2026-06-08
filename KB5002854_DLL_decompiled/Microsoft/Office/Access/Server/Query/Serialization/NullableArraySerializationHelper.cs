namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class NullableArraySerializationHelper<T> : ContextFreeSerializationHelper where T : struct
{
	internal NullableArraySerializationHelper()
		: base(typeof(T?[]))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		if (reader.ReadBoolean())
		{
			return null;
		}
		short helperId = reader.ReadInt16();
		int num = reader.ReadInt32();
		ISerializationHelper helperForHelperId = SerializationHelperSelector.GetHelperForHelperId(helperId);
		T?[] array = new T?[num];
		while (true)
		{
			int num2 = reader.ReadInt32();
			if (num2 < 0)
			{
				break;
			}
			ref T? reference = ref array[num2];
			reference = (T)helperForHelperId.Read(reader);
		}
		return array;
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		ISerializationHelper helperForType = SerializationHelperSelector.GetHelperForType(typeof(T));
		if (graph == null)
		{
			writer.Write(value: true);
			return;
		}
		writer.Write(value: false);
		T?[] array = (T?[])graph;
		writer.Write(helperForType.HelperId);
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].HasValue)
			{
				writer.Write(i);
				helperForType.Write(writer, array[i].Value);
			}
		}
	}
}
