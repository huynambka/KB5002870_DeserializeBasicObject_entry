namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public enum DocumentRoutingResultType
{
	Success,
	SuccessToDropOffLibrary,
	MissingRequiredProperties,
	NoMatchingRules,
	DocumentRoutingDisabled,
	PermissionDeniedAtDestination,
	ParsingDisabledAtDestination,
	OriginalSaveLocationIsDocumentSet,
	NoEnforcementAtOriginalSaveLocation,
	UnknownFailure
}
