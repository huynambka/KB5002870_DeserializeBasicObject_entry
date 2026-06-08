using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.IpRanges;
using Microsoft.Office.ServicesInfrastructure.Flighting;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class WacFlighting
{
	public const string DefaultFlightId = "";

	private const string DefaultFlightIdDescriptiveName = "DEFAULT";

	private const string FlightingPath = "Flighting";

	private const string AssignmentDataFolderName = "AssignmentData";

	private const string SettingDataFolderName = "SettingData";

	private static IFlightManager _flightManager;

	private static ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

	private static DeploymentEnvironment _deploymentEnvironment = (DeploymentEnvironment)0;

	private static readonly Lazy<IpAddressScrubber> _ipAddressScrubber = new Lazy<IpAddressScrubber>(() => new IpAddressScrubber());

	public static IFlightManager FlightManager
	{
		get
		{
			if (_flightManager == null)
			{
				_lock.EnterWriteLock();
				try
				{
					if (_flightManager == null)
					{
						string text = Path.Combine(Config.ServiceLocalDirectory, "Flighting", "SettingData");
						string text2 = Path.Combine(Config.ServiceLocalDirectory, "Flighting", "AssignmentData");
						if (Env == DeploymentEnvironment.Test)
						{
							_flightManager = FlightManagerFactory.CreateFlightManager(text, text2, (IFlightManagerExtensibility)(object)new WacFlightManagerExtensibilityForDefaultFlights(new WacDefaultFlightsReader(text)));
						}
						else
						{
							_flightManager = FlightManagerFactory.CreateFlightManager(text, text2, (IFlightManagerExtensibility)(object)new WacFlightManagerExtensibility(new EdgeServiceClient()));
						}
					}
				}
				finally
				{
					_lock.ExitWriteLock();
				}
			}
			return _flightManager;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			_lock.EnterWriteLock();
			try
			{
				_flightManager = value;
			}
			finally
			{
				_lock.ExitWriteLock();
			}
		}
	}

	public static bool IsFlightingEnabled => Config.GetClusterSpecificValueWithFallback("WacFlightingIsEnabled", defaultValue: false);

	public static DeploymentEnvironment Env
	{
		get
		{
			if (_deploymentEnvironment == (DeploymentEnvironment)0)
			{
				string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("WacDeploymentRing", "0");
				Dictionary<string, string> value = Config.GetValue("WacFlightingEnvironmentFromRing", new Dictionary<string, string>());
				Log.TraceTag(34914841u, (LogCategory)822, Log.Level.Info, "WacDeploymentRing:Ring:{0}", clusterSpecificValueWithFallback);
				string value2 = string.Empty;
				if (value.TryGetValue(clusterSpecificValueWithFallback, out value2))
				{
					Log.TraceTag(34959517u, (LogCategory)822, Log.Level.Info, "Environment from WacFlightingEnvironmentFromRing. Ring:{0}, Environment:{1}", clusterSpecificValueWithFallback, value2);
					foreach (DeploymentEnvironment value3 in Enum.GetValues(typeof(DeploymentEnvironment)))
					{
						if (string.Equals(value2, value3.ToString(), StringComparison.OrdinalIgnoreCase))
						{
							_deploymentEnvironment = value3;
							Log.TraceTag(34914842u, (LogCategory)822, Log.Level.Info, "WacDeploymentEnvironment from WacDeploymentRing:{0}", value3.ToString());
							break;
						}
					}
				}
				else
				{
					Log.TraceTag(34959518u, (LogCategory)822, Log.Level.Info, "Could not get Env from DeploymentEnvironment enum for Ring:{0}. Returning Environment:Test", clusterSpecificValueWithFallback);
					_deploymentEnvironment = DeploymentEnvironment.Test;
				}
			}
			return _deploymentEnvironment;
		}
	}

	public static T GetFlightedSetting<T>(string flightId, NameValueCollection queryString)
	{
		string testFlightId = ExtractTestFlightId(queryString);
		return GetFlightedSetting<T>(flightId, testFlightId);
	}

	public static T GetFlightedSetting<T>(string flightId, string testFlightId)
	{
		if (!string.IsNullOrEmpty(testFlightId))
		{
			Log.TraceTag(17150158u, (LogCategory)822, Log.Level.Info, "FlightId is {0} and TestFlightId is {1}.", flightId, testFlightId);
		}
		if (!string.IsNullOrEmpty(testFlightId) && IsValidTestFlight(testFlightId) && flightId == testFlightId)
		{
			return GetFlightedSettingForTestFlight<T>(testFlightId);
		}
		IFlight val = null;
		if (!IsFlightingEnabled)
		{
			val = FlightManager.GetFlight("", false);
		}
		else
		{
			try
			{
				val = FlightManager.GetFlight(flightId, false);
			}
			catch (CancelledFlightException)
			{
				Log.TraceTag(5023443u, (LogCategory)822, Log.Level.Verbose, "Flight {0} was cancelled, using default flight", flightId);
				val = FlightManager.GetFlight("", false);
			}
		}
		Log.TraceTag(5023444u, (LogCategory)822, Log.Level.Verbose, "Returning setting {0} from flight {1}", typeof(T).ToString(), val.FlightId);
		T setting = val.GetSetting<T>();
		Log.TraceTag(5023445u, (LogCategory)822, Log.Level.Verbose, GetSettingPropertiesString(setting));
		return setting;
	}

	public static bool IsValidTestFlight(string testFlightId)
	{
		if (!string.IsNullOrEmpty(testFlightId))
		{
			if (Env != DeploymentEnvironment.Production)
			{
				Log.TraceTag(5023446u, (LogCategory)822, Log.Level.Info, "Flight {0} is a test flight", testFlightId);
				return true;
			}
			try
			{
				if (Config.GetValue("ProductionTestFlightFromCorpIPIsEnabled", defaultValue: false) && HttpContext.Current != null && IsRequestFromMSFTAddress(new HttpRequestWrapper(HttpContext.Current.Request)))
				{
					Log.TraceTag(16836167u, (LogCategory)822, Log.Level.Info, "Flight {0} is a test flight from a CorpNet address", testFlightId);
					return true;
				}
			}
			catch (Exception ex)
			{
				Log.TraceTag(16836168u, (LogCategory)822, Log.Level.Error, "Exception thrown while validating test flight in prod environment. Exception message is {0} and call stack is {1}.", ex.Message, ex.StackTrace);
				return false;
			}
		}
		return false;
	}

	internal static bool IsRequestFromMSFTAddress(HttpRequestBase currentRequest)
	{
		if (currentRequest == null)
		{
			return false;
		}
		string text = currentRequest.Headers["X-FD-Detection-corpnet"];
		if (!string.IsNullOrEmpty(text))
		{
			Log.TraceTag(24421580u, (LogCategory)822, Log.Level.Info, "The request contains X-FD-Detection-corpnet header with value:{0}", text);
			return text.Equals("1");
		}
		IEnumerable<IPAddressRange> ipRanges = KnownIPRanges.GetIpRanges((Range)52);
		return IsRequestAddressWithinRange(currentRequest, ipRanges);
	}

	internal static bool IsRequestAddressWithinRange(HttpRequestBase currentRequest, IEnumerable<IPAddressRange> msIPRanges)
	{
		if (currentRequest == null)
		{
			return false;
		}
		string text = null;
		string text2 = currentRequest.Headers["X-FD-ClientIP"];
		if (!string.IsNullOrEmpty(text2))
		{
			Log.TraceTag(24421581u, (LogCategory)822, Log.Level.Info, "The request contains X-FD-ClientIP header");
			text = text2;
		}
		else
		{
			string text3 = currentRequest.Headers["X-Forwarded-For"];
			if (!string.IsNullOrEmpty(text3))
			{
				string[] array = text3.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null && array.Length >= 1)
				{
					text = array[0];
				}
				Log.TraceTag(16836169u, (LogCategory)822, Log.Level.Info, "The request contains X-Forwarded-For header");
			}
			else
			{
				text = currentRequest.UserHostAddress;
				Log.TraceTag(16836170u, (LogCategory)822, Log.Level.Info, "This request does not contain X-Forwarded-For header or the header value is empty");
			}
		}
		if (!IPAddress.TryParse(text, out var ipAddress))
		{
			Log.TraceTag(23078301u, (LogCategory)822, Log.Level.Warning, "Could not parse originalCustomerIP {0}", GetScrubbedIPAddress(text));
			return false;
		}
		if (msIPRanges.Any((IPAddressRange ipRange) => ipRange.IsInRange(ipAddress)))
		{
			return true;
		}
		Log.TraceTag(23078302u, (LogCategory)822, Log.Level.Info, "IpAddress could not be found in the range of IpAddresses. {0}", GetScrubbedIPAddress(text));
		return false;
	}

	internal static string ExtractTestFlightId(NameValueCollection queryString)
	{
		return queryString?["wdtf"];
	}

	public static string DetermineFlightId(string userId, string ownerId, string hostName, string ui, string applicationId, bool? isAuthenticated, string testFlightId, bool firstRelease)
	{
		Log.TraceTag(21268552u, (LogCategory)822, Log.Level.Verbose, "Flight filters: Host={0}; UI={1}; Application={2}.", hostName, ui, applicationId);
		if (IsValidTestFlight(testFlightId))
		{
			return DetermineTestFlightId(userId, ownerId, hostName, ui, applicationId, isAuthenticated, testFlightId, firstRelease);
		}
		if (!IsFlightingEnabled)
		{
			return "";
		}
		return DetermineNonTestFlightId(userId, ownerId, hostName, ui, applicationId, isAuthenticated, Config.IsProductionEnvironment(), firstRelease);
	}

	internal static string DetermineTestFlightId(string userId, string ownerId, string hostName, string ui, string applicationId, bool? isAuthenticated, string testFlightId, bool firstRelease)
	{
		if (Env != DeploymentEnvironment.Test)
		{
			return testFlightId;
		}
		ExtractTestFlightIds(testFlightId, out var testFlightsToAdd, out var testFlightsToRemove, out var testFlightsLegacyStyle);
		if (testFlightsLegacyStyle.Count > 0)
		{
			return string.Join(";", testFlightsLegacyStyle);
		}
		HashSet<string> hashSet = new HashSet<string>(DetermineNonTestFlightId(userId, ownerId, hostName, ui, applicationId, isAuthenticated, isProductionEnvironment: false, firstRelease).Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries));
		foreach (string item in testFlightsToAdd)
		{
			hashSet.Add(item);
		}
		foreach (string item2 in testFlightsToRemove)
		{
			hashSet.Remove(item2);
		}
		return string.Join(";", hashSet);
	}

	private static void ExtractTestFlightIds(string testFlightId, out List<string> testFlightsToAdd, out List<string> testFlightsToRemove, out List<string> testFlightsLegacyStyle)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		string[] array = testFlightId?.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries) ?? new string[0];
		foreach (string text in array)
		{
			if (text.StartsWith("~"))
			{
				list2.Add(NormalizeFlightId(text));
			}
			else if (text.StartsWith("-"))
			{
				list3.Add(NormalizeFlightId(text));
			}
			else
			{
				list.Add(text);
			}
		}
		testFlightsToAdd = list2;
		testFlightsToRemove = list3;
		testFlightsLegacyStyle = list;
	}

	private static string NormalizeFlightId(string flightId)
	{
		return flightId.Trim().Substring(1);
	}

	internal static string DetermineNonTestFlightId(string userId, string ownerId, string hostName, string ui, string applicationId, bool? isAuthenticated, bool isProductionEnvironment, bool firstRelease)
	{
		if (isProductionEnvironment && isAuthenticated.HasValue && !isAuthenticated.Value)
		{
			Log.TraceTag(5023447u, (LogCategory)822, Log.Level.Info, "User is unauthenticated, returning default flight");
			return "";
		}
		try
		{
			IFlight val = null;
			Dictionary<string, string> dictionary = BuildCriteriaDictionary(ui, hostName, applicationId, ownerId, firstRelease);
			using (PerfMeasurementFactory.StartNewWithThreshold((PerfMeasurementId)203, "PerfLoggingThresholdWacFlightingDetermineFlight", 100L))
			{
				val = FlightManager.GetFlight(userId, (IDictionary<string, string>)dictionary);
			}
			string text = (string.IsNullOrEmpty(val.FlightId) ? "DEFAULT" : val.FlightId);
			Log.TraceTag(5023448u, (LogCategory)822, Log.Level.Verbose, "Flight resolved to id {0}", text);
			return val.FlightId;
		}
		catch (Exception ex)
		{
			Log.TraceTag(5023449u, (LogCategory)822, Log.Level.Error, "Exception when calling GetFlight, catching in order not to fail on CheckFileInfo {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			return "";
		}
	}

	private static Dictionary<string, string> BuildCriteriaDictionary(string ui, string hostName, string applicationId, string ownerId, bool firstRelease)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ui", ui ?? string.Empty);
		dictionary.Add("host", hostName ?? string.Empty);
		dictionary.Add("env", Env.ToString());
		dictionary.Add("app", applicationId ?? string.Empty);
		if (Config.GetValue("FlightingByOwnerIdIsEnabled", defaultValue: true))
		{
			dictionary.Add("ownerId", ownerId ?? string.Empty);
		}
		dictionary.Add("firstRelease", firstRelease ? "1" : "0");
		return dictionary;
	}

	public static T GetFlightedSettingForTestFlight<T>(string testFlightId)
	{
		Log.TraceTag(5023450u, (LogCategory)822, Log.Level.Info, "Returning setting {0} from test flight {1}", typeof(T).ToString(), testFlightId);
		bool flag = string.Compare(testFlightId, "DEFAULT", StringComparison.OrdinalIgnoreCase) == 0;
		T setting = FlightManager.GetFlightForTest(flag ? "" : testFlightId).GetSetting<T>();
		Log.TraceTag(5023451u, (LogCategory)822, Log.Level.Info, GetSettingPropertiesString(setting));
		return setting;
	}

	public static string GetSettingPropertiesString(object obj)
	{
		StringBuilder stringBuilder = new StringBuilder();
		PropertyInfo[] properties = obj.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[({0}){1}={2}]; ", new object[3]
			{
				propertyInfo.PropertyType.FullName,
				propertyInfo.Name,
				propertyInfo.GetValue(obj)
			}));
		}
		return stringBuilder.ToString();
	}

	public static void LogFlightedSettingUsage<T>()
	{
		LogFlightedSettingUsage(typeof(T).ToString());
	}

	public static void LogFlightedSettingUsage(string settingType)
	{
		string traceMessage = DataMiningLoggingUtils.FormatSingleValue("The flighted setting has impacted the experience", "SettingType", settingType);
		Log.TraceTag(5566928u, (LogCategory)822, Log.Level.Info, traceMessage);
	}

	public static string GetScrubbedIPAddress(string ipAddress)
	{
		IEnumerable<ScrubbedIpAddressResult> enumerable = _ipAddressScrubber.Value.Scrub(ipAddress);
		if (enumerable != null)
		{
			return enumerable.ToShortString();
		}
		return string.Empty;
	}
}
