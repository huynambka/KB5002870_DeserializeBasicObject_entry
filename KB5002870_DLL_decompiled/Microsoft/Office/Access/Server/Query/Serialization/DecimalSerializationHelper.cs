namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class DecimalSerializationHelper : ContextFreeSerializationHelper
{
	internal DecimalSerializationHelper()
		: base(typeof(decimal))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadDecimal();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((decimal)graph);
	}
}
