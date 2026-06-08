using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Cil;
using Cil.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal class SPLoggerContext : SharePointLoggerContext
{
	private const int ContextRefreshPeriod = 60000;

	private const string AzureMARegistryKey = "Software\\AzureMA";

	private const string FarmTypeRegistryKey = "MONITORING_ISRECOVERY";

	private const string FarmTypeEnvironmentVariable = "MONITORING_ISRECOVERY";

	private const string SpoVersionRegistryKey = "SPOVersion";

	private const string SpoVersionEnvironmentvariable = "SPOVersion";

	private const string UnknownFarmType = "Unknown";

	private const string UnknownBuildNumber = "Unknown";

	private const string StaleBuildNumber = "Stale";

	private const int BuildMaxAgeDays = 30;

	private string assemblyProductVersion;

	private Timer contextRefreshTimer;

	private static readonly Guid RefreshTimerKillSwitch = new Guid("4efcffe9-1f97-49a9-8a8f-7f61b53dbd9e");

	private static readonly Guid RetrieveAssemblyProductVersionKillSwitch = new Guid("5a19510d-7d9f-4a76-b38a-46c282135168");

	private static readonly Guid RetrieveSPOVersionKillSwitch = new Guid("0d59cd4e-7d3c-49a5-9fa1-7d979c4a807c");

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FarmType { get; private set; }

	public Guid ContextCorrelationId => ULS.CorrelationGetVisibleID();

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPMajorBuildNumber { get; private set; }

	[LoggingField(SchemaName = "spFullBuildNumber")]
	public string SPFullBuildNumber { get; private set; }

	public SPLoggerContext()
	{
		assemblyProductVersion = string.Empty;
		Refresh();
		TimerCallback callback = delegate
		{
			Refresh();
		};
		contextRefreshTimer = new Timer(callback, null, 60000, 60000);
	}

	private void RetrieveContext()
	{
		if (!TryGetFromRegistry("MONITORING_ISRECOVERY", out var retrievedValue) && !TryGetFromEnvironmentVariable("MONITORING_ISRECOVERY", out retrievedValue))
		{
			retrievedValue = "Unknown";
		}
		FarmType = retrievedValue;
		if (!SPKillSwitch.IsActivated(RetrieveAssemblyProductVersionKillSwitch, "3/21/2018", "MI6 SPLoggerContext Assembly Version"))
		{
			if (string.IsNullOrEmpty(assemblyProductVersion))
			{
				assemblyProductVersion = GetAssemblyProductVersion();
			}
		}
		else
		{
			assemblyProductVersion = string.Empty;
		}
		if (!SPKillSwitch.IsActivated(RetrieveSPOVersionKillSwitch, "3/21/2018", "MI6 SPLoggerContext SPOVersion"))
		{
			PopulateBuildNumber();
			return;
		}
		SPFullBuildNumber = string.Empty;
		SPMajorBuildNumber = string.Empty;
	}

	private void PopulateBuildNumber()
	{
		try
		{
			if (!TryGetFromRegistry("SPOVersion", out var retrievedValue) && !TryGetFromEnvironmentVariable("SPOVersion", out retrievedValue))
			{
				retrievedValue = string.Empty;
			}
			ParseSpoVersion(retrievedValue, out var buildNumber, out var date);
			if (string.IsNullOrEmpty(buildNumber))
			{
				SPFullBuildNumber = "Unknown";
				SPMajorBuildNumber = "Unknown";
			}
			else if ((DateTime.Now - date).Days > 30)
			{
				if (DateTime.MinValue == date)
				{
					SPMajorBuildNumber = "Unknown";
				}
				else
				{
					SPMajorBuildNumber = "Stale";
				}
				SPFullBuildNumber = buildNumber;
			}
			else
			{
				SPFullBuildNumber = buildNumber;
				SPMajorBuildNumber = ExtractMajorVersionFromBuildNumber(buildNumber);
			}
			if (!string.IsNullOrEmpty(assemblyProductVersion) && !CheckMajorMinorMatch())
			{
				SPLogger.LogEvent(new SPAssemblyVersionMetricEvent(assemblyProductVersion), SPLogLevel.Information, "PopulateBuildNumber", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\utilities\\SPLogger.cs", 302);
			}
		}
		catch (Exception ex)
		{
			SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734212u), "Exception thrown while retrieving build number information: {0}", ex);
		}
	}

	private bool CheckMajorMinorMatch()
	{
		if (!string.IsNullOrEmpty(SPFullBuildNumber) && !string.IsNullOrEmpty(assemblyProductVersion))
		{
			string[] array = SPFullBuildNumber.Split('.');
			string[] array2 = assemblyProductVersion.Split('.');
			if (array.Length == array2.Length && array.Length == 4)
			{
				if (array[2] == array2[2])
				{
					return array[3] == array2[3];
				}
				return false;
			}
		}
		return false;
	}

	private void Refresh()
	{
		if (!SPKillSwitch.IsActivated(RefreshTimerKillSwitch, "2/1/2018", "MI6 SPLoggerContext Refresh"))
		{
			try
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(22423071u), "Capturing SPLogger Context");
				RetrieveContext();
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(22423072u), "Captured SPLogger Context: {0}", this);
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(22423073u), "Exception thrown while refreshing SPLogger's context: {0}", ex);
			}
		}
	}

	private bool TryGetFromRegistry(string registryName, out string retrievedValue)
	{
		retrievedValue = null;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\AzureMA");
			if (registryKey != null && registryKey.GetValue(registryName) is string text)
			{
				retrievedValue = text;
				return true;
			}
		}
		catch (Exception ex)
		{
			SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734213u), "Exception thrown while retrieving from registry: {0}", ex);
			return false;
		}
		return false;
	}

	private bool TryGetFromEnvironmentVariable(string variableName, out string retrievedValue)
	{
		retrievedValue = null;
		try
		{
			retrievedValue = Environment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.Machine);
		}
		catch (Exception ex)
		{
			SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734214u), "Exception thrown while retrieving environment variable: {0}", ex);
			return false;
		}
		return retrievedValue != null;
	}

	private void ParseSpoVersion(string spoVersion, out string buildNumber, out DateTime date)
	{
		buildNumber = string.Empty;
		date = DateTime.MinValue;
		if (!string.IsNullOrEmpty(spoVersion))
		{
			string[] array = spoVersion.Split(',');
			if (array.Length == 2)
			{
				buildNumber = array[0];
				DateTime.TryParse(array[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
			}
		}
	}

	private string ExtractMajorVersionFromBuildNumber(string fullBuildNumber)
	{
		if (!string.IsNullOrEmpty(fullBuildNumber))
		{
			string[] array = fullBuildNumber.Split('.');
			if (array.Length == 4)
			{
				return array[2];
			}
		}
		return string.Empty;
	}

	private string GetAssemblyProductVersion()
	{
		string result = "Unknown";
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(executingAssembly.Location);
			result = versionInfo.ProductVersion;
		}
		catch (Exception ex)
		{
			SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734215u), "Exception thrown while retrieving Assembly Product Version: {0}", ex);
		}
		return result;
	}

	public override string ToString()
	{
		return $"{{ FarmType = \"{FarmType}\", CorrelationId = \"{ContextCorrelationId}\", SPFullBuildNumber = \"{SPFullBuildNumber}\" }}";
	}
}
