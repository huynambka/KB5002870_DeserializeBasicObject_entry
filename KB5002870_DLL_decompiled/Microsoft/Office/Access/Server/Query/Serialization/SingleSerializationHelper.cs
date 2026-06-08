namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class SingleSerializationHelper : ContextFreeSerializationHelper
{
	internal SingleSerializationHelper()
		: base(typeof(float))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadSingle();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((float)graph);
	}
}
