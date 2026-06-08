using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

[Serializable]
public class NamedFeatureValue
{
	public string Name { get; private set; }

	public GaussianWithTime Belief { get; private set; }

	public NamedFeatureValue(string name, GaussianWithTime belief)
	{
		Name = name;
		Belief = belief;
	}

	protected NamedFeatureValue(SerializationInfo info, StreamingContext context)
	{
		Name = info.GetString("name");
		Belief = (GaussianWithTime)info.GetValue("belief", typeof(GaussianWithTime));
	}
}
