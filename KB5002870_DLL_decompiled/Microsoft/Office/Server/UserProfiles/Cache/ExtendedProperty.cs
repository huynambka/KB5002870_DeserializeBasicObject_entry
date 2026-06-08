using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class ExtendedProperty : Microsoft.Office.Server.UserProfiles.Cache.KeyBase
{
	internal ExtendedProperty(string name)
	{
	}
}
