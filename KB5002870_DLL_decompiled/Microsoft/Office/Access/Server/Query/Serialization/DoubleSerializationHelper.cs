namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class DoubleSerializationHelper : ContextFreeSerializationHelper
{
	internal DoubleSerializationHelper()
		: base(typeof(double))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadDouble();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((double)graph);
	}
}
