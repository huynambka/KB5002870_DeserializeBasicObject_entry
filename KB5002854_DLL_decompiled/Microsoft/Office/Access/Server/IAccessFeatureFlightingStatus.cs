namespace Microsoft.Office.Access.Server;

internal interface IAccessFeatureFlightingStatus
{
	bool IsFeatureFlighted(AccessFeatureId featureName);
}
