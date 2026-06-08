namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CharSerializationHelper : ContextFreeSerializationHelper
{
	internal CharSerializationHelper()
		: base(typeof(char))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadChar();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((char)graph);
	}
}
