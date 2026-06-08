namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class UInt16SerializationHelper : ContextFreeSerializationHelper
{
	internal UInt16SerializationHelper()
		: base(typeof(ushort))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadUInt16();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((ushort)graph);
	}
}
