using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class PrimaryKeyPart : Microsoft.Office.Server.UserProfiles.Cache.KeyBase
{
	internal PrimaryKeyPart(string name)
	{
	}
}
