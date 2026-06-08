using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class CobaltStorageOnHostFile : CobaltStorage
{
	public class OurRequestManipulator : RequestManipulator
	{
		private readonly HostFile _hostFile;

		public OurRequestManipulator(RequestProcessor next, HostFile hostFile)
			: base(next)
		{
			_hostFile = hostFile;
		}

		public override void OnBeforeExecuteRequest(Request request)
		{
			if (request.FailOnFileNotFound && !_hostFile.Exists)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound));
				return;
			}
			if (request is StreamFragmentUpdateRequest && _hostFile.Lock != null)
			{
				throw new ErrorExceptionTag(24642062u, FileLock.GetFileAlreadyLockOnServerError(_hostFile.Lock));
			}
			if (!(request is PutChangesRequest putChangesRequest))
			{
				return;
			}
			WssCellRequestOption wssCellRequestOption = request.RequestOptions.OptionOrNull<WssCellRequestOption>();
			if (wssCellRequestOption != null && wssCellRequestOption.Input.ExclusiveLockId.HasValue && putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Partial)
			{
				HostFileUpdate hostFileUpdate = _hostFile.CreateUpdate(request.PartitionId);
				DateTime timeout = DateTime.UtcNow.AddSeconds(wssCellRequestOption.Input.Timeout ?? 3600);
				ArrayGuid? clientId = null;
				if (ArrayGuid.TryParse(wssCellRequestOption.Input.ClientFileId, out var result))
				{
					clientId = result;
				}
				hostFileUpdate.LockUpdate.Lock = FileLock.TakeLock(_hostFile.Lock, LockType.ExclusiveLock, wssCellRequestOption.Input.ExclusiveLockId.Value, timeout, "", clientId, allowIfTheSame: false);
				hostFileUpdate.Commit();
			}
			if (putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Partial && putChangesRequest.Input.LockId.HasValue && (_hostFile.Lock == null || (_hostFile.Lock.Type != LockType.None && _hostFile.Lock.LockId != putChangesRequest.Input.LockId.Value)))
			{
				throw new ErrorExceptionTag(22812361u, ErrorValue.LockRequestFail);
			}
			bool? expectNoFileExists = request.WssCellRequestOption.Input.ExpectNoFileExists;
			if (expectNoFileExists.HasValue && expectNoFileExists == true && _hostFile.Exists && string.IsNullOrEmpty(request.WssCellRequestOption.Input.Etag) && (putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.Single || !_hostFile.IsMrtPlaceHolder))
			{
				if (request.RequestBatchOptions.Option<GenericRequestBatchOption>().Input.ShouldReturnDisambiguatedFileName ?? false)
				{
					request.GenericRequestBatchOption.Output.SuggestedFileName = _hostFile.GetSuggestedUniqueFilename();
				}
				throw new ErrorExceptionTag(24642063u, new Error(ErrorValue.CoherencyFailure));
			}
		}

		public override void OnAfterExecuteRequest(Request request)
		{
			if (_hostFile.Lock != null)
			{
				request.WssCellRequestOption.Output.LockType = _hostFile.Lock.Type.ToString();
			}
			if (request.CompletedSuccessfully && !string.IsNullOrEmpty(_hostFile.Etag))
			{
				QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
				PutChangesRequest putChangesRequest = request as PutChangesRequest;
				if ((putChangesRequest == null || putChangesRequest.Input.PutChangesType != PutChangesRequest.Type.Partial) && (queryChangesRequest == null || !queryChangesRequest.Output.IsPartialResult) && (queryChangesRequest != null || putChangesRequest != null))
				{
					request.WssCellRequestOption.Output.Etag = _hostFile.Etag;
				}
			}
		}

		protected override void OnAfterExecuteRequestBatch(RequestBatch requestBatch)
		{
			base.OnAfterExecuteRequestBatch(requestBatch);
			if (_hostFile.Exists && requestBatch.GenericRequestBatchOption.Input.UseResourceId)
			{
				requestBatch.GenericRequestBatchOption.Output.ResourceId = _hostFile.ResourceId;
			}
			requestBatch.GenericRequestBatchOption.Output.DocUrl = _hostFile.Url;
			requestBatch.GenericRequestBatchOption.Output.DocUrlIsEncoded = false;
			requestBatch.GenericRequestBatchOption.Output.WebUrl = _hostFile.WebUrl;
			requestBatch.GenericRequestBatchOption.Output.WebUrlIsEncoded = false;
		}
	}

	private class RequestRouterImpl : RequestRouter
	{
		private readonly CobaltStorageOnHostFile _file;

		public RequestRouterImpl(CobaltStorageOnHostFile file)
		{
			_file = file;
		}

		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.Cell;
		}

		protected override RequestProcessor RouteRequest(Request request)
		{
			if (request is QueryChangesRequest queryChangesRequest && queryChangesRequest.Input.Version != null)
			{
				_ = queryChangesRequest.Input.Version;
			}
			if (request is QueryDiagnosticStorageDumpRequest queryDiagnosticStorageDumpRequest && queryDiagnosticStorageDumpRequest.Input.Version != null)
			{
				_ = queryDiagnosticStorageDumpRequest.Input.Version;
			}
			CobaltStorage cobaltStorage = _file._hostFile.GetCobaltStorage();
			return cobaltStorage.RequestProcessor;
		}
	}

	private class RequestExecutorImpl : RequestExecutor
	{
		private readonly HostFile _hostFile;

		public RequestExecutorImpl(HostFile hostFile)
		{
			_hostFile = hostFile;
		}

		public override bool HandlesRequest(Request request)
		{
			if (!(request is CapabilitiesRequest) && !(request is RenameFileRequest))
			{
				return request is DeleteFileRequest;
			}
			return true;
		}

		protected override void OnExecuteRequest(Request request)
		{
			if (request is CapabilitiesRequest)
			{
				CapabilitiesRequest capabilitiesRequest = (CapabilitiesRequest)request;
				capabilitiesRequest.Output = new CapabilitiesRequest.OutputType
				{
					MajorVersion = 1u,
					MinorVersion = 5u
				};
				capabilitiesRequest.SetCompletedSuccessfully();
				return;
			}
			if (request is RenameFileRequest)
			{
				RenameFileRequest renameFileRequest = (RenameFileRequest)request;
				_hostFile.Rename(renameFileRequest.Input.NewFilename, renameFileRequest.Input.DestinationFolderResourceId, renameFileRequest.Input.LockId, renameFileRequest.Input.OriginatorId);
				renameFileRequest.SetCompletedSuccessfully();
				return;
			}
			if (request is DeleteFileRequest)
			{
				DeleteFileRequest deleteFileRequest = (DeleteFileRequest)request;
				_hostFile.Delete(deleteFileRequest.Input.LockId);
				deleteFileRequest.SetCompletedSuccessfully();
				return;
			}
			throw new ErrorExceptionTag(36487183u, ErrorValue.RequestNotSupported);
		}
	}

	private readonly RequestProcessor _requestProcessor;

	private readonly HostFile _hostFile;

	public override ArrayGuid UniqueId => _hostFile.Id;

	public override ScopePath StreamScope => ScopePath.Root;

	public override IStreamStorage StreamStorage => _hostFile.GetCobaltStorage().StreamStorage;

	public override RequestProcessor RequestProcessor => _requestProcessor;

	public CobaltStorageOnHostFile(HostFile hostFile)
	{
		_hostFile = hostFile;
		RequestProcessor[] processors = new RequestProcessor[4]
		{
			new LockAndCoauthoringRequestProcessor(hostFile),
			new StreamStorageProcessor(_hostFile.GetCobaltStorage().StreamStorage),
			new RequestExecutorImpl(hostFile),
			new RequestRouterImpl(this)
		};
		ServerRequestManipulator requestProcessor = new ServerRequestManipulator(new RequestRouterMultiplexier(processors), _hostFile.FileType);
		_requestProcessor = new OurRequestManipulator(_hostFile.WrapRequestProcessor(requestProcessor), _hostFile);
	}

	public override IObjectStorage GetObjectStorage(ScopePath path)
	{
		return _hostFile.GetCobaltStorage().GetObjectStorage(path);
	}

	public override Dump GetDump(ScopePath path, Progress progress)
	{
		throw new NotImplementedException();
	}

	protected override IList<StorageAnalysis> OnGetStorageAnalysis(ScopePath path, Progress progress)
	{
		List<StorageAnalysis> list = new List<StorageAnalysis>();
		using (progress = Progress.Ensure(progress, "Analyzing"))
		{
			bool flag = ScopePath.Content.IsUnderOrEqual(path);
			bool flag2 = ScopePath.Preview.IsUnderOrEqual(path);
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(flag2 ? 50 : 100)))
			{
				if (flag)
				{
					list.AddRange(_hostFile.GetCobaltStorage().GetStorageAnalysis(ScopePath.Content, progress2));
				}
			}
			using Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(flag ? 50 : 100));
			if (flag2)
			{
				list.AddRange(_hostFile.GetCobaltStorage().GetStorageAnalysis(ScopePath.Preview, progress3));
			}
		}
		return list;
	}
}
