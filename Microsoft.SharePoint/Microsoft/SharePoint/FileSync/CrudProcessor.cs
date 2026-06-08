using System;
using System.IO;
using System.Runtime.InteropServices;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003448 RID: 13384
	internal static class CrudProcessor
	{
		// Token: 0x0601F33C RID: 127804 RVA: 0x00ABC4E8 File Offset: 0x00ABA6E8
		public static void ProcessChangeWithExceptionHandler(CrudProcessor.RequestContext requestContext, ref WriteStatus writeStatus, Action fn, Action postProcessHandler)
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
				ULS.SendTraceTag(4485326U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPBITSSessionNotFoundException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex });
			}
			catch (SPBITSSessionInProgressException ex2)
			{
				writeStatus = WriteStatus.UploadSessionInProgress;
				ULS.SendTraceTag(4485327U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPBITSSessionInProgressException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex2 });
			}
			catch (SPBITSMissingRangeException ex3)
			{
				writeStatus = WriteStatus.UploadSessionIncomplete;
				ULS.SendTraceTag(4485328U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPBITSMissingRangeException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex3 });
			}
			catch (SyncResourceAlreadyExistsException ex4)
			{
				writeStatus = ex4.ItemExistsStatus;
				ULS.SendTraceTag(4485316U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncResourceAlreadyExistsException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex4 });
			}
			catch (SyncInvalidResourceTypeException ex5)
			{
				writeStatus = WriteStatus.BadArgument;
				ULS.SendTraceTag(4485317U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncInvalidResourceTypeException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex5 });
			}
			catch (SyncParentResourceNotFoundException ex6)
			{
				writeStatus = WriteStatus.ItemDoesNotExist;
				ULS.SendTraceTag(4485318U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncParentResourceNotFoundException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex6 });
			}
			catch (SyncResourceNotFoundException ex7)
			{
				writeStatus = WriteStatus.ItemDoesNotExist;
				ULS.SendTraceTag(4485319U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncResoureNotFoundException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex7 });
			}
			catch (SyncBitsCommitErrorException ex8)
			{
				writeStatus = ex8.WriteStatus;
				ULS.SendTraceTag(6054357U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncBitsCommitErrorException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex8 });
			}
			catch (SyncInvalidRootFolderOperationException ex9)
			{
				writeStatus = WriteStatus.AccessDenied;
				ULS.SendTraceTag(4801561U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncInvalidRootFolderOperationException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex9 });
			}
			catch (SyncArgumentOutOfRangeException ex10)
			{
				writeStatus = WriteStatus.ItemDoesNotExist;
				ULS.SendTraceTag(4485320U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SyncArgumentOutOfRangeException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex10 });
			}
			catch (SyncBadRequestException ex11)
			{
				if (writeStatus == WriteStatus.Unknown)
				{
					writeStatus = WriteStatus.BadArgument;
				}
				ULS.SendTraceTag(4485281U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SyncBadRequestException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex11 });
			}
			catch (SyncServerException ex12)
			{
				writeStatus = ((writeStatus == WriteStatus.Success) ? WriteStatus.InternalError : writeStatus);
				ULS.SendTraceTag(4485321U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SyncServerException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex12 });
			}
			catch (SyncException ex13)
			{
				writeStatus = WriteStatus.InternalError;
				if (ex13.ErrorCode == 3011)
				{
					writeStatus = WriteStatus.VersionNumberDoesNotMatch;
					ULS.SendTraceTag(4985606U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.ListVersionConflict) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}], Exception[{4}].", new object[] { requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag, ex13 });
				}
				else if (ex13.ErrorCode == 3012)
				{
					writeStatus = WriteStatus.ContainerNotEmpty;
					ULS.SendTraceTag(4985607U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.DeleteFolderWithSubWebs) Folder has children; DeleteIfEmpty failed for {1} with {2}. Exception: {3}.", new object[] { requestContext.CallingMethodOrCommand, requestContext.ResourceID, requestContext.ResourceETag, ex13 });
				}
				else if (ex13.SyncError == 4001)
				{
					writeStatus = WriteStatus.VersionNumberDoesNotMatch;
					ULS.SendTraceTag(4801612U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.ETagMissMatch) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}], Exception[{4}].", new object[] { requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag, ex13 });
				}
				else if (ex13.SyncError == 3033)
				{
					if (!SyncUtils.IsMacBetaClient(requestContext.SyncRequestContext.UserAgentVersion, requestContext.SyncRequestContext.UserAgentType))
					{
						writeStatus = WriteStatus.DocumentCheckedOut;
					}
					ULS.SendTraceTag(16835985U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.DocumentCheckedOut) WriteStatus[{1}] Exception[{2}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex13 });
				}
				else if (ex13.SyncError == 3015)
				{
					writeStatus = WriteStatus.InsufficientSpaceAvailable;
					ULS.SendTraceTag(19018949U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.InsufficientSpace) Exception[{1}]", new object[] { requestContext.CallingMethodOrCommand, ex13 });
				}
				else if (ex13.SyncError == 4022)
				{
					writeStatus = WriteStatus.Retry;
					ULS.SendTraceTag(20305183U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (SyncErrorCode.ConcurrentUpdateConflict) Exception[{1}]", new object[] { requestContext.CallingMethodOrCommand, ex13 });
				}
				else
				{
					ULS.SendTraceTag(4801562U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SyncException Unknown Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex13 });
				}
			}
			catch (ErrorException ex14)
			{
				if (ex14.Error != null && ex14.Error.ChainedError != null && ex14.Error.ChainedError is HResultError && (((HResultError)ex14.Error.ChainedError).ErrorValue == 2147942438U || ((HResultError)ex14.Error.ChainedError).ErrorValue == 2164392044U))
				{
					ULS.SendTraceTag(6350280U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", new object[] { requestContext.CallingMethodOrCommand, ex14 });
					writeStatus = WriteStatus.Retry;
				}
				else if (ex14.Error != null && ex14.Error.ChainedError != null && ex14.Error.ChainedError is Error && ((Error)ex14.Error.ChainedError).RawErrorValue == 65023)
				{
					ULS.SendTraceTag(22619738U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", new object[] { requestContext.CallingMethodOrCommand, ex14 });
					writeStatus = WriteStatus.MinorVersionLimitExceeded;
				}
				else if (ex14.Error != null && ex14.Error.ChainedError != null && ex14.Error.ChainedError is HResultError && ((HResultError)ex14.Error.ChainedError).ErrorValue == 2164392120U)
				{
					ULS.SendTraceTag(25211272U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", new object[] { requestContext.CallingMethodOrCommand, ex14 });
					writeStatus = WriteStatus.IrmRejected;
				}
				else
				{
					ULS.SendTraceTag(6132486U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ProcessChangeWithExceptionHandler:{0}- Cobalt.ErrorException: {1}", new object[] { requestContext.CallingMethodOrCommand, ex14 });
					writeStatus = CrudProcessor.HandleCobaltError(ex14.Error.RawErrorValue, requestContext);
				}
			}
			catch (SPException ex15)
			{
				writeStatus = WriteStatus.InternalError;
				int num2 = ex15.ErrorCode;
				if (num2 <= -2130575305)
				{
					if (num2 <= -2147023080)
					{
						if (num2 <= -2147024816)
						{
							if (num2 == -2147221018)
							{
								writeStatus = WriteStatus.InvalidFileType;
								ULS.SendTraceTag(17367507U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (V_HRESULT_BAD_FILETYPE) Exception: {0}", new object[] { ex15 });
								goto IL_119A;
							}
							if (num2 == -2147024860)
							{
								writeStatus = WriteStatus.ChildItemCountExceeded;
								ULS.SendTraceTag(19720419U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (ERROR_SHARING_BUFFER_EXCEEDED) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
								goto IL_119A;
							}
							if (num2 == -2147024816)
							{
								writeStatus = WriteStatus.ItemAlreadyExists;
								ULS.SendTraceTag(17658628U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (V_HRESULT_FILE_EXISTS) Exception: {0}", new object[] { ex15 });
								goto IL_119A;
							}
						}
						else
						{
							if (num2 == -2147024742)
							{
								writeStatus = WriteStatus.MinorVersionLimitExceeded;
								ULS.SendTraceTag(18691738U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_OFFNET_TOO_MANY_MINORVERSIONS) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
								goto IL_119A;
							}
							if (num2 == -2147024682)
							{
								writeStatus = WriteStatus.CannotMoveThickets;
								ULS.SendTraceTag(18372805U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_NO_THICKET_MOVE) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
								goto IL_119A;
							}
							if (num2 == -2147023080)
							{
								writeStatus = WriteStatus.InsufficientSpaceAvailable;
								ULS.SendTraceTag(5247316U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (ERROR_NOT_ENOUGH_QUOTA) WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex15 });
								goto IL_119A;
							}
						}
					}
					else if (num2 <= -2146232832)
					{
						if (num2 == -2147018894 || num2 == -2147018887)
						{
							writeStatus = WriteStatus.LockMismatch;
							ULS.SendTraceTag(4801570U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException ({1}) Items is locked. ResourceID:[{2}]", new object[] { requestContext.CallingMethodOrCommand, ex15.ErrorCode, requestContext.ResourceID });
							goto IL_119A;
						}
						if (num2 == -2146232832)
						{
							writeStatus = WriteStatus.ItemDoesNotExist;
							ULS.SendTraceTag(5001825U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (ItemGoneNoLongerFoundInDocLib) SPListItem no longer found {1} type {2}", new object[] { requestContext.CallingMethodOrCommand, requestContext.ResourceID, writeStatus, ex15 });
							goto IL_119A;
						}
					}
					else if (num2 <= -2130575338)
					{
						if (num2 == -2146232060)
						{
							writeStatus = WriteStatus.Retry;
							ULS.SendTraceTag(6150174U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (HR_GENERIC_SQL_ERROR) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
							goto IL_119A;
						}
						if (num2 == -2130575338)
						{
							writeStatus = WriteStatus.ItemDoesNotExist;
							ULS.SendTraceTag(5620438U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_LISTITEMDELETED) List item {1} is deleted: WriteStatus=[{2}] : {3}", new object[] { requestContext.CallingMethodOrCommand, requestContext.ResourceID, writeStatus, ex15 });
							goto IL_119A;
						}
					}
					else
					{
						if (num2 == -2130575312)
						{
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
							ULS.SendTraceTag(4801614U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (COM_MISSING_FILE_OR_INVALID_FILE_NAME): WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex15 });
							goto IL_119A;
						}
						switch (num2)
						{
						case -2130575306:
							writeStatus = WriteStatus.DocumentCheckedOut;
							ULS.SendTraceTag(18659288U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException ({1}) Item is checked out. ResourceID:[{2}]", new object[] { requestContext.CallingMethodOrCommand, ex15.ErrorCode, requestContext.ResourceID });
							goto IL_119A;
						case -2130575305:
							writeStatus = WriteStatus.VersionNumberDoesNotMatch;
							ULS.SendTraceTag(4485330U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_MD_VERSION_CONFLICT) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}]", new object[] { requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag });
							goto IL_119A;
						}
					}
				}
				else if (num2 <= -2130247142)
				{
					if (num2 <= -2130575223)
					{
						if (num2 == -2130575257)
						{
							writeStatus = SyncUtils.GetItemExistsStatus(requestContext);
							ULS.SendTraceTag(4801568U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_DOCALREADYEXISTS) Item Already Exists for {1} type {2}", new object[] { requestContext.CallingMethodOrCommand, requestContext.ResourceID, requestContext.ItemType });
							goto IL_119A;
						}
						if (num2 == -2130575245)
						{
							writeStatus = WriteStatus.InvalidCharactersInRelationshipName;
							ULS.SendTraceTag(6423774U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (TP_E_BAD_CHARS_IN_URL) Exception: {0}", new object[] { ex15 });
							goto IL_119A;
						}
						if (num2 == -2130575223)
						{
							writeStatus = WriteStatus.CancelledByEventReceiver;
							ULS.SendTraceTag(23454090U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_CANCELLED_BY_EVENT_HANDLER) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
							goto IL_119A;
						}
					}
					else
					{
						if (num2 == -2130575176)
						{
							writeStatus = WriteStatus.IrmRejected;
							ULS.SendTraceTag(25211273U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (TP_E_IRM_Rejected) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
							goto IL_119A;
						}
						if (num2 == -2130247161)
						{
							writeStatus = WriteStatus.VersionNumberDoesNotMatch;
							ULS.SendTraceTag(4801565U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_REMOVE_FILE) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}]", new object[] { requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag });
							goto IL_119A;
						}
						if (num2 == -2130247142)
						{
							writeStatus = WriteStatus.ParentDidNotSucceed;
							ULS.SendTraceTag(4801569U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_DIR_GONE) Target directory gone, Target {1}", new object[] { requestContext.CallingMethodOrCommand, requestContext.ResourceID });
							goto IL_119A;
						}
					}
				}
				else if (num2 <= -2130245305)
				{
					if (num2 == -2130246326)
					{
						writeStatus = WriteStatus.VersionNumberDoesNotMatch;
						ULS.SendTraceTag(4801566U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_LIST_VERSION_CONFLICT) ETagMismatch for ParentResourceID:[{1}], ResourceID:[{2}], ClientETag[{3}]", new object[] { requestContext.CallingMethodOrCommand, requestContext.ParentResourceID, requestContext.ResourceID, requestContext.ResourceETag });
						goto IL_119A;
					}
					if (num2 == -2130246213)
					{
						writeStatus = WriteStatus.Retry;
						ULS.SendTraceTag(18477267U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:" + requestContext.CallingMethodOrCommand + "- SPException (V_DEADLOCK_ERROR) Exception: {0}", new object[] { ex15 });
						goto IL_119A;
					}
					if (num2 == -2130245305)
					{
						writeStatus = WriteStatus.ContainerNotEmpty;
						ULS.SendTraceTag(4801567U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_CANT_DELETE_FOLDER_WITH_SUBWEBS) Folder has children; DeleteIfEmpty failed for {1} with {2}", new object[] { requestContext.CallingMethodOrCommand, requestContext.ResourceID, requestContext.ResourceETag });
						goto IL_119A;
					}
				}
				else if (num2 <= -2130245249)
				{
					if (num2 == -2130245263)
					{
						writeStatus = WriteStatus.BadArgument;
						ULS.SendTraceTag(5825554U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_NO_RENAME_TO_THICKET_FOLDER) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
						goto IL_119A;
					}
					if (num2 == -2130245249)
					{
						writeStatus = WriteStatus.RelationshipNameAlreadyExists;
						ULS.SendTraceTag(6170308U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (V_URL_NAME_CONFLICT) Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex15 });
						goto IL_119A;
					}
				}
				else
				{
					if (num2 == -2130245246)
					{
						writeStatus = WriteStatus.InternalError;
						ULS.SendTraceTag(5629088U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SPException (V_COBALT_ERROR) WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex15 });
						goto IL_119A;
					}
					if (num2 == 2147024684)
					{
						writeStatus = WriteStatus.AccessDenied;
						if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
						{
							writeStatus = WriteStatus.ServiceReadOnly;
						}
						ULS.SendTraceTag(5247315U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- SPException (COBALT_HRESULT_FILEUNAUTHORIZEDACCESS) WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex15 });
						goto IL_119A;
					}
				}
				if (CrudProcessor.IsCobaltError(ex15.ErrorCode))
				{
					ULS.SendTraceTag(6132487U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ProcessChangeWithExceptionHandler:{0}- SPException (Cobalt Error: {1}) Exception: [{2}]. NativeStackTrace: [{3}]", new object[] { requestContext.CallingMethodOrCommand, ex15.ErrorCode, ex15, ex15.NativeStackTrace });
					writeStatus = CrudProcessor.HandleCobaltError(ex15.ErrorCode, requestContext);
				}
				else
				{
					writeStatus = WriteStatus.InternalError;
					ULS.SendTraceTag(4801600U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ProcessChangeWithExceptionHandler:{0}- SPException (InternalError: {1}) Exception: [{2}]. NativeStackTrace: [{3}]", new object[] { requestContext.CallingMethodOrCommand, ex15.ErrorCode, ex15, ex15.NativeStackTrace });
				}
				IL_119A:;
			}
			catch (FileNotFoundException ex16)
			{
				writeStatus = WriteStatus.ItemDoesNotExist;
				ULS.SendTraceTag(5001826U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) FileNotFoundException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex16 });
			}
			catch (DirectoryNotFoundException ex17)
			{
				writeStatus = WriteStatus.ParentDidNotSucceed;
				ULS.SendTraceTag(17613263U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) DirectoryNotFoundException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex17 });
			}
			catch (PathTooLongException ex18)
			{
				writeStatus = WriteStatus.PathIsTooLong;
				ULS.SendTraceTag(6428615U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) PathTooLongException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex18 });
			}
			catch (UnauthorizedAccessException ex19)
			{
				writeStatus = WriteStatus.AccessDenied;
				if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
				{
					writeStatus = WriteStatus.ServiceReadOnly;
				}
				ULS.SendTraceTag(4485323U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) UnauthorizedAccessException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex19 });
			}
			catch (COMException ex20)
			{
				int num2 = ex20.ErrorCode;
				if (num2 != -2130575252)
				{
					ULS.SendTraceTag(6333652U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ProcessChangeWithExceptionHandler{0}- Unknown (COMException): {1}", new object[] { requestContext.CallingMethodOrCommand, ex20 });
					throw;
				}
				writeStatus = WriteStatus.Retry;
				ULS.SendTraceTag(6333651U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "ProcessChangeWithExceptionHandler:{0}- (Exception) COMException: WriteStatus=[{1}] : {2}", new object[] { requestContext.CallingMethodOrCommand, writeStatus, ex20 });
			}
			catch (Exception ex21)
			{
				writeStatus = WriteStatus.Unknown;
				ULS.SendTraceTag(4801601U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "ProcessChangeWithExceptionHandler{0}- UnHandled (Exception) Unknown Exception: {1}", new object[] { requestContext.CallingMethodOrCommand, ex21 });
				throw;
			}
			finally
			{
				if (postProcessHandler != null)
				{
					postProcessHandler();
				}
				if (num != null)
				{
					SyncUtils.SetErrorHandlingHint(num.Value);
				}
			}
		}

		// Token: 0x0601F33D RID: 127805 RVA: 0x00ABDABC File Offset: 0x00ABBCBC
		private static bool IsCobaltError(int hresult)
		{
			return ((ulong)(-1597308928) & (ulong)((long)hresult)) == (ulong)(-1597308928);
		}

		// Token: 0x0601F33E RID: 127806 RVA: 0x00ABDAD0 File Offset: 0x00ABBCD0
		private static WriteStatus HandleCobaltError(int cobaltHResultOrErrorCode, CrudProcessor.RequestContext requestContext)
		{
			int num = cobaltHResultOrErrorCode & 65535;
			int num2 = num;
			WriteStatus writeStatus;
			if (num2 <= 68)
			{
				if (num2 == 40)
				{
					writeStatus = WriteStatus.Retry;
					ULS.SendTraceTag(5629398U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_STORE_BUSY_RETRY_LATER) WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
					return writeStatus;
				}
				if (num2 == 68)
				{
					writeStatus = WriteStatus.InsufficientSpaceAvailable;
					ULS.SendTraceTag(4801571U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (ERROR_NOT_ENOUGH_QUOTA): WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
					return writeStatus;
				}
			}
			else
			{
				switch (num2)
				{
				case 80:
					writeStatus = WriteStatus.FileTooLarge;
					ULS.SendTraceTag(22410830U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_RAW_FILETOOLARGE) WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
					return writeStatus;
				case 81:
					break;
				case 82:
					writeStatus = WriteStatus.ItemDoesNotExist;
					ULS.SendTraceTag(6350281U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_FILE_NOT_FOUND) WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
					return writeStatus;
				case 83:
					writeStatus = WriteStatus.AccessDenied;
					if (requestContext.List != null && CrudHelper.IsListReadOnly(requestContext.List))
					{
						writeStatus = WriteStatus.ServiceReadOnly;
					}
					ULS.SendTraceTag(4801563U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_RAW_FILEUNAUTHORIZEDACCESS): WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
					return writeStatus;
				default:
					if (num2 == 127)
					{
						writeStatus = WriteStatus.ParentDidNotSucceed;
						ULS.SendTraceTag(6350282U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_PATH_NOT_FOUND) WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
						return writeStatus;
					}
					if (num2 == 65023)
					{
						writeStatus = WriteStatus.MinorVersionLimitExceeded;
						ULS.SendTraceTag(18691739U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "HandleCobaltError:{0}- (COBALT_RAW_MINORVERSIONLIMIT) WriteStatus=[{1}]", new object[] { requestContext.CallingMethodOrCommand, writeStatus });
						return writeStatus;
					}
					break;
				}
			}
			writeStatus = WriteStatus.InternalError;
			ULS.SendTraceTag(4801564U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "HandleCobaltError:{0}- (Unknown) RawErrorValue[{1}]", new object[] { requestContext.CallingMethodOrCommand, cobaltHResultOrErrorCode });
			return writeStatus;
		}

		// Token: 0x0601F33F RID: 127807 RVA: 0x00ABDDC4 File Offset: 0x00ABBFC4
		public static WriteStatus ProcessBITsRequestWithExceptionHandler(CrudProcessor.RequestContext requestContext, CrudProcessor.BitsProcessingContext bitsContext, Func<WriteStatus> fn)
		{
			WriteStatus writeStatus = WriteStatus.Unknown;
			CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
			{
				writeStatus = fn();
			}, delegate
			{
				if (writeStatus != WriteStatus.Success)
				{
					ULS.SendTraceTag(4801621U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ProcessBITsRequestWithExceptionHandler:{0} - WriteStatus=[{1}], FileUniqueID=[{2}], FragmentID=[{3}]", new object[]
					{
						requestContext.CallingMethodOrCommand,
						writeStatus,
						(bitsContext.File != null) ? SyncUtils.ToString(bitsContext.File.UniqueId) : "null",
						SyncUtils.ToString(bitsContext.SessionId)
					});
				}
			});
			return writeStatus;
		}

		// Token: 0x02003449 RID: 13385
		internal enum BITsCommand
		{
			// Token: 0x04019ABE RID: 105150
			NoSet,
			// Token: 0x04019ABF RID: 105151
			BITsCreate,
			// Token: 0x04019AC0 RID: 105152
			BITsUpdate,
			// Token: 0x04019AC1 RID: 105153
			BITsCommit,
			// Token: 0x04019AC2 RID: 105154
			BITsCancel,
			// Token: 0x04019AC3 RID: 105155
			BITSEnsure,
			// Token: 0x04019AC4 RID: 105156
			BITSQuery
		}

		// Token: 0x0200344A RID: 13386
		public class RequestContext
		{
			// Token: 0x0601F340 RID: 127808 RVA: 0x00ABDE24 File Offset: 0x00ABC024
			public RequestContext(string callingMethodOrCommand, SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
			{
				this.CallingMethodOrCommand = callingMethodOrCommand;
				this.List = list;
				if (clientChange != null)
				{
					this.ResourceETag = clientChange.ETag;
					this.ResourceID = clientChange.ResourceID;
					this.ParentResourceID = clientChange.ParentResourceID;
					this.RelationshipName = clientChange.RelationshipName;
					this.ItemType = clientChange.ItemType;
				}
				this.SyncRequestContext = syncRequestContext;
			}

			// Token: 0x0601F341 RID: 127809 RVA: 0x00ABDE8C File Offset: 0x00ABC08C
			public RequestContext(CrudProcessor.BITsCommand bitsCommand, SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
				: this(bitsCommand.ToString(), list, clientChange, syncRequestContext)
			{
			}

			// Token: 0x1700A0C9 RID: 41161
			// (get) Token: 0x0601F342 RID: 127810 RVA: 0x00ABDEA3 File Offset: 0x00ABC0A3
			// (set) Token: 0x0601F343 RID: 127811 RVA: 0x00ABDEAB File Offset: 0x00ABC0AB
			public string CallingMethodOrCommand { get; private set; }

			// Token: 0x1700A0CA RID: 41162
			// (get) Token: 0x0601F344 RID: 127812 RVA: 0x00ABDEB4 File Offset: 0x00ABC0B4
			// (set) Token: 0x0601F345 RID: 127813 RVA: 0x00ABDEDD File Offset: 0x00ABC0DD
			public SPList List
			{
				get
				{
					if (this.m_list == null && this.m_lazyLoadList != null)
					{
						this.m_list = this.m_lazyLoadList();
					}
					return this.m_list;
				}
				private set
				{
					this.m_list = value;
				}
			}

			// Token: 0x1700A0CB RID: 41163
			// (set) Token: 0x0601F346 RID: 127814 RVA: 0x00ABDEE6 File Offset: 0x00ABC0E6
			internal Func<SPList> LazyLoadList
			{
				set
				{
					this.m_lazyLoadList = value;
				}
			}

			// Token: 0x1700A0CC RID: 41164
			// (get) Token: 0x0601F347 RID: 127815 RVA: 0x00ABDEEF File Offset: 0x00ABC0EF
			// (set) Token: 0x0601F348 RID: 127816 RVA: 0x00ABDEF7 File Offset: 0x00ABC0F7
			public string ResourceETag { get; set; }

			// Token: 0x1700A0CD RID: 41165
			// (get) Token: 0x0601F349 RID: 127817 RVA: 0x00ABDF00 File Offset: 0x00ABC100
			// (set) Token: 0x0601F34A RID: 127818 RVA: 0x00ABDF08 File Offset: 0x00ABC108
			public string ResourceID { get; set; }

			// Token: 0x1700A0CE RID: 41166
			// (get) Token: 0x0601F34B RID: 127819 RVA: 0x00ABDF11 File Offset: 0x00ABC111
			// (set) Token: 0x0601F34C RID: 127820 RVA: 0x00ABDF19 File Offset: 0x00ABC119
			public SyncItemType ItemType { get; set; }

			// Token: 0x1700A0CF RID: 41167
			// (get) Token: 0x0601F34D RID: 127821 RVA: 0x00ABDF22 File Offset: 0x00ABC122
			// (set) Token: 0x0601F34E RID: 127822 RVA: 0x00ABDF2A File Offset: 0x00ABC12A
			public string ParentResourceID { get; set; }

			// Token: 0x1700A0D0 RID: 41168
			// (get) Token: 0x0601F34F RID: 127823 RVA: 0x00ABDF33 File Offset: 0x00ABC133
			// (set) Token: 0x0601F350 RID: 127824 RVA: 0x00ABDF3B File Offset: 0x00ABC13B
			public SPResourcePath RelationshipName { get; set; }

			// Token: 0x1700A0D1 RID: 41169
			// (get) Token: 0x0601F351 RID: 127825 RVA: 0x00ABDF44 File Offset: 0x00ABC144
			// (set) Token: 0x0601F352 RID: 127826 RVA: 0x00ABDF4C File Offset: 0x00ABC14C
			internal SyncRequestContext SyncRequestContext { get; private set; }

			// Token: 0x1700A0D2 RID: 41170
			// (get) Token: 0x0601F353 RID: 127827 RVA: 0x00ABDF55 File Offset: 0x00ABC155
			// (set) Token: 0x0601F354 RID: 127828 RVA: 0x00ABDF5D File Offset: 0x00ABC15D
			internal CrudUpdateType CrudUpdateType { get; set; }

			// Token: 0x1700A0D3 RID: 41171
			// (get) Token: 0x0601F355 RID: 127829 RVA: 0x00ABDF66 File Offset: 0x00ABC166
			// (set) Token: 0x0601F356 RID: 127830 RVA: 0x00ABDF6E File Offset: 0x00ABC16E
			internal SPFolder ParentFolder { get; set; }

			// Token: 0x04019AC5 RID: 105157
			private SPList m_list;

			// Token: 0x04019AC6 RID: 105158
			private Func<SPList> m_lazyLoadList;
		}

		// Token: 0x0200344B RID: 13387
		internal class BitsProcessingContext
		{
			// Token: 0x0601F357 RID: 127831 RVA: 0x00ABDF77 File Offset: 0x00ABC177
			public BitsProcessingContext()
			{
			}

			// Token: 0x0601F358 RID: 127832 RVA: 0x00ABDF7F File Offset: 0x00ABC17F
			public BitsProcessingContext(Guid bitsSessionId)
				: this(bitsSessionId, null)
			{
			}

			// Token: 0x0601F359 RID: 127833 RVA: 0x00ABDF89 File Offset: 0x00ABC189
			public BitsProcessingContext(Guid bitsSessionId, SPFile file)
			{
				this.SessionId = bitsSessionId;
				this.File = file;
			}

			// Token: 0x1700A0D4 RID: 41172
			// (get) Token: 0x0601F35A RID: 127834 RVA: 0x00ABDF9F File Offset: 0x00ABC19F
			// (set) Token: 0x0601F35B RID: 127835 RVA: 0x00ABDFA7 File Offset: 0x00ABC1A7
			public SPFile File { get; set; }

			// Token: 0x1700A0D5 RID: 41173
			// (get) Token: 0x0601F35C RID: 127836 RVA: 0x00ABDFB0 File Offset: 0x00ABC1B0
			// (set) Token: 0x0601F35D RID: 127837 RVA: 0x00ABDFB8 File Offset: 0x00ABC1B8
			public Guid SessionId { get; set; }
		}
	}
}
