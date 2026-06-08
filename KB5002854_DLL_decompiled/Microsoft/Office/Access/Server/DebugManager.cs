using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Microsoft.Office.Access.Server;

internal static class DebugManager
{
	[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true)]
	internal enum Location
	{
		[Description("This happens when the application constructor runs.")]
		ExcelServerAppConstructor,
		[Description("This happens right before the first call to the Interop layer.")]
		ExcelServerAppBeforeInterop,
		[Description("This happens when the app Close method runs.")]
		ExcelServerAppClose,
		[Description("This happens when the app Close method runs.")]
		ExcelServerAppCloseBeforeBiblsShutdown,
		[Description("This happens when the app Close method runs.")]
		ExcelServerAppCloseDone,
		[Description("This happens before the data culture cache is created.")]
		ExcelServerBeforeCacheDataCulture,
		[Description("This happens before the UI culture cache is created.")]
		ExcelServerBeforeCacheUICulture,
		[Description("When the static ctor on the API class gets instantiated")]
		ApiStaticCtor,
		[Description("When the static ctor on the Proxy class gets called")]
		ProxyStaticCtor
	}

	[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true)]
	internal enum BehaviorChange
	{
		[Description("This will make sure that the Ewr will always be shown - even when the wait-screen is on.")]
		AlwaysShowInnerEwr,
		[Description("Makes queries take longer by sleeping in their thread")]
		SleepOnQuery,
		[Description("Makes UIM dump its contents when adding and removing items.")]
		DumpUimOnAddRemove,
		[Description("Sleeps for 10 seconds after loading from the trusted location.")]
		SleepAfterLoadFromTrustedLocation,
		[Description("Tells ECS to tell BIBLS to track memory leaks.\nThis would only take affect if set before Ecs is started.")]
		TrackMemoryLeaks,
		[Description("Tells ECS to tell BIBLS to track how often the code checks for request abort state.\nThis would only take affect if set before Ecs is started.")]
		TrackAbortChecks,
		[Description("Sleeps for 10 seconds when openWorkbook is executed.")]
		SleepOnOpenWorkbook,
		[Description("Simulates that user has ViewItem right to documents (ODC, Workbooks)")]
		SimulateViewItem,
		[Description("Do not shutdown the server on unhandled exception")]
		DoNotShutdownServer,
		[Description("For the CredentialsProvider to fail to acquire credentials")]
		FailToAcquireCredentials,
		[Description("For testing slicer scenarios, this will populate the workbook properties with Param1-Param255 instead of using any published parameters.")]
		UseDummyWorkbookParameters,
		[Description("For testing cancellation - this will sleep for 10 seconds whenever there's a PreProcess request happening in the system.")]
		SleepOnPreprocess,
		[Description("For testing encoding issues, this will insert some problematic characters into a string when it's retrieved from the resource file. This will help in finding encoding issues.")]
		InsertProblematicCharsInStrings,
		[Description("For testing timing issues. Will occur just after a Request object is associated with the user request.")]
		SleepAfterRequestExists,
		[Description("For testing timing issues. Will occur just before postprocessing starts on a request.")]
		SleepOnPostProcess,
		[Description("Stays on the \"Operation in Progress\" page and does not switch to the grid. Useful for testing resizing issues.")]
		StayOnProgressPage,
		[Description("Each time there's a new operation added to the *pending* list, we will dump the whole thing to the trace")]
		DumpPendingOperationQueueOnAdd,
		[Description("Always cause operations to run asynchronously.")]
		AlwaysRunOperationsAsync,
		[Description("Forces the access model to TrustedSubsystem.")]
		ForceTssAccessModel,
		[Description("Adds a sleep in the Background Task Manager Short-Task thread, causing it to become unhealthy.")]
		SleepInShortTaskThread,
		[Description("Shows the user name (if available) in the beginning of each trace line.")]
		ShowUserOnTrace,
		[Description("Shows callstack originating the trace on each trace line.")]
		ShowCallstackOnTrace,
		[Description("Forces loading xlsrvol.dll which is the office live xlsrv module.")]
		ForceLoadOfficeLiveModule,
		[Description("Always causes considerate queued items to get defered.")]
		AlwaysDeferConsiderateItems,
		[Description("Fail randomly (with HTTP errors) when AJAX methods are called; for testing Alert and error handling.")]
		IntroduceRandomWfeAjaxHttpFailures,
		[Description("Fail randomly (with appropriate ExcelServerMessageId for the called WebMethod) when AJAX methods are called; for testing Alert and error handling.")]
		IntroduceRandomWfeAjaxFailures,
		[Description("Fail randomly on 5% of WFE Ajax WebMethod calls (equal chance of HTTP or ExcelServerMessageId when both enabled).")]
		IntroduceRandomWfeAjaxFailuresRateLow,
		[Description("Fail randomly on 20% of WFE Ajax WebMethod calls (equal chance of HTTP or ExcelServerMessageId when both enabled).")]
		IntroduceRandomWfeAjaxFailuresRateMedium,
		[Description("Fail randomly on 50% of WFE Ajax WebMethod calls (equal chance of HTTP or ExcelServerMessageId when both enabled).")]
		IntroduceRandomWfeAjaxFailuresRateHigh,
		[Description("Sets the CommandResult.WorkbookReady flag to false while this is checked, allowing testing of the EWA delayed-bootstrap process.")]
		SimulateWorkbookNotReady,
		[Description("Forces the ECS to throw a FileCorrupt error when the workbook is done loading.")]
		ForceCorruptWorkbook,
		[Description("Does not commit the saves to disk.")]
		DoNotCommitSave,
		[Description("Causes ECS to block all operation execution until the option is disabled. Note that this block happens just before an operation starts actually executing.")]
		BlockAllOperations,
		[Description("Causes ECS to run the lock analysis every time it enters a lock.")]
		AnalyzeLocksOnEveryLock,
		[Description("Show brand string usage by adding asterisks to brand string start/end.")]
		MarkBrandStrings,
		[Description("Deny file requests (works only on DevBox)")]
		DenyFileRequests,
		[Description("Causes ECS to return the SavingWorkbookFailed message on every CommandResult, making the EWA think AutoSave is offline.")]
		ForceSavingWorkbookFailed,
		[Description("Causes ECS to return the RefreshLockFailed message on every CommandResult, making the EWA think the session failed to refresh its lock on the workbook.")]
		ForceRefreshLockFailed,
		[Description("Forces the ECS to never use the OLAP user roles optimization.")]
		NeverUseOLAPUserRoles,
		[Description("Causes ECS to return the SavingWorkbookAlmostTooLarge message on every CommandResult, making the EWA think the workbook is almost too large to be AutoSaved.")]
		ForceSavingWorkbookAlmostTooLarge,
		[Description("Causes ECS to return the SavingWorkbookTooLarge message on every CommandResult, making the EWA think the workbook is too large to be AutoSaved.")]
		ForceSavingWorkbookTooLarge,
		[Description("Forces all AutoSaves to always fail.")]
		ForceAutoSaveFailure,
		[Description("Prevent any ECS background task from running.")]
		DisableBackgroundTasks,
		[Description("Forces CloseWorkbook to return only when the session is done releasing the lock over the workbook file.")]
		ForceSyncCloseWorkbook,
		[Description("Forces an AccessViolationException to be thrown on Recalc.")]
		ForceAccessViolationOnRecalc,
		[Description("Disables ADS health checking by the WFE->ADS Load Balancer.")]
		DisableAdsHealthChecks
	}

	internal sealed class SimulatedSlicerCollection : List<SimulatedSlicer>
	{
		internal SimulatedSlicerCollection()
		{
		}

		internal void Load(XmlElement topElement)
		{
		}

		internal void Save(XmlElement topElement)
		{
		}
	}

	internal sealed class SimulatedSlicer
	{
		internal bool Active
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal string BoundParameter
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		internal bool IsSingleValue
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		internal List<SimulatedSlicerValue> Values
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal SimulatedSlicer()
		{
		}

		internal SimulatedSlicer(string boundParameter, string value)
		{
		}

		internal SimulatedSlicer(string boundParameter, List<SimulatedSlicerValue> values)
		{
		}

		internal bool Load(XmlElement el)
		{
			return true;
		}

		internal void Save(XmlElement collectionElement)
		{
		}
	}

	internal sealed class SimulatedSlicerValue
	{
		internal bool Selected
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal string Value
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		internal SimulatedSlicerValue(string value)
			: this(value, selected: true)
		{
		}

		internal SimulatedSlicerValue(string value, bool selected)
		{
		}
	}

	internal sealed class OverriddenCultureInformation
	{
		internal bool IsDataCultureOverridden => false;

		internal bool IsUICultureOverridden => false;

		internal CultureInfo OverriddenDataCulture => null;

		internal CultureInfo OverriddenUICulture => null;

		internal OverriddenCultureInformation()
		{
		}

		internal OverriddenCultureInformation(bool isUICultureOverridden, CultureInfo overriddenUICulture, bool isDataCultureOverridden, CultureInfo overriddenDataCulture)
		{
		}

		internal void Clear()
		{
		}

		internal bool Load(XmlElement topElement)
		{
			return true;
		}

		internal void Save(XmlElement parentElement)
		{
		}
	}

	internal sealed class SecureStoreData
	{
		internal string UserName => null;

		internal string Password => null;

		internal SecureStoreData()
		{
			Clear();
		}

		internal SecureStoreData(string userName, string password)
		{
		}

		internal void Clear()
		{
		}

		internal bool Load(XmlElement topElement)
		{
			return true;
		}

		internal void Save(XmlElement parentElement)
		{
		}
	}

	internal static readonly string TopLevelElement = "EcsDebugSettings";

	internal static readonly string MessageIdCollectionElement = "MessageIds";

	internal static readonly string MessageIdElement = "MessageId";

	internal static readonly string LocationCollectionElement = "Locations";

	internal static readonly string LocationElement = "Location";

	internal static readonly string BehaviorChangeCollectionElement = "BehaviorChanges";

	internal static readonly string BehaviorChangeElement = "BehaviorChange";

	internal static readonly string IdAttribute = "Id";

	internal static readonly string DMMutexName = "ECSDebugManagerActiveMutex";

	internal static readonly string EcsDebugSettingsFile = "EcsDebugSettings.xml";

	internal static OverriddenCultureInformation OverriddenCultures => null;

	internal static SecureStoreData SecureStore => null;

	internal static string SettingsFileName => Path.Combine(Environment.SystemDirectory, EcsDebugSettingsFile);

	internal static SimulatedSlicerCollection Slicers => null;

	[Conditional("DEBUG")]
	internal static void AssertOnMessageId(AccessServerMessageId id)
	{
	}

	[Conditional("DEBUG")]
	internal static void AssertOnLocation(Location id)
	{
	}

	[Conditional("DEBUG")]
	internal static void AddToXml<T>(XmlDocument doc, T item)
	{
	}

	internal static bool IsBehaviorOverridden(BehaviorChange id)
	{
		return false;
	}
}
