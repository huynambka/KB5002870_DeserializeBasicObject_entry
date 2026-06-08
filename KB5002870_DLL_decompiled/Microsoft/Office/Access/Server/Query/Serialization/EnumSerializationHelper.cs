using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class EnumSerializationHelper : ContextFreeSerializationHelper
{
	internal EnumSerializationHelper(Type type)
		: base(type)
	{
	}

	public override object Read(CustomBinaryReader reader)
	{
		short helperId = reader.ReadInt16();
		ISerializationHelper helperForHelperId = SerializationHelperSelector.GetHelperForHelperId(helperId);
		return Enum.ToObject(base.ObjectType, helperForHelperId.Read(reader));
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		Type underlyingType = Enum.GetUnderlyingType(base.ObjectType);
		ISerializationHelper helperForType = SerializationHelperSelector.GetHelperForType(underlyingType);
		writer.Write(helperForType.HelperId);
		helperForType.Write(writer, graph);
	}
}
