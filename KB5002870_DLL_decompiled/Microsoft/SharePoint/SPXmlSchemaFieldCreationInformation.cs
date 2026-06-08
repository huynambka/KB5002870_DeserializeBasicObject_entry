using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "XmlSchemaFieldCreationInformation", ServerTypeId = "{27b11de3-188c-43b6-a3ac-e7123e134db7}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
internal class SPXmlSchemaFieldCreationInformation
{
	[ClientCallable]
	public string SchemaXml { get; set; }

	[ClientCallable]
	public SPAddFieldOptions Options { get; set; }
}
