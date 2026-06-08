namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class UInt64SerializationHelper : ContextFreeSerializationHelper
{
	internal UInt64SerializationHelper()
		: base(typeof(ulong))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadUInt64();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((ulong)graph);
	}
}
