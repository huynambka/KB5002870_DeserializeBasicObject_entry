using System;
using System.IO;
using System.Runtime.InteropServices;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal static class CrudProcessor
{
	internal enum BITsCommand
	{
		NoSet,
		BITsCreate,
		BITsUpdate,
		BITsCommit,
		BITsCancel,
		BITSEnsure,
		BITSQuery
	}

	public class RequestContext
	{
		private SPList m_list;

		private Func<SPList> m_lazyLoadList;

		public string CallingMethodOrCommand { get; private set; }

		public SPList List
		{
			get
			{
				if (m_list == null && m_lazyLoadList != null)
				{
					m_list = m_lazyLoadList();
				}
				return m_list;
			}
			private set
			{
				m_list = value;
			}
		}

		internal Func<SPList> LazyLoadList
		{
			set
			{
				m_lazyLoadList = value;
			}
		}

		public string ResourceETag { get; set; }

		public string ResourceID { get; set; }

		public SyncItemType ItemType { get; set; }

		public string ParentResourceID { get; set; }

		public SPResourcePath RelationshipName { get; set; }

		internal SyncRequestContext SyncRequestContext { get; private set; }

		internal CrudUpdateType CrudUpdateType { get; set; }

		internal SPFolder ParentFolder { get; set; }

		public RequestContext(string callingMethodOrCommand, SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
		{
			CallingMethodOrCommand = callingMethodOrCommand;
			List = list;
			if (clientChange != null)
			{
				ResourceETag = clientChange.ETag;
				ResourceID = clientChange.ResourceID;
				ParentResourceID = clientChange.ParentResourceID;
				RelationshipName = clientChange.RelationshipName;
				ItemType = clientChange.ItemType;
			}
			SyncRequestContext = syncRequestContext;
		}

		public RequestContext(BITsCommand bitsCommand, SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
			: this(bitsCommand.ToString(), list, clientChange, syncRequestContext)
		{
		}
	}

	internal class BitsProcessingContext
	{
		public SPFile File { get; set; }

		public Guid SessionId { get; set; }

		public BitsProcessingContext()
		{
		}

		public BitsProcessingContext(Guid bitsSessionId)
			: this(bitsSessionId, null)
		{
		}

		public BitsProcessingContext(Guid bitsSessionId, SPFile file)
		{
			SessionId = bitsSessionId;
			File = file;
		}
	}

	public static void ProcessChangeWithExceptionHandler(RequestContext requestContext, ref WriteStatus writeStatus, Action fn, Action postProcessHandler)
	{
		int? num = null;
		try
		{
			num = SyncUtils.GetErrorHandlingHint();
			SyncUtils.SetErrorHandlingHint(1);
			fn();
		}
		catch (SPBITSSessionNotFoundException ex)
		{
			writeStatus = WriteStatus.UploadSessionNotFound;
			ULS.SendTraceTag(4485326u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPBITSSessionNotFoundException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex);
		}
		catch (SPBITSSessionInProgressException ex2)
		{
			writeStatus = WriteStatus.UploadSessionInProgress;
			ULS.SendTraceTag(4485327u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPBITSSessionInProgressException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex2);
		}
		catch (SPBITSMissingRangeException ex3)
		{
			writeStatus = WriteStatus.UploadSessionIncomplete;
			ULS.SendTraceTag(4485328u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPBITSMissingRangeException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex3);
		}
		catch (SyncResourceAlreadyExistsException ex4)
		{
			writeStatus = ex4.ItemExistsStatus;
			ULS.SendTraceTag(4485316u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncResourceAlreadyExistsException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex4);
		}
		catch (SyncInvalidResourceTypeException ex5)
		{
			writeStatus = WriteStatus.BadArgument;
			ULS.SendTraceTag(4485317u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncInvalidResourceTypeException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex5);
		}
		catch (SyncParentResourceNotFoundException ex6)
		{
			writeStatus = WriteStatus.ItemDoesNotExist;
			ULS.SendTraceTag(4485318u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncParentResourceNotFoundException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex6);
		}
		catch (SyncResourceNotFoundException ex7)
		{
			writeStatus = WriteStatus.ItemDoesNotExist;
			ULS.SendTraceTag(4485319u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncResoureNotFoundException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex7);
		}
		catch (SyncBitsCommitErrorException ex8)
		{
			writeStatus = ex8.WriteStatus;
			ULS.SendTraceTag(6054357u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncBitsCommitErrorException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex8);
		}
		catch (SyncInvalidRootFolderOperationException ex9)
		{
			writeStatus = WriteStatus.AccessDenied;
			ULS.SendTraceTag(4801561u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncInvalidRootFolderOperationException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex9);
		}
		catch (SyncArgumentOutOfRangeException ex10)
		{
			writeStatus = WriteStatus.ItemDoesNotExist;
			ULS.SendTraceTag(4485320u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SyncArgumentOutOfRangeException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex10);
		}
		catch (SyncBadRequestException ex11)
		{
			if (writeStatus == WriteStatus.Unknown)
			{
				writeStatus = WriteStatus.BadArgument;
			}
			ULS.SendTraceTag(4485281u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncBadRequestException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex11);
		}
		catch (SyncServerException ex12)
		{
			writeStatus = ((writeStatus == WriteStatus.Success) ? WriteStatus.InternalError : writeStatus);
			ULS.SendTraceTag(4485321u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SyncServerException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex12);
		}
		catch (SyncException ex13)
		{
			writeStatus = WriteStatus.InternalError;
			if (ex13.ErrorCode == 3011)
			{
				writeStatus = WriteStatus.VersionNumberDoesNotMatch;
				ULS.SendTraceTag(4985606u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.ListVersionConflict) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}], Exception[{4}].", requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag, ex13);
			}
			else if (ex13.ErrorCode == 3012)
			{
				writeStatus = WriteStatus.ContainerNotEmpty;
				ULS.SendTraceTag(4985607u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.DeleteFolderWithSubWebs) Folder has children; DeleteIfEmpty failed for {1} with {2}. Exception: {3}.", requestContext.CallingMethodOrCommand, requestContext.ResourceID, requestContext.ResourceETag, ex13);
			}
			else if (ex13.SyncError == 4001)
			{
				writeStatus = WriteStatus.VersionNumberDoesNotMatch;
				ULS.SendTraceTag(4801612u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.ETagMissMatch) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}], Exception[{4}].", requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag, ex13);
			}
			else if (ex13.SyncError == 3033)
			{
				if (!SyncUtils.IsMacBetaClient(requestContext.SyncRequestContext.UserAgentVersion, requestContext.SyncRequestContext.UserAgentType))
				{
					writeStatus = WriteStatus.DocumentCheckedOut;
				}
				ULS.SendTraceTag(16835985u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.DocumentCheckedOut) WriteStatus[{1}] Exception[{2}]", requestContext.CallingMethodOrCommand, writeStatus, ex13);
			}
			else if (ex13.SyncError == 3015)
			{
				writeStatus = WriteStatus.InsufficientSpaceAvailable;
				ULS.SendTraceTag(19018949u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.InsufficientSpace) Exception[{1}]", requestContext.CallingMethodOrCommand, ex13);
			}
			else if (ex13.SyncError == 4022)
			{
				writeStatus = WriteStatus.Retry;
				ULS.SendTraceTag(20305183u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.ConcurrentUpdateConflict) Exception[{1}]", requestContext.CallingMethodOrCommand, ex13);
			}
			else
			{
				ULS.SendTraceTag(4801562u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SyncException Unknown Exception: {1}", requestContext.CallingMethodOrCommand, ex13);
			}
		}
		catch (ErrorException ex14)
		{
			if (ex14.Error != null && ex14.Error.ChainedError != null && ex14.Error.ChainedError is HResultError && (((HResultError)ex14.Error.ChainedError).ErrorValue == 2147942438u || ((HResultError)ex14.Error.ChainedError).ErrorValue == 2164392044u))
			{
				ULS.SendTraceTag(6350280u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", requestContext.CallingMethodOrCommand, ex14);
				writeStatus = WriteStatus.Retry;
			}
			else if (ex14.Error != null && ex14.Error.ChainedError != null && ex14.Error.ChainedError is Error && ((Error)ex14.Error.ChainedError).RawErrorValue == 65023)
			{
				ULS.SendTraceTag(22619738u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", requestContext.CallingMethodOrCommand, ex14);
				writeStatus = WriteStatus.MinorVersionLimitExceeded;
			}
			else if (ex14.Error != null && ex14.Error.ChainedError != null && ex14.Error.ChainedError is HResultError && ((HResultError)ex14.Error.ChainedError).ErrorValue == 2164392120u)
			{
				ULS.SendTraceTag(25211272u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", requestContext.CallingMethodOrCommand, ex14);
				writeStatus = WriteStatus.IrmRejected;
			}
			else
			{
				ULS.SendTraceTag(6132486u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", requestContext.CallingMethodOrCommand, ex14);
				writeStatus = HandleCobaltError(ex14.Error.RawErrorValue, requestContext);
			}
		}
		catch (SPException ex15)
		{
			writeStatus = WriteStatus.InternalError;
			switch (ex15.ErrorCode)
			{
			case -2130247161:
				writeStatus = WriteStatus.VersionNumberDoesNotMatch;
				ULS.SendTraceTag(4801565u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_REMOVE_FILE) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}]", requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag);
				return;
			case -2130246326:
				writeStatus = WriteStatus.VersionNumberDoesNotMatch;
				ULS.SendTraceTag(4801566u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_LIST_VERSION_CONFLICT) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}]", requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag);
				return;
			case -2130575305:
				writeStatus = WriteStatus.VersionNumberDoesNotMatch;
				ULS.SendTraceTag(4485330u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_MD_VERSION_CONFLICT) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}]", requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag);
				return;
			case -2130245305:
				writeStatus = WriteStatus.ContainerNotEmpty;
				ULS.SendTraceTag(4801567u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_CANT_DELETE_FOLDER_WITH_SUBWEBS) Folder has children; DeleteIfEmpty failed for {1} with {2}", requestContext.CallingMethodOrCommand, requestContext.ResourceID, requestContext.ResourceETag);
				return;
			case -2130575257:
				writeStatus = SyncUtils.GetItemExistsStatus(requestContext);
				ULS.SendTraceTag(4801568u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_DOCALREADYEXISTS) Item Already Exists for {1} type {2}", requestContext.CallingMethodOrCommand, requestContext.ResourceID, requestContext.ItemType);
				return;
			case -2130247142:
				writeStatus = WriteStatus.ParentDidNotSucceed;
				ULS.SendTraceTag(4801569u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_DIR_GONE) Target directory gone, Target {1}", requestContext.CallingMethodOrCommand, requestContext.ResourceID);
				return;
			case -2130575306:
				writeStatus = WriteStatus.DocumentCheckedOut;
				ULS.SendTraceTag(18659288u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException ({1}) Item is checked out. ResourceID:[{2}]", requestContext.CallingMethodOrCommand, ex15.ErrorCode, requestContext.ResourceID);
				return;
			case -2147018894:
			case -2147018887:
				writeStatus = WriteStatus.LockMismatch;
				ULS.SendTraceTag(4801570u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException ({1}) Items is locked. ResourceID:[{2}]", requestContext.CallingMethodOrCommand, ex15.ErrorCode, requestContext.ResourceID);
				return;
			case 2147024684:
				writeStatus = WriteStatus.AccessDenied;
				if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
				{
					writeStatus = WriteStatus.ServiceReadOnly;
				}
				ULS.SendTraceTag(5247315u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (COBALT_HRESULT_FILEUNAUTHORIZEDACCESS) WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex15);
				return;
			case -2130575312:
				if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
				{
					writeStatus = WriteStatus.ServiceReadOnly;
				}
				else if (SyncUtils.GetItemExistsStatus(requestContext) == WriteStatus.FileAlreadyExists)
				{
					writeStatus = WriteStatus.FileAlreadyExists;
				}
				else if (requestContext.ItemType == SyncItemType.Folder && (requestContext.CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename) || requestContext.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove)))
				{
					writeStatus = WriteStatus.PathIsTooLong;
				}
				ULS.SendTraceTag(4801614u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (COM_MISSING_FILE_OR_INVALID_FILE_NAME): WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex15);
				return;
			case -2146232832:
				writeStatus = WriteStatus.ItemDoesNotExist;
				ULS.SendTraceTag(5001825u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (ItemGoneNoLongerFoundInDocLib) SPListItem no longer found {1} type {2}", requestContext.CallingMethodOrCommand, requestContext.ResourceID, writeStatus, ex15);
				return;
			case -2147023080:
				writeStatus = WriteStatus.InsufficientSpaceAvailable;
				ULS.SendTraceTag(5247316u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (ERROR_NOT_ENOUGH_QUOTA) WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex15);
				return;
			case -2130245246:
				writeStatus = WriteStatus.InternalError;
				ULS.SendTraceTag(5629088u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SPException (V_COBALT_ERROR) WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex15);
				return;
			case -2130575338:
				writeStatus = WriteStatus.ItemDoesNotExist;
				ULS.SendTraceTag(5620438u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_LISTITEMDELETED) List item {1} is deleted: WriteStatus=[{2}] : {3}", requestContext.CallingMethodOrCommand, requestContext.ResourceID, writeStatus, ex15);
				return;
			case -2130245263:
				writeStatus = WriteStatus.BadArgument;
				ULS.SendTraceTag(5825554u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_NO_RENAME_TO_THICKET_FOLDER) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2147024682:
				writeStatus = WriteStatus.CannotMoveThickets;
				ULS.SendTraceTag(18372805u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_NO_THICKET_MOVE) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2146232060:
				writeStatus = WriteStatus.Retry;
				ULS.SendTraceTag(6150174u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (HR_GENERIC_SQL_ERROR) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2130245249:
				writeStatus = WriteStatus.RelationshipNameAlreadyExists;
				ULS.SendTraceTag(6170308u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_URL_NAME_CONFLICT) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2130575245:
				writeStatus = WriteStatus.InvalidCharactersInRelationshipName;
				ULS.SendTraceTag(6423774u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (TP_E_BAD_CHARS_IN_URL) Exception: {0}", ex15);
				return;
			case -2147221018:
				writeStatus = WriteStatus.InvalidFileType;
				ULS.SendTraceTag(17367507u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (V_HRESULT_BAD_FILETYPE) Exception: {0}", ex15);
				return;
			case -2147024816:
				writeStatus = WriteStatus.ItemAlreadyExists;
				ULS.SendTraceTag(17658628u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (V_HRESULT_FILE_EXISTS) Exception: {0}", ex15);
				return;
			case -2130246213:
				writeStatus = WriteStatus.Retry;
				ULS.SendTraceTag(18477267u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (V_DEADLOCK_ERROR) Exception: {0}", ex15);
				return;
			case -2147024742:
				writeStatus = WriteStatus.MinorVersionLimitExceeded;
				ULS.SendTraceTag(18691738u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_OFFNET_TOO_MANY_MINORVERSIONS) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2147024860:
				writeStatus = WriteStatus.ChildItemCountExceeded;
				ULS.SendTraceTag(19720419u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (ERROR_SHARING_BUFFER_EXCEEDED) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2130575223:
				writeStatus = WriteStatus.CancelledByEventReceiver;
				ULS.SendTraceTag(23454090u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_CANCELLED_BY_EVENT_HANDLER) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			case -2130575176:
				writeStatus = WriteStatus.IrmRejected;
				ULS.SendTraceTag(25211273u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_IRM_Rejected) Exception: {1}", requestContext.CallingMethodOrCommand, ex15);
				return;
			}
			if (IsCobaltError(ex15.ErrorCode))
			{
				ULS.SendTraceTag(6132487u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ProcessChangeWithExceptionHandler:{0}- SPException (Cobalt Error: {1}) Exception: [{2}]. NativeStackTrace: [{3}]", requestContext.CallingMethodOrCommand, ex15.ErrorCode, ex15, ex15.NativeStackTrace);
				writeStatus = HandleCobaltError(ex15.ErrorCode, requestContext);
			}
			else
			{
				writeStatus = WriteStatus.InternalError;
				ULS.SendTraceTag(4801600u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SPException (InternalError: {1}) Exception: [{2}]. NativeStackTrace: [{3}]", requestContext.CallingMethodOrCommand, ex15.ErrorCode, ex15, ex15.NativeStackTrace);
			}
		}
		catch (FileNotFoundException ex16)
		{
			writeStatus = WriteStatus.ItemDoesNotExist;
			ULS.SendTraceTag(5001826u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) FileNotFoundException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex16);
		}
		catch (DirectoryNotFoundException ex17)
		{
			writeStatus = WriteStatus.ParentDidNotSucceed;
			ULS.SendTraceTag(17613263u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) DirectoryNotFoundException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex17);
		}
		catch (PathTooLongException ex18)
		{
			writeStatus = WriteStatus.PathIsTooLong;
			ULS.SendTraceTag(6428615u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) PathTooLongException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex18);
		}
		catch (UnauthorizedAccessException ex19)
		{
			writeStatus = WriteStatus.AccessDenied;
			if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
			{
				writeStatus = WriteStatus.ServiceReadOnly;
			}
			ULS.SendTraceTag(4485323u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) UnauthorizedAccessException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex19);
		}
		catch (COMException ex20)
		{
			int errorCode = ex20.ErrorCode;
			if (errorCode == -2130575252)
			{
				writeStatus = WriteStatus.Retry;
				ULS.SendTraceTag(6333651u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) COMException: WriteStatus=[{1}] : {2}", requestContext.CallingMethodOrCommand, writeStatus, ex20);
				return;
			}
			ULS.SendTraceTag(6333652u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ProcessChangeWithExceptionHandler{0}- Unknown (COMException): {1}", requestContext.CallingMethodOrCommand, ex20);
			throw;
		}
		catch (Exception ex21)
		{
			writeStatus = WriteStatus.Unknown;
			ULS.SendTraceTag(4801601u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ProcessChangeWithExceptionHandler{0}- UnHandled (Exception) Unknown Exception: {1}", requestContext.CallingMethodOrCommand, ex21);
			throw;
		}
		finally
		{
			postProcessHandler?.Invoke();
			if (num.HasValue)
			{
				SyncUtils.SetErrorHandlingHint(num.Value);
			}
		}
	}

	private static bool IsCobaltError(int hresult)
	{
		return (0xA0CB0000u & hresult) == 2697658368u;
	}

	private static WriteStatus HandleCobaltError(int cobaltHResultOrErrorCode, RequestContext requestContext)
	{
		WriteStatus writeStatus;
		switch (cobaltHResultOrErrorCode & 0xFFFF)
		{
		case 83:
			writeStatus = WriteStatus.AccessDenied;
			if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
			{
				writeStatus = WriteStatus.ServiceReadOnly;
			}
			ULS.SendTraceTag(4801563u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_RAW_FILEUNAUTHORIZEDACCESS): WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		case 68:
			writeStatus = WriteStatus.InsufficientSpaceAvailable;
			ULS.SendTraceTag(4801571u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (ERROR_NOT_ENOUGH_QUOTA): WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		case 40:
			writeStatus = WriteStatus.Retry;
			ULS.SendTraceTag(5629398u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_STORE_BUSY_RETRY_LATER) WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		case 82:
			writeStatus = WriteStatus.ItemDoesNotExist;
			ULS.SendTraceTag(6350281u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_FILE_NOT_FOUND) WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		case 127:
			writeStatus = WriteStatus.ParentDidNotSucceed;
			ULS.SendTraceTag(6350282u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_PATH_NOT_FOUND) WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		case 65023:
			writeStatus = WriteStatus.MinorVersionLimitExceeded;
			ULS.SendTraceTag(18691739u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_RAW_MINORVERSIONLIMIT) WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		case 80:
			writeStatus = WriteStatus.FileTooLarge;
			ULS.SendTraceTag(22410830u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_RAW_FILETOOLARGE) WriteStatus=[{1}]", requestContext.CallingMethodOrCommand, writeStatus);
			break;
		default:
			writeStatus = WriteStatus.InternalError;
			ULS.SendTraceTag(4801564u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "HandleCobaltError:{0}- (Unknown) RawErrorValue[{1}]", requestContext.CallingMethodOrCommand, cobaltHResultOrErrorCode);
			break;
		}
		return writeStatus;
	}

	public static WriteStatus ProcessBITsRequestWithExceptionHandler(RequestContext requestContext, BitsProcessingContext bitsContext, Func<WriteStatus> fn)
	{
		WriteStatus writeStatus = WriteStatus.Unknown;
		ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
		{
			writeStatus = fn();
		}, delegate
		{
			if (writeStatus != WriteStatus.Success)
			{
				ULS.SendTraceTag(4801621u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ProcessBITsRequestWithExceptionHandler:{0} - WriteStatus=[{1}], FileUniqueID=[{2}], FragmentID=[{3}]", requestContext.CallingMethodOrCommand, writeStatus, (bitsContext.File != null) ? SyncUtils.ToString(bitsContext.File.UniqueId) : "null", SyncUtils.ToString(bitsContext.SessionId));
			}
		});
		return writeStatus;
	}
}
