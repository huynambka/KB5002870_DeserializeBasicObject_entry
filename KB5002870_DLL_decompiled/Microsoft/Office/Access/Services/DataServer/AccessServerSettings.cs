using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.DataServer;

internal class AccessServerSettings
{
	internal const int MaxHealthScore = 10000;

	internal const int ServerOrderlyShutdownInSeconds = 600;

	internal const int ServerOrderlyShutdownStartAutosaveInSeconds = 200;

	internal const int ServerOrderlyShutdownPollingFrequency = 5000;

	internal const int MemoryManagerCleanupIntervalInMilliseconds = 5000;

	internal const int ThreadPoolCleanupTaskIntervalInSeconds = 5;

	internal const int BytesInMegabytes = 1048576;

	internal const int NoMaxUnusedObjectAge = -1;

	internal const int InfiniteMaxRequestDuration = -1;

	internal const int RequestManagerCleanupIntervalInMilliseconds = 5000;

	internal const int OrphanRequestsCheckIntervalInSeconds = 300;

	internal const int InfiniteSessionTimeout = -1;

	internal const int AutoSaveFrequencyInSeconds = 120;

	internal const int MaxActiveAutoSavingThreadsPerMachine = 10;

	internal const int SessionTimeoutCleanupIntervalInMilliseconds = 5000;

	internal const int SessionAutoSaveIntervalInMilliseconds = 5000;

	internal const int DepartOngoingRequestsIntervalInMilliseconds = 1000;

	internal const int OngoingRequestInfoTimeoutInSeconds = 60;

	internal const int OngoingRequestsInfoCleanupIntervalInMilliseconds = 20000;

	internal const int NoMaxSessionsPerUser = -1;

	internal const int DeadlockTimeoutInMillisec = 540000;

	internal const int ImplicitCollaborationUserDepartureTimeoutInSeconds = 300;

	internal const int SyncCloseWorkbookTimeoutInSeconds = 300;

	internal const int PollingFrequencyForSingleUserInSeconds = 20;

	internal const int MaxBrowserPollingFrequencyInSeconds = 2;

	internal const int MaxConcurrentAddNewCollaborationUser = 3;

	internal const int PermissionVerificationIntervalInSeconds = 180;

	internal const int ShortTermLockRefreshIntervalInSeconds = 900;

	internal const int ShortTermLockRefreshFailureIntervalInSeconds = 60;

	internal const int MaxPermissionVerificationNoResponseInSeconds = 7200;

	internal const int BackgroundThreadFailuresRetries = 5000;

	internal const int WaitBetweenBackgroundThreadFailuresRetries = 20000;

	private static bool s_initialized;

	private static string s_tempPathLocation;

	private static string s_applicationName;

	internal static string ApplicationName
	{
		get
		{
			return s_applicationName;
		}
		set
		{
			if (!ApplicationHost.SessionHostInstance.ApplicationExists(value))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "The Application '{0}' does not exist in the farm.", new object[1] { value });
				throw ExceptionHelper.NewArgumentException(message, "ApplicationName");
			}
			s_applicationName = value;
		}
	}

	internal static IExcelServerHost Host => ApplicationHost.SessionHost;

	internal static IExcelServerSettingsContainer EcsSettings => ApplicationHost.SessionHost.Settings;

	internal static string EcsTempPathLocation => s_tempPathLocation;

	internal static bool TerminateProcessOnAccessViolation => ApplicationHost.SessionHost.Settings.TerminateProcessOnAccessViolation;

	internal static IExcelServerSettingsContainer AdsEcsSettings => ApplicationHost.SessionHost.Settings;

	internal static int MemoryCacheThreshold => AdsEcsSettings.MemoryCacheThreshold;

	internal static void EcsInitializeStartUpSettings()
	{
		if (!s_initialized)
		{
			s_tempPathLocation = ApplicationHost.SessionHost.CacheDirectory;
			if (string.IsNullOrEmpty(s_tempPathLocation))
			{
				s_tempPathLocation = Path.Combine(Path.GetTempPath(), "Access Server\\FileCache");
			}
			string applicationName = ApplicationName;
			Regex regex = new Regex("[&%#:?\\<>/.*\"|]");
			applicationName = regex.Replace(applicationName, "_");
			applicationName += ApplicationName.GetHashCode().ToString(CultureInfo.InvariantCulture);
			s_tempPathLocation = Path.Combine(s_tempPathLocation, applicationName);
			s_initialized = true;
		}
	}
}
