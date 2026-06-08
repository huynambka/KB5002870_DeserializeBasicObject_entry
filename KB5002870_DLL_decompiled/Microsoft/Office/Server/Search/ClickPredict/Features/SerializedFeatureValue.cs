using System;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

[Serializable]
public class SerializedFeatureValue
{
	public byte[] SerializedKey { get; private set; }

	public GaussianWithTime Belief { get; private set; }

	public SerializedFeatureValue(byte[] serializedKey, GaussianWithTime belief)
	{
		SerializedKey = serializedKey;
		Belief = belief;
	}
}
