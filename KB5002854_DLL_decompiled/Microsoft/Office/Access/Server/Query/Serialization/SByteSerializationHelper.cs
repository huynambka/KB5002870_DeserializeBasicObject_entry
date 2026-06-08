namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class SByteSerializationHelper : ContextFreeSerializationHelper
{
	internal SByteSerializationHelper()
		: base(typeof(sbyte))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadSByte();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((sbyte)graph);
	}
}
