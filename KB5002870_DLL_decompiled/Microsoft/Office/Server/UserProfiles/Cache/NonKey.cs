using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class NonKey : Microsoft.Office.Server.UserProfiles.Cache.KeyBase
{
	internal NonKey(string name)
	{
	}
}
