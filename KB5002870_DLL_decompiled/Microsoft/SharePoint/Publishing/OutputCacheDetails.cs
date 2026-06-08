using System;
using System.Globalization;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class OutputCacheDetails
{
	internal bool CanCache { get; set; }

	internal string Reason { get; set; }

	internal int ReasonNumber { get; set; }

	internal ICacheProfile CacheProfile { get; set; }

	internal ICacheProfile OtherCacheProfile { get; set; }

	internal bool EnableDebuggingOutput { get; set; }

	internal string DebugStringMessage
	{
		get
		{
			if (CanCache)
			{
				return Resources.GetFormattedString("CacheUsedDebugString", CacheProfile.Title, DateTime.Now.ToString("s", CultureInfo.InvariantCulture));
			}
			return Resources.GetFormattedString("CacheNotUsedDebugString", ReasonNumber.ToString(CultureInfo.InvariantCulture), Reason);
		}
	}

	internal OutputCacheDetails()
	{
		CanCache = false;
	}
}
