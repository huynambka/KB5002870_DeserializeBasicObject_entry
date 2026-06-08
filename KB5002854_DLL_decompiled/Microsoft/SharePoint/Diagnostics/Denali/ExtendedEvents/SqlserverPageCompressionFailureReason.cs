namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverPageCompressionFailureReason
{
	PageModCountBelowThreshold = 1,
	OnlyOneRecordFound,
	NewGeneratedInfoSameAsOld,
	NoSpaceSavings
}
