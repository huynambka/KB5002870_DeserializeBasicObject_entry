using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class FASTClassificationConfigurationService : IClassificationConfigurationService
{
	private readonly Dictionary<string, object> HardCodedSettings = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "ClassificationCache_MaxRemovedItemNumber", 1000 } };

	public T GetSetting<T>(string settingName)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			throw new ArgumentNullException("settingName");
		}
		if (HardCodedSettings.TryGetValue(settingName, out var value))
		{
			if (value == null)
			{
				return default(T);
			}
			if (value.GetType() != typeof(T))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Value of setting {0} has invalid type. Expected:{1}, Actual: {2}", new object[3]
				{
					settingName,
					typeof(T).FullName,
					value.GetType().FullName
				}));
			}
			return (T)value;
		}
		SearchServiceApplication searchServiceApplication = DLPUtilities.GetSearchServiceApplication();
		if (searchServiceApplication.ComplianceSettings == null)
		{
			throw new InvalidOperationException("The SearchServiceApplication instance does not have compliance settings.");
		}
		return searchServiceApplication.ComplianceSettings.GetSetting<T>(settingName);
	}
}
