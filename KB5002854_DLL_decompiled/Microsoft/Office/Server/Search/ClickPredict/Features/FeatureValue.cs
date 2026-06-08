using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class FeatureValue<TKey>
{
	public TKey Key { get; private set; }

	public GaussianWithTime Belief { get; private set; }

	public FeatureValue(TKey key, GaussianWithTime belief)
	{
		Key = key;
		Belief = belief;
	}
}
