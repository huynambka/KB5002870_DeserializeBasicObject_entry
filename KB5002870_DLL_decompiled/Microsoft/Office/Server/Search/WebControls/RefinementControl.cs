using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class RefinementControl
{
	public const int DefaultRefinementDeepHits = 100000;

	public const string DefaultRefinementTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js";

	public const string SliderWithGraphRefinementTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js";

	public string propertyName;

	public string spec;

	public string renderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js";

	public string countDisplay = "Both";

	public bool useDefaultDateIntervals;

	public string overrideDisplayName;

	public int deepHits = 100000;

	private static readonly int[] DefaultDateIntervalOffsets = new int[4] { -365, -30, -7, 0 };

	public RefinementControl()
	{
	}

	public RefinementControl(string propertyName, string spec, string renderTemplateId)
	{
		this.propertyName = propertyName;
		this.spec = spec;
		this.renderTemplateId = renderTemplateId;
	}

	internal RefinementControl(string propertyName, string spec, string renderTemplateId, string overrideDisplayName, bool useDefaultDateIntervals, int deepHits)
		: this(propertyName, spec, renderTemplateId)
	{
		this.overrideDisplayName = overrideDisplayName;
		this.useDefaultDateIntervals = useDefaultDateIntervals;
		if (this.useDefaultDateIntervals)
		{
			this.spec = GetDefaultDateIntervalsSpecString();
		}
		this.deepHits = deepHits;
	}

	public override int GetHashCode()
	{
		int num = base.GetHashCode();
		if (propertyName != null)
		{
			num ^= propertyName.GetHashCode();
		}
		if (spec != null)
		{
			num ^= spec.GetHashCode();
		}
		if (renderTemplateId != null)
		{
			num ^= renderTemplateId.GetHashCode();
		}
		if (overrideDisplayName != null)
		{
			num ^= overrideDisplayName.GetHashCode();
		}
		return num ^ deepHits.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (!(obj is RefinementControl refinementControl))
		{
			return false;
		}
		if (string.Equals(propertyName, refinementControl.propertyName, StringComparison.Ordinal) && string.Equals(spec, refinementControl.spec, StringComparison.Ordinal) && string.Equals(renderTemplateId, refinementControl.renderTemplateId, StringComparison.Ordinal) && string.Equals(overrideDisplayName, refinementControl.overrideDisplayName, StringComparison.Ordinal))
		{
			return deepHits == refinementControl.deepHits;
		}
		return false;
	}

	internal static string GetDefaultDateIntervalsSpecString()
	{
		DateTime dateTime = DateTime.Now;
		SPTimeZone currentTimeZone = SearchCommon.GetCurrentTimeZone();
		if (currentTimeZone != null)
		{
			dateTime = currentTimeZone.UTCToLocalTime(DateTime.UtcNow);
		}
		StringBuilder stringBuilder = new StringBuilder("(discretize=manual");
		int[] defaultDateIntervalOffsets = DefaultDateIntervalOffsets;
		foreach (int num in defaultDateIntervalOffsets)
		{
			DateTime dateTime2 = dateTime.AddDays(num);
			dateTime2 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, 0, 0, 0, DateTimeKind.Local);
			dateTime2 = ((currentTimeZone != null) ? currentTimeZone.LocalTimeToUTC(dateTime2) : dateTime2.ToUniversalTime());
			stringBuilder.Append("/");
			stringBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime2));
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	internal static void SetAllDefaultDateIntervalsSpecStrings(IEnumerable<RefinementControl> refinementCol, bool setToEmpty)
	{
		foreach (RefinementControl item in refinementCol)
		{
			if (item.useDefaultDateIntervals)
			{
				item.spec = (setToEmpty ? string.Empty : GetDefaultDateIntervalsSpecString());
			}
		}
	}
}
