namespace Microsoft.Office.Access.Services.Host;

internal class AccessFeature : AccessFeatureBase
{
	public AccessFeature(AccessFeatureId featureId)
		: base(featureId, null, null)
	{
	}

	internal bool IsFeatureFlighted()
	{
		return base.FlightingStatus.IsFeatureFlighted(base.FeatureId);
	}
}
internal class AccessFeature<T> : AccessFeatureBase where T : IAccessFlightingBehavior
{
	public AccessFeature(AccessFeatureId featureId, T enabledBehavior, T disabledBehavior)
		: base(featureId, enabledBehavior, disabledBehavior)
	{
	}

	public U GetCurrentBehavior<U>() where U : class
	{
		IAccessFlightingBehavior accessFlightingBehavior = (base.FlightingStatus.IsFeatureFlighted(base.FeatureId) ? base.EnabledBehavior : base.DisabledBehavior);
		return accessFlightingBehavior as U;
	}
}
