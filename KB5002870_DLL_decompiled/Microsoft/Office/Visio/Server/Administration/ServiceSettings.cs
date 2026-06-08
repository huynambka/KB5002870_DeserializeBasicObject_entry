using System;
using System.Globalization;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.Administration;

[Serializable]
public class ServiceSettings : SettingsBase<ServiceSettings>
{
	private long maxDiagramSize = 26214400L;

	private int minDiagramCacheAge = 5;

	private int maxDiagramCacheAge = 60;

	private string defaultSecureStoreTargetApplicationId = string.Empty;

	private int maxRecalcDuration = 60;

	private long maxCacheSize = 5120L;

	public long MaxDiagramSize
	{
		get
		{
			return maxDiagramSize;
		}
		set
		{
			if (value > 52428800 || value < 1)
			{
				throw new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMaxDiagramSize"));
			}
			maxDiagramSize = value;
		}
	}

	public int MinDiagramCacheAge
	{
		get
		{
			return minDiagramCacheAge;
		}
		set
		{
			if (value > 34560 || value < 0)
			{
				throw new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMinDiagramCacheAge"));
			}
			minDiagramCacheAge = value;
		}
	}

	public int MaxDiagramCacheAge
	{
		get
		{
			return maxDiagramCacheAge;
		}
		set
		{
			if (value > 34560 || value < 0)
			{
				throw new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMaxDiagramCacheAge"));
			}
			maxDiagramCacheAge = value;
		}
	}

	public int MaxRecalcDuration
	{
		get
		{
			return maxRecalcDuration;
		}
		set
		{
			if (value > 120 || value < 10)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("ServiceSettingsInvalidMaxRecalcDuration"), new object[2] { 10, 120 }));
			}
			maxRecalcDuration = value;
		}
	}

	public long MaxCacheSize
	{
		get
		{
			return maxCacheSize;
		}
		set
		{
			if (value > 1024000 || value < 100)
			{
				throw new ArgumentException(StringResourceManager.GetString("ServiceSettingsInvalidMaxCacheSize"));
			}
			maxCacheSize = value;
		}
	}

	public string DefaultSecureStoreTargetApplicationId
	{
		get
		{
			return defaultSecureStoreTargetApplicationId;
		}
		set
		{
			defaultSecureStoreTargetApplicationId = value;
		}
	}
}
