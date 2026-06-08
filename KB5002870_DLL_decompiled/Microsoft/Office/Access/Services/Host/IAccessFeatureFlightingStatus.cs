namespace Microsoft.Office.Access.Services.Host;

internal interface IAccessFeatureFlightingStatus
{
	bool IsFeatureFlighted(AccessFeatureId featureName);
}
