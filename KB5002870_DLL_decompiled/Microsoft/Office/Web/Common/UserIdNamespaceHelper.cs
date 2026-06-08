using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public static class UserIdNamespaceHelper
{
	public static IdNamespace GetIdNamespace(UserIdFieldType idField, string fileSource)
	{
		IdNamespace result = IdNamespace.Unknown;
		if (Config.GetValue(idField.ToString() + "Namespace", new Dictionary<string, string>()).TryGetValue(fileSource, out var value))
		{
			if (Enum.TryParse<IdNamespace>(value, ignoreCase: true, out var result2))
			{
				return result2;
			}
			Log.TraceTag(25191453u, (LogCategory)670, Log.Level.Warning, "Invalid Id namespace specified in config: {0}, Filesource: {1}, and id field : {2}", value, fileSource, idField);
		}
		return result;
	}
}
