using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt.BranchStorage;

public abstract class Branch : CobaltEndpoint, IStreamStorage, IEquatable<Branch>
{
	public enum CopyComplexity
	{
		Shallow,
		Deep
	}

	public class UploadOptions
	{
		public static readonly UploadOptions Default = new UploadOptions();

		public VersioningBehavior RequestedVersioningBehavior { get; private set; }

		public bool RequestExtendedCoherencyWrite { get; private set; }

		public DateTime? LastModifiedTime { get; private set; }

		public CollabVectorClock VectorClock { get; private set; }

		public ImmutableList<ContentProperty> ContentPropertiesToUpdate { get; private set; }

		public UploadOptions(VersioningBehavior requestedVersioningBehavior = VersioningBehavior.Default, bool extendedCoherencyWrite = false, DateTime? lastModifiedTime = null, CollabVectorClock vectorClock = null, ImmutableList<ContentProperty> contentPropertiesToUpdate = null)
		{
			RequestedVersioningBehavior = requestedVersioningBehavior;
			RequestExtendedCoherencyWrite = extendedCoherencyWrite;
			LastModifiedTime = lastModifiedTime;
			VectorClock = vectorClock;
			ContentPropertiesToUpdate = contentPropertiesToUpdate;
		}
	}

	public class UploadResult
	{
		public Knowledge DestinationKnowledge { get; private set; }

		public EndpointSignature DestinationSignature { get; private set; }

		public VersionToken DestinationVersionToken { get; private set; }

		public CoherentEndpoint UpdatedCoherentEndpoint { get; private set; }

		public VersionToken PreChangeVersionToken { get; private set; }

		public bool PreChangeVersionTokenIsRestorable { get; private set; }

		public ulong BytesUploaded { get; private set; }

		public UploadResult(CopyCellStorage copyOperation)
		{
			DestinationKnowledge = Knowledge.Merge(copyOperation.SourceKnowledgeAfter, copyOperation.DestKnowledgeAfter);
			DestinationSignature = new CellEndpointSignature(copyOperation.Source);
			DestinationVersionToken = copyOperation.DestVersionToken;
			UpdatedCoherentEndpoint = new CoherentEndpoint(copyOperation.Dest, DestinationKnowledge, DestinationSignature);
			PreChangeVersionToken = copyOperation.PreChangeVersionToken;
			PreChangeVersionTokenIsRestorable = copyOperation.PreChangeVersionTokenIsRestorable;
			BytesUploaded = copyOperation.BytesCopied;
		}
	}

	public class DownloadOptions
	{
		public static readonly DownloadOptions Default = new DownloadOptions();

		public bool UserContentEquivalentVersionOk { get; private set; }

		public ImmutableList<ContentPropertyNamespaceAndId> ContentPropertiesToReturn { get; private set; }

		public DownloadOptions(bool userContentEquivalentVersionOk = false, ImmutableList<ContentPropertyNamespaceAndId> contentPropertiesToReturn = null)
		{
			UserContentEquivalentVersionOk = userContentEquivalentVersionOk;
			ContentPropertiesToReturn = contentPropertiesToReturn;
		}
	}

	public class DownloadResult
	{
		public Knowledge SourceKnowledge { get; private set; }

		public EndpointSignature SourceSignature { get; private set; }

		public VersionToken SourceVersionToken { get; private set; }

		public bool UserContentEquivalentVersionReturned { get; private set; }

		public CoherentEndpoint UpdatedCoherentEndpoint { get; private set; }

		public bool DownloadedOnlyExtendedCoherencyChanges { get; private set; }

		public ImmutableList<ContentProperty> QueriedContentProperties { get; private set; }

		public ulong BytesDownloaded { get; private set; }

		public DownloadResult(CopyCellStorage copyOperation)
		{
			SourceKnowledge = Knowledge.Merge(copyOperation.SourceKnowledgeAfter, copyOperation.DestKnowledgeAfter);
			SourceSignature = new CellEndpointSignature(copyOperation.Dest);
			SourceVersionToken = copyOperation.SourceVersionToken;
			UserContentEquivalentVersionReturned = copyOperation.UserContentEquivalentVersionReturned;
			UpdatedCoherentEndpoint = new CoherentEndpoint(copyOperation.Source, SourceKnowledge, SourceSignature);
			DownloadedOnlyExtendedCoherencyChanges = copyOperation.CopiedOnlyExtendedCoherencyChanges;
			QueriedContentProperties = copyOperation.QueriedContentProperties;
			BytesDownloaded = copyOperation.BytesCopied;
		}
	}

	public const ulong LargeCopySize = 4194304uL;

	public ExtendedGuid BranchId { get; private set; }

	public UserAgent BranchUserAgent { get; private set; }

	protected Branch(ExtendedGuid branchId, UserAgent userAgent)
	{
		BranchId = branchId;
		BranchUserAgent = userAgent;
	}

	public virtual void CopyFrom(Branch source)
	{
		CopyCellStorage copyCellStorage = new CopyCellStorage(source, this);
		copyCellStorage.AllowFragments = false;
		copyCellStorage.BufferSize = 4194304uL;
		CopyCellStorage copyCellStorage2 = copyCellStorage;
		copyCellStorage2.Copy();
	}

	public virtual Task CopyFromAsync(Branch source, AsyncArgs asyncArgs = null)
	{
		using (CallContext.Set(asyncArgs))
		{
			CopyCellStorage copyCellStorage = new CopyCellStorage(source, this);
			copyCellStorage.AllowFragments = false;
			copyCellStorage.BufferSize = 4194304uL;
			CopyCellStorage copyCellStorage2 = copyCellStorage;
			bool throwAnyErrors = true;
			return copyCellStorage2.CopyAsync(asyncArgs, null, null, null, null, throwAnyErrors);
		}
	}

	public CopyComplexity GetCopyComplexity(Branch source)
	{
		return CopyComplexity.Deep;
	}

	public virtual UploadResult Upload(CobaltEndpoint destination, Knowledge destinationKnowledge, EndpointSignature requiredDestinationSignature, UploadOptions uploadOptions = null, Progress progress = null)
	{
		CopyCellStorage uploadCopyOperation = GetUploadCopyOperation(destination, destinationKnowledge, requiredDestinationSignature, uploadOptions);
		uploadCopyOperation.Copy(progress);
		return new UploadResult(uploadCopyOperation);
	}

	public virtual async Task<UploadResult> UploadAsync(CobaltEndpoint destination, Knowledge destinationKnowledge, EndpointSignature requiredDestinationSignature, UploadOptions uploadOptions = null, AsyncArgs asyncArgs = null)
	{
		using (CallContext.Set(asyncArgs))
		{
			CopyCellStorage copyOperation = GetUploadCopyOperation(destination, destinationKnowledge, requiredDestinationSignature, uploadOptions);
			using (CallContext.PauseForThreadSwitch())
			{
				await copyOperation.CopyAsync(asyncArgs);
			}
			return new UploadResult(copyOperation);
		}
	}

	private CopyCellStorage GetUploadCopyOperation(CobaltEndpoint destination, Knowledge destinationKnowledge, EndpointSignature requiredDestinationSignature, UploadOptions uploadOptions)
	{
		uploadOptions = uploadOptions ?? UploadOptions.Default;
		CopyCellStorage copyCellStorage = new CopyCellStorage(this, destination);
		copyCellStorage.BufferSize = 16777216uL;
		copyCellStorage.AllowFragments = false;
		copyCellStorage.KnowledgeBefore = destinationKnowledge;
		copyCellStorage.UserAgent = BranchUserAgent;
		copyCellStorage.UploadOptions = uploadOptions;
		CopyCellStorage copyCellStorage2 = copyCellStorage;
		if (requiredDestinationSignature != null && !requiredDestinationSignature.IsAnySignature)
		{
			if (requiredDestinationSignature.IsEmptySignature)
			{
				copyCellStorage2.FullFileReplacePut = false;
				copyCellStorage2.CoherencyStorageIndex = StorageIndex.Empty;
				copyCellStorage2.ImplyNullExpectedIfNoMapping = true;
			}
			else
			{
				if (!(requiredDestinationSignature is CellEndpointSignature cellEndpointSignature))
				{
					throw new ArgumentOutOfRangeException("requiredDestinationSignature", "EndpointSignature type not supported");
				}
				copyCellStorage2.FullFileReplacePut = false;
				copyCellStorage2.CoherencyStorageIndex = cellEndpointSignature.StorageIndex;
				copyCellStorage2.ImplyNullExpectedIfNoMapping = true;
			}
		}
		else
		{
			if (destinationKnowledge == null || destinationKnowledge.KnowsNothing)
			{
				copyCellStorage2.FullFileReplacePut = true;
			}
			copyCellStorage2.CoherencyStorageIndex = null;
			copyCellStorage2.ImplyNullExpectedIfNoMapping = false;
		}
		return copyCellStorage2;
	}

	public virtual UploadResult Upload(CoherentEndpoint coherentEndpoint, UploadOptions uploadOptions = null, Progress progress = null)
	{
		return Upload(coherentEndpoint.Endpoint, coherentEndpoint.Knowledge, coherentEndpoint.Signature, uploadOptions, progress);
	}

	public virtual async Task<UploadResult> UploadAsync(CoherentEndpoint coherentEndpoint, UploadOptions uploadOptions = null, AsyncArgs asyncArgs = null)
	{
		using (CallContext.Set(asyncArgs))
		{
			using (CallContext.PauseForThreadSwitch())
			{
				return await UploadAsync(coherentEndpoint.Endpoint, coherentEndpoint.Knowledge, coherentEndpoint.Signature, uploadOptions, asyncArgs);
			}
		}
	}

	public virtual DownloadResult Download(CobaltEndpoint source, Knowledge sourceKnowledge, VersionToken versionToken = null, DownloadOptions downloadOptions = null, Progress progress = null)
	{
		CopyCellStorage downloadCopyOperation = GetDownloadCopyOperation(source, sourceKnowledge, versionToken, downloadOptions);
		downloadCopyOperation.Copy(progress);
		return new DownloadResult(downloadCopyOperation);
	}

	public virtual async Task<DownloadResult> DownloadAsync(CobaltEndpoint source, Knowledge sourceKnowledge = null, VersionToken versionToken = null, DownloadOptions downloadOptions = null, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (CallContext.Set(asyncArgs))
		{
			CopyCellStorage copyOperation = GetDownloadCopyOperation(source, sourceKnowledge, versionToken, downloadOptions);
			using (CallContext.PauseForThreadSwitch())
			{
				await copyOperation.CopyAsync(asyncArgs);
			}
			return new DownloadResult(copyOperation);
		}
	}

	private CopyCellStorage GetDownloadCopyOperation(CobaltEndpoint source, Knowledge sourceKnowledge, VersionToken versionToken, DownloadOptions downloadOptions)
	{
		downloadOptions = downloadOptions ?? DownloadOptions.Default;
		CopyCellStorage copyCellStorage = new CopyCellStorage(source, this);
		copyCellStorage.BufferSize = 16777216uL;
		copyCellStorage.AllowFragments = false;
		copyCellStorage.KnowledgeBefore = sourceKnowledge;
		copyCellStorage.UserAgent = BranchUserAgent;
		copyCellStorage.HandleOutOfDateSourceKnowledge = true;
		copyCellStorage.Version = versionToken;
		copyCellStorage.UserContentEquivalentVersionOk = downloadOptions.UserContentEquivalentVersionOk;
		copyCellStorage.ContentPropertiesToReturn = downloadOptions.ContentPropertiesToReturn;
		copyCellStorage.FullFileReplacePut = true;
		copyCellStorage.CoherencyStorageIndex = null;
		copyCellStorage.ImplyNullExpectedIfNoMapping = false;
		return copyCellStorage;
	}

	public virtual DownloadResult Download(CoherentEndpoint coherentEndpoint, VersionToken versionToken = null, DownloadOptions downloadOptions = null, Progress progress = null)
	{
		return Download(coherentEndpoint.Endpoint, coherentEndpoint.Knowledge, versionToken, downloadOptions, progress);
	}

	public virtual async Task<DownloadResult> DownloadAsync(CoherentEndpoint coherentEndpoint, VersionToken versionToken = null, DownloadOptions downloadOptions = null, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (CallContext.Set(asyncArgs))
		{
			using (CallContext.PauseForThreadSwitch())
			{
				return await DownloadAsync(coherentEndpoint.Endpoint, coherentEndpoint.Knowledge, versionToken, downloadOptions, asyncArgs);
			}
		}
	}

	public virtual DownloadResult Download(CobaltEndpoint endpoint, VersionToken versionToken = null, DownloadOptions downloadOptions = null, Progress progress = null)
	{
		return Download(endpoint, null, versionToken, downloadOptions, progress);
	}

	public virtual async Task<DownloadResult> DownloadAsync(CobaltEndpoint endpoint, VersionToken versionToken = null, DownloadOptions downloadOptions = null, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (CallContext.Set(asyncArgs))
		{
			using (CallContext.PauseForThreadSwitch())
			{
				return await DownloadAsync(endpoint, null, versionToken, downloadOptions, asyncArgs);
			}
		}
	}

	public virtual bool IsEmpty()
	{
		return GetStreamInfo(ScopePath.Root.AsEnumerable()).IsEmpty;
	}

	public virtual EndpointSignature GetBranchSignature()
	{
		return new CellEndpointSignature(this);
	}

	public override string ToString()
	{
		StreamInfo streamInfo = ((IEnumerable<StreamInfo>)GetStreamInfo(StreamPath.Content.AsEnumerable())).SingleOrDefault();
		if (streamInfo == null)
		{
			return "No stream";
		}
		return $"Content Length:{streamInfo.Length}, Hash:{Convert.ToBase64String(streamInfo.XorHash)}";
	}

	public bool Equals(Branch other)
	{
		if (other == null)
		{
			return false;
		}
		return GetBranchSignature().Equals(other.GetBranchSignature());
	}

	public abstract ImmutableList<StreamPath> EnumerateStreams(ScopePath scopePath);

	public abstract Task<ImmutableList<StreamPath>> EnumerateStreamsAsync(ScopePath scopePath, AsyncArgs asyncArgs = null);

	public abstract ImmutableList<StreamInfo> GetStreamInfo(IEnumerable<Cobalt.StreamStorage.Path> paths);

	public abstract Task<ImmutableList<StreamInfo>> GetStreamInfoAsync(IEnumerable<Cobalt.StreamStorage.Path> paths, AsyncArgs asyncArgs = null);

	public abstract IEnumerable<GetStreamDataResult> GetStreamData(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null);

	public abstract Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	public abstract GetStreamDataResult GetStreamData(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null);

	public abstract Task<GetStreamDataResult> GetStreamDataAsync(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	public abstract void SetStreamData(IEnumerable<SetStreamData> streamsToSet);

	public abstract Task SetStreamDataAsync(IEnumerable<SetStreamData> streamsToSet, AsyncArgs asyncArgs = null);

	public abstract ITransacted<Bytes> GetStreamForWrite(StreamPath streamPath);

	public abstract void RemoveStreams(IEnumerable<Cobalt.StreamStorage.Path> paths);

	public abstract Task RemoveStreamsAsync(IEnumerable<Cobalt.StreamStorage.Path> paths, AsyncArgs asyncArgs = null);

	public abstract UpdateSessionStatus CreateStreamUpdateSession(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null);

	public abstract Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	public abstract ulong StreamFragmentUpdate(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null);

	public abstract Task<ulong> StreamFragmentUpdateAsync(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	public abstract void CommitUpdateSession(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null);

	public abstract Task CommitUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null);

	public abstract void AbortUpdateSession(StreamPath streamPath, ArrayGuid sessionId);

	public abstract Task AbortUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null);

	public abstract UpdateSessionStatus GetUpdateSessionStatus(StreamPath streamPath, ArrayGuid sessionId);

	public abstract Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null);

	public abstract Manifest GetStreamManifest(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken);

	public abstract Task<Manifest> GetStreamManifestAsync(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null);

	public abstract DiffGram GetStreamDiffGram(StreamPath streamPath, Manifest manifest);

	public abstract Task<DiffGram> GetStreamDiffGramAsync(StreamPath streamPath, Manifest manifest, AsyncArgs asyncArgs = null);
}
