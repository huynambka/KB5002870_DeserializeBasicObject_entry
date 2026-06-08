using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class WatchdogHelper
{
	public delegate List<HealthResult> CheckServiceInstance(ServiceInstance serviceInstance);

	private static EventWaitHandle _breakHandle;

	private static List<WatchdogCallbackRegistration> _monitoringCallbacks;

	private static HashSet<OfficeServiceType> _monitoredAgents;

	private static OfficeServiceType _watchdogService;

	private static string _shouldRunSettingName;

	private static Stopwatch _startToFirstHealthyStopwatch;

	private static DateTime _startTime;

	private static bool _exitedStartup;

	private const uint DefaultSleepIntervalInSeconds = 300u;

	private const bool DefaultShouldRunValue = false;

	private const uint ShouldRunRefreshTimeInSeconds = 300u;

	private const string HealthParameterAndValue = "health=1";

	public const string HealthParameterName = "health";

	private static ConcurrentDictionary<string, int> latestProcessIds = new ConcurrentDictionary<string, int>();

	internal static void ReportHealthProperties(OfficeServiceType watchdogService, IEnumerable<HealthResult> resultsToReport, ServiceInstance serviceInstance)
	{
		PerfCounterAverageTimer perfCounterAverageTimer = new PerfCounterAverageTimer();
		perfCounterAverageTimer.Start(RuntimePerfCounters.OsiWatchdogResultReportTime);
		try
		{
			if (HostEnvironment.HealthReportingAdapter is IHealthReportingAdapter3 healthReportingAdapter)
			{
				healthReportingAdapter.ReportHealthProperties(watchdogService, resultsToReport, serviceInstance);
			}
			else
			{
				HostEnvironment.HealthReportingAdapter.ReportHealthProperties(watchdogService, resultsToReport);
			}
		}
		finally
		{
			perfCounterAverageTimer.End();
		}
	}

	public static void PrepareRegistrations(OfficeServiceType watchdogAgentType)
	{
		PrepareRegistrations(watchdogAgentType, watchdogAgentType);
	}

	public static void PrepareRegistrations(OfficeServiceType watchdogAgentType, OfficeServiceType watchedAgentType)
	{
		if (_monitoringCallbacks != null)
		{
			throw new InvalidOperationException("PrepareRegistrations cannot be called more than once");
		}
		ServiceInstance localAgentInstance = ServiceInstanceFinder.GetLocalAgentInstance(watchdogAgentType);
		if (localAgentInstance == null)
		{
			Log.TraceTag(19173538u, (LogCategory)392, Log.Level.Warning, "Could not find service '{0}' locally, changing to '{1}'", watchdogAgentType, watchedAgentType);
			watchdogAgentType = watchedAgentType;
			localAgentInstance = ServiceInstanceFinder.GetLocalAgentInstance(watchdogAgentType);
		}
		if (!(localAgentInstance is WatchdogAgentInstance watchdogAgentInstance))
		{
			Log.TraceTag(19173539u, (LogCategory)392, Log.Level.Warning, "Could not retrieve service properties for this watchdog service ({0})", watchdogAgentType);
			_shouldRunSettingName = string.Empty;
		}
		else
		{
			_shouldRunSettingName = watchdogAgentInstance.ShouldRunSettingName;
		}
		_watchdogService = watchdogAgentType;
		_monitoringCallbacks = new List<WatchdogCallbackRegistration>();
	}

	public static void WatchMachines(OfficeServiceType myServiceType, CheckServiceInstance watchMachineCallback, OfficeServiceType serviceTypeToWatch, string worstResultToEverReportSettingName)
	{
		PrepareRegistrations(myServiceType, serviceTypeToWatch);
		RegisterCallback(serviceTypeToWatch, _shouldRunSettingName, watchMachineCallback, worstResultToEverReportSettingName);
		WatchAgents();
	}

	public static void WatchMachinesWithCancellationToken(OfficeServiceType myServiceType, CheckServiceInstance watchMachineCallback, OfficeServiceType serviceTypeToWatch, IOsiSetting<string> worstResultToEverReportSetting, CancellationToken cancellationToken)
	{
		PrepareRegistrations(myServiceType, serviceTypeToWatch);
		RegisterCallback(serviceTypeToWatch, _shouldRunSettingName, watchMachineCallback, worstResultToEverReportSetting);
		WatchAgentsWithCancellationToken(cancellationToken);
	}

	public static void WatchMachines(OfficeServiceType myServiceType, CheckServiceInstance watchMachineCallback, OfficeServiceType serviceTypeToWatch, IOsiSetting<string> worstResultToEverReportSetting)
	{
		PrepareRegistrations(myServiceType, serviceTypeToWatch);
		RegisterCallback(serviceTypeToWatch, _shouldRunSettingName, watchMachineCallback, worstResultToEverReportSetting);
		WatchAgents();
	}

	public static void RegisterCallback(OfficeServiceType serviceTypeToWatch, string shouldRunSettingName, CheckServiceInstance watchMachineCallback, string worstResultToEverReportSettingName)
	{
		if (_monitoringCallbacks == null)
		{
			throw new InvalidOperationException("Cannot Register a callback without having called PrepareRegistrations");
		}
		if (_monitoredAgents != null)
		{
			throw new InvalidOperationException("Cannot Register a new callback once WatchAgents has begun");
		}
		_monitoringCallbacks.Add(new WatchdogCallbackRegistration(serviceTypeToWatch, watchMachineCallback, worstResultToEverReportSettingName, shouldRunSettingName));
	}

	public static void RegisterCallback(OfficeServiceType serviceTypeToWatch, string shouldRunSettingName, CheckServiceInstance watchMachineCallback, IOsiSetting<string> worstResultToEverReportSetting)
	{
		if (_monitoringCallbacks == null)
		{
			throw new InvalidOperationException("Cannot Register a callback without having called PrepareRegistrations");
		}
		if (_monitoredAgents != null)
		{
			throw new InvalidOperationException("Cannot Register a new callback once WatchAgents has begun");
		}
		_monitoringCallbacks.Add(new WatchdogCallbackRegistration(serviceTypeToWatch, watchMachineCallback, worstResultToEverReportSetting, shouldRunSettingName));
	}

	public static void WatchAgents()
	{
		WatchAgentsWithCancellationToken(default(CancellationToken));
	}

	public static void WatchAgentsWithCancellationToken(CancellationToken cancellationToken)
	{
		if (_monitoringCallbacks == null)
		{
			throw new InvalidOperationException("Cannot WatchAgents without having called PrepareRegistrations");
		}
		SetupFirstHealthyReportStopwatch();
		_monitoredAgents = new HashSet<OfficeServiceType>(_monitoringCallbacks.Select((WatchdogCallbackRegistration mc) => mc.AgentType));
		using (_breakHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset))
		{
			ExecutionModel.RegisterServiceExitEventCallbackWithCancellationToken(_watchdogService, ServiceStopEventHandler, cancellationToken);
			using WatchdogHelperThreadManager watchdogHelperThreadManager = new WatchdogHelperThreadManager(_watchdogService, _monitoringCallbacks);
			while (!_breakHandle.WaitOne(0, exitContext: false))
			{
				ExecuteWatchdogs(watchdogHelperThreadManager);
				Log.ShipAssertTag(4539776u, (LogCategory)392, watchdogHelperThreadManager?.IsFinishedWatchingMachines ?? true, "How did we leave the thread watch loop without putting all the threads to sleep?");
				uint sleepInterval = GetSleepInterval(watchdogHelperThreadManager.HasErrorResult);
				Log.TraceTag(4539777u, (LogCategory)392, Log.Level.Verbose, "Sleeping for {0} seconds before restarting watch loop.", sleepInterval);
				_breakHandle.WaitOne(checked((int)sleepInterval * 1000), exitContext: false);
			}
			Log.TraceTag(4539778u, (LogCategory)392, Log.Level.Info, "Exiting loop because break was triggered.");
		}
	}

	private static void SetupFirstHealthyReportStopwatch()
	{
		_startToFirstHealthyStopwatch = new Stopwatch();
		_startToFirstHealthyStopwatch.Start();
		_startTime = DateTime.UtcNow;
	}

	private static void ExecuteWatchdogs(WatchdogHelperThreadManager watchdogThreadManager)
	{
		bool flag = IsWatchdogEnabled(_shouldRunSettingName);
		if (flag)
		{
			IEnumerable<ServiceInstance> localAgentInstances = ServiceInstanceFinder.GetLocalAgentInstances();
			List<ServiceInstance> list = new List<ServiceInstance>();
			foreach (ServiceInstance item in localAgentInstances)
			{
				if (_monitoredAgents.Contains(item.ServiceType))
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				Log.TraceTag(4539779u, (LogCategory)392, Log.Level.Warning, "Watchdog {0} is supposed to watch agent(s) {1}, but there is no information suggesting that any of those agent(s) are running locally", _watchdogService, string.Join(", ", _monitoredAgents.Select((OfficeServiceType ma) => ma.Name)));
			}
			watchdogThreadManager.StartWatchingMachines(list);
			while (flag && !watchdogThreadManager.IsFinishedWatchingMachines)
			{
				Log.TraceTag(4539780u, (LogCategory)392, Log.Level.Verbose, "Sleeping for {0} seconds while we wait for watching to finish...", 300u);
				watchdogThreadManager.FinishedWatchingMachinesEvent.WaitOne(300000, exitContext: false);
				flag = IsWatchdogEnabled(_shouldRunSettingName);
				if (!flag)
				{
					Log.TraceTag(4539781u, (LogCategory)392, Log.Level.Info, "Should run value (retrieved from {0} setting) has changed to FALSE. Stopping watching threads.", _shouldRunSettingName);
					watchdogThreadManager.StopWatchingMachines();
					Log.TraceTag(4539782u, (LogCategory)392, Log.Level.Verbose, "Watching threads have been told to stop, sleeping until they do...");
					watchdogThreadManager.FinishedWatchingMachinesEvent.WaitOne();
				}
			}
			Log.TraceTag(4539783u, (LogCategory)392, Log.Level.Info, "We have finished watching service instances, shouldRun = {0}, isFinished = {1}", flag, watchdogThreadManager.IsFinishedWatchingMachines);
		}
		else
		{
			Log.TraceTag(4539784u, (LogCategory)392, Log.Level.Info, "Our configuration setting ({0}) tells us not to run.", _shouldRunSettingName);
			HostEnvironment.HealthReportingAdapter.ReportWatchdogDisabledState(watchdogThreadManager.WatchdogService);
		}
	}

	private static uint GetSleepInterval(bool localErrorResult)
	{
		string text = "WatchdogSleepDelayInSeconds";
		if (!_exitedStartup)
		{
			if (!localErrorResult && HostEnvironment.HealthReportingAdapter.HealthyStateAttained)
			{
				_exitedStartup = true;
			}
			else
			{
				text = "WatchdogStartupSleepDelayInSeconds";
			}
		}
		if (!Config.TryGetValue<uint>(text, out var value))
		{
			Log.TraceTag(4539785u, (LogCategory)392, Log.Level.Warning, "Could not read sleep interval setting (\"{0}\") from configuration store, using default of {1} seconds", text, 300u);
			return 300u;
		}
		Log.TraceTag(4539786u, (LogCategory)392, Log.Level.Info, "Read sleep interval setting (\"{0}\") from configuration store, value = {1} seconds", text, value);
		return value;
	}

	public static HealthResult CheckWfeRedirect(ServiceInstance instance, Enum category)
	{
		return CheckWfeRedirect(instance, Convert.ToInt16(category), category.ToString());
	}

	public static HealthResult CheckWfeRedirect(ServiceInstance instance, short category, string categoryName)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		HealthResult healthResult = CreateNewResult(category, categoryName);
		if (instance.ServiceUri == null)
		{
			healthResult.Status = HealthStatus.Warning;
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Agent instance object did not supply ServiceUri for agent {0}", new object[1] { instance.ServiceType });
			return healthResult;
		}
		Uri uri = new Uri(instance.ServiceUri, "default.aspx");
		try
		{
			HttpWebRequest obj = (HttpWebRequest)WebRequest.Create(uri);
			obj.AllowAutoRedirect = false;
			HttpWebResponse httpWebResponse = (HttpWebResponse)obj.GetResponse();
			if (httpWebResponse.StatusCode == HttpStatusCode.Found)
			{
				string text = httpWebResponse.Headers[HttpResponseHeader.Location];
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "{0} resulted in redirect to '{1}'", new object[2]
				{
					uri.AbsolutePath,
					text ?? "(null)"
				});
				try
				{
					if (text != null)
					{
						Uri uri2 = new Uri(text);
						if (string.Equals("www.office.com", uri2.Host, StringComparison.OrdinalIgnoreCase) || !string.IsNullOrEmpty(httpWebResponse.Headers["X-OfficeDefaultPage"]))
						{
							healthResult.Status = HealthStatus.Okay;
						}
					}
				}
				catch (FormatException)
				{
				}
				return healthResult;
			}
			if (httpWebResponse.StatusCode == HttpStatusCode.Forbidden)
			{
				healthResult.Status = HealthStatus.Warning;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "{0} returned a 403, which suggests default.aspx is not part of the agent setup", new object[1] { uri.AbsolutePath });
				return healthResult;
			}
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "{0} resulted in unexpected HTTP response code {1} ({2})", new object[3]
			{
				uri.AbsolutePath,
				(int)httpWebResponse.StatusCode,
				httpWebResponse.StatusCode
			});
		}
		catch (WebException ex2)
		{
			HttpWebResponse httpWebResponse2 = ex2.Response as HttpWebResponse;
			if (httpWebResponse2 != null && httpWebResponse2.StatusCode == HttpStatusCode.Forbidden)
			{
				healthResult.Status = HealthStatus.Warning;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "{0} returned a 403, which suggests default.aspx is not part of the agent setup", new object[1] { uri.AbsolutePath });
				return healthResult;
			}
			if (httpWebResponse2 != null && httpWebResponse2.StatusCode == HttpStatusCode.NotFound && !string.IsNullOrEmpty(httpWebResponse2.Headers["X-OfficeDefaultPage"]))
			{
				healthResult.Status = HealthStatus.Okay;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "{0} returned a 404, which means that we didn't have where to redirect.", new object[1] { uri.AbsolutePath });
				return healthResult;
			}
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Exception when checking {0}: {1}", new object[2] { uri.AbsolutePath, ex2 });
		}
		catch (Exception ex3)
		{
			if (ExceptionUtils.IsFatalException(ex3))
			{
				ExceptionReporting.ReportExceptionTag(4539787u, (LogCategory)392, ex3, "Fatal exception encountered in WatchdogHelper.CheckWfeRedirect: {0} - {1}", ex3.GetType().FullName, ex3.Message);
				throw;
			}
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Exception when checking {0}: {1}", new object[2] { uri.AbsolutePath, ex3 });
		}
		return healthResult;
	}

	public static HealthResult CheckServiceToService403(ServiceInstance instance, Enum healthCategory)
	{
		return CheckServiceToService403(instance, Convert.ToInt16(healthCategory), healthCategory.ToString());
	}

	public static HealthResult CheckServiceToService403(ServiceInstance instance, short categoryId, string categoryName)
	{
		if (instance.ServiceUri == null)
		{
			return new HealthResult
			{
				Category = categoryId,
				CategoryName = categoryName,
				Message = "Could not perform health check because ServiceUri was null",
				ServiceType = instance.ServiceType,
				Status = HealthStatus.Warning
			};
		}
		return CheckServiceToService403(instance.ServiceType, instance.ServiceUri, categoryId, categoryName);
	}

	public static HealthResult CheckServiceToService403(OfficeServiceType agentType, Uri uri, Enum healthCategory)
	{
		return CheckServiceToService403(agentType, uri, Convert.ToInt16(healthCategory), healthCategory.ToString());
	}

	public static HealthResult CheckServiceToService403(OfficeServiceType agentType, Uri uri, short categoryId, string categoryName)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		HealthResult healthResult = new HealthResult
		{
			Category = categoryId,
			CategoryName = categoryName,
			Message = "No message provided",
			ServiceType = agentType,
			Status = HealthStatus.Warning
		};
		try
		{
			Log.TraceTag(4539788u, (LogCategory)392, Log.Level.Info, "Making request to {0}, expect a 403 result.", uri.AbsoluteUri);
			using (WebRequest.Create(uri).GetResponse())
			{
				healthResult.Status = HealthStatus.Error;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Request to {0} succeeded when it should have resulted in 403 (Forbidden)", new object[1] { uri.AbsoluteUri });
			}
		}
		catch (WebException ex)
		{
			using HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
			if (httpWebResponse != null)
			{
				bool flag = httpWebResponse.StatusCode == HttpStatusCode.Forbidden;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Request to {0} resulted in {1} HTTP {2} ({3})", uri.AbsoluteUri, flag ? "expected" : "unexpected", (int)httpWebResponse.StatusCode, httpWebResponse.StatusCode);
				healthResult.Status = ((!flag) ? HealthStatus.Error : HealthStatus.Okay);
			}
			else
			{
				healthResult.Status = HealthStatus.Error;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Request to {0} resulted in WebException: {1}", new object[2] { uri.AbsoluteUri, ex });
			}
		}
		return healthResult;
	}

	public static HealthResult CheckAshxHandler(ServiceInstance instance, string root, string ashxEndpointName, Enum category)
	{
		return CheckAshxHandler(CreateNewResult(Convert.ToInt16(category), category.ToString()), instance, root, ashxEndpointName);
	}

	public static HealthResult CheckAshxHandler(ServiceInstance instance, string root, string ashxEndpointName, Enum category, int port)
	{
		return CheckAshxHandler(CreateNewResult(Convert.ToInt16(category), category.ToString()), instance, root, ashxEndpointName, port);
	}

	public static HealthResult CheckAshxHandler(HealthResult resultReader, ServiceInstance instance, string root, string ashxEndpointName)
	{
		return CheckAshxHandler(resultReader, instance, root, ashxEndpointName, null);
	}

	public static HealthResult CheckAshxHandler(HealthResult resultReader, ServiceInstance instance, string root, string ashxEndpointName, int? port)
	{
		string text = ((!(instance.ServiceUri == null)) ? instance.ServiceUri.Host : instance.MachineName);
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = ((instance.ServiceUri != null) ? instance.ServiceUri.Scheme : "http");
		uriBuilder.Host = text;
		uriBuilder.Path = root + "/" + ashxEndpointName;
		uriBuilder.Query = "health=1";
		if (port.HasValue)
		{
			uriBuilder.Port = port.Value;
		}
		Uri uri = uriBuilder.Uri;
		Log.TraceTag(4539789u, (LogCategory)392, Log.Level.Verbose, "Contacting {0} from machine {1}", ashxEndpointName, text);
		HttpWebRequest httpWebRequest = WebRequest.Create(uri) as HttpWebRequest;
		try
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string fileName = Path.GetFileName(httpWebResponse.ResponseUri.AbsolutePath);
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				resultReader.Message = string.Format(CultureInfo.InvariantCulture, "Contacting the {0} web service failed with status code {1}", new object[2] { ashxEndpointName, httpWebResponse.StatusCode });
				resultReader.Status = HealthStatus.Error;
			}
			else if (fileName.Equals("error.html"))
			{
				resultReader.Message = string.Format(CultureInfo.InvariantCulture, "Contacting the {0} web service failed and redirected to error page {1}", new object[2] { ashxEndpointName, fileName });
				resultReader.Status = HealthStatus.Error;
			}
			else
			{
				resultReader.Message = string.Format(CultureInfo.InvariantCulture, "Contacting the {0} web service succeeded", new object[1] { ashxEndpointName });
				resultReader.Status = HealthStatus.Okay;
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			resultReader.Message = "Contacting the " + ashxEndpointName + " web handler failed with an exception: " + ex.Message;
			resultReader.Status = HealthStatus.Error;
		}
		Log.TraceTag(4539790u, (LogCategory)392, Log.Level.Verbose, "{0} result status {1}", ashxEndpointName, resultReader.Status.ToString());
		return resultReader;
	}

	public static HealthResult CheckCertificatePrivateKeyAccess(ServiceInstance instance, X509Certificate2 certificate, Enum healthCategory)
	{
		return CheckCertificatePrivateKeyAccess(instance, certificate, Convert.ToInt16(healthCategory), healthCategory.ToString());
	}

	public static HealthResult CheckCertificatePrivateKeyAccess(ServiceInstance instance, X509Certificate2 certificate, short category, string categoryName)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		HealthResult healthResult = new HealthResult
		{
			Category = category,
			CategoryName = categoryName,
			ServiceType = instance.ServiceType,
			Status = HealthStatus.Error,
			Message = "Message was not assigned"
		};
		if (certificate == null)
		{
			healthResult.Status = HealthStatus.Error;
			healthResult.Message = "No certificate object was provided to check";
			return healthResult;
		}
		string nameInfo = certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
		if (!certificate.HasPrivateKey)
		{
			healthResult.Status = HealthStatus.Error;
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) does not have a private key", new object[1] { nameInfo });
			return healthResult;
		}
		try
		{
			if (certificate.PrivateKey == null)
			{
				healthResult.Status = HealthStatus.Error;
				healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) PrivateKey object returned null when HasPrivateKey is true", new object[1] { nameInfo });
				return healthResult;
			}
		}
		catch (CryptographicException ex)
		{
			healthResult.Status = HealthStatus.Error;
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) has a PrivateKey which cannot be read: {1}", new object[2] { nameInfo, ex.Message });
			return healthResult;
		}
		healthResult.Status = HealthStatus.Okay;
		healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) has a PrivateKey which was successfully read", new object[1] { nameInfo });
		return healthResult;
	}

	public static HealthResult CheckCertificateExpiration(ServiceInstance instance, X509Certificate2 certificate, TimeSpan expirationWarningRange, Enum healthCategory)
	{
		return CheckCertificateExpiration(instance, certificate, expirationWarningRange, Convert.ToInt16(healthCategory), healthCategory.ToString());
	}

	public static HealthResult CheckCertificateExpiration(ServiceInstance instance, X509Certificate2 certificate, TimeSpan expirationWarningRange, short category, string categoryName)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		HealthResult healthResult = new HealthResult
		{
			Category = category,
			CategoryName = categoryName,
			ServiceType = instance.ServiceType,
			Status = HealthStatus.Error,
			Message = "Message was not assigned"
		};
		if (certificate == null)
		{
			healthResult.Status = HealthStatus.Error;
			healthResult.Message = "No certificate object was provided to check";
			return healthResult;
		}
		string nameInfo = certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = certificate.NotBefore.ToUniversalTime();
		DateTime dateTime2 = certificate.NotAfter.ToUniversalTime();
		if (dateTime > utcNow)
		{
			healthResult.Status = HealthStatus.Error;
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) is not yet valid.  Validity begins at {1}", new object[2] { nameInfo, dateTime });
			return healthResult;
		}
		if (dateTime2 < utcNow)
		{
			healthResult.Status = HealthStatus.Error;
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) has expired.  Validity ended at {1}", new object[2] { nameInfo, dateTime2 });
			return healthResult;
		}
		if (dateTime2 - expirationWarningRange < utcNow)
		{
			healthResult.Status = HealthStatus.Warning;
			healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) is nearing expiration.  Validity ends at {1}", new object[2] { nameInfo, dateTime2 });
			return healthResult;
		}
		healthResult.Status = HealthStatus.Okay;
		healthResult.Message = string.Format(CultureInfo.InvariantCulture, "Certificate ({0}) is within its validity period", new object[1] { nameInfo });
		return healthResult;
	}

	public static HealthResult WorstResult(params HealthResult[] results)
	{
		if (results == null || results.Length == 0)
		{
			return null;
		}
		return WorstResult((IEnumerable<HealthResult>)results);
	}

	public static HealthResult WorstResult(IEnumerable<HealthResult> results)
	{
		if (results == null)
		{
			return null;
		}
		HealthResult healthResult = null;
		HealthResult healthResult2 = null;
		foreach (HealthResult result in results)
		{
			if (result != null)
			{
				if (result.Status == HealthStatus.Error)
				{
					return result;
				}
				if (healthResult == null && result.Status == HealthStatus.Warning)
				{
					healthResult = result;
				}
				else if (healthResult2 == null && result.Status == HealthStatus.Okay)
				{
					healthResult2 = result;
				}
			}
		}
		return healthResult ?? healthResult2;
	}

	public static HealthResult CreateNewResult(short category)
	{
		return CreateNewResult(category, category.ToString(CultureInfo.InvariantCulture));
	}

	public static HealthResult CreateNewResult(short category, string categoryName)
	{
		if (_monitoringCallbacks == null || _monitoringCallbacks.Count == 0)
		{
			throw new InvalidOperationException("No agent is being watched, no health result can be created");
		}
		OfficeServiceType serviceToWatch = _monitoringCallbacks[0].AgentType;
		if (_monitoringCallbacks.Any((WatchdogCallbackRegistration t) => t.AgentType != serviceToWatch))
		{
			throw new InvalidOperationException("More than one agent type is being watched, must build HealthResult explicitly");
		}
		return new HealthResult
		{
			ServiceType = serviceToWatch,
			Category = category,
			CategoryName = categoryName,
			Status = HealthStatus.Error
		};
	}

	private static void ServiceStopEventHandler()
	{
		Log.TraceTag(4539791u, (LogCategory)392, Log.Level.Info, "Break has been triggered.");
		_breakHandle.Set();
	}

	public static bool IsWatchdogEnabled(string watchdogShouldRunSettingName)
	{
		if (string.IsNullOrWhiteSpace(watchdogShouldRunSettingName))
		{
			Log.TraceTag(19173568u, (LogCategory)392, Log.Level.Info, "Skipping blank should run setting (\"{0}\") with automatic value = {1}", watchdogShouldRunSettingName, true);
			return true;
		}
		bool clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback(watchdogShouldRunSettingName, defaultValue: false);
		Log.TraceTag(4539792u, (LogCategory)392, Log.Level.Info, "Read should run setting (\"{0}\") with value = {1}", watchdogShouldRunSettingName, clusterSpecificValueWithFallback);
		return clusterSpecificValueWithFallback;
	}

	public static void RemoveFromLoadBalancer(string reason)
	{
		Log.TraceTag(6293341u, (LogCategory)392, Log.Level.Error, "RemoveFromLoadBalancer called because {0}.", reason);
		LoadBalancerProbeManager.RemoveFromLoadBalancer();
	}

	internal static void ReportIfFirstHealthyWatchdog(OfficeServiceType watchdogServiceType)
	{
		if (_startToFirstHealthyStopwatch != null)
		{
			_startToFirstHealthyStopwatch.Stop();
			Log.TraceTag(16802332u, (LogCategory)392, Log.Level.Info, "First healthy report. [Watchdog:{0}] [StartTime:{1}] [TimeToFirstHealthyReportInMilliseconds:{2}]", watchdogServiceType.Name, _startTime, _startToFirstHealthyStopwatch.ElapsedMilliseconds);
			_startToFirstHealthyStopwatch = null;
		}
	}

	public static HealthResult VerifyProcessIsRunning(short category, string categoryName, OfficeServiceType serviceType, string processName, TimeSpan timeout, bool verifyPidConsistency = true)
	{
		Log.TraceTag(18217056u, (LogCategory)392, Log.Level.Info, $"WatchdogHelper checking for existence of process '{processName}' for '{timeout.TotalSeconds}' seconds");
		if (!latestProcessIds.TryGetValue(processName, out var value))
		{
			value = (latestProcessIds[processName] = -1);
		}
		Process process = Process.GetProcessesByName(processName).FirstOrDefault();
		if (process == null && value == -1)
		{
			DateTime utcNow = DateTime.UtcNow;
			while (process == null && DateTime.UtcNow - utcNow < timeout)
			{
				Thread.Sleep(TimeSpan.FromSeconds(2.0));
				Log.TraceTag(18217057u, (LogCategory)384, Log.Level.Info, "Process '{0}' has not been seen, nor is one currently running. Querying processes...", processName);
				process = Process.GetProcessesByName(processName).FirstOrDefault();
			}
		}
		string empty = string.Empty;
		HealthStatus healthStatus = HealthStatus.Okay;
		if (process == null)
		{
			empty = string.Format(CultureInfo.InvariantCulture, "Unable to find running process '{0}'", new object[1] { processName });
			healthStatus = HealthStatus.Error;
		}
		else if (value != process.Id && value != -1)
		{
			empty = string.Format(CultureInfo.InvariantCulture, "Process '{0}' PID has changed from {1} to {2}", new object[3] { processName, value, process.Id });
			value = process.Id;
			healthStatus = (verifyPidConsistency ? HealthStatus.Error : HealthStatus.Okay);
		}
		else
		{
			empty = string.Format(CultureInfo.InvariantCulture, "Process '{0}' is running with PID {1}.", new object[2] { processName, process.Id });
			value = process.Id;
			healthStatus = HealthStatus.Okay;
		}
		latestProcessIds[processName] = value;
		Log.TraceTag(18217058u, (LogCategory)384, Log.Level.Info, empty);
		return new HealthResult
		{
			ServiceType = serviceType,
			Category = category,
			CategoryName = categoryName,
			Status = healthStatus,
			Message = empty
		};
	}
}
