using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class CopyStreamToStreamStorage : CopyStorage<Stream>
{
	public StreamPath DestStreamPath { get; private set; }

	public ulong BlockSize { get; set; }

	public bool UseSingleRequestIfUnderBlockSize { get; set; }

	public bool UseDeltaCopy { get; set; }

	public bool ValidateFinalHash { get; set; }

	public static void Copy(Stream source, CobaltEndpoint dest, Progress progress = null)
	{
		CopyStreamToStreamStorage copyStreamToStreamStorage = new CopyStreamToStreamStorage(source, dest);
		copyStreamToStreamStorage.Copy(progress);
	}

	public static void Copy(Bytes source, CobaltEndpoint dest, Progress progress = null)
	{
		CopyStreamToStreamStorage copyStreamToStreamStorage = new CopyStreamToStreamStorage(new StreamFromBytes(source), dest);
		copyStreamToStreamStorage.Copy(progress);
	}

	public CopyStreamToStreamStorage(Stream source, CobaltEndpoint dest, StreamPath destStreamPath = null)
		: base(source, dest)
	{
		DestStreamPath = destStreamPath;
		BlockSize = 4194304uL;
	}

	public override Task<bool> CopyAsync(AsyncArgs asyncArgs = null, bool throwAnyErrors = true, bool executeSynchronously = false)
	{
		if (UseSingleRequestIfUnderBlockSize && base.Source.Length <= checked((long)BlockSize))
		{
			return CopyInSingleUpload(asyncArgs, throwAnyErrors, executeSynchronously);
		}
		return CopyInBlocks(asyncArgs, throwAnyErrors, executeSynchronously);
	}

	private async Task<bool> CopyInSingleUpload(AsyncArgs asyncArgs = null, bool throwAnyErrors = true, bool executeSynchronously = false)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (Progress.Ensure(asyncArgs.Progress, "Uploading"))
		{
			Stopwatch stopWatch = Stopwatch.StartNew();
			Manifest manifest = null;
			if (UseDeltaCopy)
			{
				manifest = await GetStreamManifest(asyncArgs, throwAnyErrors, executeSynchronously);
			}
			FileHash expectedFinalDataHash = null;
			if (ValidateFinalHash)
			{
				QuickXorHash quickXorHash = new QuickXorHash(includeLength: true);
				expectedFinalDataHash = new FileHash(FileHash.HashType.AggregatedXorHash, quickXorHash.ComputeHash(base.Source));
			}
			RequestBatch requestBatch = new RequestBatch();
			SetStreamDataRequest startRequest = requestBatch.CreateRequest<SetStreamDataRequest>();
			startRequest.Input = new SetStreamDataRequest.InputType
			{
				StreamPath = DestStreamPath,
				IsDiffGram = UseDeltaCopy,
				Data = (UseDeltaCopy ? DiffGram.Compute(manifest, Atom.CreateFromStream(base.Source)).SerializeToBinary() : Atom.CreateFromStream(base.Source)),
				ExpectedFinalDataHash = expectedFinalDataHash
			};
			using (CallContext.PauseForThreadSwitch())
			{
				await ExecuteDestRequestBatchAsync(requestBatch, asyncArgs.Get(default(NoWorkValue)), executeSynchronously);
			}
			if (startRequest.Failed)
			{
				if (throwAnyErrors)
				{
					startRequest.ThrowIfError();
				}
				base.DestError = startRequest.Error;
				return false;
			}
			asyncArgs.Progress.NormalOutput.WriteLineFormat(string.Format("Upload took {0}", stopWatch.Elapsed.ToString("g")));
		}
		return true;
	}

	private async Task<Manifest> GetStreamManifest(AsyncArgs asyncArgs, bool throwAnyErrors, bool executeSynchronously)
	{
		RequestBatch requestBatch = new RequestBatch();
		GetStreamManifestRequest getStreamManifestRequest = requestBatch.CreateRequest<GetStreamManifestRequest>();
		getStreamManifestRequest.Input = new GetStreamManifestRequest.InputType
		{
			StreamPath = DestStreamPath,
			AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Rdc
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await ExecuteDestRequestBatchAsync(requestBatch, asyncArgs.Get(default(NoWorkValue)), executeSynchronously);
		}
		if (getStreamManifestRequest.Failed)
		{
			if (throwAnyErrors)
			{
				getStreamManifestRequest.ThrowIfError();
			}
			base.DestError = getStreamManifestRequest.Error;
			return null;
		}
		return getStreamManifestRequest.Output.Manifest;
	}

	private async Task<bool> CopyInBlocks(AsyncArgs asyncArgs = null, bool throwAnyErrors = true, bool executeSynchronously = false)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		checked
		{
			using (Progress.Ensure(asyncArgs.Progress, "Uploading"))
			{
				Manifest manifest = null;
				if (UseDeltaCopy)
				{
					manifest = await GetStreamManifest(asyncArgs, throwAnyErrors, executeSynchronously);
				}
				Atom sourceBytes = Atom.CreateFromStream(base.Source);
				ArrayGuid sessionId = ArrayGuid.NewGuid();
				Atom coherencyToken = null;
				RequestBatch requestBatch = new RequestBatch();
				CreateStreamUpdateSessionRequest startRequest = requestBatch.CreateRequest<CreateStreamUpdateSessionRequest>();
				startRequest.Input = new CreateStreamUpdateSessionRequest.InputType
				{
					StreamPath = DestStreamPath,
					SessionId = sessionId
				};
				using (CallContext.PauseForThreadSwitch())
				{
					await ExecuteDestRequestBatchAsync(requestBatch, asyncArgs.Get(default(NoWorkValue)), executeSynchronously);
				}
				if (startRequest.Failed)
				{
					if (throwAnyErrors)
					{
						startRequest.ThrowIfError();
					}
					base.DestError = startRequest.Error;
					return false;
				}
				if (startRequest.Output != null)
				{
					sessionId = startRequest.Output.UpdateSessionStatus.SessionId;
					coherencyToken = startRequest.Output.UpdateSessionStatus.CoherencyToken;
				}
				using (Progress childProgress = asyncArgs.Progress.CreateChildProgress(new PercentageWorkValue(95), "Uploading"))
				{
					ThroughputProgressHelper throughputProgressHelper = new ThroughputProgressHelper(childProgress, "uploaded", base.Source.Length);
					Stopwatch stopWatch = Stopwatch.StartNew();
					List<Tuple<Atom, Range>> atomRangeCollection = new List<Tuple<Atom, Range>>();
					if (UseDeltaCopy)
					{
						DiffGram diffGram = DiffGram.Compute(manifest, sourceBytes);
						IEnumerable<DiffGram> source = diffGram.ChunkToSize(BlockSize);
						atomRangeCollection.AddRange(source.Select((DiffGram diffGramFragment) => new Tuple<Atom, Range>(diffGramFragment.SerializeToBinary(), diffGramFragment.UpdatedDataRange)));
					}
					else
					{
						atomRangeCollection.AddRange(from block in Utils.GetRangeBlocksForFileLength(BlockSize, (ulong)base.Source.Length)
							select new Tuple<Atom, Range>(sourceBytes.MakeAtom(block), block));
					}
					foreach (Tuple<Atom, Range> atomRangeTuple in atomRangeCollection)
					{
						Atom blockData = atomRangeTuple.Item1;
						Range blockRange = atomRangeTuple.Item2;
						RequestBatch requestBatch2 = new RequestBatch();
						StreamFragmentUpdateRequest updateRequest = requestBatch2.CreateRequest<StreamFragmentUpdateRequest>();
						updateRequest.Input = new StreamFragmentUpdateRequest.InputType
						{
							StreamPath = DestStreamPath,
							SessionId = sessionId,
							StreamRange = blockRange,
							Data = blockData,
							ExpectedFinalLength = (ulong)base.Source.Length,
							CoherencyToken = coherencyToken,
							IsDiffGram = UseDeltaCopy
						};
						Stopwatch stopwatch = Stopwatch.StartNew();
						using (CallContext.PauseForThreadSwitch())
						{
							await ExecuteDestRequestBatchAsync(requestBatch2, new AsyncArgs(asyncArgs, childProgress), executeSynchronously);
						}
						if (updateRequest.Failed)
						{
							base.DestError = updateRequest.Error;
							if (throwAnyErrors)
							{
								updateRequest.ThrowIfError();
							}
							return false;
						}
						throughputProgressHelper.Update((long)blockRange.Length, stopwatch.Elapsed);
					}
					asyncArgs.Progress.NormalOutput.WriteLineFormat($"Upload took {stopWatch.Elapsed}");
				}
				using (Progress childProgress2 = asyncArgs.Progress.CreateChildProgress(new PercentageWorkValue(5), "Committing"))
				{
					Stopwatch stopWatch2 = Stopwatch.StartNew();
					FileHash expectedFinalDataHash = null;
					if (ValidateFinalHash)
					{
						base.Source.Position = 0L;
						QuickXorHash quickXorHash = new QuickXorHash(includeLength: true);
						expectedFinalDataHash = new FileHash(FileHash.HashType.AggregatedXorHash, quickXorHash.ComputeHash(base.Source));
					}
					RequestBatch requestBatch3 = new RequestBatch();
					CommitStreamUpdateRequest commitRequest = requestBatch3.CreateRequest<CommitStreamUpdateRequest>();
					commitRequest.Input = new CommitStreamUpdateRequest.InputType
					{
						StreamPath = DestStreamPath,
						SessionId = sessionId,
						ExpectedLength = (ulong)base.Source.Length,
						CoherencyToken = coherencyToken,
						ExpectedFinalDataHash = expectedFinalDataHash
					};
					using (CallContext.PauseForThreadSwitch())
					{
						await ExecuteDestRequestBatchAsync(requestBatch3, new AsyncArgs(asyncArgs, childProgress2), executeSynchronously);
					}
					if (commitRequest.Failed)
					{
						base.DestError = commitRequest.Error;
						if (throwAnyErrors)
						{
							commitRequest.ThrowIfError();
						}
						return false;
					}
					asyncArgs.Progress.NormalOutput.WriteLineFormat($"Commit took {stopWatch2.Elapsed}");
				}
				return true;
			}
		}
	}
}
