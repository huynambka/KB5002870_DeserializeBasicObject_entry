using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class RoutedCobaltStorage : CobaltStorage
{
	private class StreamStorageRouter : StreamStorageOnScopeSpecificStreamStorages
	{
		private readonly RoutedCobaltStorage _cobaltStorage;

		public StreamStorageRouter(RoutedCobaltStorage cobaltStorage)
		{
			_cobaltStorage = cobaltStorage;
		}

		protected override IStreamStorage GetStreamStorageForPath(Path path)
		{
			ScopePath scopePath = path as ScopePath;
			if (scopePath == null)
			{
				StreamPath streamPath = (StreamPath)path;
				scopePath = streamPath.Scope;
			}
			return _cobaltStorage.GetCobaltStorageForPath(scopePath).StreamStorage;
		}

		protected override Task<IStreamStorage> GetStreamStorageForPathAsync(Path path)
		{
			throw new NotImplementedException();
		}
	}

	private class RequestRouterImpl : RequestRouter
	{
		private readonly RoutedCobaltStorage _cobaltStorage;

		private readonly StreamStorageProcessor _streamStorageProcessor;

		public RequestRouterImpl(RoutedCobaltStorage cobaltStorage)
		{
			_cobaltStorage = cobaltStorage;
			_streamStorageProcessor = new StreamStorageProcessor(cobaltStorage.StreamStorage);
		}

		public override bool HandlesRequest(Request request)
		{
			if (!_streamStorageProcessor.HandlesRequest(request))
			{
				return _cobaltStorage.GetCobaltStorageForPath(new ScopePath(request.PartitionId)).RequestProcessor.HandlesRequest(request);
			}
			return true;
		}

		protected override RequestProcessor RouteRequest(Request request)
		{
			if (_streamStorageProcessor.HandlesRequest(request))
			{
				return _streamStorageProcessor;
			}
			ScopePath path = new ScopePath(request.PartitionId);
			return _cobaltStorage.GetCobaltStorageForPath(path).RequestProcessor;
		}
	}

	private readonly StreamStorageRouter _streamStorageRouter;

	private readonly RequestRouterImpl _requestRouterImpl;

	public override ScopePath StreamScope => ScopePath.Root;

	public override IStreamStorage StreamStorage => _streamStorageRouter;

	public override RequestProcessor RequestProcessor => _requestRouterImpl;

	protected RoutedCobaltStorage()
	{
		_streamStorageRouter = new StreamStorageRouter(this);
		_requestRouterImpl = new RequestRouterImpl(this);
	}

	public override IObjectStorage GetObjectStorage(ScopePath path)
	{
		return GetCobaltStorageForPath(path).GetObjectStorage(path);
	}

	public override Dump GetDump(ScopePath path, Progress progress)
	{
		return GetCobaltStorageForPath(path).GetDump(path, progress);
	}

	protected override IList<StorageAnalysis> OnGetStorageAnalysis(ScopePath path, Progress progress)
	{
		return GetCobaltStorageForPath(path).GetStorageAnalysis(path, progress);
	}

	protected abstract CobaltStorage GetCobaltStorageForPath(ScopePath path);
}
