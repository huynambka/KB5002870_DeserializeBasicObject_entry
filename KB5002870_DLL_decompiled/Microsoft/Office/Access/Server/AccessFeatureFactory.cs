namespace Microsoft.Office.Access.Server;

internal class AccessFeatureFactory
{
	public static IAccessFeatureFlightingStatus GetInstance()
	{
		return new AccessFeatureFlightingStatus();
	}
}
