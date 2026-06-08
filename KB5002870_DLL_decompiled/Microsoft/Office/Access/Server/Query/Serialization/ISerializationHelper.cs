using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal interface ISerializationHelper
{
	Type ObjectType { get; }

	short HelperId { get; set; }

	object Read(CustomBinaryReader reader);

	void Write(CustomBinaryWriter writer, object graph);
}
