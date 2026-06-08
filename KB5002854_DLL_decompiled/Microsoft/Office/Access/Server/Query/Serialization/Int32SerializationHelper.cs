namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class Int32SerializationHelper : ContextFreeSerializationHelper
{
	internal Int32SerializationHelper()
		: base(typeof(int))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadInt32();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((int)graph);
	}
}
