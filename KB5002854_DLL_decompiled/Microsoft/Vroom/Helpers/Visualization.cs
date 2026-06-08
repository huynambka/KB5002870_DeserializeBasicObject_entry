using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class Visualization
{
	[JsonCachePropertyName(PropertyName = "pi")]
	public bool PrivacyIndicator { get; set; }
}
