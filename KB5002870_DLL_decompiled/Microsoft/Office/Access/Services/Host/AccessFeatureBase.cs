namespace Microsoft.Office.Access.Services.Host;

internal abstract class AccessFeatureBase
{
	private readonly IAccessFlightingBehavior m_enabledBehavior;

	private readonly IAccessFlightingBehavior m_disabledBehavior;

	private IAccessFeatureFlightingStatus m_flightingStatus;

	public AccessFeatureId FeatureId { get; private set; }

	internal IAccessFeatureFlightingStatus FlightingStatus
	{
		get
		{
			return m_flightingStatus;
		}
		set
		{
			m_flightingStatus = value;
		}
	}

	internal IAccessFlightingBehavior EnabledBehavior => m_enabledBehavior;

	internal IAccessFlightingBehavior DisabledBehavior => m_disabledBehavior;

	public AccessFeatureBase(AccessFeatureId featureId, IAccessFlightingBehavior enabledBehavior, IAccessFlightingBehavior disabledBehavior)
	{
		FeatureId = featureId;
		m_enabledBehavior = enabledBehavior;
		m_disabledBehavior = disabledBehavior;
		m_flightingStatus = CreateFlightingStatusInstance();
	}

	private static IAccessFeatureFlightingStatus CreateFlightingStatusInstance()
	{
		return HostManager.GetInstance<IAccessFeatureFlightingStatus>(null);
	}
}
