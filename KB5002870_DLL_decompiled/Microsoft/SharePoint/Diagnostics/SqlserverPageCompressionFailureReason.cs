namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverPageCompressionFailureReason
{
	PageModCountBelowThreshold = 1,
	OnlyOneRecordFound,
	NewGeneratedInfoSameAsOld,
	NoSpaceSavings
}
