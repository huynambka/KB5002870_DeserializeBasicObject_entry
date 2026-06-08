using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemComplianceInfo", ValueObject = true, ServerTypeId = "{10b4bdbf-7199-4371-a35f-63cbb4a0c7ce}")]
public class ListItemComplianceInfo : ClientValueObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{10b4bdbf-7199-4371-a35f-63cbb4a0c7ce}";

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
