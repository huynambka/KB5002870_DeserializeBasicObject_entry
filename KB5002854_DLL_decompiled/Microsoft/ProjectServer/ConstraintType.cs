using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "548EB5A7-0996-4AF6-B654-B38DA275C54A")]
public enum ConstraintType
{
	NotSpecified,
	AsSoonAsPossible,
	AsLateAsPossible,
	MustStartOn,
	MustFinishOn,
	StartNoEarlierThan,
	StartNoLaterThan,
	FinishNoEarlierThan,
	FinishNoLaterThan
}
