using System;
using System.IO;
using Cobalt;
using Cobalt.Base;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001147 RID: 4423
	internal class StsFileOperationRequestProcessor : RequestExecutor
	{
		// Token: 0x0600B167 RID: 45415 RVA: 0x00479450 File Offset: 0x00477650
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.FileOperation;
		}

		// Token: 0x0600B168 RID: 45416 RVA: 0x0047945C File Offset: 0x0047765C
		protected override void OnExecuteRequest(Request request)
		{
			if (this.m_spFile == null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason, 0U));
				return;
			}
			try
			{
				RenameFileRequest renameFileRequest = request as RenameFileRequest;
				DeleteFileRequest deleteFileRequest = request as DeleteFileRequest;
				if (renameFileRequest != null)
				{
					StsFileOperationRequestProcessor.HandleRename(renameFileRequest, this.m_spFile);
				}
				else if (deleteFileRequest != null)
				{
					StsFileOperationRequestProcessor.HandleDelete(deleteFileRequest, this.m_spFile);
				}
				else
				{
					request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported, 0U));
				}
			}
			catch (FileNotFoundException)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound, 0U));
			}
			catch (UnauthorizedAccessException ex)
			{
				request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError(this.m_spFile.Web.Site, request), ex.Message, 0U));
			}
			catch (ErrorException ex2)
			{
				request.SetCompletedWithError(ex2.Error);
			}
			catch (Exception ex3)
			{
				HostServices.Instance.CompleteRequestWithError(request, ex3);
			}
		}

		// Token: 0x0600B169 RID: 45417 RVA: 0x00479554 File Offset: 0x00477754
		private static void HandleRename(RenameFileRequest request, SPFile spFile)
		{
			request.Output = new RenameFileRequest.OutputType();
			if (spFile.LockType != SPFile.SPLockType.None)
			{
				if (request.Input.LockId == null || !request.Input.LockId.Value.Equals(new LockId(spFile.LockId)))
				{
					request.SetCompletedWithError(new Error(ErrorValue.FileAlreadyLockedOnServer, 0U));
					return;
				}
			}
			else if (request.Input.LockId != null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotLockedOnServer2, 0U));
				return;
			}
			string text;
			if (!string.IsNullOrEmpty(request.Input.NewFilename))
			{
				if (!StsFileOperationRequestProcessor.IsValidName(request.Input.NewFilename))
				{
					request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument, 0U));
					return;
				}
				text = request.Input.NewFilename;
			}
			else
			{
				text = spFile.Name;
			}
			SPFolder spfolder;
			if (!string.IsNullOrEmpty(request.Input.DestinationFolderResourceId))
			{
				try
				{
					spfolder = SyncUtils.SPFolderFromResourceId(spFile.Web, request.Input.DestinationFolderResourceId);
					goto IL_011C;
				}
				catch (FormatException)
				{
					request.SetCompletedWithError(new Error(ErrorValue.InvalidResourceIdFormat, 0U));
					return;
				}
			}
			spfolder = spFile.ParentFolder;
			IL_011C:
			SPResourcePath spresourcePath = SPResourcePath.Concat(spfolder.Path, SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(text));
			string text2;
			spFile.MoveCopyInternal(spresourcePath, MoveUrlFlags.BypassLockCheck, true, null, (request.Input.OriginatorId != null) ? request.Input.OriginatorId.Value : Guid.Empty, out text2, false);
			byte[] array;
			string text3;
			string text4;
			long num;
			spFile.GenerateAndGetHash(out array, out text3, out text4, out num, false);
			request.SetCompletedSuccessfully();
		}

		// Token: 0x0600B16A RID: 45418 RVA: 0x00479700 File Offset: 0x00477900
		private static void HandleDelete(DeleteFileRequest request, SPFile spFile)
		{
			spFile.Delete();
			request.SetCompletedSuccessfully();
		}

		// Token: 0x17003544 RID: 13636
		// (get) Token: 0x0600B16B RID: 45419 RVA: 0x0047970E File Offset: 0x0047790E
		// (set) Token: 0x0600B16C RID: 45420 RVA: 0x00479716 File Offset: 0x00477916
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x0600B16D RID: 45421 RVA: 0x0047971F File Offset: 0x0047791F
		private static bool IsValidName(string name)
		{
			return name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1;
		}

		// Token: 0x04006591 RID: 26001
		private SPFile m_spFile;
	}
}
