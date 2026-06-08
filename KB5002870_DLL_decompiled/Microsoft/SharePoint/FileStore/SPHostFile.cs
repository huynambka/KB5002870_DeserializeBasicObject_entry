using System;
using System.Collections.Generic;
using System.IO;
using Cobalt;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class SPHostFile : HostFile
{
	private FileCheckOutInfo _fileCheckOutInfo;

	private bool _fileCheckOutInfoRetrieved;

	private FileLock _fileLock;

	private bool _fileLockRetrieved;

	private FileLockHelper _fileLockHelper;

	private EditorsTableHelper _editorsTableHelper;

	private ConciseFileInfo _conciseFileInfo;

	private ConciseFileStateInfo _conciseFileStateInfoForContent;

	private readonly SqlSession _sqlSession;

	private readonly SPWeb _spWeb;

	private readonly SPFile _spFile;

	private SPCobaltStorage _cobaltStorage;

	private EditorsTableHelper EditorsTableHelper
	{
		get
		{
			if (_editorsTableHelper == null)
			{
				_editorsTableHelper = new EditorsTableHelper(_spFile);
			}
			return _editorsTableHelper;
		}
		set
		{
			_editorsTableHelper = value;
		}
	}

	private FileLockHelper FileLockHelper
	{
		get
		{
			if (_fileLockHelper == null)
			{
				_fileLockHelper = new FileLockHelper(_spFile);
			}
			return _fileLockHelper;
		}
		set
		{
			_fileLockHelper = value;
		}
	}

	public override ArrayGuid Id => _conciseFileInfo.DocId;

	public override string ResourceId => SyncUtils.ResourceIdFromSPFile(_spFile);

	public override string Url => _spFile.FullUrl;

	public override string WebUrl => SPUtility.GetFullUrl(_spFile.Web.Site, _spFile.Web.ServerRelativeUrl);

	public override FileType FileType => FileType.GetFromFilename(_conciseFileStateInfoForContent.LeafName);

	public override bool DisableCoauthoring => _spFile.Web.Site.WebApplication.DisableCoauthoring;

	public override bool Exists => _spFile.Exists;

	public override BlobStore MrtStore
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SPHostFile(SPFile spFile)
	{
		_conciseFileInfo = ConciseFileInfo.Get(spFile);
		_conciseFileStateInfoForContent = _conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Content);
		_sqlSession = spFile.Web.Site.SqlSession;
		_spFile = spFile;
		_spWeb = spFile.Web;
	}

	public SPHostFile(ConciseFileInfo conciseFileInfo, SqlSession sqlSession, SPWeb spWeb)
	{
		_conciseFileInfo = conciseFileInfo;
		_conciseFileStateInfoForContent = _conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Content);
		_sqlSession = sqlSession;
		_spWeb = spWeb;
		_spFile = new SPFile(spWeb, conciseFileInfo.DocId);
	}

	public void CommitEditorsTableUpdate(EditorsTableUpdate editorsTableUpdate)
	{
		EditorsTableHelper.CommitEditorsTableUpdate(editorsTableUpdate);
		EditorsTableHelper = null;
	}

	public void CommitFileLockUpdate(LockUpdate lockUpdate)
	{
		FileLockHelper.CommitFileLockUpdate(lockUpdate);
		FileLockHelper = null;
	}

	public void WaitForPendingUpdatesToFinish()
	{
		if (_cobaltStorage != null)
		{
			_cobaltStorage.WaitForPendingUpdatesToFinish();
		}
	}

	public override void Rename(string newFileName, string destinationFolderResourceId, LockId? lockId, ArrayGuid? originatorId)
	{
		SPFile spFile = _spFile;
		if (spFile.LockType != SPFile.SPLockType.None)
		{
			if (!lockId.HasValue || !lockId.Value.Equals(new LockId(spFile.LockId)))
			{
				throw new ErrorException(ErrorValue.FileAlreadyLockedOnServer);
			}
		}
		else if (lockId.HasValue)
		{
			throw new ErrorException(ErrorValue.FileNotLockedOnServer2);
		}
		string path;
		if (!string.IsNullOrEmpty(newFileName))
		{
			if (!IsValidName(newFileName))
			{
				throw new ErrorException(ErrorValue.InvalidArgument);
			}
			path = newFileName;
		}
		else
		{
			path = spFile.Name;
		}
		SPFolder sPFolder = (string.IsNullOrEmpty(destinationFolderResourceId) ? spFile.ParentFolder : SyncUtils.SPFolderFromResourceId(spFile.Web, destinationFolderResourceId));
		SPResourcePath newUrl = SPResourcePath.Concat(sPFolder.Path, SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(path));
		spFile.MoveCopyInternal(newUrl, (MoveUrlFlags)256, requireWebFilePermission: true, null, originatorId.HasValue ? ((Guid)originatorId.Value) : Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
		spFile.GenerateAndGetHash(out var _, out var _, out var _, out var _);
	}

	private static bool IsValidName(string name)
	{
		return name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1;
	}

	public override void Delete(LockId? lockId)
	{
		_spFile.Delete();
	}

	public override void RefreshCoherentView()
	{
		base.RefreshCoherentView();
		_fileCheckOutInfo = null;
		_fileCheckOutInfoRetrieved = false;
		_fileLock = null;
		_fileLockRetrieved = false;
		_fileLockHelper = null;
		_editorsTableHelper = null;
		_conciseFileInfo = ConciseFileInfo.Get(_spFile);
	}

	public override void ExecuteQuery(IEnumerable<HostFileQuery> queries)
	{
		foreach (HostFileQuery query in queries)
		{
			if (query is QueryEditorsTable)
			{
				QueryEditorsTable queryEditorsTable = query as QueryEditorsTable;
				if (queryEditorsTable.EditorsTable == null)
				{
					queryEditorsTable.EditorsTable = EditorsTableHelper.GetEditorsTable();
					queryEditorsTable.ChangeWaterline = EditorsTableHelper.GetChangeWaterline();
				}
				continue;
			}
			if (query is QueryFileLock)
			{
				QueryFileLock queryFileLock = query as QueryFileLock;
				if (!_fileLockRetrieved)
				{
					_fileLock = FileLockHelper.GetFileLock();
					_fileLockRetrieved = true;
				}
				queryFileLock.FileLock = _fileLock;
				continue;
			}
			if (query is QueryFileCheckOutInfo)
			{
				QueryFileCheckOutInfo queryFileCheckOutInfo = query as QueryFileCheckOutInfo;
				if (!_fileCheckOutInfoRetrieved)
				{
					_fileCheckOutInfo = HostFileHelper.GetFileCheckOutInfo(_spFile);
					_fileCheckOutInfoRetrieved = true;
				}
				queryFileCheckOutInfo.FileCheckOutInfo = _fileCheckOutInfo;
				continue;
			}
			throw new NotSupportedException();
		}
	}

	public override void ExecuteQuery(IEnumerable<HostMetadataStore.Query> queries)
	{
		throw new NotImplementedException();
	}

	public override HostFileUpdate CreateUpdate(FilePartitionId filePartitionId)
	{
		return new SPHostFileUpdate(this, filePartitionId, _spFile);
	}

	public override CobaltStorage GetCobaltStorage()
	{
		if (SPBITSSession.IsParallelFileUploadEnabled)
		{
			if (_cobaltStorage == null)
			{
				_cobaltStorage = new SPCobaltStorage(_conciseFileInfo, _sqlSession, _spWeb, _spFile);
			}
			return _cobaltStorage;
		}
		return new SPCobaltStorage(_conciseFileInfo, _sqlSession, _spWeb, _spFile);
	}

	public override Cobalt.RequestProcessor WrapRequestProcessor(Cobalt.RequestProcessor requestProcessor)
	{
		return new SPRequestExaminer(requestProcessor, ConciseFileInfo.Get(_spFile), _spFile);
	}
}
