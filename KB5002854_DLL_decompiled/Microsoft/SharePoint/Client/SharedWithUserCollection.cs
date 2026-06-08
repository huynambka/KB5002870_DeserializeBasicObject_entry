using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharedWithUserCollection", ValueObject = true, ServerTypeId = "{c60fa59c-1de9-4b4f-a6ed-2b4b625ff300}")]
public sealed class SharedWithUserCollection : ClientValueObjectCollection<SharedWithUser>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{c60fa59c-1de9-4b4f-a6ed-2b4b625ff300}";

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
		base.WriteToXml(writer, serializationContext);
	}
}
