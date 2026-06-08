using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Cobalt;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class HostServices : Cobalt.HostServices
{
	private class LogConfigImpl : LogConfig
	{
		private readonly bool[] _levelCache;

		private bool _levelCacheValid;

		private readonly Stopwatch _stopwatch;

		public LogConfigImpl()
		{
			_stopwatch = new Stopwatch();
			_stopwatch.Start();
			_levelCache = new bool[8];
		}

		public override bool IsEnabled(ComponentId tag, Log.Level level)
		{
			if (_stopwatch.ElapsedMilliseconds > 5000)
			{
				CacheLevels();
				_stopwatch.Restart();
			}
			if (_levelCacheValid)
			{
				if ((int)level >= _levelCache.Length)
				{
					return false;
				}
				return LogOverrides.IsTagEnabled(tag) ?? _levelCache[(uint)level];
			}
			return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, UlsFromCobaltLevel(level));
		}

		private void CacheLevels()
		{
			for (Log.Level level = Log.Level.Always; level <= Log.Level.Max; level++)
			{
				_levelCache[(uint)level] = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, UlsFromCobaltLevel(level));
			}
			_levelCacheValid = !_levelCache[6];
		}
	}

	private class LogWriterImpl : DefaultLogWriter
	{
		public LogWriterImpl(LogConfig config)
			: base(config)
		{
		}

		protected override void OnDerivedBeginScope(LogParams logParams, string originalLabel, string formattedLabel)
		{
			WriteToUls(logParams, formattedLabel);
		}

		protected override void OnDerivedEndScope(LogParams logParams, string endScopeDetails)
		{
			WriteToUls(logParams, endScopeDetails);
		}

		protected override void OnDerivedWriteMessage(LogParams logParams, string message)
		{
			WriteToUls(logParams, message);
		}

		private void WriteToUls(LogParams logParams, string message)
		{
			uint num = logParams.TagId;
			if (num == 0)
			{
				num = 316810u;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("|");
			stringBuilder.Append(message);
			ULSTraceLevel uLSTraceLevel = UlsFromCobaltLevel(logParams.Level);
			if (uLSTraceLevel > ULSTraceLevel.Medium && LogOverrides.IsTagEnabled(logParams.Tag) == true)
			{
				uLSTraceLevel = ULSTraceLevel.Medium;
			}
			ULS.SendTraceTag(num, ULSCat.msoulscat_WSS_Cobalt, uLSTraceLevel, stringBuilder.ToString());
		}
	}

	private static class LogOverrides
	{
		public static bool? IsTagEnabled(ComponentId tag)
		{
			bool? result = null;
			try
			{
				GetLogTagOverrides(tag, out var enableTagOverride, out var disableTagOverride);
				if (disableTagOverride)
				{
					result = false;
					return result;
				}
				if (enableTagOverride)
				{
					result = true;
					return result;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363661u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Checking Cobalt Log Tag overrides threw exception '{0}', stack: {1}", ex.Message, ex.StackTrace);
			}
			return result;
		}

		private static void GetLogTagOverrides(ComponentId tag, out bool enableTagOverride, out bool disableTagOverride)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			GetLogTagOverrideFlags(tag, out var enableTagFlag, out var disableTagFlag);
			enableTagOverride = SPFarm.CheckFlag(enableTagFlag);
			disableTagOverride = SPFarm.CheckFlag(disableTagFlag);
		}

		private static void GetLogTagOverrideFlags(ComponentId tag, out ServerDebugFlags enableTagFlag, out ServerDebugFlags disableTagFlag)
		{
			checked
			{
				enableTagFlag = (ServerDebugFlags)(int)(2u * unchecked((uint)tag) + 27000);
				disableTagFlag = (ServerDebugFlags)(int)(2u * unchecked((uint)tag) + 27000 + 1);
			}
		}
	}

	private readonly LogWriterImpl _logWriter = new LogWriterImpl(new LogConfigImpl());

	private static volatile HostServices _instance;

	private static readonly object _syncRoot = new object();

	private LazyEvaluatedProperty<long> _largestMemoryBuffer = new LazyEvaluatedProperty<long>(() => SPCoordinatedStreamBufferFactory.FileReadChunkSize, TimeSpan.FromMinutes(5.0));

	public static HostServices Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (_syncRoot)
				{
					if (_instance == null)
					{
						_instance = new HostServices();
					}
				}
			}
			return _instance;
		}
	}

	public override LogWriter LogWriter => _logWriter;

	public override FilePath FolderForTemporaryBufferAllocations
	{
		get
		{
			using SPRequest sPRequest = SPFarm.RequestNoAuth;
			return FilePath.GetFolder(sPRequest.GetTemporaryFileDirectory());
		}
	}

	public override long MemoryBudgetInBytesForTemporaryBufferAllocations => SpFileStoreSettings.MemoryBudgetForTemporaryBufferAllocations;

	public override long AlwaysInMemoryThresholdForTemporaryBufferAllocations => SpFileStoreSettings.AlwaysInMemoryThresholdForTemporaryBufferAllocations;

	public override long SizeThresholdForTrackingTemporaryBufferAllocations => SpFileStoreSettings.SizeThresholdForTrackingTemporaryBufferAllocations;

	public override long UploadBufferBlockSize => SpFileStoreSettings.UploadBufferBlockSize;

	public override long LargestMemoryBuffer => _largestMemoryBuffer.Value;

	public static SPFileStoreSettings SpFileStoreSettings
	{
		get
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				return contentService.SPFileStoreSettings;
			}
			return new SPFileStoreSettings();
		}
	}

	public override void WriteLoggingFailure(string message)
	{
		ULS.SendTraceTag(17363658u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, message);
	}

	public override void OnBeginCallContext(CallContext callContext)
	{
		RequestInstrumentationScopeManager.OnBeginCallContext(callContext);
	}

	public override void OnEndCallContext(CallContext callContext)
	{
		RequestInstrumentationScopeManager.OnEndCallContext(callContext);
	}

	public override Task RunTask(Action action, CancellationToken cancellationToken)
	{
		SPDiagnosticsState diagnosticsState = SPDiagnosticsState.Current;
		return Task.Run(delegate
		{
			using (new SPAsyncThreadDiagnosticsContext(diagnosticsState))
			{
				action();
			}
		}, cancellationToken);
	}

	public override ThreadResourceCounter CreateThreadResourceCounter()
	{
		return new ThreadResourceCounterImpl();
	}

	public override FileStream CreateFileStreamForTemporaryBufferAllocation(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options)
	{
		FileStream fileStream = null;
		SecurityContext.RunAsProcess(delegate
		{
			using (SPRequest sPRequest = SPFarm.RequestNoAuth)
			{
				sPRequest.GetTemporaryFileDirectory();
			}
			fileStream = new FileStream(path, mode, access, share, bufferSize, options);
		});
		return fileStream;
	}

	public void CompleteRequestWithError(Request request, Exception e)
	{
		Error completedWithError = MapExceptionToCobaltError(e, request);
		ULS.SendTraceTag(17363662u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Partition request failed with exception: {0} Stack: {1}", e.Message, e.StackTrace);
		if (!request.Completed)
		{
			request.SetCompletedWithError(completedWithError);
		}
	}

	public override bool IsDebugFlagSet(int flag)
	{
		return SPFarm.CheckFlag((ServerDebugFlags)flag);
	}

	public override bool IsKillSwitchActivated(Guid id, string lastModifiedDate, string label)
	{
		return SPKillSwitch.IsActivated(id, lastModifiedDate, label);
	}

	public override bool IsFlightActive(int id, bool useContext = true)
	{
		try
		{
			if (useContext)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, (ExpFeatureId)id);
			}
			return VariantConfiguration.GetGlobalSnapshot().GetExpFeature<IExpFeatureToggle>((ExpFeatureId)id, new KeyValuePair<string, string>[0]).Enabled;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36779604u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to determine status of flight (ID: {0}, useContext: {1}). Exception: {3}", id, useContext, ex);
			return false;
		}
	}

	internal static Log.Level UlsFromCobaltLevel(ULSTraceLevel ulsTraceLevel)
	{
		return ulsTraceLevel switch
		{
			ULSTraceLevel.Unexpected => Log.Level.Critical, 
			ULSTraceLevel.Monitorable => Log.Level.Error, 
			ULSTraceLevel.High => Log.Level.Warning, 
			ULSTraceLevel.Medium => Log.Level.Info, 
			ULSTraceLevel.Verbose => Log.Level.Verbose, 
			ULSTraceLevel.VerboseEx => Log.Level.VerboseEx, 
			_ => Log.Level.Info, 
		};
	}

	internal static ULSTraceLevel UlsFromCobaltLevel(Log.Level level)
	{
		switch (level)
		{
		case Log.Level.Always:
		case Log.Level.Critical:
			return ULSTraceLevel.Unexpected;
		case Log.Level.Error:
		case Log.Level.Warning:
			return ULSTraceLevel.Monitorable;
		case Log.Level.Info:
			return ULSTraceLevel.Medium;
		case Log.Level.Verbose:
			return ULSTraceLevel.Verbose;
		case Log.Level.VerboseEx:
			return ULSTraceLevel.VerboseEx;
		case Log.Level.Max:
			return ULSTraceLevel.VerboseEx;
		default:
			return ULSTraceLevel.High;
		}
	}

	internal static TraceSeverity TraceSeverityFromCobaltLevel(Log.Level level)
	{
		switch (level)
		{
		case Log.Level.Always:
		case Log.Level.Critical:
			return TraceSeverity.Unexpected;
		case Log.Level.Error:
		case Log.Level.Warning:
			return TraceSeverity.Monitorable;
		case Log.Level.Info:
			return TraceSeverity.Medium;
		case Log.Level.Verbose:
			return TraceSeverity.Verbose;
		case Log.Level.VerboseEx:
		case Log.Level.Max:
			return TraceSeverity.VerboseEx;
		default:
			return TraceSeverity.High;
		}
	}

	public override Error MapExceptionToCobaltError(Exception e)
	{
		return MapExceptionToCobaltError(e, null);
	}

	public static Error MapExceptionToCobaltError(Exception e, Request request)
	{
		if (e == null)
		{
			return new Error(ErrorValue.ClrException_NotMapped, Error.MapExceptionToMessage(null, includeCallstack: false));
		}
		if (e.InnerException is ErrorException ex && ex.Error != null)
		{
			return ex.Error;
		}
		SPException ex2 = e as SPException;
		COMException ex3 = e as COMException;
		uint num = (uint)(ex2?.ErrorCode ?? ex3?.ErrorCode ?? Marshal.GetHRForException(e));
		ErrorValue errorValue = CobaltUtils.MapHResultToCobaltErrorValue(num, request);
		bool includeCallstack = false;
		if (errorValue == ErrorValue.Unknown)
		{
			errorValue = Error.MapExceptionToErrorValue(e);
			includeCallstack = true;
		}
		Error error = new Error(errorValue, Error.MapExceptionToMessage(e, includeCallstack));
		error.ChainedError = new HResultError(num, null);
		return error;
	}

	public override bool IsHostTooBusyForNoninteractiveWork()
	{
		if (SPAlternateUrl.ContextUri == null)
		{
			ULS.SendTraceTag(34412258u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "ContextUri is null. Skipping CPU check");
			return false;
		}
		try
		{
			using SPSite sPSite = SPControl.SPSiteFromContextNoCache();
			SPRequestManagementSettings requestManagementSettings = sPSite.WebApplication.RequestManagementSettings;
			return sPSite.IsSiteContentDatabaseBusy(requestManagementSettings.MaxCobaltNoninteractiveDatabasePercent) || sPSite.IsSiteCpuBusy(requestManagementSettings.MaxCobaltNoninteractiveHealthScore);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34412259u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Monitorable, "Error in IsHostTooBusyForNoninteractiveWork: {0}", ex.ToString());
		}
		return false;
	}
}
