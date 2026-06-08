using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common;
using Microsoft.Win32;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class NtPerfCounterAdapter : PerfCounterAdapterBase
{
	private static class PerformanceCounterCache
	{
		private static ConcurrentDictionary<Tuple<string, string>, PerformanceCounter> _cache = new ConcurrentDictionary<Tuple<string, string>, PerformanceCounter>();

		private static readonly char[] _disallowedPerfCounterCharacters = new char[2] { '\\', '/' };

		private const char _safeChar = '_';

		public static PerformanceCounter OpenPerfCounter(PerfCounterId id, string instanceName)
		{
			instanceName = SanitizeInstanceName(instanceName);
			PerfCounterMetadata counterMetaData = PerfCounterMetadata.GetPerfCounterMetadataByName(id.Name);
			Tuple<string, string> key = new Tuple<string, string>(counterMetaData.Name, instanceName);
			return _cache.GetOrAdd(key, (Tuple<string, string> f) => new PerformanceCounter(counterMetaData.Category, counterMetaData.Name, instanceName, readOnly: false));
		}

		private static string SanitizeInstanceName(string instanceName)
		{
			if (instanceName == null)
			{
				return null;
			}
			char[] disallowedPerfCounterCharacters = _disallowedPerfCounterCharacters;
			foreach (char oldChar in disallowedPerfCounterCharacters)
			{
				instanceName = instanceName.Replace(oldChar, '_');
			}
			return instanceName;
		}
	}

	private const string _perfCounterKeyFormatString = "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\{0}\\Performance";

	private const string _perfCounterMappingSizeValueName = "FileMappingSize";

	protected const string TotalInstanceName = "__Total__";

	protected const string InstanceInitializePerfCounterName = "OsiPerfCounterInitializeCount";

	private readonly HashSet<PerfCounterId> _validCounters;

	private const string correlationIdStorageName = "Wac.PerfCounterAdapter.CorrelationId";

	protected NtPerfCounterAdapter(IEnumerable<PerfCounterId> validCounters)
	{
		_validCounters = new HashSet<PerfCounterId>(validCounters);
	}

	public override void Initialize()
	{
		try
		{
			CreatePerfCounters();
			PerfCounterRegistration.VerifySystemCountersOrRebuild();
		}
		catch (AccessViolationException)
		{
			Log.TraceTag(5645593u, (LogCategory)501, Log.Level.Warning, "PerfCounterAdapter: PerfCounters could not be inited: expected on devsite");
		}
	}

	private void CreatePerfCounters()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(5645594u, (LogCategory)501, Log.Level.Verbose, "NtPerfCounterAdapter: Deleting and triggering creation of perf counters");
		Dictionary<Tuple<string, string>, CounterCreationDataCollection> dictionary = new Dictionary<Tuple<string, string>, CounterCreationDataCollection>();
		foreach (PerfCounterId validCounter in _validCounters)
		{
			PerfCounterMetadata perfCounterMetadataByName = PerfCounterMetadata.GetPerfCounterMetadataByName(validCounter.Name);
			string categorySymbol = perfCounterMetadataByName.CategorySymbol;
			string category = perfCounterMetadataByName.Category;
			Tuple<string, string> key = new Tuple<string, string>(categorySymbol, category);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new CounterCreationDataCollection();
				dictionary.Add(key, value);
			}
			value.Add(new CounterCreationData(validCounter.Name, string.Empty, NtPerfCounterTypeFromOsiPerfCounterType(perfCounterMetadataByName.Type)));
		}
		foreach (Tuple<string, string> key2 in dictionary.Keys)
		{
			dictionary[key2].Add(new CounterCreationData("OsiPerfCounterInitializeCount", string.Empty, PerformanceCounterType.NumberOfItems32));
		}
		foreach (KeyValuePair<Tuple<string, string>, CounterCreationDataCollection> item3 in dictionary)
		{
			string item = item3.Key.Item1;
			string item2 = item3.Key.Item2;
			CounterCreationDataCollection value2 = item3.Value;
			try
			{
				PerfCounterRegistration.RegisterCategory(item2, value2);
				uint defaultInstanceCount = GetDefaultInstanceCount();
				uint maxPerfCounterInstanceCountFromConfig = GetMaxPerfCounterInstanceCountFromConfig(item);
				uint num = ((maxPerfCounterInstanceCountFromConfig > defaultInstanceCount) ? maxPerfCounterInstanceCountFromConfig : defaultInstanceCount);
				Log.TraceTag(5645595u, (LogCategory)501, Log.Level.Info, "Perfcounter instance count defined in the config for the current category is  {0}. The default instance count is '{1}'. We'll take the bigger value of the two which is '{2}'.", maxPerfCounterInstanceCountFromConfig, defaultInstanceCount, num);
				uint perfCounterSharedMemorySizeInBytes = GetPerfCounterSharedMemorySizeInBytes(item2, value2, num);
				string text = $"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\{item2}\\Performance";
				Log.TraceTag(5645596u, (LogCategory)501, Log.Level.Info, "Setting registry key {0} value '{1}' to {2} bytes", text, "FileMappingSize", perfCounterSharedMemorySizeInBytes);
				Registry.SetValue(text, "FileMappingSize", perfCounterSharedMemorySizeInBytes, RegistryValueKind.DWord);
				InitializeCounterValues(item2);
			}
			catch (InvalidOperationException ex)
			{
				Log.TraceTag(5645597u, (LogCategory)501, Log.Level.Warning, "NtPerfCounterAdapter: Creating the performance counters for category {0} caused an exception: {1}", item2, ex);
			}
			Log.TraceTag(5645598u, (LogCategory)501, Log.Level.Info, "NtPerfCounterAdapter: {0} PerfCounters created for category '{1}'", value2.Count, item2);
		}
		Log.TraceTag(5645599u, (LogCategory)501, Log.Level.Info, "Finish attempting to create {0} perf counter categories.", dictionary.Keys.Count);
	}

	protected virtual void InitializeCounterValues(string categoryName)
	{
	}

	protected virtual uint GetDefaultInstanceCount()
	{
		return 1u;
	}

	private static uint GetMaxPerfCounterInstanceCountFromConfig(string categorySymbol)
	{
		string settingName = "MaxPerfCounterInstanceCount_" + categorySymbol;
		uint num = 0u;
		if (HostEnvironment.DefinitionsAdapter != null)
		{
			if (HostEnvironment.DefinitionsAdapter.GetOsiDefinitions().SettingsDefinitions.SelectMany((Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings s) => s.DefinedSettings).FirstOrDefault((IOsiSetting setting) => setting.BrsName.Equals(settingName, StringComparison.OrdinalIgnoreCase)) is AOsiSetting<uint> aOsiSetting)
			{
				Log.TraceTag(8455297u, (LogCategory)385, Log.Level.Info, "GetMaxPerfCounterInstanceCountFromConfig found tenantized setting {0} with value {1}", settingName, aOsiSetting.CurrentValue);
				return aOsiSetting.CurrentValue;
			}
			num = HostEnvironment.DefinitionsAdapter.GetOsiDefinitions().PerfCounterDefinitions.SelectMany((IOsiPerfCountersDefinition x) => x.DefinedPerfCounterCategories).FirstOrDefault((OsiPerfCounterCategory cat) => cat.Symbol == categorySymbol)?.MaxInstanceCount ?? num;
		}
		return Config.GetClusterSpecificValueWithFallback(settingName, num);
	}

	private static uint GetPerfCounterSharedMemorySizeInBytes(string categoryName, CounterCreationDataCollection counters, uint numberOfInstances)
	{
		uint num = 0u;
		checked
		{
			foreach (CounterCreationData counter in counters)
			{
				num += (uint)counter.CounterName.Length + 1;
			}
			uint num2 = (uint)counters.Count * 32;
			uint num3 = num * 2;
			uint num4 = num2 + num3 + (numberOfInstances - 1) * num2;
			Log.TraceTag(5645600u, (LogCategory)501, Log.Level.Info, "Memory needed for {0} instances of {1} perf counters in category '{2}' without buffer is {3} bytes (instance data = {4} bytes, perf counter names [first instance only] = {5} bytes)", numberOfInstances, counters.Count, categoryName, num4, num2, num3);
			double num5 = Config.GetValue("PerfCounterExtraMemoryBufferPercentageOverride", 10.0) / 100.0;
			uint value = Config.GetValue("PerfCounterMinimumExtraMemoryBufferInBytes", 102400u);
			uint num6 = (uint)(num5 * (double)num4);
			if (num6 < value)
			{
				num6 = value;
			}
			num4 += num6;
			Log.TraceTag(5645601u, (LogCategory)501, Log.Level.Info, "Total memory to be allocated for all {0} instances of perf counters in category '{1}' (including {2} bytes of buffer) is {3} bytes", numberOfInstances, categoryName, num6, num4);
			return num4;
		}
	}

	public static PerformanceCounterType NtPerfCounterTypeFromOsiPerfCounterType(PerfCounterType wacType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		return (int)wacType switch
		{
			0 => PerformanceCounterType.NumberOfItems32, 
			1 => PerformanceCounterType.RateOfCountsPerSecond32, 
			4 => PerformanceCounterType.AverageBase, 
			3 => PerformanceCounterType.AverageCount64, 
			2 => PerformanceCounterType.AverageTimer32, 
			6 => PerformanceCounterType.SampleBase, 
			5 => PerformanceCounterType.SampleFraction, 
			_ => throw new NotImplementedException(), 
		};
	}

	public override void Set(PerfCounterId id, long value)
	{
		Set(id, GetCorrelationId(), value);
	}

	public override void Set(PerfCounterId id, string instanceName, long value)
	{
		if (!_validCounters.Contains(id))
		{
			Log.TraceTag(5645602u, (LogCategory)501, Log.Level.Error, "PerfCounter '{0}' is not valid for the current environment", id);
			return;
		}
		try
		{
			PerformanceCounterCache.OpenPerfCounter(id, "__Total__").RawValue = value;
			if (!string.IsNullOrEmpty(instanceName))
			{
				PerformanceCounterCache.OpenPerfCounter(id, instanceName).RawValue = value;
			}
		}
		catch (InvalidOperationException ex)
		{
			Log.TraceTag(5645603u, (LogCategory)501, Log.Level.Error, "PerfCounter Set failed for '{0}': likely they aren't installed correctly. {1}", id, ex.Message);
		}
	}

	public override void Add(PerfCounterId id, long value)
	{
		Add(id, GetCorrelationId(), value);
	}

	public override void Add(PerfCounterId id, string instanceName, long value)
	{
		if (!_validCounters.Contains(id))
		{
			Log.TraceTag(5645632u, (LogCategory)501, Log.Level.Error, "PerfCounter '{0}' is not valid for the current environment", id);
			return;
		}
		try
		{
			PerformanceCounterCache.OpenPerfCounter(id, "__Total__").IncrementBy(value);
			if (!string.IsNullOrEmpty(instanceName))
			{
				PerformanceCounterCache.OpenPerfCounter(id, instanceName).IncrementBy(value);
			}
		}
		catch (InvalidOperationException ex)
		{
			Log.TraceTag(5645633u, (LogCategory)501, Log.Level.Error, "PerfCounter Add failed for '{0}': likely they aren't installed correctly. {1}", id, ex.Message);
		}
	}

	public override long GetCountValue(PerfCounterId id)
	{
		return GetCountValue(id, "__Total__");
	}

	public override long GetCountValue(PerfCounterId id, string instanceName)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (!_validCounters.Contains(id))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "PerfCounter '{0}' is not valid for the current environment", new object[1] { id });
			Log.TraceTag(5645634u, (LogCategory)501, Log.Level.Error, text);
			throw new ArgumentException(text, "id");
		}
		if (string.IsNullOrEmpty(instanceName))
		{
			Log.TraceTag(5645635u, (LogCategory)501, Log.Level.Warning, "Empty or NULL instance name is passed in to PerfCounter GetCountValue. The value of the '{0}' instance will be returned instead.", "__Total__");
			instanceName = "__Total__";
		}
		PerfCounterMetadata perfCounterMetadataByName = PerfCounterMetadata.GetPerfCounterMetadataByName(id.Name);
		if ((int)perfCounterMetadataByName.Type != 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Performance counter '{0}' is of type '{1}' which is not 'Count'", new object[2] { id, perfCounterMetadataByName.Type }), "id");
		}
		try
		{
			return PerformanceCounterCache.OpenPerfCounter(id, instanceName).RawValue;
		}
		catch (InvalidOperationException exception)
		{
			ExceptionReporting.ReportExceptionTag(5645636u, (LogCategory)501, exception, "Error accessing perf counter " + id);
			return -1L;
		}
	}

	public override long GetRawValue(PerfCounterId id)
	{
		return GetRawValue(id, "__Total__");
	}

	public override long GetRawValue(PerfCounterId id, string instanceName)
	{
		if (!_validCounters.Contains(id))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "PerfCounter '{0}' is not valid for the current environment", new object[1] { id });
			Log.TraceTag(5645637u, (LogCategory)501, Log.Level.Error, text);
			throw new ArgumentException(text, "id");
		}
		if (string.IsNullOrEmpty(instanceName))
		{
			Log.TraceTag(5645638u, (LogCategory)501, Log.Level.Warning, "Empty or NULL instance name is passed in to PerfCounter GetRawValue. The value of the '{0}' instance will be returned instead.", "__Total__");
			instanceName = "__Total__";
		}
		PerfCounterMetadata.GetPerfCounterMetadataByName(id.Name);
		try
		{
			return PerformanceCounterCache.OpenPerfCounter(id, instanceName).RawValue;
		}
		catch (InvalidOperationException exception)
		{
			ExceptionReporting.ReportExceptionTag(5645639u, (LogCategory)501, exception, "Error accessing perf counter '{0}' when trying to get the raw value.", id);
			return -1L;
		}
	}

	public override bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
	{
		return false;
	}

	protected void SetCorrelationId(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			Log.TraceTag(5645640u, (LogCategory)501, Log.Level.Verbose, "PerfCounter Correlation cleared");
		}
		else
		{
			Log.TraceTag(5645641u, (LogCategory)501, Log.Level.Verbose, "PerfCounter Correlation set to {0}", id);
		}
		if (HttpContext.Current == null)
		{
			CallContext.SetData("Wac.PerfCounterAdapter.CorrelationId", id);
		}
		else
		{
			HttpContext.Current.Items["Wac.PerfCounterAdapter.CorrelationId"] = id;
		}
	}

	protected string GetCorrelationId()
	{
		if (HttpContext.Current == null)
		{
			return CallContext.GetData("Wac.PerfCounterAdapter.CorrelationId") as string;
		}
		return HttpContext.Current.Items["Wac.PerfCounterAdapter.CorrelationId"] as string;
	}
}
