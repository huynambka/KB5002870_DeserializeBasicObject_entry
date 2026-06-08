using System;
using System.Globalization;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.Common;

internal sealed class FeatureList
{
	internal const string PkgRegisteryAddedFeatureKeyRoot = "Software\\Microsoft\\Microsoft SQL Server\\Microsoft Analysis Services\\Settings\\AdditionalFeatures";

	private static Feature enabledFeatures;

	private static bool isListRetrieved;

	internal static void GetEnabledFeatureList()
	{
		if (isListRetrieved)
		{
			return;
		}
		_ = string.Empty;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Microsoft SQL Server\\Microsoft Analysis Services\\Settings\\AdditionalFeatures"))
		{
			if (registryKey != null)
			{
				bool flag = false;
				object value = registryKey.GetValue(Feature.ALL.ToString());
				if (value != null)
				{
					int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
					flag = num == 1;
				}
				if (flag)
				{
					enabledFeatures = Feature.ALL;
				}
				else
				{
					foreach (Feature value3 in Enum.GetValues(typeof(Feature)))
					{
						if (value3 == Feature.NONE || value3 == Feature.ALL)
						{
							continue;
						}
						object value2 = registryKey.GetValue(value3.ToString());
						if (value2 != null)
						{
							int num2 = Convert.ToInt32(value2, CultureInfo.InvariantCulture);
							if (num2 == 1)
							{
								enabledFeatures |= value3;
							}
						}
					}
				}
			}
		}
		isListRetrieved = true;
	}

	private static bool IsEnabled(Feature featureList)
	{
		if (!isListRetrieved)
		{
			GetEnabledFeatureList();
		}
		return (enabledFeatures & featureList) != 0;
	}
}
