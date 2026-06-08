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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200200C RID: 8204
	internal static class SPBITSSession
	{
		// Token: 0x060143C1 RID: 82881 RVA: 0x007D2CEC File Offset: 0x007D0EEC
		static SPBITSSession()
		{
			Context.Global.SetHostServices(HostServices.Instance, false);
		}

		// Token: 0x060143C2 RID: 82882 RVA: 0x007D2D3A File Offset: 0x007D0F3A
		internal static bool IsDirectCobaltOperationEnabled(StreamPath streamPath)
		{
			return !(streamPath != null) || !(streamPath == StreamPath.Content) || SPFarm.CheckFlag(ServerDebugFlags.EnableAlternateStreamsDirectForContent);
		}

		// Token: 0x17006148 RID: 24904
		// (get) Token: 0x060143C3 RID: 82883 RVA: 0x007D2D61 File Offset: 0x007D0F61
		public static bool IsAddFragmentDirectEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.BitsDirectFragmentsUpload);
			}
		}

		// Token: 0x17006149 RID: 24905
		// (get) Token: 0x060143C4 RID: 82884 RVA: 0x007D2D74 File Offset: 0x007D0F74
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

		// Token: 0x060143C5 RID: 82885 RVA: 0x007D2D9C File Offset: 0x007D0F9C
		internal static bool IsDirectCobaltOperationEnabled(ScopePath scopePath)
		{
			return !(scopePath != null) || !(scopePath == ScopePath.Content) || SPFarm.CheckFlag(ServerDebugFlags.EnableAlternateStreamsDirectForContent);
		}

		// Token: 0x060143C6 RID: 82886 RVA: 0x007D2F00 File Offset: 0x007D1100
		public static IList<StreamPath> EnumerateStreams(SPFile file, SPFileLevel? levelOverride, string scope, bool retryTransientFailures = false)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			SPInstrumentationScope.SetTargetFile(file, null);
			IList<StreamPath> list;
			try
			{
				ScopePath scopePath = new ScopePath(scope);
				list = ExceptionRetry.RetryTransientExceptions<ImmutableList<StreamPath>>(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						return file.GetCobaltStorage().StreamStorage.EnumerateStreams(scopePath);
					}
					if (SPBITSSession.IsDirectCobaltOperationEnabled(null))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							SPStreamStorage spstreamStorage = SPStreamStorage.Create(disposalEscrow, file, levelOverride);
							return spstreamStorage.EnumerateStreams(scopePath);
						}
					}
					ImmutableList<StreamPath> streamPaths;
					using (DisposalEscrow disposalEscrow2 = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						EnumerateStreamsRequest enumerateStreamsRequest = requestBatch.CreateRequest<EnumerateStreamsRequest>();
						enumerateStreamsRequest.Input = new EnumerateStreamsRequest.InputType
						{
							ScopePath = scopePath
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow2, file, null, null, levelOverride);
						requestBatch.ThrowIfAnyError();
						streamPaths = enumerateStreamsRequest.Output.StreamPaths;
					}
					return streamPaths;
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
			return list;
		}

		// Token: 0x060143C7 RID: 82887 RVA: 0x007D30D8 File Offset: 0x007D12D8
		public static void RemoveStreams(SPFile file, SPFileLevel? levelOverride, string scope, bool retryTransientFailures = false)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			SPInstrumentationScope.SetTargetFile(file, null);
			try
			{
				ScopePath scopePath = new ScopePath(scope);
				ExceptionRetry.RetryTransientExceptions(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						file.GetCobaltStorage().StreamStorage.RemoveStreams(scopePath.AsEnumerable<ScopePath>());
						return;
					}
					if (SPBITSSession.IsDirectCobaltOperationEnabled(null))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							SPStreamStorage spstreamStorage = SPStreamStorage.Create(disposalEscrow, file, levelOverride);
							spstreamStorage.RemoveStreams(scopePath.AsEnumerable<ScopePath>());
							return;
						}
					}
					using (DisposalEscrow disposalEscrow2 = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						RemoveStreamsRequest removeStreamsRequest = requestBatch.CreateRequest<RemoveStreamsRequest>();
						removeStreamsRequest.Input = new RemoveStreamsRequest.InputType
						{
							StreamsToRemove = ImmutableList.Create<global::Cobalt.StreamStorage.Path>(scopePath)
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow2, file, null, null, levelOverride);
						requestBatch.ThrowIfAnyError();
					}
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
		}

		// Token: 0x060143C8 RID: 82888 RVA: 0x007D32FC File Offset: 0x007D14FC
		public static Stream GetStream(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, bool retryTransientFailures = false)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			streamPath = streamPath ?? StreamPath.Content;
			SPInstrumentationScope.SetTargetFile(file, null);
			Stream stream;
			try
			{
				stream = ExceptionRetry.RetryTransientExceptions<Stream>(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						return new StreamFromBytes(file.GetCobaltStorage().StreamStorage.GetStreamData(streamPath), default(PositiveInt), false);
					}
					if (SPBITSSession.IsDirectCobaltOperationEnabled(streamPath))
					{
						DisposalEscrow disposalEscrow = new DisposalEscrow();
						try
						{
							SPStreamStorage spstreamStorage = SPStreamStorage.Create(disposalEscrow, file, levelOverride);
							StreamFromBytes streamFromBytes = new StreamFromBytes(spstreamStorage.GetStreamData(streamPath), default(PositiveInt), false);
							disposalEscrow.Add(spstreamStorage);
							return new StreamDisposalWrapper(streamFromBytes, disposalEscrow);
						}
						catch (Exception)
						{
							if (disposalEscrow != null)
							{
								disposalEscrow.Dispose();
							}
							throw;
						}
					}
					Stream stream2;
					using (DisposalEscrow disposalEscrow2 = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						GetStreamDataRequest getStreamDataRequest = requestBatch.CreateRequest<GetStreamDataRequest>();
						getStreamDataRequest.Input = new GetStreamDataRequest.InputType
						{
							StreamPath = streamPath,
							StreamRange = global::Cobalt.Range.CreateFromMinMax(0, 18446744073709551614UL)
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow2, file, null, null, levelOverride);
						requestBatch.ThrowIfAnyError();
						stream2 = new StreamFromBytes(getStreamDataRequest.Output.Data, default(PositiveInt), false);
					}
					return stream2;
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
			return stream;
		}

		// Token: 0x060143C9 RID: 82889 RVA: 0x007D33A4 File Offset: 0x007D15A4
		public static Stream GetManifest(SPFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			SPInstrumentationScope.SetTargetFile(file, null);
			Stream stream;
			try
			{
				if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
				{
					stream = new StreamFromBytes(file.GetCobaltStorage().StreamStorage.GetStreamManifest(StreamPath.Content, UnitOfChangeAnalysis.AnalysisTypes.Rdc, null).SerializeToBinary(), default(PositiveInt), false);
				}
				else
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						GetStreamManifestRequest getStreamManifestRequest = requestBatch.CreateRequest<GetStreamManifestRequest>();
						getStreamManifestRequest.Input = new GetStreamManifestRequest.InputType
						{
							AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Rdc
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, null, null);
						requestBatch.ThrowIfAnyError();
						stream = new StreamFromBytes(getStreamManifestRequest.Output.Manifest.SerializeToBinary(), default(PositiveInt), false);
					}
				}
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
			return stream;
		}

		// Token: 0x060143CA RID: 82890 RVA: 0x007D3740 File Offset: 0x007D1940
		public static void SetStream(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Stream content, SPFileSaveBinaryParameters saveBinaryParams, bool retryTransientFailures = false, bool isDiffGram = false, StreamAccessHints streamAccessHints = null, byte[] finalDataHash = null)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			streamPath = streamPath ?? StreamPath.Content;
			SPInstrumentationScope.SetTargetFile(file, null);
			FileHash expectedFinalDataHash = ((finalDataHash != null) ? new FileHash(FileHash.HashType.AggregatedXorHash, finalDataHash) : null);
			try
			{
				ExceptionRetry.RetryTransientExceptions(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						file.GetCobaltStorage().StreamStorage.SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash, streamAccessHints);
						return;
					}
					if (SPBITSSession.IsDirectCobaltOperationEnabled(streamPath))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							SPStreamStorage spstreamStorage = SPStreamStorage.Create(disposalEscrow, file, levelOverride);
							spstreamStorage.SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash, streamAccessHints);
							return;
						}
					}
					using (DisposalEscrow disposalEscrow2 = new DisposalEscrow())
					{
						SPBITSSession.CobaltEndpointFromFileParameters cobaltEndpointFromFileParameters = new SPBITSSession.CobaltEndpointFromFileParameters(disposalEscrow2, file, levelOverride, saveBinaryParams);
						if (!SPKillSwitch.IsActivated(SPBITSSession.PackageHandlingKillSwitch, "8/18/2017", "PackageHandlingKillSwitch"))
						{
							using (CobaltStream cobaltStream = CobaltStream.Get(content, false))
							{
								bool flag;
								using (CobaltStream cobaltStream2 = cobaltStream.Fork(null))
								{
									flag = PackagingFormat.IsPackage(cobaltStream2);
								}
								if (flag)
								{
									PackagingUtils.PutStream(cobaltStream, cobaltEndpointFromFileParameters);
								}
								else
								{
									StreamStorageOnEndpoint streamStorageOnEndpoint = new StreamStorageOnEndpoint(cobaltEndpointFromFileParameters);
									StreamStorageUtils.SetStreamDataUsingFragmentSessionIfNecessary(streamStorageOnEndpoint, new Action<IEnumerable<SetStreamData>>(streamStorageOnEndpoint.SetStreamData), new SetStreamData[]
									{
										new SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash, null)
									}, (long)SPBITSSession.SpFileStoreSettings.UploadBufferBlockSize);
								}
								goto IL_0202;
							}
						}
						StreamStorageOnEndpoint streamStorageOnEndpoint2 = new StreamStorageOnEndpoint(cobaltEndpointFromFileParameters);
						StreamStorageUtils.SetStreamDataUsingFragmentSessionIfNecessary(streamStorageOnEndpoint2, new Action<IEnumerable<SetStreamData>>(streamStorageOnEndpoint2.SetStreamData), new SetStreamData[]
						{
							new SetStreamData(streamPath, Atom.CreateFromStream(content), isDiffGram, null, expectedFinalDataHash, null)
						}, (long)SPBITSSession.SpFileStoreSettings.UploadBufferBlockSize);
						IL_0202:;
					}
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
		}

		// Token: 0x060143CB RID: 82891 RVA: 0x007D3A50 File Offset: 0x007D1C50
		public static void SetStreams(SPFile file, SPFileLevel? levelOverride, IList<Tuple<StreamPath, Stream, bool, StreamAccessHints>> streamsToSet, SPFileSaveBinaryParameters saveBinaryParams, bool retryTransientFailures = false)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			SPInstrumentationScope.SetTargetFile(file, null);
			ScopePath scopePath;
			if (!streamsToSet.Select<Tuple<StreamPath, Stream, bool, StreamAccessHints>, ScopePath>((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => x.Item1.Scope).AreAllElementsTheSame<ScopePath>(out scopePath, null))
			{
				throw new ArgumentException("All stream paths must be under the same scope");
			}
			try
			{
				ExceptionRetry.RetryTransientExceptions(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						file.GetCobaltStorage().StreamStorage.SetStreamData(streamsToSet.Select<Tuple<StreamPath, Stream, bool, StreamAccessHints>, SetStreamData>((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => new SetStreamData(x.Item1, Atom.CreateFromStream(x.Item2), x.Item3, null, null, x.Item4)));
						return;
					}
					if (streamsToSet.All<Tuple<StreamPath, Stream, bool, StreamAccessHints>>((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => SPBITSSession.IsDirectCobaltOperationEnabled(x.Item1)))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							SPStreamStorage spstreamStorage = SPStreamStorage.Create(disposalEscrow, file, levelOverride);
							spstreamStorage.SetStreamData(streamsToSet.Select<Tuple<StreamPath, Stream, bool, StreamAccessHints>, SetStreamData>((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => new SetStreamData(x.Item1, Atom.CreateFromStream(x.Item2), x.Item3, null, null, x.Item4)));
							return;
						}
					}
					using (DisposalEscrow disposalEscrow2 = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						SetMultipleStreamsDataRequest setMultipleStreamsDataRequest = requestBatch.CreateRequest<SetMultipleStreamsDataRequest>();
						RequestBase<SetMultipleStreamsDataRequest.InputType, SetMultipleStreamsDataRequest.OutputType> requestBase = setMultipleStreamsDataRequest;
						SetMultipleStreamsDataRequest.InputType inputType = new SetMultipleStreamsDataRequest.InputType();
						inputType.StreamsToSet = streamsToSet.Select<Tuple<StreamPath, Stream, bool, StreamAccessHints>, SetStreamData>((Tuple<StreamPath, Stream, bool, StreamAccessHints> x) => new SetStreamData(x.Item1, Atom.CreateFromStream(x.Item2), x.Item3, null, null, x.Item4)).ToList<SetStreamData>();
						requestBase.Input = inputType;
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow2, file, null, saveBinaryParams, levelOverride);
						requestBatch.ThrowIfAnyError();
					}
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
		}

		// Token: 0x060143CC RID: 82892 RVA: 0x007D3B30 File Offset: 0x007D1D30
		public static void SetStream(SPFile file, Stream content, SPFileSaveBinaryParameters saveBinaryParams, bool retryTransientFailures = false, bool isDiffGram = false, byte[] finalDataHash = null)
		{
			SPBITSSession.SetStream(file, null, StreamPath.Content, content, saveBinaryParams, retryTransientFailures, isDiffGram, null, finalDataHash);
		}

		// Token: 0x060143CD RID: 82893 RVA: 0x007D3B5C File Offset: 0x007D1D5C
		public static Guid Create(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
		{
			SPBITSSession.UploadStatus uploadStatus = SPBITSSession.EnsureSession(file, levelOverride, streamPath, sessionId, retryTransientFailures);
			ULS.SendTraceTag(23606684U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Session created: Session: {0}, File: {1}", new object[] { sessionId, file.UniqueId });
			return uploadStatus.SessionId;
		}

		// Token: 0x060143CE RID: 82894 RVA: 0x007D3D5C File Offset: 0x007D1F5C
		public static SPBITSSession.UploadStatus EnsureSession(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
		{
			if (levelOverride != null)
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
			SPInstrumentationScope.SetTargetFile(file, null);
			SPBITSSession.UploadStatus uploadStatus;
			try
			{
				uploadStatus = ExceptionRetry.RetryTransientExceptions<SPBITSSession.UploadStatus>(delegate
				{
					if (!SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						if (!SPBITSSession.IsParallelFileUploadEnabled)
						{
							goto IL_008D;
						}
					}
					try
					{
						UpdateSessionStatus updateSessionStatus = file.GetCobaltStorage().StreamStorage.CreateStreamUpdateSession(streamPath, sessionId, null);
						return SPBITSSession.UploadStatus.Create(updateSessionStatus.SessionId, updateSessionStatus.ExpirationDateTime, updateSessionStatus.NextExpectedRanges.Select<global::Cobalt.Range, SPBITSSession.Range>(new Func<global::Cobalt.Range, SPBITSSession.Range>(SPBITSSession.Range.Create)).ToList<SPBITSSession.Range>(), updateSessionStatus.ExpectedFinalLength);
					}
					finally
					{
						if (SPBITSSession.IsParallelFileUploadEnabled)
						{
							file.WaitForPendingUpdatesToFinish();
						}
					}
					IL_008D:
					SPBITSSession.UploadStatus uploadStatus2;
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						CreateStreamUpdateSessionRequest createStreamUpdateSessionRequest = requestBatch.CreateRequest<CreateStreamUpdateSessionRequest>();
						createStreamUpdateSessionRequest.Input = new CreateStreamUpdateSessionRequest.InputType
						{
							StreamPath = streamPath,
							SessionId = sessionId
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, null, null);
						requestBatch.ThrowIfAnyError();
						uploadStatus2 = SPBITSSession.UploadStatus.Create(createStreamUpdateSessionRequest.Output.UpdateSessionStatus.SessionId, createStreamUpdateSessionRequest.Output.UpdateSessionStatus.ExpirationDateTime, createStreamUpdateSessionRequest.Output.UpdateSessionStatus.NextExpectedRanges.Select<global::Cobalt.Range, SPBITSSession.Range>(new Func<global::Cobalt.Range, SPBITSSession.Range>(SPBITSSession.Range.Create)).ToList<SPBITSSession.Range>(), createStreamUpdateSessionRequest.Output.UpdateSessionStatus.ExpectedFinalLength);
					}
					return uploadStatus2;
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
			return uploadStatus;
		}

		// Token: 0x060143CF RID: 82895 RVA: 0x007D3E38 File Offset: 0x007D2038
		public static Guid Create(SPFile file, Guid sessionId, bool retryTransientFailures = false)
		{
			return SPBITSSession.Create(file, null, StreamPath.Content, sessionId, retryTransientFailures);
		}

		// Token: 0x060143D0 RID: 82896 RVA: 0x007D3E5C File Offset: 0x007D205C
		public static SPBITSSession.UploadStatus EnsureSession(SPFile file, Guid sessionId, bool retryTransientFailures = false)
		{
			return SPBITSSession.EnsureSession(file, null, StreamPath.Content, sessionId, retryTransientFailures);
		}

		// Token: 0x060143D1 RID: 82897 RVA: 0x007D4158 File Offset: 0x007D2358
		public static long AddFragment(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, long startFile, long count, Stream content, ulong? expectedFinalLength = null, bool retryTransientFailures = false, bool isDiffGram = false)
		{
			if (levelOverride != null)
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
			SPInstrumentationScope.SetTargetFile(file, null);
			ULS.SendTraceTag(23606685U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS upload: AddFragment: Session: {0}, File: {1}, Offset: {2}, Length: {3}", new object[] { sessionId, file.UniqueId, startFile, count });
			streamPath = streamPath ?? StreamPath.Content;
			long num;
			try
			{
				num = ExceptionRetry.RetryTransientExceptions<long>(delegate
				{
					long result2;
					using (DisposalEscrow disposal = new DisposalEscrow())
					{
						long result = 0L;
						ulong startOffset = (ulong)startFile;
						Action<Atom> action;
						if (SPBITSSession.IsAddFragmentDirectEnabled)
						{
							SPStreamStorage streamStorageOperation = SPStreamStorage.Create(disposal, file, null);
							action = delegate(Atom atom)
							{
								ulong length = (ulong)atom.Length;
								global::Cobalt.Range range = global::Cobalt.Range.CreateFromFirstAndSize(startOffset, length);
								result = (long)streamStorageOperation.StreamFragmentUpdate(streamPath, sessionId, range, atom, expectedFinalLength, false, null);
								startOffset += length;
							};
						}
						else
						{
							action = delegate(Atom atom)
							{
								ulong length2 = (ulong)atom.Length;
								global::Cobalt.Range range2 = global::Cobalt.Range.CreateFromFirstAndSize(startOffset, length2);
								result = (long)SPBITSSession.UpdateStreamFragment(file, streamPath, sessionId, expectedFinalLength, range2, atom, disposal, isDiffGram);
								startOffset += length2;
							};
						}
						try
						{
							if (SPBITSSession.IsParallelFileUploadEnabled && HttpContext.Current != null && HttpContext.Current.Request.QueryString["_use_raw_stream_read"] != null)
							{
								StreamStorageUtils.RunOnStreamChunks_UsingStreamDotRead(content, count, SPBITSSession.SpFileStoreSettings.UploadBufferBlockSize, SPBITSSession.SpFileStoreSettings.UploadBufferLength, action, 65536);
							}
							else
							{
								StreamStorageUtils.RunOnStreamChunks(content, count, SPBITSSession.SpFileStoreSettings.UploadBufferBlockSize, SPBITSSession.SpFileStoreSettings.UploadBufferLength, action);
							}
						}
						finally
						{
							if (SPBITSSession.IsParallelFileUploadEnabled)
							{
								file.WaitForPendingUpdatesToFinish();
							}
						}
						result2 = result;
					}
					return result2;
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
			return num;
		}

		// Token: 0x060143D2 RID: 82898 RVA: 0x007D42BC File Offset: 0x007D24BC
		private static ulong UpdateStreamFragment(SPFile file, StreamPath streamPath, Guid sessionId, ulong? expectedFinalLength, global::Cobalt.Range range, Atom atom, DisposalEscrow disposal, bool isDiffGram = false)
		{
			RequestBatch requestBatch = new RequestBatch();
			requestBatch.UserAgent = SPBITSSession.GetUserAgent();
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
			if (SPBITSSession.IsParallelFileUploadEnabled)
			{
				ULS.SendTraceTag(34939013U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Start to update stream fragment in parallel.");
				file.GetCobaltStorage().RequestProcessor.ExecuteRequestBatch(requestBatch);
			}
			else
			{
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposal, file, null, null, null);
			}
			requestBatch.ThrowIfAnyError();
			return streamFragmentUpdateRequest.Output.StreamLengthSoFar;
		}

		// Token: 0x060143D3 RID: 82899 RVA: 0x007D4378 File Offset: 0x007D2578
		public static long AddFragment(SPFile file, Guid sessionId, long startFile, long count, Stream content, ulong? expectedFinalLength = null, bool retryTransientFailures = false, bool isDiffGram = false)
		{
			return SPBITSSession.AddFragment(file, null, StreamPath.Content, sessionId, startFile, count, content, expectedFinalLength, retryTransientFailures, isDiffGram);
		}

		// Token: 0x060143D4 RID: 82900 RVA: 0x007D44F0 File Offset: 0x007D26F0
		public static void CloseAndCommit(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, long? expectedLength, SPFileSaveBinaryParameters saveBinaryParams, byte[] finalDataHash = null, bool retryTransientFailures = false)
		{
			if (levelOverride != null)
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
			SPInstrumentationScope.SetTargetFile(file, null);
			FileHash expectedFinalDataHash = ((finalDataHash != null) ? new FileHash(FileHash.HashType.AggregatedXorHash, finalDataHash) : null);
			try
			{
				ExceptionRetry.RetryTransientExceptions(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						file.GetCobaltStorage().StreamStorage.CommitUpdateSession(streamPath, sessionId, (expectedLength != null) ? new ulong?((ulong)expectedLength.Value) : null, null, expectedFinalDataHash);
						return;
					}
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						CommitStreamUpdateRequest commitStreamUpdateRequest = requestBatch.CreateRequest<CommitStreamUpdateRequest>();
						commitStreamUpdateRequest.Input = new CommitStreamUpdateRequest.InputType
						{
							StreamPath = streamPath,
							SessionId = sessionId,
							ExpectedLength = ((expectedLength != null) ? new ulong?((ulong)expectedLength.Value) : null),
							ExpectedFinalDataHash = expectedFinalDataHash
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, saveBinaryParams, null);
						requestBatch.ThrowIfAnyError();
					}
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
		}

		// Token: 0x060143D5 RID: 82901 RVA: 0x007D45EC File Offset: 0x007D27EC
		public static void CloseAndCommit(SPFile file, Guid sessionId, long? expectedLength, SPFileSaveBinaryParameters saveBinaryParams, byte[] expectedFinalDataHash = null, bool retryTransientFailures = false)
		{
			SPBITSSession.CloseAndCommit(file, null, StreamPath.Content, sessionId, expectedLength, saveBinaryParams, expectedFinalDataHash, retryTransientFailures);
		}

		// Token: 0x060143D6 RID: 82902 RVA: 0x007D4614 File Offset: 0x007D2814
		public static void CloseAndCommit(SPFile file, SPFileLevel? levelOverride, Guid sessionId, long? expectedLength, bool retryTransientFailures = false)
		{
			SPBITSSession.CloseAndCommit(file, levelOverride, StreamPath.Content, sessionId, expectedLength, null, null, retryTransientFailures);
		}

		// Token: 0x060143D7 RID: 82903 RVA: 0x007D47A4 File Offset: 0x007D29A4
		public static void Cancel(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
		{
			if (levelOverride != null)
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
			SPInstrumentationScope.SetTargetFile(file, null);
			try
			{
				bool flag = false;
				ExceptionRetry.RetryTransientExceptions(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						file.GetCobaltStorage().StreamStorage.AbortUpdateSession(streamPath, sessionId);
						return;
					}
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						GetStreamUpdateStatusRequest getStreamUpdateStatusRequest = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
						getStreamUpdateStatusRequest.Input = new GetStreamUpdateStatusRequest.InputType
						{
							StreamPath = streamPath,
							SessionId = sessionId
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, null, null);
						requestBatch.ThrowIfAnyError();
					}
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
				try
				{
					if (file.Properties.ContainsKey("vti_bitsstubfile") && file.Length == 0L)
					{
						ULS.SendTraceTag(8757774U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Cobalt Upload: Deleting stub file on cancel operation. Session: {0} File: {1}", new object[] { sessionId, file.UniqueId });
						file.Delete(file.ETag);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8757775U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, ex.Message);
				}
				if (!flag)
				{
					ExceptionRetry.RetryTransientExceptions(delegate
					{
						using (DisposalEscrow disposalEscrow2 = new DisposalEscrow())
						{
							RequestBatch requestBatch2 = new RequestBatch();
							requestBatch2.UserAgent = SPBITSSession.GetUserAgent();
							AbortStreamUpdateRequest abortStreamUpdateRequest = requestBatch2.CreateRequest<AbortStreamUpdateRequest>();
							abortStreamUpdateRequest.Input = new AbortStreamUpdateRequest.InputType
							{
								StreamPath = streamPath,
								SessionId = sessionId
							};
							SPUtility.ExecuteCobaltRequestBatch(requestBatch2, disposalEscrow2, file, null, null, null);
							requestBatch2.ThrowIfAnyError();
						}
					}, retryTransientFailures, delegate
					{
						file.Dirty();
					});
				}
			}
			catch (ErrorException ex2)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex2);
				throw;
			}
		}

		// Token: 0x060143D8 RID: 82904 RVA: 0x007D498C File Offset: 0x007D2B8C
		public static void Cancel(SPFile file, Guid sessionId, bool retryTransientFailures = false)
		{
			SPBITSSession.Cancel(file, null, StreamPath.Content, sessionId, retryTransientFailures);
		}

		// Token: 0x060143D9 RID: 82905 RVA: 0x007D4C0C File Offset: 0x007D2E0C
		public static SPBITSSession.UploadStatus GetStatus(SPFile file, SPFileLevel? levelOverride, StreamPath streamPath, Guid sessionId, bool retryTransientFailures = false)
		{
			if (levelOverride != null)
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
			SPInstrumentationScope.SetTargetFile(file, null);
			SPBITSSession.UploadStatus uploadStatus;
			try
			{
				uploadStatus = ExceptionRetry.RetryTransientExceptions<SPBITSSession.UploadStatus>(delegate
				{
					if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
					{
						UpdateSessionStatus updateSessionStatus = file.GetCobaltStorage().StreamStorage.GetUpdateSessionStatus(streamPath, sessionId);
						SPBITSSession.UploadStatus uploadStatus2 = SPBITSSession.UploadStatus.Create(updateSessionStatus.SessionId, updateSessionStatus.ExpirationDateTime, updateSessionStatus.NextExpectedRanges.Select<global::Cobalt.Range, SPBITSSession.Range>(new Func<global::Cobalt.Range, SPBITSSession.Range>(SPBITSSession.Range.Create)).ToList<SPBITSSession.Range>(), updateSessionStatus.ExpectedFinalLength);
						ULS.SendTraceTag(23606686U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Session status: Session: {0}, File: {1}, NextRange: {2}, ExpectedLength: {3}", new object[]
						{
							sessionId,
							file.UniqueId,
							uploadStatus2.NextExpectedRanges.First<SPBITSSession.Range>(),
							uploadStatus2.ExpectedFinalLength
						});
						return uploadStatus2;
					}
					SPBITSSession.UploadStatus uploadStatus4;
					using (DisposalEscrow disposalEscrow = new DisposalEscrow())
					{
						RequestBatch requestBatch = new RequestBatch();
						requestBatch.UserAgent = SPBITSSession.GetUserAgent();
						GetStreamUpdateStatusRequest getStreamUpdateStatusRequest = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
						getStreamUpdateStatusRequest.Input = new GetStreamUpdateStatusRequest.InputType
						{
							StreamPath = streamPath,
							SessionId = sessionId
						};
						SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, null, null, null);
						requestBatch.ThrowIfAnyError();
						SPBITSSession.UploadStatus uploadStatus3 = SPBITSSession.UploadStatus.Create(getStreamUpdateStatusRequest.Output.UpdateSessionStatus.SessionId, getStreamUpdateStatusRequest.Output.UpdateSessionStatus.ExpirationDateTime, getStreamUpdateStatusRequest.Output.UpdateSessionStatus.NextExpectedRanges.Select<global::Cobalt.Range, SPBITSSession.Range>(new Func<global::Cobalt.Range, SPBITSSession.Range>(SPBITSSession.Range.Create)).ToList<SPBITSSession.Range>(), getStreamUpdateStatusRequest.Output.UpdateSessionStatus.ExpectedFinalLength);
						ULS.SendTraceTag(23606687U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BITS Session status: Session: {0}, File: {1}, NextRange: {2}, ExpectedLength: {3}", new object[]
						{
							sessionId,
							file.UniqueId,
							uploadStatus3.NextExpectedRanges.First<SPBITSSession.Range>(),
							uploadStatus3.ExpectedFinalLength
						});
						uploadStatus4 = uploadStatus3;
					}
					return uploadStatus4;
				}, retryTransientFailures, delegate
				{
					file.Dirty();
				});
			}
			catch (ErrorException ex)
			{
				SPBITSSession.RethrowWrappedCobaltErrorException(ex);
				throw;
			}
			return uploadStatus;
		}

		// Token: 0x060143DA RID: 82906 RVA: 0x007D4CE8 File Offset: 0x007D2EE8
		public static SPBITSSession.UploadStatus GetStatus(SPFile file, Guid sessionId, bool retryTransientFailures = false)
		{
			return SPBITSSession.GetStatus(file, null, StreamPath.Content, sessionId, retryTransientFailures);
		}

		// Token: 0x060143DB RID: 82907 RVA: 0x007D4D0C File Offset: 0x007D2F0C
		private static UserAgent GetUserAgent()
		{
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null && SPServiceContext.Current != null)
			{
				string title = spappRequestContext.GetAppPrincipalInfo(SPServiceContext.Current).Title;
				if (title.Equals("Media Analysis and Transformation Service", StringComparison.OrdinalIgnoreCase))
				{
					return new UserAgent(UserAgentClient.Known.MediaAnalysisAndXFormService, UserAgentPlatform.Known.Service, BuildNumber.CobaltBuildNumber);
				}
			}
			return UserAgent.NotSpecified;
		}

		// Token: 0x060143DC RID: 82908 RVA: 0x007D4D68 File Offset: 0x007D2F68
		private static void RethrowWrappedCobaltErrorException(ErrorException e)
		{
			ErrorValue errorValue = e.Error.ErrorValue;
			if (errorValue <= ErrorValue.FileTooLarge)
			{
				if (errorValue == ErrorValue.StoreBusyRetryLater || errorValue == ErrorValue.FileTooLarge)
				{
					return;
				}
			}
			else
			{
				if (errorValue == ErrorValue.FileAlreadyLockedOnServer)
				{
					throw new SPException(SPResource.GetString("SPFileExclusiveLock", new object[0]), -2147018887);
				}
				switch (errorValue)
				{
				case ErrorValue.StreamUpdateSessionAlreadyInProgress:
					throw new SPBITSSessionInProgressException();
				case ErrorValue.StreamUpdateSessionNotFound:
					throw new SPBITSSessionNotFoundException();
				case ErrorValue.StreamUpdateSessionIncomplete:
					throw new SPBITSSessionIncompleteException();
				case ErrorValue.FileHashDoesNotMatch:
					throw new SPBITSSessionHashMismatchException();
				}
			}
			ULS.SendTraceTag(4264645U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "BITS Upload: Unexpected ErrorException: {0}", new object[] { e.ToString() });
		}

		// Token: 0x1700614A RID: 24906
		// (get) Token: 0x060143DD RID: 82909 RVA: 0x007D4E1C File Offset: 0x007D301C
		internal static bool IsParallelFileUploadEnabled
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPBITSSession.ParallelUploadKillSwitch, "1/16/2018", "ParallelUploadKillSwitch"))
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

		// Token: 0x0400D3F6 RID: 54262
		public static readonly TimeSpan Timeout = TimeSpan.FromMinutes(15.0);

		// Token: 0x0400D3F7 RID: 54263
		private static readonly Guid PackageHandlingKillSwitch = new Guid("{723F5C0A-7C15-45CB-8B57-1EB568245129}");

		// Token: 0x0400D3F8 RID: 54264
		private static readonly Guid ParallelUploadKillSwitch = new Guid("86b2408b-a991-43c1-a59a-9c2437c55c12");

		// Token: 0x0200200D RID: 8205
		[ClientCallableType(ServerTypeId = "b67bb458-2b47-4e3c-8a50-f7ae33a1d7d3")]
		public class UploadStatus
		{
			// Token: 0x060143DF RID: 82911 RVA: 0x007D4EA3 File Offset: 0x007D30A3
			public static SPBITSSession.UploadStatus Create(Guid sessionId, DateTime expirationDateTime, IReadOnlyList<SPBITSSession.Range> nextExpectedRanges, ulong? expectedFinalLength)
			{
				return new SPBITSSession.UploadStatus(sessionId, expirationDateTime, nextExpectedRanges, expectedFinalLength);
			}

			// Token: 0x060143E0 RID: 82912 RVA: 0x007D4EAE File Offset: 0x007D30AE
			private UploadStatus(Guid sessionId, DateTime expirationDateTime, IReadOnlyList<SPBITSSession.Range> nextExpectedRanges, ulong? expectedFinalLength)
			{
				this.SessionId = sessionId;
				this.ExpirationDateTime = expirationDateTime;
				this.NextExpectedRanges = nextExpectedRanges;
				this.ExpectedFinalLength = expectedFinalLength;
			}

			// Token: 0x1700614B RID: 24907
			// (get) Token: 0x060143E1 RID: 82913 RVA: 0x007D4ED3 File Offset: 0x007D30D3
			// (set) Token: 0x060143E2 RID: 82914 RVA: 0x007D4EDB File Offset: 0x007D30DB
			[ClientCallable(Name = "UploadId")]
			public Guid SessionId { get; set; }

			// Token: 0x1700614C RID: 24908
			// (get) Token: 0x060143E3 RID: 82915 RVA: 0x007D4EE4 File Offset: 0x007D30E4
			// (set) Token: 0x060143E4 RID: 82916 RVA: 0x007D4EEC File Offset: 0x007D30EC
			[ClientCallable]
			public DateTime ExpirationDateTime { get; set; }

			// Token: 0x1700614D RID: 24909
			// (get) Token: 0x060143E5 RID: 82917 RVA: 0x007D4EF5 File Offset: 0x007D30F5
			// (set) Token: 0x060143E6 RID: 82918 RVA: 0x007D4EFD File Offset: 0x007D30FD
			public IReadOnlyList<SPBITSSession.Range> NextExpectedRanges { get; set; }

			// Token: 0x1700614E RID: 24910
			// (get) Token: 0x060143E7 RID: 82919 RVA: 0x007D4F06 File Offset: 0x007D3106
			[ClientCallable]
			public string ExpectedContentRange
			{
				get
				{
					return this.NextExpectedRanges.First<SPBITSSession.Range>().ToString();
				}
			}

			// Token: 0x1700614F RID: 24911
			// (get) Token: 0x060143E8 RID: 82920 RVA: 0x007D4F18 File Offset: 0x007D3118
			// (set) Token: 0x060143E9 RID: 82921 RVA: 0x007D4F20 File Offset: 0x007D3120
			public ulong? ExpectedFinalLength { get; set; }
		}

		// Token: 0x0200200E RID: 8206
		public class Range
		{
			// Token: 0x060143EA RID: 82922 RVA: 0x007D4F29 File Offset: 0x007D3129
			public static SPBITSSession.Range Create(global::Cobalt.Range cobaltRange)
			{
				return new SPBITSSession.Range(cobaltRange);
			}

			// Token: 0x060143EB RID: 82923 RVA: 0x007D4F31 File Offset: 0x007D3131
			private Range(global::Cobalt.Range cobaltRange)
			{
				this._cobaltRange = cobaltRange;
			}

			// Token: 0x060143EC RID: 82924 RVA: 0x007D4F40 File Offset: 0x007D3140
			public new string ToString()
			{
				return this._cobaltRange.ToString();
			}

			// Token: 0x17006150 RID: 24912
			// (get) Token: 0x060143ED RID: 82925 RVA: 0x007D4F53 File Offset: 0x007D3153
			public ulong Min
			{
				get
				{
					return this._cobaltRange.Min;
				}
			}

			// Token: 0x17006151 RID: 24913
			// (get) Token: 0x060143EE RID: 82926 RVA: 0x007D4F60 File Offset: 0x007D3160
			public ulong Max
			{
				get
				{
					return this._cobaltRange.Max;
				}
			}

			// Token: 0x0400D3FE RID: 54270
			private global::Cobalt.Range _cobaltRange;
		}

		// Token: 0x0200200F RID: 8207
		private class CobaltEndpointFromFileParameters : CobaltEndpoint
		{
			// Token: 0x060143EF RID: 82927 RVA: 0x007D4F6D File Offset: 0x007D316D
			public CobaltEndpointFromFileParameters(DisposalEscrow disposal, SPFile file, SPFileLevel? levelOverride, SPFileSaveBinaryParameters saveBinaryParams)
			{
				this._disposal = disposal;
				this._file = file;
				this._levelOverride = levelOverride;
				this._saveBinaryParams = saveBinaryParams;
			}

			// Token: 0x060143F0 RID: 82928 RVA: 0x007D4F92 File Offset: 0x007D3192
			public override void ExecuteRequestBatch(RequestBatch requestBatch)
			{
				SPUtility.ExecuteCobaltRequestBatch(requestBatch, this._disposal, this._file, null, this._saveBinaryParams, this._levelOverride);
			}

			// Token: 0x0400D3FF RID: 54271
			private readonly DisposalEscrow _disposal;

			// Token: 0x0400D400 RID: 54272
			private readonly SPFile _file;

			// Token: 0x0400D401 RID: 54273
			private readonly SPFileLevel? _levelOverride;

			// Token: 0x0400D402 RID: 54274
			private readonly SPFileSaveBinaryParameters _saveBinaryParams;
		}
	}
}
