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

namespace Microsoft.SharePoint
{
	// Token: 0x020010DF RID: 4319
	internal class HostServices : HostServices
	{
		// Token: 0x17003489 RID: 13449
		// (get) Token: 0x0600ADC3 RID: 44483 RVA: 0x0045DCD0 File Offset: 0x0045BED0
		public static HostServices Instance
		{
			get
			{
				if (HostServices._instance == null)
				{
					lock (HostServices._syncRoot)
					{
						if (HostServices._instance == null)
						{
							HostServices._instance = new HostServices();
						}
					}
				}
				return HostServices._instance;
			}
		}

		// Token: 0x1700348A RID: 13450
		// (get) Token: 0x0600ADC4 RID: 44484 RVA: 0x0045DD30 File Offset: 0x0045BF30
		public override LogWriter LogWriter
		{
			get
			{
				return this._logWriter;
			}
		}

		// Token: 0x0600ADC5 RID: 44485 RVA: 0x0045DD38 File Offset: 0x0045BF38
		public override void WriteLoggingFailure(string message)
		{
			ULS.SendTraceTag(17363658U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, message);
		}

		// Token: 0x0600ADC6 RID: 44486 RVA: 0x0045DD4C File Offset: 0x0045BF4C
		public override void OnBeginCallContext(CallContext callContext)
		{
			RequestInstrumentationScopeManager.OnBeginCallContext(callContext);
		}

		// Token: 0x0600ADC7 RID: 44487 RVA: 0x0045DD54 File Offset: 0x0045BF54
		public override void OnEndCallContext(CallContext callContext)
		{
			RequestInstrumentationScopeManager.OnEndCallContext(callContext);
		}

		// Token: 0x0600ADC8 RID: 44488 RVA: 0x0045DDA4 File Offset: 0x0045BFA4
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

		// Token: 0x0600ADC9 RID: 44489 RVA: 0x0045DDDD File Offset: 0x0045BFDD
		public override ThreadResourceCounter CreateThreadResourceCounter()
		{
			return new ThreadResourceCounterImpl();
		}

		// Token: 0x1700348B RID: 13451
		// (get) Token: 0x0600ADCA RID: 44490 RVA: 0x0045DDE4 File Offset: 0x0045BFE4
		public override FilePath FolderForTemporaryBufferAllocations
		{
			get
			{
				FilePath folder;
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					folder = FilePath.GetFolder(requestNoAuth.GetTemporaryFileDirectory());
				}
				return folder;
			}
		}

		// Token: 0x0600ADCB RID: 44491 RVA: 0x0045DE90 File Offset: 0x0045C090
		public override FileStream CreateFileStreamForTemporaryBufferAllocation(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options)
		{
			FileStream fileStream = null;
			SecurityContext.RunAsProcess(delegate
			{
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					requestNoAuth.GetTemporaryFileDirectory();
				}
				fileStream = new FileStream(path, mode, access, share, bufferSize, options);
			});
			return fileStream;
		}

		// Token: 0x1700348C RID: 13452
		// (get) Token: 0x0600ADCC RID: 44492 RVA: 0x0045DEEE File Offset: 0x0045C0EE
		public override long MemoryBudgetInBytesForTemporaryBufferAllocations
		{
			get
			{
				return (long)HostServices.SpFileStoreSettings.MemoryBudgetForTemporaryBufferAllocations;
			}
		}

		// Token: 0x1700348D RID: 13453
		// (get) Token: 0x0600ADCD RID: 44493 RVA: 0x0045DEFB File Offset: 0x0045C0FB
		public override long AlwaysInMemoryThresholdForTemporaryBufferAllocations
		{
			get
			{
				return (long)HostServices.SpFileStoreSettings.AlwaysInMemoryThresholdForTemporaryBufferAllocations;
			}
		}

		// Token: 0x1700348E RID: 13454
		// (get) Token: 0x0600ADCE RID: 44494 RVA: 0x0045DF08 File Offset: 0x0045C108
		public override long SizeThresholdForTrackingTemporaryBufferAllocations
		{
			get
			{
				return (long)HostServices.SpFileStoreSettings.SizeThresholdForTrackingTemporaryBufferAllocations;
			}
		}

		// Token: 0x1700348F RID: 13455
		// (get) Token: 0x0600ADCF RID: 44495 RVA: 0x0045DF15 File Offset: 0x0045C115
		public override long UploadBufferBlockSize
		{
			get
			{
				return (long)HostServices.SpFileStoreSettings.UploadBufferBlockSize;
			}
		}

		// Token: 0x0600ADD0 RID: 44496 RVA: 0x0045DF24 File Offset: 0x0045C124
		public void CompleteRequestWithError(Request request, Exception e)
		{
			Error error = HostServices.MapExceptionToCobaltError(e, request);
			ULS.SendTraceTag(17363662U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Partition request failed with exception: {0} Stack: {1}", new object[] { e.Message, e.StackTrace });
			if (!request.Completed)
			{
				request.SetCompletedWithError(error);
			}
		}

		// Token: 0x0600ADD1 RID: 44497 RVA: 0x0045DF78 File Offset: 0x0045C178
		public override bool IsDebugFlagSet(int flag)
		{
			return SPFarm.CheckFlag((ServerDebugFlags)flag);
		}

		// Token: 0x0600ADD2 RID: 44498 RVA: 0x0045DF80 File Offset: 0x0045C180
		public override bool IsKillSwitchActivated(Guid id, string lastModifiedDate, string label)
		{
			return SPKillSwitch.IsActivated(id, lastModifiedDate, label);
		}

		// Token: 0x0600ADD3 RID: 44499 RVA: 0x0045DF8C File Offset: 0x0045C18C
		public override bool IsFlightActive(int id, bool useContext = true)
		{
			bool flag;
			try
			{
				if (useContext)
				{
					flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, (ExpFeatureId)id);
				}
				else
				{
					flag = VariantConfiguration.GetGlobalSnapshot().GetExpFeature<IExpFeatureToggle>((ExpFeatureId)id, new KeyValuePair<string, string>[0]).Enabled;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36779604U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to determine status of flight (ID: {0}, useContext: {1}). Exception: {3}", new object[] { id, useContext, ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x17003490 RID: 13456
		// (get) Token: 0x0600ADD4 RID: 44500 RVA: 0x0045E010 File Offset: 0x0045C210
		public override long LargestMemoryBuffer
		{
			get
			{
				return this._largestMemoryBuffer.Value;
			}
		}

		// Token: 0x0600ADD5 RID: 44501 RVA: 0x0045E020 File Offset: 0x0045C220
		internal static Log.Level UlsFromCobaltLevel(ULSTraceLevel ulsTraceLevel)
		{
			if (ulsTraceLevel <= ULSTraceLevel.High)
			{
				if (ulsTraceLevel == ULSTraceLevel.Unexpected)
				{
					return Log.Level.Critical;
				}
				if (ulsTraceLevel == ULSTraceLevel.Monitorable)
				{
					return Log.Level.Error;
				}
				if (ulsTraceLevel == ULSTraceLevel.High)
				{
					return Log.Level.Warning;
				}
			}
			else
			{
				if (ulsTraceLevel == ULSTraceLevel.Medium)
				{
					return Log.Level.Info;
				}
				if (ulsTraceLevel == ULSTraceLevel.Verbose)
				{
					return Log.Level.Verbose;
				}
				if (ulsTraceLevel == ULSTraceLevel.VerboseEx)
				{
					return Log.Level.VerboseEx;
				}
			}
			return Log.Level.Info;
		}

		// Token: 0x0600ADD6 RID: 44502 RVA: 0x0045E068 File Offset: 0x0045C268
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

		// Token: 0x0600ADD7 RID: 44503 RVA: 0x0045E0BC File Offset: 0x0045C2BC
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

		// Token: 0x17003491 RID: 13457
		// (get) Token: 0x0600ADD8 RID: 44504 RVA: 0x0045E108 File Offset: 0x0045C308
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

		// Token: 0x0600ADD9 RID: 44505 RVA: 0x0045E130 File Offset: 0x0045C330
		public override Error MapExceptionToCobaltError(Exception e)
		{
			return HostServices.MapExceptionToCobaltError(e, null);
		}

		// Token: 0x0600ADDA RID: 44506 RVA: 0x0045E13C File Offset: 0x0045C33C
		public static Error MapExceptionToCobaltError(Exception e, Request request)
		{
			if (e == null)
			{
				return new Error(ErrorValue.ClrException_NotMapped, Error.MapExceptionToMessage(null, false), 0U);
			}
			ErrorException ex = e.InnerException as ErrorException;
			if (ex != null && ex.Error != null)
			{
				return ex.Error;
			}
			SPException ex2 = e as SPException;
			COMException ex3 = e as COMException;
			uint num;
			if (ex2 != null)
			{
				num = (uint)ex2.ErrorCode;
			}
			else if (ex3 != null)
			{
				num = (uint)ex3.ErrorCode;
			}
			else
			{
				num = (uint)Marshal.GetHRForException(e);
			}
			ErrorValue errorValue = CobaltUtils.MapHResultToCobaltErrorValue(num, request);
			bool flag = false;
			if (errorValue == ErrorValue.Unknown)
			{
				errorValue = Error.MapExceptionToErrorValue(e);
				flag = true;
			}
			return new Error(errorValue, Error.MapExceptionToMessage(e, flag), 0U)
			{
				ChainedError = new HResultError(num, null)
			};
		}

		// Token: 0x0600ADDB RID: 44507 RVA: 0x0045E1F4 File Offset: 0x0045C3F4
		public override bool IsHostTooBusyForNoninteractiveWork()
		{
			if (SPAlternateUrl.ContextUri == null)
			{
				ULS.SendTraceTag(34412258U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "ContextUri is null. Skipping CPU check");
				return false;
			}
			try
			{
				using (SPSite spsite = SPControl.SPSiteFromContextNoCache())
				{
					SPRequestManagementSettings requestManagementSettings = spsite.WebApplication.RequestManagementSettings;
					return spsite.IsSiteContentDatabaseBusy(requestManagementSettings.MaxCobaltNoninteractiveDatabasePercent) || spsite.IsSiteCpuBusy(requestManagementSettings.MaxCobaltNoninteractiveHealthScore);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34412259U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Monitorable, "Error in IsHostTooBusyForNoninteractiveWork: {0}", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x040063C7 RID: 25543
		private readonly HostServices.LogWriterImpl _logWriter = new HostServices.LogWriterImpl(new HostServices.LogConfigImpl());

		// Token: 0x040063C8 RID: 25544
		private static volatile HostServices _instance;

		// Token: 0x040063C9 RID: 25545
		private static readonly object _syncRoot = new object();

		// Token: 0x040063CA RID: 25546
		private LazyEvaluatedProperty<long> _largestMemoryBuffer = new LazyEvaluatedProperty<long>(() => (long)SPCoordinatedStreamBufferFactory.FileReadChunkSize, TimeSpan.FromMinutes(5.0));

		// Token: 0x020010E0 RID: 4320
		private class LogConfigImpl : LogConfig
		{
			// Token: 0x0600ADDF RID: 44511 RVA: 0x0045E31D File Offset: 0x0045C51D
			public LogConfigImpl()
			{
				this._stopwatch = new Stopwatch();
				this._stopwatch.Start();
				this._levelCache = new bool[8];
			}

			// Token: 0x0600ADE0 RID: 44512 RVA: 0x0045E348 File Offset: 0x0045C548
			public override bool IsEnabled(ComponentId tag, Log.Level level)
			{
				if (this._stopwatch.ElapsedMilliseconds > 5000L)
				{
					this.CacheLevels();
					this._stopwatch.Restart();
				}
				if (!this._levelCacheValid)
				{
					return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, HostServices.UlsFromCobaltLevel(level));
				}
				if (level >= (Log.Level)this._levelCache.Length)
				{
					return false;
				}
				bool? flag = HostServices.LogOverrides.IsTagEnabled(tag);
				bool? flag2 = flag;
				if (flag2 == null)
				{
					return this._levelCache[(int)level];
				}
				return flag2.GetValueOrDefault();
			}

			// Token: 0x0600ADE1 RID: 44513 RVA: 0x0045E3C4 File Offset: 0x0045C5C4
			private void CacheLevels()
			{
				for (Log.Level level = Log.Level.Always; level <= Log.Level.Max; level += 1U)
				{
					this._levelCache[(int)level] = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, HostServices.UlsFromCobaltLevel(level));
				}
				this._levelCacheValid = !this._levelCache[6];
			}

			// Token: 0x040063CC RID: 25548
			private readonly bool[] _levelCache;

			// Token: 0x040063CD RID: 25549
			private bool _levelCacheValid;

			// Token: 0x040063CE RID: 25550
			private readonly Stopwatch _stopwatch;
		}

		// Token: 0x020010E1 RID: 4321
		private class LogWriterImpl : DefaultLogWriter
		{
			// Token: 0x0600ADE2 RID: 44514 RVA: 0x0045E406 File Offset: 0x0045C606
			public LogWriterImpl(LogConfig config)
				: base(config, null)
			{
			}

			// Token: 0x0600ADE3 RID: 44515 RVA: 0x0045E410 File Offset: 0x0045C610
			protected override void OnDerivedBeginScope(LogParams logParams, string originalLabel, string formattedLabel)
			{
				this.WriteToUls(logParams, formattedLabel);
			}

			// Token: 0x0600ADE4 RID: 44516 RVA: 0x0045E41A File Offset: 0x0045C61A
			protected override void OnDerivedEndScope(LogParams logParams, string endScopeDetails)
			{
				this.WriteToUls(logParams, endScopeDetails);
			}

			// Token: 0x0600ADE5 RID: 44517 RVA: 0x0045E424 File Offset: 0x0045C624
			protected override void OnDerivedWriteMessage(LogParams logParams, string message)
			{
				this.WriteToUls(logParams, message);
			}

			// Token: 0x0600ADE6 RID: 44518 RVA: 0x0045E430 File Offset: 0x0045C630
			private void WriteToUls(LogParams logParams, string message)
			{
				uint num = logParams.TagId;
				if (num == 0U)
				{
					num = 316810U;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("|");
				stringBuilder.Append(message);
				ULSTraceLevel ulstraceLevel = HostServices.UlsFromCobaltLevel(logParams.Level);
				if (ulstraceLevel > ULSTraceLevel.Medium && HostServices.LogOverrides.IsTagEnabled(logParams.Tag) == true)
				{
					ulstraceLevel = ULSTraceLevel.Medium;
				}
				ULS.SendTraceTag(num, ULSCat.msoulscat_WSS_Cobalt, ulstraceLevel, stringBuilder.ToString());
			}
		}

		// Token: 0x020010E2 RID: 4322
		private static class LogOverrides
		{
			// Token: 0x0600ADE7 RID: 44519 RVA: 0x0045E4B0 File Offset: 0x0045C6B0
			public static bool? IsTagEnabled(ComponentId tag)
			{
				bool? flag = null;
				try
				{
					bool flag2;
					bool flag3;
					HostServices.LogOverrides.GetLogTagOverrides(tag, out flag2, out flag3);
					if (flag3)
					{
						flag = new bool?(false);
					}
					else if (flag2)
					{
						flag = new bool?(true);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17363661U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Checking Cobalt Log Tag overrides threw exception '{0}', stack: {1}", new object[] { ex.Message, ex.StackTrace });
				}
				return flag;
			}

			// Token: 0x0600ADE8 RID: 44520 RVA: 0x0045E530 File Offset: 0x0045C730
			private static void GetLogTagOverrides(ComponentId tag, out bool enableTagOverride, out bool disableTagOverride)
			{
				ServerDebugFlags serverDebugFlags;
				ServerDebugFlags serverDebugFlags2;
				HostServices.LogOverrides.GetLogTagOverrideFlags(tag, out serverDebugFlags, out serverDebugFlags2);
				enableTagOverride = SPFarm.CheckFlag(serverDebugFlags);
				disableTagOverride = SPFarm.CheckFlag(serverDebugFlags2);
			}

			// Token: 0x0600ADE9 RID: 44521 RVA: 0x0045E557 File Offset: 0x0045C757
			private static void GetLogTagOverrideFlags(ComponentId tag, out ServerDebugFlags enableTagFlag, out ServerDebugFlags disableTagFlag)
			{
				checked
				{
					enableTagFlag = (ServerDebugFlags)(ComponentId.Untracked * tag + 27000U);
					disableTagFlag = (ServerDebugFlags)(ComponentId.Untracked * tag + 27000U + 1U);
				}
			}
		}
	}
}
