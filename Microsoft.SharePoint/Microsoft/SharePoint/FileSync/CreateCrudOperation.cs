using System;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003443 RID: 13379
	internal class CreateCrudOperation : CrudOperationBase
	{
		// Token: 0x0601F31A RID: 127770 RVA: 0x00AB9C4F File Offset: 0x00AB7E4F
		public CreateCrudOperation()
			: base(WriteMode.Create)
		{
		}

		// Token: 0x0601F31B RID: 127771 RVA: 0x00AB9C58 File Offset: 0x00AB7E58
		public override SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			clientChange = CrudOperationBase.ValidateAndNormalizeInputs(clientChange, WriteMode.Create);
			SyncChange syncChange = CreateCrudOperation.CreateOperation(list, clientChange, requestContext);
			CreateCrudOperation.ValidateOperationResult(syncChange.WriteStatus, clientChange, syncChange);
			syncQueryResults.Add(syncChange);
			ULS.SendTraceTag(4317519U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.ExecuteCrudOperation: [Done] Item ResourceID=[{0}], SyncToken=[{1}]", new object[] { syncChange.ResourceID, syncQueryResults.SyncToken });
			return syncQueryResults;
		}

		// Token: 0x0601F31C RID: 127772 RVA: 0x00AB9CC4 File Offset: 0x00AB7EC4
		protected static SyncChange CreateOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
		{
			SyncChange syncChange = clientChange;
			using (new SPMonitoredScope("CreateCrudOperation"))
			{
				if (clientChange.IsFileCopyChange)
				{
					syncChange = CreateCrudOperation.DoCopy(list, clientChange, requestContext);
				}
				else
				{
					syncChange = CreateCrudOperation.DoCreate(list, clientChange, requestContext);
				}
				if (syncChange.WriteStatus != WriteStatus.Success)
				{
					ULS.SendTraceTag(4317520U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.CreateOperation: [Error] Item ResourceID=[{0}], ParentResourceID=[{1}], WriteStatus=[{2}]", new object[] { syncChange.ResourceID, syncChange.ParentResourceID, syncChange.WriteStatus });
					return syncChange;
				}
			}
			ULS.SendTraceTag(4317521U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.CreateOperation: [Done] Item ResourceID=[{0}], ParentResourceID=[{1}], WriteStatus=[{2}]", new object[] { syncChange.ResourceID, syncChange.ParentResourceID, syncChange.WriteStatus });
			return syncChange;
		}

		// Token: 0x0601F31D RID: 127773 RVA: 0x00ABA0B0 File Offset: 0x00AB82B0
		protected static SyncChange DoCreate(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
		{
			WriteStatus writeStatus = WriteStatus.Unknown;
			ISyncView view = SyncViews.SkyDriveCrudView.Instance;
			SyncChange serverChange = clientChange;
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoCreate", list, clientChange, syncRequestContext);
			CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
			{
				writeStatus = WriteStatus.AccessDenied;
				SyncChange syncChange = new SyncChange(list);
				CrudHelper.BlockRootFolderOperations(syncChange, clientChange.ParentResourceID, true);
				writeStatus = WriteStatus.ItemDoesNotExist;
				if (clientChange.ItemType == SyncItemType.Document)
				{
					writeStatus = WriteStatus.BadArgument;
					if (Guid.Empty != clientChange.FragmentSessionID)
					{
						writeStatus = BitsUpload.BITs_Commit(list, clientChange, ref serverChange, syncRequestContext);
						return;
					}
					return;
				}
				else
				{
					if (clientChange.ItemType == SyncItemType.Folder)
					{
						if (syncRequestContext != null && SyncUtils.ShouldThrottleSpecialFolderOperations && !string.IsNullOrEmpty(clientChange.RelationshipName.DecodedUrl) && SyncUtils.IsSpecialFolderToThrottle(clientChange.RelationshipName.DecodedUrl))
						{
							syncRequestContext.IsFrequentUpdateDetected = true;
						}
						string ETagAfterCreate;
						SPFolder folder = SPFileSyncObjectHelper.CreateSPFolder(syncRequestContext, list.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName, clientChange.OriginatorId, out ETagAfterCreate);
						string newETag = ETagAfterCreate;
						DateTime dateModifiedOnClient = clientChange.DateModifiedOnClient;
						if (dateModifiedOnClient != DateTime.MinValue)
						{
							try
							{
								string ETagAfterUpdate;
								SyncUtils.LogETagExceptionHandler<SPFolder>("DoCreate:LMT", ETagAfterCreate, out ETagAfterUpdate, ref folder, delegate
								{
									using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
									{
										SyncUtils.UpdateTimestamps(folder, dateModifiedOnClient, DateTime.MinValue, ETagAfterCreate, clientChange.OriginatorId, out ETagAfterUpdate);
									}
									newETag = ETagAfterUpdate;
								});
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(5297349U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CreateCrudOperation.Create: Best effor operation: setting last modified time on folder [{0}] failed with exception: {1}", new object[] { clientChange.ETag, ex });
							}
						}
						serverChange = new SyncChange(folder, view, newETag);
						writeStatus = WriteStatus.Success;
						return;
					}
					ULS.SendTraceTag(4485267U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateCrudOperation.Create: Operation does not support on item type: [{0}]", new object[] { clientChange.ItemType });
					throw new SyncInvalidResourceTypeException("Crud: not supported item type.");
				}
			}, delegate
			{
				CreateCrudOperation.SetRecord(list, writeStatus, serverChange);
			});
			ULS.SendTraceTag(4801546U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateCrudOperation.Create: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}], OriginatorId=[{5}]", new object[] { serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, clientChange.OriginatorId });
			return serverChange;
		}

		// Token: 0x0601F31E RID: 127774 RVA: 0x00ABA504 File Offset: 0x00AB8704
		protected static SyncChange DoCopy(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
		{
			WriteStatus writeStatus = WriteStatus.Unknown;
			ISyncView view = SyncViews.SkyDriveCrudView.Instance;
			SyncChange serverChange = clientChange;
			if (!list.ParentWeb.Site.ContentDatabase.SupportsSyncFileCopy)
			{
				throw new ClientSyncBadRequestException("Database does not support file copy");
			}
			ULS.SendTraceTag(21631382U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateCrudOperation.DoCopy: [Start] ParentResourceId=[{0}], OriginatorId=[{1}], SourceResourceId=[{2}], SourceETag=[{3}], SourceLength=[{4}]", new object[]
			{
				clientChange.ParentResourceID,
				clientChange.OriginatorId,
				clientChange.DefaultStream.SourceSegment.SourceResourceId,
				clientChange.DefaultStream.SourceSegment.SourceETag,
				clientChange.DefaultStream.SourceSegment.Length
			});
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoCopy", list, clientChange, syncRequestContext);
			CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
			{
				SyncChange syncChange = new SyncChange(list);
				CrudHelper.BlockRootFolderOperations(syncChange, clientChange.ParentResourceID, true);
				StreamSegment sourceSegment = clientChange.DefaultStream.SourceSegment;
				SPFile spfile = SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, SyncUtils.UniqueIdFromResourceId(sourceSegment.SourceResourceId));
				if (spfile.DocumentLibraryId != list.ID)
				{
					throw new SyncInvalidResourceTypeException("Source file is not in this library.");
				}
				if (!SyncUtils.CompareETags(spfile.ETag, sourceSegment.SourceETag, "DoCopy"))
				{
					throw new SyncException(4001, "CreateCrudOperation.DoCopy");
				}
				if (spfile.Length != sourceSegment.Length)
				{
					throw new SyncInvalidResourceTypeException("Source file length does not match");
				}
				SPFolder spfolder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ParentResourceID);
				if (spfolder.ParentListId != list.ID)
				{
					throw new SyncInvalidResourceTypeException("Destination folder is not in this library.");
				}
				SPResourcePath spresourcePath = SPResourcePath.Concat(SPResourcePath.FromDecodedUrl(spfolder.Path.DecodedUrl.Trim(new char[] { '/' })), SPResourcePath.DirectorySeparator, clientChange.RelationshipName);
				string newETag;
				spfile.CopyTo(spresourcePath, sourceSegment.SourceETag, clientChange.OriginatorId, out newETag, list);
				writeStatus = WriteStatus.Success;
				SPFile newFile = SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName);
				if (!(clientChange.DateModifiedOnClient != DateTime.MinValue))
				{
					if (!(clientChange.DateCreatedOnClient != DateTime.MinValue))
					{
						goto IL_0234;
					}
				}
				try
				{
					string ETagAfterUpdate;
					SyncUtils.LogETagExceptionHandler<SPFile>("DoCopy:LMT", newETag, out ETagAfterUpdate, ref newFile, delegate
					{
						using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
						{
							SyncUtils.UpdateTimestamps(newFile, clientChange.DateModifiedOnClient, clientChange.DateCreatedOnClient, newETag, clientChange.OriginatorId, out ETagAfterUpdate);
						}
						newETag = ETagAfterUpdate;
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21631383U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CreateCrudOperation.DoCopy: Setting last modified time on new file [{0}] failed with exception: {1}", new object[] { newETag, ex });
				}
				IL_0234:
				serverChange = new SyncChange(newFile, view, newETag);
			}, delegate
			{
				serverChange.WriteMode = WriteMode.Create;
				serverChange.WriteStatus = writeStatus;
			});
			ULS.SendTraceTag(21631384U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateCrudOperation.DoCopy: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}]", new object[] { serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag });
			return serverChange;
		}

		// Token: 0x0601F31F RID: 127775 RVA: 0x00ABA6A7 File Offset: 0x00AB88A7
		protected static void SetRecord(SPList list, WriteStatus WriteStatus, SyncChange serverRecord)
		{
			serverRecord.WriteMode = WriteMode.Create;
			serverRecord.WriteStatus = WriteStatus;
			serverRecord.DateModified = list.LastItemModifiedDate;
		}

		// Token: 0x0601F320 RID: 127776 RVA: 0x00ABA6C4 File Offset: 0x00AB88C4
		protected static WriteStatus ValidateOperationResult(WriteStatus WriteStatus, SyncChange reqChange, SyncChange resultChange)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (reqChange.WriteMode != resultChange.WriteMode || reqChange.ItemType != resultChange.ItemType)
			{
				text = "Item";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.WriteMode:[{0}];resultChange.WriteMode:[{1}];reqChange.ItemType:[{2}];resultChange.ItemType:[{3}]", new object[] { reqChange.WriteMode, resultChange.WriteMode, reqChange.ItemType, resultChange.ItemType });
			}
			else if (resultChange.WriteMode != WriteMode.Create)
			{
				text = "WriteMode";
				text2 = string.Format(CultureInfo.InvariantCulture, "resultChange.WriteMode:[{0}];", new object[] { resultChange.WriteMode });
			}
			else if (resultChange.IsDeleted)
			{
				text = "IsDeleted";
			}
			if (resultChange.WriteStatus == WriteStatus.Success && string.IsNullOrEmpty(text))
			{
				if (string.IsNullOrEmpty(resultChange.ResourceID))
				{
					text = "ResourceID";
				}
				else if (string.IsNullOrEmpty(resultChange.ETag))
				{
					text = "ETag";
				}
				else if (string.Compare(SPResourcePath.GetDecodedUrlOrDefault(reqChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(resultChange.RelationshipName), StringComparison.Ordinal) != 0)
				{
					text = "RelationshipName";
					text2 = string.Empty;
				}
				else if (string.Compare(reqChange.ParentResourceID, resultChange.ParentResourceID, StringComparison.OrdinalIgnoreCase) != 0)
				{
					text = "ParentResourceID";
					text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ParentResourceID:[{0}];resultChange.ParentResourceID:[{1}]", new object[] { reqChange.ParentResourceID, resultChange.ParentResourceID });
				}
				else if (resultChange.DateModified.Equals(DateTime.MinValue))
				{
					text = "DateModified";
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4317533U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.ValidateOperationResult: [Done] Sanity Check passed, WriteStatus [{0}]", new object[] { WriteStatus });
			}
			else
			{
				ULS.SendTraceTag(4485276U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "CreateCrudOperation.ValidateOperationResult: [Done] Sanity Check failed, WriteStatus [{0}] State: [{1}]. Details: {2}", new object[]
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
