using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class QueryHealthMonitoringSettingsWrapper
{
	private QueryHealthMonitoringSettings settings;

	internal bool VerboseQueryMonitoring => settings.VerboseQueryMonitoring;

	internal int LatencyTrendBucketMs => settings.LatencyTrendBucketMs;

	internal bool LatencyTrendUseAggregation => settings.LatencyTrendUseAggregation;

	internal int AggregatedBufferFlushTimeoutMinutes => settings.AggregatedBufferFlushTimeoutMinutes;

	internal int MaxSizeMb => settings.MaxSizeMb;

	internal int RetentionPeriodDays => settings.RetentionPeriodDays;

	internal QueryHealthMonitoringSettingsWrapper(QueryHealthMonitoringSettings settings)
	{
		this.settings = settings;
	}

	internal bool ShouldLogVerboseQuery(VerboseQueryTagDataBuffer buffer, int latencyMs)
	{
		if (VerboseQueryMonitoring)
		{
			return true;
		}
		if (latencyMs > settings.VerboseLatencyThreshold)
		{
			return true;
		}
		if (buffer == null)
		{
			return false;
		}
		if (settings.VerboseFilters[0].Contains(";" + buffer.Tags.TenantId + ";"))
		{
			return true;
		}
		if (settings.VerboseFilters[1].Contains(";" + buffer.Tags.ApplicationType + ";"))
		{
			return true;
		}
		if (settings.VerboseFilters[2].Contains(";" + buffer.Tags.ResultPageUrl + ";"))
		{
			return true;
		}
		if (settings.VerboseFilters[3].Contains(";" + buffer.Tags.ImsFlow + ";"))
		{
			return true;
		}
		if (settings.VerboseFilters[4].Contains(";" + buffer.Tags.CustomTags + ";"))
		{
			return true;
		}
		return false;
	}

	internal bool AggregateOn(QueryAggregatorFilterType eType)
	{
		if ((int)eType >= settings.AggregatorFilters.Length)
		{
			ULS.SendTraceTag(906380u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Out of AggregatorFilterType enumeration bounds: {0}", eType);
			return false;
		}
		return settings.AggregatorFilters[(int)eType];
	}

	internal string GetAggregatedBufferKey(VerboseQueryTagDataBuffer buffer)
	{
		string text = "";
		text += GetApplicationId(buffer).ToString();
		text += GetApplicationType(buffer) ?? "";
		text += GetResultPageUrl(buffer) ?? "";
		text += GetImsFlow(buffer) ?? "";
		text += GetTenantId(buffer) ?? "";
		text += GetCustomTags(buffer) ?? "";
		return text + (GetConstellation(buffer) ?? "");
	}

	internal Guid GetApplicationId(VerboseQueryTagDataBuffer buffer)
	{
		return buffer?.ApplicationId ?? Guid.Empty;
	}

	internal string GetTenantId(VerboseQueryTagDataBuffer buffer)
	{
		if (settings.AggregatorFilters[0] && buffer != null)
		{
			return buffer.Tags.TenantId;
		}
		return null;
	}

	internal string GetResultPageUrl(VerboseQueryTagDataBuffer buffer)
	{
		if (settings.AggregatorFilters[2] && buffer != null)
		{
			return buffer.Tags.ResultPageUrl;
		}
		return null;
	}

	internal string GetApplicationType(VerboseQueryTagDataBuffer buffer)
	{
		if (settings.AggregatorFilters[1] && buffer != null)
		{
			return buffer.Tags.ApplicationType;
		}
		return null;
	}

	internal string GetImsFlow(VerboseQueryTagDataBuffer buffer)
	{
		if (settings.AggregatorFilters[3] && buffer != null)
		{
			return buffer.Tags.ImsFlow;
		}
		return null;
	}

	internal string GetCustomTags(VerboseQueryTagDataBuffer buffer)
	{
		if (settings.AggregatorFilters[4] && buffer != null)
		{
			return buffer.Tags.CustomTags;
		}
		return null;
	}

	internal string GetConstellation(VerboseQueryTagDataBuffer buffer)
	{
		if (settings.AggregatorFilters[5] && buffer != null)
		{
			return buffer.Tags.Constellation;
		}
		return null;
	}
}
