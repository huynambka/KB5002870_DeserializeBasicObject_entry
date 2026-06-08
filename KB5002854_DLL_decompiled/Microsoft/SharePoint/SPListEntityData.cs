using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListEntityData", ServerTypeId = "{c2bb2cd4-16ac-485b-8dbd-10c8f856af27}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class SPListEntityData
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public Guid TemplateFeatureId { get; set; }

	[ClientCallable]
	public int BaseTemplate { get; set; }

	[ClientCallable]
	public string SchemaXml { get; set; }
}
