namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class StringSerializationHelper : ContextFreeSerializationHelper
{
	internal StringSerializationHelper()
		: base(typeof(string))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadString();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((string)graph);
	}
}
