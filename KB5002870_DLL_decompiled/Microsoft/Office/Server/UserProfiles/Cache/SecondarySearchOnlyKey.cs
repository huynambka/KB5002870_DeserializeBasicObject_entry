using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SecondarySearchOnlyKey : Microsoft.Office.Server.UserProfiles.Cache.KeyBase
{
	internal SecondarySearchOnlyKey(string name)
	{
	}
}
