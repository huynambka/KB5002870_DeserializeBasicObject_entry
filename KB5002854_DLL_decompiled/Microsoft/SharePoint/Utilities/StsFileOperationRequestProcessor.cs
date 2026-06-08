using System;
using System.IO;
using Cobalt;
using Cobalt.Base;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class StsFileOperationRequestProcessor : RequestExecutor
{
	private SPFile m_spFile;

	public SPFile SpFile
	{
		get
		{
			return m_spFile;
		}
		set
		{
			m_spFile = value;
		}
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.FileOperation;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (m_spFile == null)
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason));
			return;
		}
		try
		{
			RenameFileRequest renameFileRequest = request as RenameFileRequest;
			DeleteFileRequest deleteFileRequest = request as DeleteFileRequest;
			if (renameFileRequest != null)
			{
				HandleRename(renameFileRequest, m_spFile);
			}
			else if (deleteFileRequest != null)
			{
				HandleDelete(deleteFileRequest, m_spFile);
			}
			else
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
			}
		}
		catch (FileNotFoundException)
		{
			request.SetCompletedWithError(new Error(ErrorValue.FileNotFound));
		}
		catch (UnauthorizedAccessException ex2)
		{
			request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError(m_spFile.Web.Site, request), ex2.Message));
		}
		catch (ErrorException ex3)
		{
			request.SetCompletedWithError(ex3.Error);
		}
		catch (Exception e)
		{
			HostServices.Instance.CompleteRequestWithError(request, e);
		}
	}

	private static void HandleRename(RenameFileRequest request, SPFile spFile)
	{
		request.Output = new RenameFileRequest.OutputType();
		if (spFile.LockType != SPFile.SPLockType.None)
		{
			if (!request.Input.LockId.HasValue || !request.Input.LockId.Value.Equals(new LockId(spFile.LockId)))
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileAlreadyLockedOnServer));
				return;
			}
		}
		else if (request.Input.LockId.HasValue)
		{
			request.SetCompletedWithError(new Error(ErrorValue.FileNotLockedOnServer2));
			return;
		}
		string path;
		if (!string.IsNullOrEmpty(request.Input.NewFilename))
		{
			if (!IsValidName(request.Input.NewFilename))
			{
				request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument));
				return;
			}
			path = request.Input.NewFilename;
		}
		else
		{
			path = spFile.Name;
		}
		SPFolder sPFolder;
		if (!string.IsNullOrEmpty(request.Input.DestinationFolderResourceId))
		{
			try
			{
				sPFolder = SyncUtils.SPFolderFromResourceId(spFile.Web, request.Input.DestinationFolderResourceId);
			}
			catch (FormatException)
			{
				request.SetCompletedWithError(new Error(ErrorValue.InvalidResourceIdFormat));
				return;
			}
		}
		else
		{
			sPFolder = spFile.ParentFolder;
		}
		SPResourcePath newUrl = SPResourcePath.Concat(sPFolder.Path, SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(path));
		spFile.MoveCopyInternal(newUrl, (MoveUrlFlags)256, requireWebFilePermission: true, null, request.Input.OriginatorId.HasValue ? ((Guid)request.Input.OriginatorId.Value) : Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
		spFile.GenerateAndGetHash(out var _, out var _, out var _, out var _);
		request.SetCompletedSuccessfully();
	}

	private static void HandleDelete(DeleteFileRequest request, SPFile spFile)
	{
		spFile.Delete();
		request.SetCompletedSuccessfully();
	}

	private static bool IsValidName(string name)
	{
		return name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1;
	}
}
