using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CurrencyInformationCollection", ValueObject = true, ServerTypeId = "{c00c915f-131d-45ff-9ffb-8df65751b89f}")]
public class CurrencyInformationCollection : ClientValueObjectCollection<CurrencyInformation>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{c00c915f-131d-45ff-9ffb-8df65751b89f}";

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
