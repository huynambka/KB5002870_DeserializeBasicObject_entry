using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003444 RID: 13380
	internal class DeleteCrudOperation : CrudOperationBase
	{
		// Token: 0x0601F321 RID: 127777 RVA: 0x00ABA8DD File Offset: 0x00AB8ADD
		public DeleteCrudOperation(WriteMode WriteMode)
			: base(WriteMode)
		{
		}

		// Token: 0x0601F322 RID: 127778 RVA: 0x00ABA8E8 File Offset: 0x00AB8AE8
		public override SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			clientChange = CrudOperationBase.ValidateAndNormalizeInputs(clientChange, clientChange.WriteMode);
			SyncChange syncChange = this.DeleteOperation(list, clientChange, requestContext);
			this.ValidateOperationResult(syncChange.WriteStatus, clientChange, syncChange);
			syncQueryResults.Add(syncChange);
			ULS.SendTraceTag(4272834U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "DeleteCrudOperation.ExecuteCrudOperation: [Done] Item ResourceID=[{0}], SyncToken=[{1}]", new object[] { syncChange.ResourceID, syncQueryResults.SyncToken });
			return syncQueryResults;
		}

		// Token: 0x0601F323 RID: 127779 RVA: 0x00ABA95C File Offset: 0x00AB8B5C
		protected SyncChange DeleteOperation(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
		{
			SyncChange syncChange = clientChange;
			DeleteCrudOperation.SetRecord(list, syncChange.WriteMode, WriteStatus.Unknown, syncChange);
			using (new SPMonitoredScope("DeleteOperation.DoDelete"))
			{
				syncChange = this.DoDelete(list, clientChange, syncRequestContext);
			}
			return syncChange;
		}

		// Token: 0x0601F324 RID: 127780 RVA: 0x00ABA9AC File Offset: 0x00AB8BAC
		private SyncChange ValidateETag(SyncChange clientChange, ISPFileSyncObject obj, ISyncView view, string logText)
		{
			if (!string.IsNullOrEmpty(clientChange.ETag) && !SyncUtils.CompareETags(clientChange.ETag, obj.ETag, logText))
			{
				clientChange.ETag = obj.ETag;
				if (obj.Item.File != null)
				{
					clientChange.DateModified = obj.Item.File.TimeLastModified;
				}
				throw new SyncException(4001, "DoDelete ETag mismatch");
			}
			return new SyncChange(obj, view, clientChange.ETag);
		}

		// Token: 0x0601F325 RID: 127781 RVA: 0x00ABACE4 File Offset: 0x00AB8EE4
		protected SyncChange DoDelete(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
		{
			WriteStatus writeStatus = WriteStatus.Unknown;
			WriteMode WriteMode = clientChange.WriteMode;
			SyncChange serverChange = clientChange;
			ISyncView view = SyncViews.SkyDriveCrudView.Instance;
			string thisETag = clientChange.ETag;
			DeleteCrudOperation.SetRecord(list, WriteMode, writeStatus, serverChange);
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoDelete", list, clientChange, syncRequestContext);
			CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
			{
				writeStatus = WriteStatus.AccessDenied;
				SyncChange syncChange = new SyncChange(list);
				CrudHelper.BlockRootFolderOperations(syncChange, clientChange.ResourceID, false);
				writeStatus = WriteStatus.ItemDoesNotExist;
				if (clientChange.ItemType == SyncItemType.Document)
				{
					SPFile file = SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, clientChange);
					SyncUtils.ValidateCheckOutState(file, "DoDelete");
					serverChange = this.ValidateETag(clientChange, file, view, "DoDelete File");
					string text;
					SyncUtils.LogETagExceptionHandler<SPFile>("DoDelete", thisETag, out text, ref file, delegate
					{
						file.TryRecycle(thisETag, clientChange.OriginatorId);
					});
					serverChange.ETag = thisETag;
					writeStatus = WriteStatus.Success;
					return;
				}
				if (clientChange.ItemType == SyncItemType.Folder)
				{
					SPFolder folder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ResourceID);
					bool DeleteIfEmpty = clientChange.WriteMode == WriteMode.DeleteIfEmpty;
					serverChange = this.ValidateETag(clientChange, folder, view, "DoDelete Folder");
					if (syncRequestContext != null && SyncUtils.ShouldThrottleSpecialFolderOperations && !string.IsNullOrEmpty(folder.Name) && SyncUtils.IsSpecialFolderToThrottle(folder.Name))
					{
						syncRequestContext.IsFrequentUpdateDetected = true;
					}
					string text2;
					SyncUtils.LogETagExceptionHandler<SPFolder>("DoDelete", thisETag, out text2, ref folder, delegate
					{
						folder.TryRecycle(DeleteIfEmpty, thisETag, clientChange.OriginatorId);
					});
					serverChange.ETag = thisETag;
					writeStatus = WriteStatus.Success;
					return;
				}
				ULS.SendTraceTag(4801547U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "DeleteCrudOperation.DoDelete: Operation does not support [{0}]", new object[] { clientChange.ItemType });
				throw new SyncInvalidResourceTypeException("Crud: not supported item type.");
			}, delegate
			{
				DeleteCrudOperation.SetRecord(list, WriteMode, writeStatus, serverChange);
			});
			ULS.SendTraceTag(4801548U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "DeleteCrudOperation.DoDelete: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}], OriginatorId=[{5}]", new object[] { serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, clientChange.OriginatorId });
			return serverChange;
		}

		// Token: 0x0601F326 RID: 127782 RVA: 0x00ABAE39 File Offset: 0x00AB9039
		protected static void SetRecord(SPList list, WriteMode WriteMode, WriteStatus WriteStatus, SyncChange serverRecord)
		{
			if (WriteStatus == WriteStatus.Success)
			{
				serverRecord.IsDeleted = true;
			}
			else
			{
				serverRecord.IsDeleted = false;
			}
			serverRecord.WriteStatus = WriteStatus;
			serverRecord.WriteMode = WriteMode;
			serverRecord.DateModified = list.LastItemDeletedDate;
		}

		// Token: 0x0601F327 RID: 127783 RVA: 0x00ABAE68 File Offset: 0x00AB9068
		protected WriteStatus ValidateOperationResult(WriteStatus WriteStatus, SyncChange reqChange, SyncChange resultChange)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (reqChange.ResourceID != resultChange.ResourceID || reqChange.ItemType != resultChange.ItemType)
			{
				text = "Item";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ItemType:[{0}];resultChange.ItemType:[{1}];reqChange.ResourceId:[{2}];resultChange.ResourceId:[{3}]", new object[] { reqChange.ItemType, resultChange.ItemType, reqChange.ResourceID, resultChange.ResourceID });
			}
			else if (resultChange.WriteMode != base.WriteMode)
			{
				text = "WriteMode";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.WriteMode:[{0}];resultChange.WriteMode:[{1}]", new object[] { reqChange.WriteMode, resultChange.WriteMode });
			}
			else if (resultChange.DateModified.Equals(DateTime.MinValue))
			{
				text = "DateModified";
			}
			if (resultChange.WriteStatus == WriteStatus.Success && string.IsNullOrEmpty(text))
			{
				if (!resultChange.IsDeleted)
				{
					text = "IsDeleted";
				}
				else if (!CrudHelper.CompareETags(reqChange, resultChange, null))
				{
					text = "MisMatchETags";
				}
				else if (string.Compare(SPResourcePath.GetDecodedUrlOrDefault(reqChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(resultChange.RelationshipName), StringComparison.Ordinal) != 0)
				{
					text = "RelationshipName";
					text2 = string.Empty;
				}
				else if (string.Compare(reqChange.ParentResourceID, resultChange.ParentResourceID, StringComparison.OrdinalIgnoreCase) != 0 && !string.IsNullOrEmpty(reqChange.ParentResourceID))
				{
					text = "ParentResourceID";
					text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ParentResourceID:[{0}];resultChange.ParentResourceID:[{1}]", new object[] { reqChange.ParentResourceID, resultChange.ParentResourceID });
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4317535U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "DeleteCrudOperation.ValidateOperationResult: [Done] Sanity Check passed, WriteStatus [{0}]", new object[] { WriteStatus });
			}
			else
			{
				ULS.SendTraceTag(4317536U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "DeleteCrudOperation.ValidateOperationResult: [Done] Sanity Check failed, WriteStatus [{0}] State: [{1}]. Details: {2}", new object[]
				{
					WriteStatus.Unknown,
					text,
					text2
				});
			}
			return resultChange.WriteStatus;
		}
	}
}
