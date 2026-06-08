using System;

namespace Microsoft.Office.Server.UserProfiles.Cache;

[AttributeUsage(AttributeTargets.Property)]
internal class KeyBase : Attribute
{
	internal string columnName;

	internal KeyBase()
	{
	}

	internal KeyBase(string name)
	{
	}
}
