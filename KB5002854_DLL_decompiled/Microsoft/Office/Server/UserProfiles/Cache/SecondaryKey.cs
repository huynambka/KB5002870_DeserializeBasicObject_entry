using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SecondaryKey : Microsoft.Office.Server.UserProfiles.Cache.KeyBase
{
	internal SecondaryKey(string name)
	{
	}
}
