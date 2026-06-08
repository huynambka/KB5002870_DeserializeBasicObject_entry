using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class Config
{
	private const string UsernamePasswordSecretSeparator = "]||[";

	private static string _complianceCleanupFolderName = "ComplianceCleanup";

	private static string _complianceSafeToKeepFolderName = "ComplianceSafeToKeep";

	private static string _complianceCleanupFolderPath;

	private static string _complianceSafeToKeepFolderPath;

	private static IConfigAdapter2 _v2Adapter;

	private static bool _triedV2Adapter;

	private static readonly HashSet<string> _restartIfChangedSettingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static string _buildVersion;

	private static string _contentVersion;

	private static IConfigAdapter2 V2Adapter
	{
		get
		{
			if (!_triedV2Adapter)
			{
				_v2Adapter = HostEnvironment.ConfigAdapter as IConfigAdapter2;
				_triedV2Adapter = true;
			}
			else if (_v2Adapter != null && _v2Adapter != HostEnvironment.ConfigAdapter)
			{
				_v2Adapter = HostEnvironment.ConfigAdapter as IConfigAdapter2;
			}
			return _v2Adapter;
		}
	}

	public static DateTime? EffectiveConfigurationTime
	{
		get
		{
			if (V2Adapter == null)
			{
				return null;
			}
			return V2Adapter.EffectiveConfigurationTime;
		}
	}

	public static string DataDirectory => HostEnvironment.ConfigAdapter.DataDirectory;

	public static string DataDirectoryCleanup
	{
		get
		{
			if (string.IsNullOrEmpty(_complianceCleanupFolderPath))
			{
				_complianceCleanupFolderPath = Path.Combine(HostEnvironment.ConfigAdapter.DataDirectory, _complianceCleanupFolderName);
			}
			return _complianceCleanupFolderPath;
		}
	}

	public static string DataDirectoryKeep
	{
		get
		{
			if (string.IsNullOrEmpty(_complianceSafeToKeepFolderPath))
			{
				_complianceSafeToKeepFolderPath = Path.Combine(HostEnvironment.ConfigAdapter.DataDirectory, _complianceSafeToKeepFolderName);
			}
			return _complianceSafeToKeepFolderPath;
		}
	}

	public static string AppDirectory => HostEnvironment.ConfigAdapter.AppDirectory;

	public static string AppDirectoryCurrent
	{
		get
		{
			string text = Path.Combine(AppDirectory, "Current");
			if (Directory.Exists(text))
			{
				return text;
			}
			return AppDirectory;
		}
	}

	public static string CacheDirectory => HostEnvironment.ConfigAdapter.CacheDirectory;

	public static string WorkingDirectory => HostEnvironment.ConfigAdapter.WorkingDirectory;

	public static string ServiceLocalDirectory => HostEnvironment.ConfigAdapter.ServiceLocalDirectory;

	public static bool SupportsSettingsUpdateNotifications => HostEnvironment.ConfigAdapter.SupportsSettingsUpdateNotifications;

	public static bool IsEmulatedEnvironment
	{
		get
		{
			if (!RuntimeSettings.Instance.IsDevFabric.TryGetCurrentValue(out var value))
			{
				return false;
			}
			return value;
		}
	}

	public static bool ShouldRunAppWorkersAtLowPriority => HostEnvironment.ConfigAdapter.ShouldRunAppWorkersAtLowPriority;

	public static string BuildVersion
	{
		get
		{
			if (string.IsNullOrEmpty(_buildVersion))
			{
				if (HostEnvironment.ConfigAdapter is IBuildVersionAdapter buildVersionAdapter)
				{
					_buildVersion = buildVersionAdapter.BuildVersion;
				}
				else
				{
					string path = Path.Combine(GetValue("FixedOfficeVersionPath", PathFinder.GetAbsolutePathForAuxilliaryFiles(Assembly.GetExecutingAssembly().Location)), "OfficeVersion.inc");
					if (File.Exists(path))
					{
						try
						{
							using StreamReader streamReader = new StreamReader(path);
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							string input;
							while ((input = streamReader.ReadLine()) != null)
							{
								Match match = Regex.Match(input, "^(.*) = (.*)$");
								if (match != Match.Empty)
								{
									dictionary[match.Groups[1].Value] = match.Groups[2].Value;
								}
							}
							if (dictionary.ContainsKey("RMJ") && dictionary.ContainsKey("RMM") && dictionary.ContainsKey("RUP") && dictionary.ContainsKey("RPR"))
							{
								_buildVersion = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", dictionary["RMJ"], dictionary["RMM"], dictionary["RUP"], dictionary["RPR"]);
							}
						}
						catch (Exception e)
						{
							if (ExceptionUtils.IsFatalException(e))
							{
								throw;
							}
						}
					}
				}
			}
			if (string.IsNullOrEmpty(_buildVersion))
			{
				_buildVersion = Version.FullBuildVersion;
			}
			return _buildVersion;
		}
	}

	public static string ContentVersion
	{
		get
		{
			if (string.IsNullOrEmpty(_contentVersion))
			{
				_contentVersion = BuildVersion.Replace(".0.", "").Replace(".", "");
			}
			return _contentVersion;
		}
	}

	public static event EventHandler<EventArgs> SettingsUpdated
	{
		add
		{
			HostEnvironment.ConfigAdapter.SettingsUpdated += value;
		}
		remove
		{
			HostEnvironment.ConfigAdapter.SettingsUpdated -= value;
		}
	}

	public static event EventHandler<SettingChangedEventArgs> OnSettingChanged
	{
		add
		{
			if (V2Adapter != null)
			{
				V2Adapter.OnSettingChanged += value;
			}
		}
		remove
		{
			if (V2Adapter != null)
			{
				V2Adapter.OnSettingChanged -= value;
			}
		}
	}

	public static string GetNativeBinaryNameWithRequiredQualification(string binary)
	{
		return HostEnvironment.ConfigAdapter.GetNativeBinaryNameWithRequiredQualification(binary);
	}

	public static bool TryGetValue<T>(string settingName, out T value)
	{
		return HostEnvironment.ConfigAdapter.TryGetValue<T>(settingName.ToUpperInvariant(), out value);
	}

	public static bool TryGetOverride<T>(string settingName, out T value)
	{
		if (V2Adapter == null)
		{
			return TryGetValue<T>(settingName, out value);
		}
		return V2Adapter.TryGetOverride<T>(settingName.ToUpperInvariant(), out value);
	}

	public static Type GetTypeOfSetting(string settingName)
	{
		if (V2Adapter != null)
		{
			return V2Adapter.GetTypeOfSetting(settingName);
		}
		return null;
	}

	public static T GetValue<T>(string settingName, T defaultValue)
	{
		if (settingName == null || !TryGetValue<T>(settingName, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	public static bool TryGetSettingWithClusterFallback(string settingName, out string settingValue)
	{
		if (TryGetValue<string>(settingName, out settingValue) && !string.IsNullOrEmpty(settingValue))
		{
			return true;
		}
		return TryGetClusterSpecificValue<string>(settingName, out settingValue);
	}

	public static bool TryGetSettingWithClusterFallback<T>(string settingName, out T settingValue)
	{
		if (TryGetValue<T>(settingName, out settingValue))
		{
			return true;
		}
		return TryGetClusterSpecificValue<T>(settingName, out settingValue);
	}

	public static T GetSettingWithClusterFallback<T>(string settingName, T defaultValue)
	{
		if (TryGetSettingWithClusterFallback(settingName, out T settingValue))
		{
			return settingValue;
		}
		return defaultValue;
	}

	public static bool TryGetClusterSpecificValue<T>(string settingName, out T value)
	{
		return HostEnvironment.ConfigAdapter.TryGetClusterSpecificValue<T>(settingName.ToUpperInvariant(), out value);
	}

	public static T GetClusterSpecificValue<T>(string settingName, T defaultValue)
	{
		if (settingName == null || !TryGetClusterSpecificValue<T>(settingName, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	public static T GetClusterSpecificValueWithFallback<T>(string settingName, T defaultValue)
	{
		if (settingName == null || (!TryGetClusterSpecificValue<T>(settingName, out var value) && !TryGetValue<T>(settingName, out value)))
		{
			return defaultValue;
		}
		return value;
	}

	public static bool TryGetClusterSpecificUsernameAndPassword(string settingName, out string username, out string password)
	{
		if (!TryGetClusterSpecificValue<string>(settingName, out var value))
		{
			username = (password = null);
			return false;
		}
		string[] array = value.Split(new string[1] { "]||[" }, 2, StringSplitOptions.None);
		if (array == null || array.Length != 2)
		{
			string traceMessage = string.Format(CultureInfo.InvariantCulture, "Setting {0} does not contain the Username/Password separator ({1})", new object[2] { settingName, "]||[" });
			Log.TraceTag(4486853u, (LogCategory)389, Log.Level.Error, traceMessage);
			username = (password = null);
			return false;
		}
		username = array[0];
		password = array[1];
		return true;
	}

	public static bool TryGetClusterSpecificSettingNames(out IEnumerable<string> settingNames)
	{
		return HostEnvironment.ConfigAdapter.TryGetClusterSpecificSettingNames(out settingNames);
	}

	public static bool CanModifyConfiguration()
	{
		return HostEnvironment.ConfigAdapter.SupportsConfigurationModification();
	}

	public static void SetValue(string settingName, object value)
	{
		if (settingName == null)
		{
			throw new ArgumentNullException("settingName");
		}
		HostEnvironment.ConfigAdapter.SetValue(settingName.ToUpperInvariant(), value);
	}

	public static bool IsProductionEnvironment()
	{
		return HostEnvironment.ConfigAdapter.IsProductionEnvironment();
	}

	public static Guid GetDeploymentId()
	{
		Guid result = default(Guid);
		if (!RuntimeSettings.Instance.OsiDeploymentId.TryGetCurrentValue(out var value))
		{
			Log.TraceTag(20744349u, (LogCategory)389, Log.Level.Error, "Unable to obtain OsiDeploymentId");
		}
		else if (!Guid.TryParse(value, out result))
		{
			Log.TraceTag(20744350u, (LogCategory)389, Log.Level.Error, string.Format(CultureInfo.InvariantCulture, "OsiDeploymentId does not appear to be a valid GUID.  '{0}'", new object[1] { value }));
		}
		return result;
	}

	public static string GetWacOutagePageLocation(HttpContext currentHttpContext)
	{
		return HttpHelper.ConvertUriToHttpsIfNeeded(GetValue("WacOutagePageLocation", string.Empty), currentHttpContext);
	}

	public static void RegisterRestartOnSettingChange(params string[] settingNames)
	{
		if (settingNames != null && settingNames.Length != 0)
		{
			RegisterRestartOnSettingChange((IEnumerable<string>)settingNames);
		}
	}

	public static void RegisterRestartOnSettingChange(IEnumerable<string> settingNames)
	{
		if (settingNames == null)
		{
			return;
		}
		List<string> list = new List<string>(settingNames);
		if (list.Count == 0)
		{
			return;
		}
		lock (_restartIfChangedSettingNames)
		{
			if (_restartIfChangedSettingNames.Count == 0)
			{
				OnSettingChanged += CancelOnSettingChange;
			}
			Log.TraceTag(4486854u, (LogCategory)389, Log.Level.Info, "Changes to ({0}) will cause the AppDomain to recycle or exit.  Requested by {1}", string.Join(", ", list), new StackTrace(1));
			_restartIfChangedSettingNames.UnionWith(list);
		}
	}

	private static void CancelOnSettingChange(object sender, SettingChangedEventArgs e)
	{
		lock (_restartIfChangedSettingNames)
		{
			if (_restartIfChangedSettingNames.Contains(e.Name))
			{
				Log.TraceTag(4486855u, (LogCategory)389, Log.Level.Warning, "Signalling that setting {0} cannot be correctly re-interpreted, AppDomain will exit", e.Name);
				e.Cancel();
			}
		}
	}
}
