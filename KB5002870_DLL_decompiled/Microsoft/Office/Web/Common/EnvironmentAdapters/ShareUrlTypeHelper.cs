using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class ShareUrlTypeHelper
{
	private static Dictionary<string, ShareUrlType> shareUrlTypeMap = new Dictionary<string, ShareUrlType>(StringComparer.InvariantCultureIgnoreCase)
	{
		{
			"ReadOnly",
			ShareUrlType.ReadOnly
		},
		{
			"ReadWrite",
			ShareUrlType.ReadWrite
		}
	};

	public static ShareUrlType ConvertStringArrayToType(string[] typesAsString)
	{
		if (typesAsString == null)
		{
			return ShareUrlType.None;
		}
		ShareUrlType shareUrlType = ShareUrlType.None;
		foreach (string text in typesAsString)
		{
			if (shareUrlTypeMap.TryGetValue(text, out var value))
			{
				shareUrlType |= value;
				continue;
			}
			Log.TraceTag(21550418u, (LogCategory)670, Log.Level.Warning, "Unsupported share url type: {0}", text);
			throw new ArgumentException("Unsupported share url type", text);
		}
		return shareUrlType;
	}
}
