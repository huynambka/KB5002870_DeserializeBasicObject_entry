namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class Int64SerializationHelper : ContextFreeSerializationHelper
{
	internal Int64SerializationHelper()
		: base(typeof(long))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadInt64();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((long)graph);
	}
}
