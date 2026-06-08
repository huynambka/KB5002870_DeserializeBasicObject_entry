using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class DateTimeSerializationHelper : ContextFreeSerializationHelper
{
	internal DateTimeSerializationHelper()
		: base(typeof(DateTime))
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		return reader.ReadDateTime();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		writer.Write((DateTime)graph);
	}
}
