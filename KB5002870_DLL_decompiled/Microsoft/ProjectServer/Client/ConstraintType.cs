namespace Microsoft.ProjectServer.Client;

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
