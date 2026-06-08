namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class UInt32SerializationHelper : ContextFreeSerializationHelper
{
	internal UInt32SerializationHelper()
		: base(typeof(uint))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadUInt32();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((uint)graph);
	}
}
