using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public abstract class StreamStorageOnScopeSpecificStreamStorages : IStreamStorage
{
	protected virtual IEnumerable<ScopePath> SupportedScopes => (IEnumerable<ScopePath>)ScopePath.AllScopes;

	public ImmutableList<StreamPath> EnumerateStreams(ScopePath scopePath)
	{
		Builder<StreamPath> val = ImmutableList.CreateBuilder<StreamPath>();
		foreach (ScopePath supportedScope in SupportedScopes)
		{
			if (scopePath.IsUnderOrEqual(supportedScope))
			{
				val.AddRange((IEnumerable<StreamPath>)GetStreamStorageForPath(supportedScope).EnumerateStreams(supportedScope));
			}
		}
		return val.ToImmutable();
	}

	public async Task<ImmutableList<StreamPath>> EnumerateStreamsAsync(ScopePath scopePath, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			Builder<StreamPath> builder = ImmutableList.CreateBuilder<StreamPath>();
			foreach (ScopePath scope in SupportedScopes)
			{
				if (scopePath.IsUnderOrEqual(scope))
				{
					builder.AddRange((IEnumerable<StreamPath>)(await (await GetStreamStorageForPathAsync(scope)).EnumerateStreamsAsync(scope, asyncArgs)));
				}
			}
			return builder.ToImmutable();
		}
	}

	public ImmutableList<StreamInfo> GetStreamInfo(IEnumerable<Path> paths)
	{
		Builder<StreamInfo> val = ImmutableList.CreateBuilder<StreamInfo>();
		foreach (KeyValuePair<ScopePath, ISet<Path>> item in Path.SortByScope(paths))
		{
			val.AddRange((IEnumerable<StreamInfo>)GetStreamStorageForPath(item.Key).GetStreamInfo(item.Value));
		}
		return val.ToImmutable();
	}

	public async Task<ImmutableList<StreamInfo>> GetStreamInfoAsync(IEnumerable<Path> paths, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			Builder<StreamInfo> builder = ImmutableList.CreateBuilder<StreamInfo>();
			foreach (KeyValuePair<ScopePath, ISet<Path>> kv in Path.SortByScope(paths))
			{
				StreamStorageOnScopeSpecificStreamStorages streamStorageOnScopeSpecificStreamStorages = this;
				KeyValuePair<ScopePath, ISet<Path>> keyValuePair = kv;
				IStreamStorage obj = await streamStorageOnScopeSpecificStreamStorages.GetStreamStorageForPathAsync(keyValuePair.Key);
				KeyValuePair<ScopePath, ISet<Path>> keyValuePair2 = kv;
				builder.AddRange((IEnumerable<StreamInfo>)(await obj.GetStreamInfoAsync(keyValuePair2.Value, asyncArgs)));
			}
			return builder.ToImmutable();
		}
	}

	public IEnumerable<GetStreamDataResult> GetStreamData(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null)
	{
		return GetStreamStorageForPath(streamPath).GetStreamData(streamPath, streamRanges, coherencyToken);
	}

	public async Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		List<GetStreamDataResult> list = new List<GetStreamDataResult>();
		using (CallContext.PauseForThreadSwitch())
		{
			list.AddRange(await (await GetStreamStorageForPathAsync(streamPath)).GetStreamDataAsync(streamPath, streamRanges, coherencyToken, asyncArgs));
			return list;
		}
	}

	public GetStreamDataResult GetStreamData(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null)
	{
		return GetStreamStorageForPath(streamPath).GetStreamData(streamPath, streamRange, destStream, coherencyToken);
	}

	public async Task<GetStreamDataResult> GetStreamDataAsync(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			return await (await GetStreamStorageForPathAsync(streamPath)).GetStreamDataAsync(streamPath, streamRange, destStream, coherencyToken, asyncArgs);
		}
	}

	public void SetStreamData(IEnumerable<SetStreamData> streamsToSet)
	{
		foreach (KeyValuePair<ScopePath, ISet<SetStreamData>> item in Path.SortByScope(streamsToSet, (SetStreamData x) => x.StreamPath))
		{
			GetStreamStorageForPath(item.Key).SetStreamData(item.Value);
		}
	}

	public async Task SetStreamDataAsync(IEnumerable<SetStreamData> streamsToSet, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			foreach (KeyValuePair<ScopePath, ISet<SetStreamData>> kv in Path.SortByScope(streamsToSet, (SetStreamData x) => x.StreamPath))
			{
				StreamStorageOnScopeSpecificStreamStorages streamStorageOnScopeSpecificStreamStorages = this;
				KeyValuePair<ScopePath, ISet<SetStreamData>> keyValuePair = kv;
				IStreamStorage obj = await streamStorageOnScopeSpecificStreamStorages.GetStreamStorageForPathAsync(keyValuePair.Key);
				KeyValuePair<ScopePath, ISet<SetStreamData>> keyValuePair2 = kv;
				await obj.SetStreamDataAsync(keyValuePair2.Value, asyncArgs);
			}
		}
	}

	public ITransacted<Bytes> GetStreamForWrite(StreamPath streamPath)
	{
		return GetStreamStorageForPath(streamPath).GetStreamForWrite(streamPath);
	}

	public void RemoveStreams(IEnumerable<Path> paths)
	{
		foreach (KeyValuePair<ScopePath, ISet<Path>> item in Path.SortByScope(paths))
		{
			GetStreamStorageForPath(item.Key).RemoveStreams(item.Value);
		}
	}

	public async Task RemoveStreamsAsync(IEnumerable<Path> paths, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			foreach (KeyValuePair<ScopePath, ISet<Path>> kv in Path.SortByScope(paths))
			{
				StreamStorageOnScopeSpecificStreamStorages streamStorageOnScopeSpecificStreamStorages = this;
				KeyValuePair<ScopePath, ISet<Path>> keyValuePair = kv;
				IStreamStorage obj = await streamStorageOnScopeSpecificStreamStorages.GetStreamStorageForPathAsync(keyValuePair.Key);
				KeyValuePair<ScopePath, ISet<Path>> keyValuePair2 = kv;
				await obj.RemoveStreamsAsync(keyValuePair2.Value, asyncArgs);
			}
		}
	}

	public UpdateSessionStatus CreateStreamUpdateSession(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null)
	{
		return GetStreamStorageForPath(streamPath).CreateStreamUpdateSession(streamPath, sessionId, coherencyToken);
	}

	public async Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			return await (await GetStreamStorageForPathAsync(streamPath)).CreateStreamUpdateSessionAsync(streamPath, sessionId, coherencyToken, asyncArgs);
		}
	}

	public ulong StreamFragmentUpdate(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null)
	{
		return GetStreamStorageForPath(streamPath).StreamFragmentUpdate(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken);
	}

	public async Task<ulong> StreamFragmentUpdateAsync(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			return await (await GetStreamStorageForPathAsync(streamPath)).StreamFragmentUpdateAsync(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken, asyncArgs);
		}
	}

	public void CommitUpdateSession(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null)
	{
		GetStreamStorageForPath(streamPath).CommitUpdateSession(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash);
	}

	public async Task CommitUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			await (await GetStreamStorageForPathAsync(streamPath)).CommitUpdateSessionAsync(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash, asyncArgs);
		}
	}

	public void AbortUpdateSession(StreamPath streamPath, ArrayGuid sessionId)
	{
		GetStreamStorageForPath(streamPath).AbortUpdateSession(streamPath, sessionId);
	}

	public async Task AbortUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			await (await GetStreamStorageForPathAsync(streamPath)).AbortUpdateSessionAsync(streamPath, sessionId);
		}
	}

	public UpdateSessionStatus GetUpdateSessionStatus(StreamPath streamPath, ArrayGuid sessionId)
	{
		return GetStreamStorageForPath(streamPath).GetUpdateSessionStatus(streamPath, sessionId);
	}

	public async Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			return await (await GetStreamStorageForPathAsync(streamPath)).GetUpdateSessionStatusAsync(streamPath, sessionId, asyncArgs);
		}
	}

	public Manifest GetStreamManifest(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken)
	{
		return GetStreamStorageForPath(streamPath).GetStreamManifest(streamPath, analysisType, coherencyToken);
	}

	public async Task<Manifest> GetStreamManifestAsync(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			return await (await GetStreamStorageForPathAsync(streamPath)).GetStreamManifestAsync(streamPath, analysisType, coherencyToken, asyncArgs);
		}
	}

	public DiffGram GetStreamDiffGram(StreamPath streamPath, Manifest manifest)
	{
		return GetStreamStorageForPath(streamPath).GetStreamDiffGram(streamPath, manifest);
	}

	public async Task<DiffGram> GetStreamDiffGramAsync(StreamPath streamPath, Manifest manifest, AsyncArgs asyncArgs = null)
	{
		using (CallContext.PauseForThreadSwitch())
		{
			return await (await GetStreamStorageForPathAsync(streamPath)).GetStreamDiffGramAsync(streamPath, manifest, asyncArgs);
		}
	}

	protected abstract IStreamStorage GetStreamStorageForPath(Path path);

	protected abstract Task<IStreamStorage> GetStreamStorageForPathAsync(Path path);
}
