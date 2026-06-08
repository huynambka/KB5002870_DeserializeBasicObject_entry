using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldEntityData", ServerTypeId = "{1e760655-b990-4f6f-8319-add93e96a28b}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class SPFieldEntityData
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable(Name = "FieldTypeKind")]
	public SPFieldType Type { get; set; }

	[ClientCallable]
	public bool Required { get; set; }
}
