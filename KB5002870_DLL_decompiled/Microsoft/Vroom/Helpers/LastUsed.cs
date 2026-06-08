using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class LastUsed
{
	[JsonCachePropertyName(PropertyName = "la")]
	public DateTimeOffset LastAccessedDateTime { get; set; }

	[JsonCachePropertyName(PropertyName = "lm")]
	public DateTimeOffset LastModifiedDateTime { get; set; }
}
