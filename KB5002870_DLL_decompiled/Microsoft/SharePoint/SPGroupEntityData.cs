using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "GroupEntityData", ServerTypeId = "{0a72c1d0-013f-4659-bb0f-af08f1ead17a}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
internal class SPGroupEntityData
{
	[ClientCallableConstraint(FixedId = "reqex1", Type = ClientCallableConstraintType.RegularExpression, Value = "[^\\s\"/\\\\\\[\\]:|<>+=;,?*'@]+[^\"/\\\\\\[\\]:|<>+=;,?*'@]*", Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 3)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallable]
	public string LoginName { get; set; }

	[ClientCallableConstraint(FixedId = "reqex1", Type = ClientCallableConstraintType.RegularExpression, Value = "[^\\s\"/\\\\\\[\\]:|<>+=;,?*'@]+[^\"/\\\\\\[\\]:|<>+=;,?*'@]*", Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 3)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
	[ClientCallable]
	public string Description { get; set; }
}
