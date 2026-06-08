using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public static class HostEnvironment
{
	private static IEnvironmentInitAdapter _initAdapter;

	private static Lazy<IDefinitionsAdapter> _definitionsAdapter;

	private static Lazy<ILogAdapter> _logAdapter;

	private static Lazy<IAssertAdapter> _assertAdapter;

	private static Lazy<IEventLogAdapter> _eventLogAdapter;

	private static Lazy<IConfigAdapter> _configAdapter;

	private static Lazy<IHttpHelperAdapter> _httpHelperAdapter;

	private static Lazy<IPiiScrubberAdapter> _piiScrubberAdapter;

	private static Lazy<IServiceInstanceFinderAdapter> _serviceInstanceFinderAdapter;

	private static Lazy<IPerfCounterAdapter> _perfCounterAdapter;

	private static Lazy<ISqmAdapter> _sqmAdapter;

	private static Lazy<IExceptionReportingAdapter> _exceptionReportingAdapter;

	private static Lazy<IHealthReportingAdapter> _healthReportingAdapter;

	public static IEnvironmentInitAdapter EnvironmentInitAdapter => _initAdapter;

	public static IDefinitionsAdapter DefinitionsAdapter => _definitionsAdapter.Value;

	public static ILogAdapter LogAdapter => _logAdapter.Value;

	public static IAssertAdapter AssertAdapter => _assertAdapter.Value;

	public static IEventLogAdapter EventLogAdapter => _eventLogAdapter.Value;

	public static IConfigAdapter ConfigAdapter => _configAdapter.Value;

	internal static IHttpHelperAdapter HttpHelperAdapter => _httpHelperAdapter.Value;

	internal static IPiiScrubberAdapter PiiScrubberAdapter => _piiScrubberAdapter.Value;

	public static IServiceInstanceFinderAdapter ServiceInstanceFinderAdapter => _serviceInstanceFinderAdapter.Value;

	public static IPerfCounterAdapter PerfCounterAdapter => _perfCounterAdapter.Value;

	public static ISqmAdapter SqmAdapter => _sqmAdapter.Value;

	public static IExceptionReportingAdapter ExceptionReportingAdapter => _exceptionReportingAdapter.Value;

	public static IHealthReportingAdapter HealthReportingAdapter => _healthReportingAdapter.Value;

	private static void LoadLazyLoaders(bool readAppConfigOnly)
	{
		_initAdapter = BuildAdapterLoader<IEnvironmentInitAdapter>(isBasic: true, readAppConfigOnly).Value;
		_definitionsAdapter = BuildAdapterLoader<IDefinitionsAdapter>(isBasic: false, readAppConfigOnly);
		_logAdapter = BuildAdapterLoader<ILogAdapter>(isBasic: true, readAppConfigOnly);
		_assertAdapter = BuildAdapterLoader<IAssertAdapter>(isBasic: true, readAppConfigOnly);
		_exceptionReportingAdapter = BuildAdapterLoader<IExceptionReportingAdapter>(isBasic: false, readAppConfigOnly);
		_eventLogAdapter = BuildAdapterLoader<IEventLogAdapter>(isBasic: false, readAppConfigOnly);
		_perfCounterAdapter = BuildAdapterLoader<IPerfCounterAdapter>(isBasic: false, readAppConfigOnly);
		_configAdapter = BuildAdapterLoader<IConfigAdapter>(isBasic: false, readAppConfigOnly);
		_httpHelperAdapter = BuildAdapterLoader<IHttpHelperAdapter>(isBasic: false, readAppConfigOnly);
		_piiScrubberAdapter = BuildAdapterLoader<IPiiScrubberAdapter>(isBasic: false, readAppConfigOnly);
		_sqmAdapter = BuildAdapterLoader<ISqmAdapter>(isBasic: false, readAppConfigOnly);
		_serviceInstanceFinderAdapter = BuildAdapterLoader<IServiceInstanceFinderAdapter>(isBasic: false, readAppConfigOnly);
		_healthReportingAdapter = BuildAdapterLoader<IHealthReportingAdapter>(isBasic: false, readAppConfigOnly);
	}

	private static Lazy<T> BuildAdapterLoader<T>(bool isBasic, bool readAppConfigOnly)
	{
		string name = typeof(T).Name;
		Match match = Regex.Match(name, "^I(.*)Adapter$");
		if (!match.Success || match.Groups.Count != 2)
		{
			throw new InvalidOperationException("Adapter interface must match the naming convention I(.*)Adapter");
		}
		string value = match.Groups[1].Value;
		return new AdapterLoadInformation<T>
		{
			IsBasic = isBasic,
			ReadAppConfigOnly = readAppConfigOnly,
			AppConfigSettingName = string.Format(CultureInfo.InvariantCulture, "{0}AdapterAssemblyQualifiedTypeName", new object[1] { value }),
			DefaultTypeName = HostEnvironmentSettings.GetDefaultTypeName(name),
			AllowNonPublicConstructorToMatch = HostEnvironmentSettings.GetAllowNonPublicConstructorToMatch(name)
		}.BuildInstance();
	}

	static HostEnvironment()
	{
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		Trace.AutoFlush = true;
		AddConsoleTraceListenerIfEnabled();
		LoadLazyLoaders(readAppConfigOnly: false);
		HostEnvironmentSettings.HostEnvironmentInitialized = true;
	}

	private static void AddConsoleTraceListenerIfEnabled()
	{
		string value = ConfigurationManager.AppSettings["EnableConsoleTraceListener"];
		bool result = false;
		if (!string.IsNullOrWhiteSpace(value) && bool.TryParse(value, out result) && result)
		{
			ConsoleTraceListener listener = new ConsoleTraceListener
			{
				Name = "ServicePlatformConsoleTracer"
			};
			Trace.Listeners.Add(listener);
		}
	}

	private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		Exception ex = e.ExceptionObject as Exception;
		if (ExceptionReportingAdapter != null)
		{
			try
			{
				ExceptionReporting.ReportExceptionTag(6390416u, (LogCategory)385, ex, "Unhandled exception is being reported by SI platform. {0}", ex);
			}
			catch (Exception)
			{
			}
		}
	}

	public static void LoadAdapters(Func<bool> isLoaded, IEnumerable<AdapterLoadInformation> adapterLoadInformations, Action loadedCallback)
	{
		if (isLoaded())
		{
			throw new InvalidOperationException("You cannot initialize the HostEnvironment more than once!");
		}
		IEnumerable<AdapterLoadInformation> adaptersToLoad = ((!HostEnvironmentSettings.LoadOnlyBasicAdaptersFromSettings) ? adapterLoadInformations : adapterLoadInformations.Where((AdapterLoadInformation adapterInfo) => adapterInfo.IsBasic));
		try
		{
			LoadAdapters(adaptersToLoad, readAppConfigOnly: false);
		}
		catch (Exception e)
		{
			ReportAdapterLoadFailure(e);
			throw;
		}
		loadedCallback();
	}

	private static void ReportAdapterLoadFailure(Exception e)
	{
		_ = e.InnerException;
		if (HostingEnvironment.IsHosted)
		{
			HttpRuntime.UnloadAppDomain();
		}
	}

	private static void LoadAdapters(IEnumerable<AdapterLoadInformation> adaptersToLoad, bool readAppConfigOnly)
	{
		foreach (AdapterLoadInformation item in adaptersToLoad)
		{
			object obj = LoadAdapterInstance(item, readAppConfigOnly);
			item.ClassFieldSetter(obj);
		}
	}

	internal static object LoadAdapterInstance(AdapterLoadInformation adapterInfo, bool readAppConfigOnly)
	{
		string text = ConfigurationManager.AppSettings[adapterInfo.AppConfigSettingName];
		if (string.IsNullOrEmpty(text) && !readAppConfigOnly)
		{
			text = adapterInfo.DefaultTypeName;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		object obj = Activator.CreateInstance(Type.GetType(text, throwOnError: true, ignoreCase: false), adapterInfo.AllowNonPublicConstructorToMatch);
		if (adapterInfo.AdapterInterface == typeof(IEnvironmentInitAdapter))
		{
			((IEnvironmentInitAdapter)obj).Init();
		}
		return obj;
	}

	public static void LoadAdaptersForDevTests()
	{
		LoadLazyLoaders(readAppConfigOnly: true);
	}

	public static void ForceReloadAdaptersFromAppConfigForUnitTests()
	{
		LoadLazyLoaders(readAppConfigOnly: true);
	}
}
