using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Interfaces;

internal class ContextualFlightImplementation : ISharePointFlight
{
	private ExpFeatureId m_featureId;

	public ContextualFlightImplementation(ExpFeatureId featureId)
	{
		m_featureId = featureId;
	}

	public virtual bool IsActive()
	{
		SPContext current = SPContext.Current;
		if (current != null && VariantConfiguration.IsExpFeatureToggleEnabled(current, m_featureId))
		{
			return true;
		}
		return false;
	}
}
