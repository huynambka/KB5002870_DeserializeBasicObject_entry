using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class GuidSerializationHelper : ContextFreeSerializationHelper
{
	internal GuidSerializationHelper()
		: base(typeof(Guid))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadGuid();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((Guid)graph);
	}
}
