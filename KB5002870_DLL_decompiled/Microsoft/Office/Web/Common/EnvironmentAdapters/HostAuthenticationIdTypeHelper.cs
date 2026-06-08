using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class HostAuthenticationIdTypeHelper
{
	private static readonly Dictionary<string, HostAuthenticationIdType> HostAuthenticationIdTypeMap = new Dictionary<string, HostAuthenticationIdType>(StringComparer.InvariantCultureIgnoreCase)
	{
		{
			"orgidpuid",
			HostAuthenticationIdType.OrgIdPuid
		},
		{
			"msacid",
			HostAuthenticationIdType.MsaCid
		},
		{
			"msapuid",
			HostAuthenticationIdType.MsaPuid
		}
	};

	public static HostAuthenticationIdType FromString(string typeAsString)
	{
		if (string.IsNullOrEmpty(typeAsString))
		{
			return HostAuthenticationIdType.None;
		}
		if (HostAuthenticationIdTypeMap.TryGetValue(typeAsString, out var value))
		{
			return value;
		}
		Log.TraceTag(21550417u, (LogCategory)670, Log.Level.Warning, "Unsupported user id type: {0}", typeAsString);
		throw new ArgumentException("Unsupported user id type", typeAsString);
	}
}
