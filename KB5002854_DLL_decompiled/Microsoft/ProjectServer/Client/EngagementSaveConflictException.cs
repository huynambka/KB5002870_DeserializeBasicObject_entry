using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EngagementSaveConflictException", ValueObject = true, ServerTypeId = "{33d7a6a8-1b61-42ea-92b7-33f5c069d7c0}")]
public class EngagementSaveConflictException : ClientValueObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{33d7a6a8-1b61-42ea-92b7-33f5c069d7c0}";

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}
}
