using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppLicenseCollection", ValueObject = true, ServerTypeId = "{47beb529-4c4b-41ba-b717-28d18fbdf258}")]
public sealed class AppLicenseCollection : ClientValueObjectCollection<AppLicense>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{47beb529-4c4b-41ba-b717-28d18fbdf258}";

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
