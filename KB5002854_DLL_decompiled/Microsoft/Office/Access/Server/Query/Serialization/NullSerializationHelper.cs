namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class NullSerializationHelper : ContextFreeSerializationHelper
{
	internal NullSerializationHelper()
		: base(typeof(NullSerializationHelper))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return null;
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
	}
}
