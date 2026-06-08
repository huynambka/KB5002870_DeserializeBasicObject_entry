namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class ByteSerializationHelper : ContextFreeSerializationHelper
{
	internal ByteSerializationHelper()
		: base(typeof(byte))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadByte();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((byte)graph);
	}
}
