using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class GroupMembershipToken
{
	[JsonCachePropertyName(PropertyName = "Token")]
	public string Token { get; set; }
}
