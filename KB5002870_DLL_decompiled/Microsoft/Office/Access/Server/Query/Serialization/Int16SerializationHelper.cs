namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class Int16SerializationHelper : ContextFreeSerializationHelper
{
	internal Int16SerializationHelper()
		: base(typeof(short))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadInt16();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((short)graph);
	}
}
