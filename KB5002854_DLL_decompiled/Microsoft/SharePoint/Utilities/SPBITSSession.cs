using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Web;
using Cobalt;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.StreamStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal static class SPBITSSession
{
	[ClientCallableType(ServerTypeId = "b67bb458-2b47-4e3c-8a50-f7ae33a1d7d3")]
	public class UploadStatus
	{
		[ClientCallable(Name = "UploadId")]
		public Guid SessionId { get; set; }

		[ClientCallable]
		public DateTime ExpirationDateTime { get; set; }

		public IReadOnlyList<Range> NextExpectedRanges { get; set; }

		[ClientCallable]
		public string ExpectedContentRange => NextExpectedRanges.First().ToString();

		public ulong? ExpectedFinalLength { get; set; }

		public static UploadStatus Create(Guid sessionId, DateTime expirationDateTime, IReadOnlyList<Range> nextExpectedRanges, ulong? expectedFinalLength)
		{
			return new UploadStatus(sessionId, expirationDateTime, nextExpectedRanges, expectedFinalLength);
		}

		private UploadStatus(Guid sessionId, DateTime expirationDateTime, IReadOnlyList<Range> nextExpectedRanges, ulong? expectedFinalLength)
		{
			SessionId = sessionId;
			ExpirationDateTime = expirationDateTime;
			NextExpectedRanges = nextExpectedRanges;
			ExpectedFinalLength = expectedFinalLength;
		}
	}

	public class Range
	{
		private Cobalt.Range _cobaltRange;

		public ulong Min => _cobaltRange.Min;

		public ulong Max => _cobaltRange.Max;

		public static Range Create(Cobalt.Range cobaltRange)
		{
			return new Range(cobaltRange);
		}

		private Range(Cobalt.Range cobaltRange)
		{
			_cobaltRange = cobaltRange;
		}

		public new string ToString()
		{
			return _cobaltRange.ToString();
		}
	}

	private class CobaltEndpointFromFileParameters : CobaltEndpoint
	{
		private readonly DisposalEscrow _disposal;

		private readonly SPFile _file;

		private readonly SPFileLevel? _levelOverride;

		private readonly SPFileSaveBinaryParameters _saveBinaryParams;

		public CobaltEndpointFromFileParameters(DisposalEscrow disposal, SPFile file, SPFileLevel? levelOverride, SPFileSaveBinaryParameters saveBinaryParams)
		{
			_disposal = disposal;
			_file = file;
			_levelOverride = levelOverride;
			_saveBinaryParams = saveBinaryParams;
		}

		public override void ExecuteRequestBatch(RequestBatch requestBatch)
		{
			SPUtility.ExecuteCobaltRequestBatch(requestBatch, _disposal, _file, null, _saveBinaryParams, _levelOverride);
		}
	}

	public static readonly TimeSpan Timeout;

	private static readonly Guid PackageHandlingKillSwitch;

	private static readonly Guid ParallelUploadKillSwitch;

	public static bool IsAddFragmentDirectEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BitsDirectFragmentsUpload);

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

	internal static bool IsParallelFileUploadEnabled
	{
		get
		{
			if (SPKillSwitch.IsActivated(ParallelUploadKillSwitch, "1/16/2018", "ParallelUploadKillSwitch"))
			{
				return false;
			}
			if (HttpContext.Current != null && HttpContext.Current.Request.QueryString["_force_parallel_upload"] != null)
			{
				return HttpContext.Current.Request.QueryString["_force_parallel_upload"] == "1";
			}
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			return globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ParallelFileUpload, new KeyValuePair<string, string>[0]).Enabled;
		}
	}

	static SPBITSSession()
	{
		Timeout = TimeSpan.FromMinutes(15.0);
		PackageHandlingKillSwitch = new Guid("{723F5C0A-7C15-45CB-8B57-1EB568245129}");
		ParallelUploadKillSwitch = new Guid("86b2408b-a991-43c1-a59a-9c2437c55c12");
		Context.Global.SetHostServices(HostServices.Instance);
	}

	internal static bool IsDirectCobaltOperationEnabled(StreamPath streamPath)
	{
		if (streamPath != null && streamPath == StreamPath.Content && !SPFarm.CheckFlag((ServerDebugFlags)25075))
		{
			return false;
		}
		return true;
	}

	internal static bool IsDirectCobaltOperationEnabled(ScopePath scopePath)
	{
		if (scopePath != null && scopePath == ScopePath.Content && !SPFarm.CheckFlag((ServerDebugFlags)25075))
		{
			return false;
		}
		return true;
	}

	public static IList<StreamPath> EnumerateStreams(SPFile file, SPFileLevel? levelOverride, string scope, bool retryTransientFailures = false)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			ScopePath scopePath = new ScopePath(scope);
			return (IList<StreamPath>)ExceptionRetry.RetryTransientExceptions((Func<ImmutableList<StreamPath>>)delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					return file.GetCobaltStorage().StreamStorage.EnumerateStreams(scopePath);
				}
				if (IsDirectCobaltOperationEnabled((StreamPath)null))
				{
					using (DisposalEscrow disposal = new DisposalEscrow())
					{
						SPStreamStorage sPStreamStorage = SPStreamStorage.Create(disposal, file, levelOverride);
						return sPStreamStorage.EnumerateStreams(scopePath);
					}
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				EnumerateStreamsRequest enumerateStreamsRequest = requestBatch.CreateRequest<EnumerateStreamsRequest>();
				enumerateStreamsRequest.Input = new EnumerateStreamsRequest.InputType
				{
					ScopePath = scopePath
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, null, levelOverride);
				requestBatch.ThrowIfAnyError();
				return enumerateStreamsRequest.Output.StreamPaths;
			}, retryTransientFailures, (Action)delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static void RemoveStreams(SPFile file, SPFileLevel? levelOverride, string scope, bool retryTransientFailures = false)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			ScopePath scopePath = new ScopePath(scope);
			ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					file.GetCobaltStorage().StreamStorage.RemoveStreams(scopePath.AsEnumerable());
					return;
				}
				if (IsDirectCobaltOperationEnabled((StreamPath)null))
				{
					using (DisposalEscrow disposal = new DisposalEscrow())
					{
						SPStreamStorage sPStreamStorage = SPStreamStorage.Create(disposal, file, levelOverride);
						sPStreamStorage.RemoveStreams(scopePath.AsEnumerable());
						return;
					}
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				RemoveStreamsRequest removeStreamsRequest = requestBatch.CreateRequest<RemoveStreamsRequest>();
				removeStreamsRequest.Input = new RemoveStreamsRequest.InputType
				{
					StreamsToRemove = ImmutableList.Create<Cobalt.StreamStorage.Path>((Cobalt.StreamStorage.Path)scopePath)
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, null, levelOverride);
				requestBatch.ThrowIfAnyError();
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static Stream GetStream(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, bool retryTransientFailures = false)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		streamPath = streamPath ?? StreamPath.Content;
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			return ExceptionRetry.RetryTransientExceptions((Func<Stream>)delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					return new StreamFromBytes(file.GetCobaltStorage().StreamStorage.GetStreamData(streamPath));
				}
				if (IsDirectCobaltOperationEnabled(streamPath))
				{
					DisposalEscrow disposalEscrow = new DisposalEscrow();
					try
					{
						SPStreamStorage sPStreamStorage = SPStreamStorage.Create(disposalEscrow, file, levelOverride);
						StreamFromBytes stream = new StreamFromBytes(sPStreamStorage.GetStreamData(streamPath));
						disposalEscrow.Add(sPStreamStorage);
						return new StreamDisposalWrapper(stream, disposalEscrow);
					}
					catch (Exception)
					{
						disposalEscrow?.Dispose();
						throw;
					}
				}
				using DisposalEscrow disposalEscrow2 = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				GetStreamDataRequest getStreamDataRequest = requestBatch.CreateRequest<GetStreamDataRequest>();
				getStreamDataRequest.Input = new GetStreamDataRequest.InputType
				{
					StreamPath = streamPath,
					StreamRange = Cobalt.Range.CreateFromMinMax(0, 18446744073709551614uL)
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow2, file, null, null, levelOverride);
				requestBatch.ThrowIfAnyError();
				return new StreamFromBytes(getStreamDataRequest.Output.Data);
			}, retryTransientFailures, (Action)delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static Stream GetManifest(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)35016))
			{
				return new StreamFromBytes(file.GetCobaltStorage().StreamStorage.GetStreamManifest(StreamPath.Content, UnitOfChangeAnalysis.AnalysisTypes.Rdc, null).SerializeToBinary());
			}
			using DisposalEscrow disposalEscrow = new DisposalEscrow();
			RequestBatch requestBatch = new RequestBatch();
			requestBatch.UserAgent = GetUserAgent();
			GetStreamManifestRequest getStreamManifestRequest = requestBatch.CreateRequest<GetStreamManifestRequest>();
			getStreamManifestRequest.Input = new GetStreamManifestRequest.InputType
			{
				AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Rdc
			};
			SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file);
			requestBatch.ThrowIfAnyError();
			return new StreamFromBytes(getStreamManifestRequest.Output.Manifest.SerializeToBinary());
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static void SetStream(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Stream content, SPFileSaveBinaryParameters saveBinaryParams, bool retryTransientFailures = false, bool isDiffGram = false, StreamAccessHints streamAccessHints = null, byte[] finalDataHash = null)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		streamPath = streamPath ?? StreamPath.Content;
		SPInstrumentationScope.SetTargetFile(file);
		FileHash expectedFinalDataHash = ((finalDataHash != null) ? new FileHash(FileHash.HashType.AggregatedXorHash, finalDataHash) : null);
		try
		{
			ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					file.GetCobaltStorage().StreamStorage.SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash, streamAccessHints);
					return;
				}
				if (IsDirectCobaltOperationEnabled(streamPath))
				{
					using (DisposalEscrow disposal = new DisposalEscrow())
					{
						SPStreamStorage streamStorage = SPStreamStorage.Create(disposal, file, levelOverride);
						streamStorage.SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash, streamAccessHints);
						return;
					}
				}
				using DisposalEscrow disposal2 = new DisposalEscrow();
				CobaltEndpointFromFileParameters endpoint = new CobaltEndpointFromFileParameters(disposal2, file, levelOverride, saveBinaryParams);
				if (!SPKillSwitch.IsActivated(PackageHandlingKillSwitch, "8/18/2017", "PackageHandlingKillSwitch"))
				{
					using (Cobalt.Base.IO.CobaltStream cobaltStream = Cobalt.Base.IO.CobaltStream.Get(content))
					{
						bool flag;
						using (Cobalt.Base.IO.CobaltStream cobaltStream2 = cobaltStream.Fork())
						{
							flag = PackagingFormat.IsPackage(cobaltStream2);
						}
						if (flag)
						{
							PackagingUtils.PutStream(cobaltStream, endpoint);
						}
						else
						{
							StreamStorageOnEndpoint streamStorageOnEndpoint = new StreamStorageOnEndpoint(endpoint);
							StreamStorageUtils.SetStreamDataUsingFragmentSessionIfNecessary(streamStorageOnEndpoint, streamStorageOnEndpoint.SetStreamData, new SetStreamData[1]
							{
								new SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash)
							}, SpFileStoreSettings.UploadBufferBlockSize);
						}
						return;
					}
				}
				StreamStorageOnEndpoint streamStorageOnEndpoint2 = new StreamStorageOnEndpoint(endpoint);
				StreamStorageUtils.SetStreamDataUsingFragmentSessionIfNecessary(streamStorageOnEndpoint2, streamStorageOnEndpoint2.SetStreamData, new SetStreamData[1]
				{
					new SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash)
				}, SpFileStoreSettings.UploadBufferBlockSize);
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static void SetStreams(SPFile file, SPFileLevel? levelOverride, IList<Tuple<StreamPath, Stream, bool, StreamAccessHints>> streamsToSet, SPFileSaveBinaryParameters saveBinaryParams, bool retryTransientFailures = false)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		SPInstrumentationScope.SetTargetFile(file);
		if (!streamsToSet.Select((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => x.Item1.Scope).AreAllElementsTheSame(out var _))
		{
			throw new ArgumentException("All stream paths must be under the same scope");
		}
		try
		{
			ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					file.GetCobaltStorage().StreamStorage.SetStreamData(streamsToSet.Select((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => new SetStreamData(x.Item1, Atom.CreateFromStream(x.Item2), x.Item3, null, null, x.Item4)));
					return;
				}
				if (streamsToSet.All((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => IsDirectCobaltOperationEnabled(x.Item1)))
				{
					using (DisposalEscrow disposal = new DisposalEscrow())
					{
						SPStreamStorage sPStreamStorage = SPStreamStorage.Create(disposal, file, levelOverride);
						sPStreamStorage.SetStreamData(streamsToSet.Select((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => new SetStreamData(x.Item1, Atom.CreateFromStream(x.Item2), x.Item3, null, null, x.Item4)));
						return;
					}
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				SetMultipleStreamsDataRequest setMultipleStreamsDataRequest = requestBatch.CreateRequest<SetMultipleStreamsDataRequest>();
				setMultipleStreamsDataRequest.Input = new SetMultipleStreamsDataRequest.InputType
				{
					StreamsToSet = streamsToSet.Select((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => new SetStreamData(x.Item1, Atom.CreateFromStream(x.Item2), x.Item3, null, null, x.Item4)).ToList()
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, saveBinaryParams, levelOverride);
				requestBatch.ThrowIfAnyError();
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static void SetStream(SPFile file, Stream content, SPFileSaveBinaryParameters saveBinaryParams, bool retryTransientFailures = false, bool isDiffGram = false, byte[] finalDataHash = null)
	{
		SetStream(file, null, StreamPath.Content, content, saveBinaryParams, retryTransientFailures, isDiffGram, null, finalDataHash);
	}

	public static Guid Create(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
	{
		UploadStatus uploadStatus = EnsureSession(file, levelOverride, streamPath, sessionId, retryTransientFailures);
		ULS.SendTraceTag(23606684u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Session created: Session: {0}, File: {1}", sessionId, file.UniqueId);
		return uploadStatus.SessionId;
	}

	public static UploadStatus EnsureSession(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
	{
		if (levelOverride.HasValue)
		{
			throw new NotImplementedException("levelOverride is NYI");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (sessionId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("sessionId");
		}
		streamPath = streamPath ?? StreamPath.Content;
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			return ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016) || IsParallelFileUploadEnabled)
				{
					try
					{
						UpdateSessionStatus updateSessionStatus = file.GetCobaltStorage().StreamStorage.CreateStreamUpdateSession(streamPath, sessionId);
						return UploadStatus.Create(updateSessionStatus.SessionId, updateSessionStatus.ExpirationDateTime, ((IEnumerable<Cobalt.Range>)updateSessionStatus.NextExpectedRanges).Select(Range.Create).ToList(), updateSessionStatus.ExpectedFinalLength);
					}
					finally
					{
						if (IsParallelFileUploadEnabled)
						{
							file.WaitForPendingUpdatesToFinish();
						}
					}
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				CreateStreamUpdateSessionRequest createStreamUpdateSessionRequest = requestBatch.CreateRequest<CreateStreamUpdateSessionRequest>();
				createStreamUpdateSessionRequest.Input = new CreateStreamUpdateSessionRequest.InputType
				{
					StreamPath = streamPath,
					SessionId = sessionId
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file);
				requestBatch.ThrowIfAnyError();
				return UploadStatus.Create(createStreamUpdateSessionRequest.Output.UpdateSessionStatus.SessionId, createStreamUpdateSessionRequest.Output.UpdateSessionStatus.ExpirationDateTime, ((IEnumerable<Cobalt.Range>)createStreamUpdateSessionRequest.Output.UpdateSessionStatus.NextExpectedRanges).Select(Range.Create).ToList(), createStreamUpdateSessionRequest.Output.UpdateSessionStatus.ExpectedFinalLength);
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static Guid Create(SPFile file, Guid sessionId, bool retryTransientFailures = false)
	{
		return Create(file, null, StreamPath.Content, sessionId, retryTransientFailures);
	}

	public static UploadStatus EnsureSession(SPFile file, Guid sessionId, bool retryTransientFailures = false)
	{
		return EnsureSession(file, null, StreamPath.Content, sessionId, retryTransientFailures);
	}

	public static long AddFragment(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, long startFile, long count, Stream content, ulong? expectedFinalLength = null, bool retryTransientFailures = false, bool isDiffGram = false)
	{
		if (levelOverride.HasValue)
		{
			throw new NotImplementedException("levelOverride is NYI");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (sessionId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("sessionId");
		}
		SPInstrumentationScope.SetTargetFile(file);
		ULS.SendTraceTag(23606685u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS upload: AddFragment: Session: {0}, File: {1}, Offset: {2}, Length: {3}", sessionId, file.UniqueId, startFile, count);
		streamPath = streamPath ?? StreamPath.Content;
		try
		{
			return ExceptionRetry.RetryTransientExceptions(delegate
			{
				DisposalEscrow disposal = new DisposalEscrow();
				try
				{
					long result = 0L;
					ulong startOffset = (ulong)startFile;
					Action<Atom> action;
					if (IsAddFragmentDirectEnabled)
					{
						SPStreamStorage streamStorageOperation = SPStreamStorage.Create(disposal, file, null);
						action = delegate(Atom atom)
						{
							ulong length = (ulong)atom.Length;
							Cobalt.Range streamRange = Cobalt.Range.CreateFromFirstAndSize(startOffset, length);
							result = (long)streamStorageOperation.StreamFragmentUpdate(streamPath, sessionId, streamRange, atom, expectedFinalLength);
							startOffset += length;
						};
					}
					else
					{
						action = delegate(Atom atom)
						{
							ulong length = (ulong)atom.Length;
							Cobalt.Range range = Cobalt.Range.CreateFromFirstAndSize(startOffset, length);
							result = (long)UpdateStreamFragment(file, streamPath, sessionId, expectedFinalLength, range, atom, disposal, isDiffGram);
							startOffset += length;
						};
					}
					try
					{
						if (IsParallelFileUploadEnabled && HttpContext.Current != null && HttpContext.Current.Request.QueryString["_use_raw_stream_read"] != null)
						{
							StreamStorageUtils.RunOnStreamChunks_UsingStreamDotRead(content, count, SpFileStoreSettings.UploadBufferBlockSize, SpFileStoreSettings.UploadBufferLength, action);
						}
						else
						{
							StreamStorageUtils.RunOnStreamChunks(content, count, SpFileStoreSettings.UploadBufferBlockSize, SpFileStoreSettings.UploadBufferLength, action);
						}
					}
					finally
					{
						if (IsParallelFileUploadEnabled)
						{
							file.WaitForPendingUpdatesToFinish();
						}
					}
					return result;
				}
				finally
				{
					if (disposal != null)
					{
						((IDisposable)disposal).Dispose();
					}
				}
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	private static ulong UpdateStreamFragment(SPFile file, StreamPath streamPath, Guid sessionId, ulong? expectedFinalLength, Cobalt.Range range, Atom atom, DisposalEscrow disposal, bool isDiffGram = false)
	{
		RequestBatch requestBatch = new RequestBatch();
		requestBatch.UserAgent = GetUserAgent();
		StreamFragmentUpdateRequest streamFragmentUpdateRequest = requestBatch.CreateRequest<StreamFragmentUpdateRequest>();
		streamFragmentUpdateRequest.Input = new StreamFragmentUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			StreamRange = range,
			Data = atom,
			ExpectedFinalLength = expectedFinalLength,
			IsDiffGram = isDiffGram
		};
		if (IsParallelFileUploadEnabled)
		{
			ULS.SendTraceTag(34939013u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Start to update stream fragment in parallel.");
			file.GetCobaltStorage().RequestProcessor.ExecuteRequestBatch(requestBatch);
		}
		else
		{
			SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposal, file);
		}
		requestBatch.ThrowIfAnyError();
		return streamFragmentUpdateRequest.Output.StreamLengthSoFar;
	}

	public static long AddFragment(SPFile file, Guid sessionId, long startFile, long count, Stream content, ulong? expectedFinalLength = null, bool retryTransientFailures = false, bool isDiffGram = false)
	{
		return AddFragment(file, null, StreamPath.Content, sessionId, startFile, count, content, expectedFinalLength, retryTransientFailures, isDiffGram);
	}

	public static void CloseAndCommit(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, long? expectedLength, SPFileSaveBinaryParameters saveBinaryParams, byte[] finalDataHash = null, bool retryTransientFailures = false)
	{
		if (levelOverride.HasValue)
		{
			throw new NotImplementedException("levelOverride is NYI");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (sessionId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("sessionId");
		}
		streamPath = streamPath ?? StreamPath.Content;
		SPInstrumentationScope.SetTargetFile(file);
		FileHash expectedFinalDataHash = ((finalDataHash != null) ? new FileHash(FileHash.HashType.AggregatedXorHash, finalDataHash) : null);
		try
		{
			ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					file.GetCobaltStorage().StreamStorage.CommitUpdateSession(streamPath, sessionId, expectedLength.HasValue ? new ulong?((ulong)expectedLength.Value) : ((ulong?)null), null, expectedFinalDataHash);
					return;
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				CommitStreamUpdateRequest commitStreamUpdateRequest = requestBatch.CreateRequest<CommitStreamUpdateRequest>();
				commitStreamUpdateRequest.Input = new CommitStreamUpdateRequest.InputType
				{
					StreamPath = streamPath,
					SessionId = sessionId,
					ExpectedLength = (expectedLength.HasValue ? new ulong?((ulong)expectedLength.Value) : ((ulong?)null)),
					ExpectedFinalDataHash = expectedFinalDataHash
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, saveBinaryParams);
				requestBatch.ThrowIfAnyError();
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static void CloseAndCommit(SPFile file, Guid sessionId, long? expectedLength, SPFileSaveBinaryParameters saveBinaryParams, byte[] expectedFinalDataHash = null, bool retryTransientFailures = false)
	{
		CloseAndCommit(file, null, StreamPath.Content, sessionId, expectedLength, saveBinaryParams, expectedFinalDataHash, retryTransientFailures);
	}

	public static void CloseAndCommit(SPFile file, SPFileLevel? levelOverride, Guid sessionId, long? expectedLength, bool retryTransientFailures = false)
	{
		CloseAndCommit(file, levelOverride, StreamPath.Content, sessionId, expectedLength, null, null, retryTransientFailures);
	}

	public static void Cancel(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
	{
		if (levelOverride.HasValue)
		{
			throw new NotImplementedException("levelOverride is NYI");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (sessionId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("sessionId");
		}
		streamPath = streamPath ?? StreamPath.Content;
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			bool flag = false;
			ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					file.GetCobaltStorage().StreamStorage.AbortUpdateSession(streamPath, sessionId);
					return;
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				GetStreamUpdateStatusRequest getStreamUpdateStatusRequest = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
				getStreamUpdateStatusRequest.Input = new GetStreamUpdateStatusRequest.InputType
				{
					StreamPath = streamPath,
					SessionId = sessionId
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file);
				requestBatch.ThrowIfAnyError();
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
			try
			{
				if (file.Properties.ContainsKey("vti_bitsstubfile") && file.Length == 0)
				{
					ULS.SendTraceTag(8757774u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Cobalt Upload: Deleting stub file on cancel operation. Session: {0} File: {1}", sessionId, file.UniqueId);
					file.Delete(file.ETag);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8757775u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, ex.Message);
			}
			if (flag)
			{
				return;
			}
			ExceptionRetry.RetryTransientExceptions(delegate
			{
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				AbortStreamUpdateRequest abortStreamUpdateRequest = requestBatch.CreateRequest<AbortStreamUpdateRequest>();
				abortStreamUpdateRequest.Input = new AbortStreamUpdateRequest.InputType
				{
					StreamPath = streamPath,
					SessionId = sessionId
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file);
				requestBatch.ThrowIfAnyError();
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static void Cancel(SPFile file, Guid sessionId, bool retryTransientFailures = false)
	{
		Cancel(file, null, StreamPath.Content, sessionId, retryTransientFailures);
	}

	public static UploadStatus GetStatus(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
	{
		if (levelOverride.HasValue)
		{
			throw new NotImplementedException("levelOverride is NYI");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (sessionId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("sessionId");
		}
		streamPath = streamPath ?? StreamPath.Content;
		SPInstrumentationScope.SetTargetFile(file);
		try
		{
			return ExceptionRetry.RetryTransientExceptions(delegate
			{
				if (SPFarm.CheckFlag((ServerDebugFlags)35016))
				{
					UpdateSessionStatus updateSessionStatus = file.GetCobaltStorage().StreamStorage.GetUpdateSessionStatus(streamPath, sessionId);
					UploadStatus uploadStatus = UploadStatus.Create(updateSessionStatus.SessionId, updateSessionStatus.ExpirationDateTime, ((IEnumerable<Cobalt.Range>)updateSessionStatus.NextExpectedRanges).Select(Range.Create).ToList(), updateSessionStatus.ExpectedFinalLength);
					ULS.SendTraceTag(23606686u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Session status: Session: {0}, File: {1}, NextRange: {2}, ExpectedLength: {3}", sessionId, file.UniqueId, uploadStatus.NextExpectedRanges.First(), uploadStatus.ExpectedFinalLength);
					return uploadStatus;
				}
				using DisposalEscrow disposalEscrow = new DisposalEscrow();
				RequestBatch requestBatch = new RequestBatch
				{
					UserAgent = GetUserAgent()
				};
				GetStreamUpdateStatusRequest getStreamUpdateStatusRequest = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
				getStreamUpdateStatusRequest.Input = new GetStreamUpdateStatusRequest.InputType
				{
					StreamPath = streamPath,
					SessionId = sessionId
				};
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file);
				requestBatch.ThrowIfAnyError();
				UploadStatus uploadStatus2 = UploadStatus.Create(getStreamUpdateStatusRequest.Output.UpdateSessionStatus.SessionId, getStreamUpdateStatusRequest.Output.UpdateSessionStatus.ExpirationDateTime, ((IEnumerable<Cobalt.Range>)getStreamUpdateStatusRequest.Output.UpdateSessionStatus.NextExpectedRanges).Select(Range.Create).ToList(), getStreamUpdateStatusRequest.Output.UpdateSessionStatus.ExpectedFinalLength);
				ULS.SendTraceTag(23606687u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Session status: Session: {0}, File: {1}, NextRange: {2}, ExpectedLength: {3}", sessionId, file.UniqueId, uploadStatus2.NextExpectedRanges.First(), uploadStatus2.ExpectedFinalLength);
				return uploadStatus2;
			}, retryTransientFailures, delegate
			{
				file.Dirty();
			});
		}
		catch (ErrorException e)
		{
			RethrowWrappedCobaltErrorException(e);
			throw;
		}
	}

	public static UploadStatus GetStatus(SPFile file, Guid sessionId, bool retryTransientFailures = false)
	{
		return GetStatus(file, null, StreamPath.Content, sessionId, retryTransientFailures);
	}

	private static UserAgent GetUserAgent()
	{
		SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
		if (sPAppRequestContext != null && SPServiceContext.Current != null)
		{
			string title = sPAppRequestContext.GetAppPrincipalInfo(SPServiceContext.Current).Title;
			if (title.Equals("Media Analysis and Transformation Service", StringComparison.OrdinalIgnoreCase))
			{
				return new UserAgent(UserAgentClient.Known.MediaAnalysisAndXFormService, UserAgentPlatform.Known.Service, BuildNumber.CobaltBuildNumber);
			}
		}
		return UserAgent.NotSpecified;
	}

	private static void RethrowWrappedCobaltErrorException(ErrorException e)
	{
		switch (e.Error.ErrorValue)
		{
		case ErrorValue.StreamUpdateSessionAlreadyInProgress:
			throw new SPBITSSessionInProgressException();
		case ErrorValue.StreamUpdateSessionNotFound:
			throw new SPBITSSessionNotFoundException();
		case ErrorValue.StreamUpdateSessionIncomplete:
			throw new SPBITSSessionIncompleteException();
		case ErrorValue.FileAlreadyLockedOnServer:
			throw new SPException(SPResource.GetString("SPFileExclusiveLock"), -2147018887);
		case ErrorValue.StoreBusyRetryLater:
		case ErrorValue.FileTooLarge:
			return;
		case ErrorValue.FileHashDoesNotMatch:
			throw new SPBITSSessionHashMismatchException();
		}
		ULS.SendTraceTag(4264645u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "BITS Upload: Unexpected ErrorException: {0}", e.ToString());
	}
}
