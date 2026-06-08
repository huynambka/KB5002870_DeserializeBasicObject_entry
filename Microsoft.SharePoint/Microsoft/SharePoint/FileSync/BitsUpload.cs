using System;
using System.Collections;
using System.IO;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200348D RID: 13453
	internal class BitsUpload
	{
		// Token: 0x0601F641 RID: 128577 RVA: 0x00AC7AD8 File Offset: 0x00AC5CD8
		internal static BitsUploadResult ProcessUploadRequest(BitsUploadInfo uploadInfo, Func<string, bool> shouldThrottleFileRequest = null)
		{
			BitsUploadResult bitsUploadResult = new BitsUploadResult(uploadInfo);
			try
			{
				if (uploadInfo == null)
				{
					throw new SyncServerException("BitsUpload: uploadInfo is null");
				}
				using (new SPMonitoredScope("BitsUpload.ProcessUploadRequest"))
				{
					using (ComponentTracer.Create(ComponentId.SharePointFileSyncService, Log.Level.Verbose, "ProcessUploadRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\SkySync\\DataModel\\BitsUpload.cs", 105))
					{
						if (uploadInfo.BitsOperation == BitsOperation.CreateSession || uploadInfo.BitsOperation == BitsOperation.EnsureSession)
						{
							bitsUploadResult = BitsUpload.CreateBitsUploadSession(uploadInfo, shouldThrottleFileRequest);
						}
						else if (uploadInfo.BitsOperation == BitsOperation.Fragment)
						{
							bitsUploadResult = BitsUpload.AddBitsUploadFragment(uploadInfo);
						}
						else if (uploadInfo.BitsOperation == BitsOperation.CancelSession)
						{
							bitsUploadResult = BitsUpload.CancelBitsUploadSession(uploadInfo);
						}
						else if (uploadInfo.BitsOperation == BitsOperation.QuerySession)
						{
							bitsUploadResult = BitsUpload.QueryBitsUploadSession(uploadInfo);
						}
						else
						{
							bitsUploadResult.BitsSessionId = uploadInfo.BitsSessionId;
							bitsUploadResult.BitsOperation = uploadInfo.BitsOperation;
							bitsUploadResult.WriteStatus = WriteStatus.BadArgument;
							ULS.SendTraceTag(4839134U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "BitsUpload.ProcessUploadRequest: Unsupported BitsPacketType: {0}", new object[] { uploadInfo.BitsOperation });
						}
					}
				}
			}
			catch (SyncResourceAlreadyExistsException ex)
			{
				ULS.SendTraceTag(4317507U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "BitsUpload.ProcessUploadRequest: Exception: {0}", new object[] { ex });
				bitsUploadResult.WriteStatus = WriteStatus.RelationshipNameAlreadyExists;
			}
			catch (SyncArgumentOutOfRangeException ex2)
			{
				ULS.SendTraceTag(4317508U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "BitsUpload.ProcessUploadRequest: Exception: {0}", new object[] { ex2 });
				bitsUploadResult.WriteStatus = WriteStatus.BadArgument;
			}
			catch (SyncInvalidResourceTypeException ex3)
			{
				ULS.SendTraceTag(4317509U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "BitsUpload.ProcessUploadRequest: Exception: {0}", new object[] { ex3 });
				bitsUploadResult.WriteStatus = WriteStatus.BadArgument;
			}
			catch (SyncParentResourceNotFoundException ex4)
			{
				ULS.SendTraceTag(4317510U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "BitsUpload.ProcessUploadRequest: Exception: {0}", new object[] { ex4 });
				bitsUploadResult.WriteStatus = WriteStatus.ParentDidNotSucceed;
			}
			catch (SyncResourceNotFoundException ex5)
			{
				ULS.SendTraceTag(4317511U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "BitsUpload.ProcessUploadRequest: Exception: {0}", new object[] { ex5 });
				bitsUploadResult.WriteStatus = WriteStatus.ItemDoesNotExist;
			}
			return bitsUploadResult;
		}

		// Token: 0x0601F642 RID: 128578 RVA: 0x00AC7DF4 File Offset: 0x00AC5FF4
		private static BitsUploadResult QueryBitsUploadSession(BitsUploadInfo uploadInfo)
		{
			BitsUploadResult uploadResult = new BitsUploadResult(uploadInfo);
			CrudProcessor.BitsProcessingContext bitsContext = new CrudProcessor.BitsProcessingContext(uploadInfo.BitsSessionId);
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext(CrudProcessor.BITsCommand.BITSQuery, null, null, uploadInfo.SyncRequestContext);
			ULS.SendTraceTag(20571227U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.QueryBitsUploadSession: Begin - BITSSessionId[{0}], FileId[{1}], FileETag[{3}]", new object[] { bitsContext.SessionId, uploadInfo.FileId, uploadInfo.FileETag });
			uploadResult.WriteStatus = CrudProcessor.ProcessBITsRequestWithExceptionHandler(requestContext, bitsContext, delegate
			{
				requestContext.LazyLoadList = () => BitsUpload.GetSPList(uploadInfo.SyncScope);
				bitsContext.File = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, uploadInfo);
				bitsContext.File.SkipIrmChecks = uploadInfo.SyncRequestContext != null && uploadInfo.SyncRequestContext.EmitIrm;
				SPBITSSession.UploadStatus status = SPBITSSession.GetStatus(bitsContext.File, bitsContext.SessionId, false);
				uploadResult.UploadStatus = status;
				return WriteStatus.Success;
			});
			if (uploadResult.WriteStatus == WriteStatus.Success && uploadResult.UploadStatus != null)
			{
				ULS.SendTraceTag(20571228U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.QueryBitsUploadSession: BITSSessionId[{0}], NextExpectedRanges[{1}], ExpirationDateTime[{2}]", new object[]
				{
					bitsContext.SessionId,
					uploadResult.UploadStatus.NextExpectedRanges,
					uploadResult.UploadStatus.ExpirationDateTime
				});
			}
			return uploadResult;
		}

		// Token: 0x0601F643 RID: 128579 RVA: 0x00AC8538 File Offset: 0x00AC6738
		private static BitsUploadResult CreateBitsUploadSession(BitsUploadInfo uploadInfo, Func<string, bool> shouldThrottleFileRequest = null)
		{
			string newETag = null;
			BitsUploadResult uploadResult = new BitsUploadResult(uploadInfo);
			CrudProcessor.BitsProcessingContext bitsContext = new CrudProcessor.BitsProcessingContext();
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext(CrudProcessor.BITsCommand.BITsCreate, null, null, uploadInfo.SyncRequestContext);
			ULS.SendTraceTag(5572565U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.CreateBitsUploadSession: Begin - Filename[{0}], FileId[{1}], FileETag[{2}], IsNewFile[{3}]", new object[] { uploadInfo.Filename, uploadInfo.FileId, uploadInfo.FileETag, uploadInfo.IsNewFile });
			using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
			{
				uploadResult.WriteStatus = CrudProcessor.ProcessBITsRequestWithExceptionHandler(requestContext, bitsContext, delegate
				{
					requestContext.LazyLoadList = () => BitsUpload.GetSPList(uploadInfo.SyncScope);
					try
					{
						if (uploadInfo.FileSize != null)
						{
							SPSite site = requestContext.List.ParentWeb.Site;
							if (site.StorageQuota != 0L && site.StorageUsed + uploadInfo.FileSize > site.StorageQuota)
							{
								ULS.SendTraceTag(19018948U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.CreateBitsUploadSession: File size exceeds available storage. StorageQuota: {0} StorageUsed: {1} FileSize: {2}", new object[] { site.StorageQuota, site.StorageUsed, uploadInfo.FileSize });
								throw new SyncException(3015, "BitsUpload.CreateBitsUploadSession");
							}
						}
						if (uploadInfo.IsNewFile)
						{
							using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SharePointFileSyncService, Log.Level.Verbose, "Create stub file", new object[0]))
							{
								bitsContext.File = BitsUpload.CreateSpFileAndCheckLength(uploadInfo.SyncRequestContext, requestContext.List.ParentWeb, uploadInfo.ParentFolderId, uploadInfo.Filename, out newETag);
								goto IL_0283;
							}
						}
						using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SharePointFileSyncService, Log.Level.Verbose, "Get SPFile", new object[0]))
						{
							bitsContext.File = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, uploadInfo);
							if (!SPKillSwitch.IsActivated(SyncConstants.SyncFileThrottling, "03/25/2018", "SyncApi_FileThrottling") && uploadInfo.BitsOperation == BitsOperation.CreateSession && shouldThrottleFileRequest != null && bitsContext.File != null && shouldThrottleFileRequest(bitsContext.File.Name))
							{
								return WriteStatus.RequestThrottled;
							}
							SyncUtils.ValidateCheckOutState(bitsContext.File, "BitsUpload.CreateBitsUploadSession");
							if (!SyncUtils.CompareETags(uploadInfo.FileETag, bitsContext.File.ETag, "BitsUpload.CreateBitsUploadSession"))
							{
								throw new SyncException(4001, "BitsUpload.CreateBitsUploadSession");
							}
						}
						IL_0283:
						requestContext.ResourceETag = uploadInfo.FileETag;
						requestContext.ResourceID = uploadInfo.FileId;
					}
					catch (SyncResourceAlreadyExistsException)
					{
						if (!uploadInfo.IsNewFile)
						{
							throw;
						}
						bitsContext.File = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, uploadInfo);
						requestContext.ResourceETag = uploadInfo.FileETag;
						requestContext.ResourceID = uploadInfo.FileId;
						bool flag = false;
						if (bitsContext.File.Properties.ContainsKey("vti_bitsstubfile"))
						{
							string text = bitsContext.File.Properties["vti_bitsstubfile"] as string;
							if (string.Equals(text, bool.TrueString, StringComparison.OrdinalIgnoreCase))
							{
								flag = true;
							}
						}
						if (!flag)
						{
							ULS.SendTraceTag(5001822U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.CreateBitsUploadSession: Error encountered pre-existing file with same name. BITs CreateSession Failure. FileId[{0}], FileName[{1}], FileETag[{2}], IsNewFile[{3}]", new object[] { uploadInfo.FileId, uploadInfo.Filename, uploadInfo.FileETag, uploadResult.IsNewFile });
							throw;
						}
						ULS.SendTraceTag(5001823U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.CreateBitsUploadSession: Warning encountered pre-existing BITs stub file. FileId[{0}], FileName[{1}], FileETag[{2}], IsNewFile[{3}]", new object[] { uploadInfo.FileId, uploadInfo.Filename, uploadInfo.FileETag, uploadResult.IsNewFile });
					}
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SharePointFileSyncService, Log.Level.Verbose, "Create Bits sesstion", new object[0]))
					{
						SPFile file = bitsContext.File;
						if (uploadInfo.BitsSessionId != Guid.Empty)
						{
							bitsContext.SessionId = uploadInfo.BitsSessionId;
						}
						else
						{
							bitsContext.SessionId = Guid.NewGuid();
						}
						file.SkipIrmChecks = uploadInfo.SyncRequestContext != null && uploadInfo.SyncRequestContext.EmitIrm;
						if (uploadInfo.BitsOperation == BitsOperation.CreateSession)
						{
							bitsContext.SessionId = SPBITSSession.Create(file, bitsContext.SessionId, false);
							uploadResult.BitsSessionId = bitsContext.SessionId;
						}
						else
						{
							SPBITSSession.UploadStatus uploadStatus = SPBITSSession.EnsureSession(file, bitsContext.SessionId, false);
							uploadResult.UploadStatus = uploadStatus;
							uploadResult.BitsSessionId = uploadStatus.SessionId;
						}
						uploadResult.ETag = newETag ?? file.ETag;
						uploadResult.ResourceId = SyncUtils.ResourceIdFromSPFile(file);
					}
					return WriteStatus.Success;
				});
			}
			ULS.SendTraceTag(5572566U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.CreateBitsUploadSession: BITSSessionId[{0}], FileId[{1}], FileETag[{2}], WriteStatus[{3}], IsNewFile[{4}]", new object[] { bitsContext.SessionId, uploadInfo.FileId, uploadInfo.FileETag, uploadResult.WriteStatus, uploadResult.IsNewFile });
			return uploadResult;
		}

		// Token: 0x0601F644 RID: 128580 RVA: 0x00AC88D8 File Offset: 0x00AC6AD8
		private static BitsUploadResult AddBitsUploadFragment(BitsUploadInfo uploadInfo)
		{
			BitsUploadResult uploadResult = new BitsUploadResult(uploadInfo);
			CrudProcessor.BitsProcessingContext bitsContext = new CrudProcessor.BitsProcessingContext(uploadInfo.BitsSessionId);
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext(CrudProcessor.BITsCommand.BITsUpdate, null, null, uploadInfo.SyncRequestContext);
			ULS.SendTraceTag(5572567U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.AddBitsUploadFragment: Begin - BITSSessionId[{0}], StartingByte[{1}], EndingByte[{2}]", new object[] { bitsContext.SessionId, uploadInfo.StartingByte, uploadInfo.EndingByte });
			uploadResult.WriteStatus = CrudProcessor.ProcessBITsRequestWithExceptionHandler(requestContext, bitsContext, delegate
			{
				requestContext.LazyLoadList = () => BitsUpload.GetSPList(uploadInfo.SyncScope);
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					bitsContext.File = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, uploadInfo);
				}
				requestContext.ResourceETag = uploadInfo.FileETag;
				requestContext.ResourceID = uploadInfo.FileId;
				if (!string.IsNullOrEmpty(uploadInfo.FileETag) && !SyncUtils.CompareETags(uploadInfo.FileETag, bitsContext.File.ETag, "BitsUpload.AddBitsUploadFragment"))
				{
					throw new SyncException(4001, "BitsUpload.AddBitsUploadFragment");
				}
				long num = 0L;
				if (uploadInfo.TotalBytes > 0L && uploadInfo.EndingByte >= uploadInfo.StartingByte)
				{
					num = uploadInfo.EndingByte - uploadInfo.StartingByte + 1L;
				}
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(bitsContext.File.FullUrl))
				{
					bitsContext.File.SkipIrmChecks = uploadInfo.SyncRequestContext != null && uploadInfo.SyncRequestContext.EmitIrm;
					uploadResult.BytesSaved = SPBITSSession.AddFragment(bitsContext.File, bitsContext.SessionId, uploadInfo.StartingByte, uploadInfo.IsDiffGram ? uploadInfo.ContentLength : num, uploadInfo.BitsFileStream, new ulong?((ulong)uploadInfo.TotalBytes), false, uploadInfo.IsDiffGram);
				}
				return WriteStatus.Success;
			});
			ULS.SendTraceTag(5572569U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.AddBitsUploadFragment: Added Fragment BITSSessionId[{0}], WriteStatus[{1}], FileId[{2}], FileETag[{3}], IsNewFile[{4}], StartingBytes[{5}], BytesSaved[{6}], TotalBytes[{7}]", new object[] { bitsContext.SessionId, uploadResult.WriteStatus, uploadInfo.FileId, uploadInfo.FileETag, uploadResult.IsNewFile, uploadInfo.StartingByte, uploadResult.BytesSaved, uploadInfo.TotalBytes });
			return uploadResult;
		}

		// Token: 0x0601F645 RID: 128581 RVA: 0x00AC8B94 File Offset: 0x00AC6D94
		private static BitsUploadResult CancelBitsUploadSession(BitsUploadInfo uploadInfo)
		{
			BitsUploadResult bitsUploadResult = new BitsUploadResult(uploadInfo);
			CrudProcessor.BitsProcessingContext bitsContext = new CrudProcessor.BitsProcessingContext(uploadInfo.BitsSessionId);
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext(CrudProcessor.BITsCommand.BITsCancel, null, null, uploadInfo.SyncRequestContext);
			ULS.SendTraceTag(5572570U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.CancelBitsUploadSession: Begin - BITSSessionId[{0}], FileId[{1}], FileETag[{3}]", new object[] { bitsContext.SessionId, uploadInfo.FileId, uploadInfo.FileETag });
			bitsUploadResult.WriteStatus = CrudProcessor.ProcessBITsRequestWithExceptionHandler(requestContext, bitsContext, delegate
			{
				requestContext.LazyLoadList = () => BitsUpload.GetSPList(uploadInfo.SyncScope);
				bitsContext.File = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, uploadInfo);
				requestContext.ResourceETag = uploadInfo.FileETag;
				requestContext.ResourceID = uploadInfo.FileId;
				try
				{
					bitsContext.File.SkipIrmChecks = uploadInfo.SyncRequestContext != null && uploadInfo.SyncRequestContext.EmitIrm;
					SPBITSSession.Cancel(bitsContext.File, bitsContext.SessionId, false);
				}
				catch (ErrorException ex)
				{
					if (ex.Error != null && ex.Error.ErrorValue == ErrorValue.FileNotFound)
					{
						ULS.SendTraceTag(17330206U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CancelBitsUploadSession: Race condition, returning WriteStatus.Retry.");
						return WriteStatus.Retry;
					}
					throw;
				}
				return WriteStatus.Success;
			});
			ULS.SendTraceTag(5572571U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.CancelBitsUploadSession: Canceled BITSSessionId[{0}], WriteStatus[{1}], FileId[{2}], FileETag[{3}], IsNewFile[{4}]", new object[] { bitsContext.SessionId, bitsUploadResult.WriteStatus, uploadInfo.FileId, uploadInfo.FileETag, bitsUploadResult.IsNewFile });
			return bitsUploadResult;
		}

		// Token: 0x0601F646 RID: 128582 RVA: 0x00AC9E64 File Offset: 0x00AC8064
		public static WriteStatus BITs_Commit(SPList list, SyncChange clientChange, ref SyncChange serverChange, SyncRequestContext syncRequestContext)
		{
			bool flag = false;
			SPFileBITSStreamInfo bitsStreamInfo = null;
			long thisBytesCommitted = 0L;
			string inETag = clientChange.ETag;
			string ETagFromSave = string.Empty;
			WriteStatus writeStatus = WriteStatus.Unknown;
			bool createFile = clientChange.DocumentContent != null && clientChange.WriteMode == WriteMode.Create;
			SPFile file = (createFile ? null : SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, clientChange));
			bool isDiffGram = syncRequestContext != null && syncRequestContext.Headers.ContainsKey(HeaderType.ContentType) && syncRequestContext.Headers[HeaderType.ContentType].Equals("application/Delta", StringComparison.OrdinalIgnoreCase);
			bool shouldAddNGSCChunkSizesKillSwitch = !SPKillSwitch.IsActivated(BitsUpload.addNGSCSyncChunkSizesToAuditEventsKillSwitch, "6/7/2017", "SNAP-ContentStore-AddChunkSizesToNGSCUploadAndDownloadSyncAuditEvents");
			CrudProcessor.BitsProcessingContext bitsContext = new CrudProcessor.BitsProcessingContext(clientChange.FragmentSessionID, file);
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext(CrudProcessor.BITsCommand.BITsCommit, list, clientChange, syncRequestContext);
			ULS.SendTraceTag(5572572U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.BITs_Commit: Begin - BITSSessionId[{0}], FileId[{1}], FileETag[{2}], WriteMode[{3}], DataSize[{4}], MultiPartMime[{5}], OriginatorId=[{6}]", new object[]
			{
				clientChange.FragmentSessionID,
				clientChange.ResourceID,
				clientChange.ETag,
				clientChange.WriteMode,
				clientChange.DataSize,
				clientChange.DocumentContent != null,
				clientChange.OriginatorId
			});
			writeStatus = CrudProcessor.ProcessBITsRequestWithExceptionHandler(requestContext, bitsContext, delegate
			{
				if (createFile)
				{
					if (!SPKillSwitch.IsActivated(BitsUpload.InlineUploadThroughSetStreamApiKillSwitch, "11/21/2017", "FileStore_InlineUploadThroughSetStreamApi"))
					{
						string text = null;
						try
						{
							using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
							{
								bitsContext.File = BitsUpload.CreateSpFileAndCheckLength(syncRequestContext, list.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName, out text);
							}
						}
						catch (SyncResourceAlreadyExistsException)
						{
							SPFile spfile = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName);
							bool flag2 = false;
							if (spfile.Properties.ContainsKey("vti_bitsstubfile"))
							{
								string text2 = spfile.Properties["vti_bitsstubfile"] as string;
								if (string.Equals(text2, bool.TrueString, StringComparison.OrdinalIgnoreCase))
								{
									flag2 = true;
									bitsContext.File = spfile;
								}
							}
							if (!flag2)
							{
								ULS.SendTraceTag(19248919U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.BITSs_Commit: Error encountered pre-existing file with same name. Existing FileETag[{0}], IsNewFile[true]", new object[] { spfile.ETag });
								throw;
							}
							ULS.SendTraceTag(19248920U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITSs_Commit: Warning encountered pre-existing BITs stub file during inline upload. Existing FileETag[{0}], IsNewFile[true]", new object[] { spfile.ETag });
						}
						file = bitsContext.File;
						using (Stream documentContent = clientChange.DocumentContent)
						{
							long length = documentContent.Length;
							if (clientChange.DataSize != length)
							{
								ULS.SendTraceTag(7341895U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error Bits size mismatch, cannot commit. clientChange.DataSize:[{0}]; size:[{1}]", new object[] { clientChange.DataSize, length });
								throw new SyncBitsCommitErrorException(WriteStatus.UploadSessionIncomplete, "BitsUpload.Commit: " + WriteStatus.UploadSessionIncomplete.ToString());
							}
							SPFileSaveBinaryParameters spfileSaveBinaryParameters = new SPFileSaveBinaryParameters();
							spfileSaveBinaryParameters.CheckRequiredFields = true;
							spfileSaveBinaryParameters.CreateVersion = true;
							spfileSaveBinaryParameters.ETagMatch = inETag;
							DateTime dateModifiedOnClient = clientChange.DateModifiedOnClient;
							if (dateModifiedOnClient != DateTime.MinValue)
							{
								spfileSaveBinaryParameters.TimeLastModified = dateModifiedOnClient;
								spfileSaveBinaryParameters.UseTimeLastModified = true;
							}
							spfileSaveBinaryParameters.TimeCreated = clientChange.DateCreatedOnClient;
							spfileSaveBinaryParameters.UseTimeCreated = true;
							spfileSaveBinaryParameters.PersistBITSStreamInfo = true;
							spfileSaveBinaryParameters.BITSSessionId = bitsContext.SessionId;
							spfileSaveBinaryParameters.OriginatorId = clientChange.OriginatorId;
							try
							{
								using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(bitsContext.File.FullUrl))
								{
									bitsContext.File.SkipIrmChecks = syncRequestContext != null && syncRequestContext.EmitIrm;
									SPBITSSession.SetStream(bitsContext.File, clientChange.DocumentContent, spfileSaveBinaryParameters, false, false, clientChange.ExpectedFinalDataHash);
								}
							}
							catch (SPBITSSessionHashMismatchException)
							{
								ULS.SendTraceTag(33560770U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error Data hash mismatch, cannot commit.");
								throw new SyncBitsCommitErrorException(WriteStatus.HashMismatch, "BitsUpload.Commit: " + WriteStatus.HashMismatch.ToString());
							}
							if (shouldAddNGSCChunkSizesKillSwitch)
							{
								SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, clientChange.BytesCommitted);
							}
							ETagFromSave = spfileSaveBinaryParameters.OutETagNew;
							bitsStreamInfo = spfileSaveBinaryParameters.OutBITSStreamInfo;
							goto IL_09BA;
						}
					}
					SPFolder parentFolder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ParentResourceID);
					SPFileCollectionAddParameters addParms = new SPFileCollectionAddParameters
					{
						CheckRequiredFields = true,
						Overwrite = false,
						TimeCreated = clientChange.DateCreatedOnClient,
						BITSSessionId = clientChange.FragmentSessionID,
						PersistBITSStreamInfo = true,
						OriginatorId = clientChange.OriginatorId
					};
					object obj = null;
					Hashtable hashtable = new Hashtable();
					hashtable["vti_timelastmodified_nooverwrite"] = clientChange.DateModifiedOnClient;
					SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
					addParms.PropertiesArray = obj;
					try
					{
						SyncUtils.LogETagExceptionHandler<SPFile>("BITs_Commit", inETag, out ETagFromSave, ref file, delegate
						{
							using ((!SPKillSwitch.IsActivated(BitsUpload.suppressExtraNGSCFileSyncAuditEventsKillSwitch, "5/01/2017", "SNAP_ContentStore_SuppressExtraNGSCSyncAuditEvents")) ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
							{
								file = parentFolder.Files.Add(clientChange.RelationshipName, clientChange.DocumentContent, addParms);
							}
						});
						if (shouldAddNGSCChunkSizesKillSwitch)
						{
							SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, clientChange.BytesCommitted);
						}
						ETagFromSave = addParms.OutETag;
						bitsStreamInfo = new SPFileBITSStreamInfo(parentFolder.UniqueId, addParms.OutBITSStreamInfo.Name, addParms.OutBITSStreamInfo.BITSSessionID, addParms.OutBITSStreamInfo.OriginalETag, ETagFromSave, addParms.OutBITSStreamInfo.StreamHash, addParms.OutBITSStreamInfo.OriginalLength, addParms.OutBITSStreamInfo.Decrypted);
						goto IL_09BA;
					}
					catch (SPException ex)
					{
						if (ex.ErrorCode != -2130575257)
						{
							ULS.SendTraceTag(19248923U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.BITSs_Commit: Error encountered. BITs inline upload Failure, IsNewFile[true]");
							throw;
						}
						SPFile spfile2 = SPFileSyncObjectHelper.GetSPFile(requestContext.List.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName);
						bool flag3 = false;
						if (spfile2.Properties.ContainsKey("vti_bitsstubfile"))
						{
							string text3 = spfile2.Properties["vti_bitsstubfile"] as string;
							if (string.Equals(text3, bool.TrueString, StringComparison.OrdinalIgnoreCase))
							{
								flag3 = true;
								addParms.Overwrite = true;
								SyncUtils.LogETagExceptionHandler<SPFile>("BITs_Commit", inETag, out ETagFromSave, ref file, delegate
								{
									file = parentFolder.Files.Add(clientChange.RelationshipName, clientChange.DocumentContent, addParms);
								});
								if (shouldAddNGSCChunkSizesKillSwitch)
								{
									SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, clientChange.BytesCommitted);
								}
								ETagFromSave = addParms.OutETag;
								bitsStreamInfo = new SPFileBITSStreamInfo(parentFolder.UniqueId, addParms.OutBITSStreamInfo.Name, addParms.OutBITSStreamInfo.BITSSessionID, addParms.OutBITSStreamInfo.OriginalETag, ETagFromSave, addParms.OutBITSStreamInfo.StreamHash, addParms.OutBITSStreamInfo.OriginalLength, addParms.OutBITSStreamInfo.Decrypted);
							}
						}
						if (!flag3)
						{
							ULS.SendTraceTag(19248921U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.BITSs_Commit: Error encountered pre-existing file with same name. Existing FileETag[{0}], IsNewFile[true]", new object[] { spfile2.ETag });
							throw;
						}
						ULS.SendTraceTag(19248922U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITSs_Commit: Warning encountered pre-existing BITs stub file during inline upload. Existing FileETag[{0}], IsNewFile[true]", new object[] { spfile2.ETag });
						goto IL_09BA;
					}
				}
				if (clientChange.WriteMode == WriteMode.Create && !SyncUtils.ReadBooleanProperty(file, "vti_bitsstubfile"))
				{
					ULS.SendTraceTag(5859291U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error encountered non-BitsStubFile with same name/ID. Create/Bits_Commit Failure. FileId[{0}], FileETag[{1}]", new object[] { clientChange.ResourceID, clientChange.ETag });
					throw new SyncResourceAlreadyExistsException("BITs_Commit");
				}
				if (!string.IsNullOrEmpty(inETag) && !SyncUtils.CompareETags(inETag, file.ETag, "DoUploadContent File"))
				{
					writeStatus = WriteStatus.VersionNumberDoesNotMatch;
					throw new SyncException(4001, "DoUploadContent");
				}
				SPFileSaveBinaryParameters param = new SPFileSaveBinaryParameters();
				param.CheckRequiredFields = true;
				param.CreateVersion = true;
				param.ETagMatch = inETag;
				DateTime dateModifiedOnClient2 = clientChange.DateModifiedOnClient;
				if (dateModifiedOnClient2 != DateTime.MinValue)
				{
					param.TimeLastModified = dateModifiedOnClient2;
					param.UseTimeLastModified = true;
				}
				if (bitsContext.File.Properties.ContainsKey("vti_bitsstubfile"))
				{
					DateTime dateCreatedOnClient = clientChange.DateCreatedOnClient;
					if (dateCreatedOnClient != DateTime.MinValue)
					{
						param.TimeCreated = dateCreatedOnClient;
						param.UseTimeCreated = true;
					}
				}
				param.PersistBITSStreamInfo = true;
				param.BITSSessionId = bitsContext.SessionId;
				param.OriginatorId = clientChange.OriginatorId;
				SyncUtils.LogETagExceptionHandler<SPFile>("BITs_Commit", inETag, out ETagFromSave, ref file, delegate
				{
					if (clientChange.DocumentContent == null)
					{
						try
						{
							using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(bitsContext.File.FullUrl))
							{
								file.SkipIrmChecks = syncRequestContext != null && syncRequestContext.EmitIrm;
								SPBITSSession.CloseAndCommit(file, bitsContext.SessionId, new long?(clientChange.DataSize), param, clientChange.ExpectedFinalDataHash, false);
							}
							if (shouldAddNGSCChunkSizesKillSwitch)
							{
								SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, clientChange.BytesCommitted);
							}
							else
							{
								SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, 0L);
							}
							return;
						}
						catch (SPBITSSessionIncompleteException)
						{
							ULS.SendTraceTag(7341894U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error Bits size mismatch, cannot commit. clientChange.DataSize:[{0}]", new object[] { clientChange.DataSize });
							throw new SyncBitsCommitErrorException(WriteStatus.UploadSessionIncomplete, "BitsUpload.Commit: " + WriteStatus.UploadSessionIncomplete.ToString());
						}
						catch (SPBITSSessionHashMismatchException)
						{
							ULS.SendTraceTag(33560771U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error Data hash mismatch, cannot commit.");
							throw new SyncBitsCommitErrorException(WriteStatus.HashMismatch, "BitsUpload.Commit: " + WriteStatus.HashMismatch.ToString());
						}
					}
					using (Stream documentContent2 = clientChange.DocumentContent)
					{
						long length2 = documentContent2.Length;
						if (clientChange.DataSize != length2)
						{
							ULS.SendTraceTag(17434075U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error Bits size mismatch, cannot commit. clientChange.DataSize:[{0}]; size:[{1}]", new object[] { clientChange.DataSize, length2 });
							throw new SyncBitsCommitErrorException(WriteStatus.UploadSessionIncomplete, "BitsUpload.Commit: " + WriteStatus.UploadSessionIncomplete.ToString());
						}
						try
						{
							using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(bitsContext.File.FullUrl))
							{
								if (!SPKillSwitch.IsActivated(BitsUpload.InlineUploadThroughSetStreamApiKillSwitch, "11/21/2017", "FileStore_InlineUploadThroughSetStreamApi"))
								{
									file.SkipIrmChecks = syncRequestContext != null && syncRequestContext.EmitIrm;
									SPBITSSession.SetStream(file, documentContent2, param, isDiffGram, false, clientChange.ExpectedFinalDataHash);
								}
								else
								{
									file.SaveBinary(documentContent2, param);
								}
							}
							if (shouldAddNGSCChunkSizesKillSwitch)
							{
								SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, clientChange.BytesCommitted);
							}
							else
							{
								SPFile.WriteSyncAuditLog(file, SharePointAuditOperation.FileSyncUploadedFull, (syncRequestContext != null) ? syncRequestContext.ClientMachineGuid : Guid.Empty, (syncRequestContext != null) ? syncRequestContext.DomainMachineGuid : Guid.Empty, 0L);
							}
						}
						catch (SPBITSSessionHashMismatchException)
						{
							ULS.SendTraceTag(33560772U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Error Data hash mismatch, cannot commit.");
							throw new SyncBitsCommitErrorException(WriteStatus.HashMismatch, "BitsUpload.Commit: " + WriteStatus.HashMismatch.ToString());
						}
					}
				});
				ETagFromSave = param.OutETagNew;
				bitsStreamInfo = param.OutBITSStreamInfo;
				IL_09BA:
				if (clientChange.DocumentContent != null)
				{
					clientChange.DocumentContent.Close();
					clientChange.DocumentContent = null;
				}
				if (bitsStreamInfo != null)
				{
					bool flag4;
					if (!SPFile.CompareETags(ETagFromSave, bitsStreamInfo.FinalETag, out flag4) || !flag4)
					{
						ULS.SendTraceTag(5837652U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: New ETag from BITS Info did not match for BitsSessionId=[{0}], FileUniqueID=[{1}], ETagFromBITS=[{2}], ETagFromSave=[{3}]", new object[]
						{
							SyncUtils.ToString(bitsContext.SessionId),
							SyncUtils.ToString(file.UniqueId),
							ETagFromSave,
							bitsStreamInfo.FinalETag
						});
					}
					thisBytesCommitted = bitsStreamInfo.OriginalLength;
					return WriteStatus.Success;
				}
				ULS.SendTraceTag(5837653U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "BitsUpload.BITs_Commit: Could not get OutBITSStreamInfo for BitsSessionId=[{0}], FileUniqueID=[{1}], ETag=[{2}]", new object[]
				{
					SyncUtils.ToString(bitsContext.SessionId),
					SyncUtils.ToString(file.UniqueId),
					ETagFromSave
				});
				throw new SyncServerException(4020);
			});
			SPFileBITSStreamInfo spfileBITSStreamInfo;
			if (writeStatus != WriteStatus.Success && BitsUpload.IsSuccessfulReplay(file, clientChange, bitsContext.SessionId, inETag, out spfileBITSStreamInfo))
			{
				ETagFromSave = spfileBITSStreamInfo.FinalETag;
				bitsStreamInfo = spfileBITSStreamInfo;
				thisBytesCommitted = 0L;
				writeStatus = WriteStatus.Success;
				flag = true;
				ULS.SendTraceTag(5837654U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Request was a retry of a previously successful commit. Resending response (ResourceID={0},ETag={1})", new object[]
				{
					(file == null) ? string.Empty : SyncUtils.ToString(file.UniqueId),
					ETagFromSave
				});
			}
			string etagFromSave = ETagFromSave;
			SPFileBITSStreamInfo bitsStreamInfo2 = bitsStreamInfo;
			ULS.SendTraceTag(5572573U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUpload.BITs_Commit: BitsSessionId=[{0}], WriteStatus=[{1}], FileUniqueID=[{2}], BytesCommitted=[{3}], ETag=[{4}], IsReplay=[{5}]", new object[]
			{
				SyncUtils.ToString(bitsContext.SessionId),
				writeStatus,
				(file == null) ? string.Empty : SyncUtils.ToString(file.UniqueId),
				SyncUtils.ToString(thisBytesCommitted, "D"),
				etagFromSave,
				flag
			});
			if (writeStatus == WriteStatus.Success)
			{
				serverChange = new SyncChange(file, etagFromSave, bitsStreamInfo2, flag, syncRequestContext);
			}
			return writeStatus;
		}

		// Token: 0x0601F647 RID: 128583 RVA: 0x00ACA210 File Offset: 0x00AC8410
		private static SPFile CreateSpFileAndCheckLength(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName, out string newETag)
		{
			SPFile spfile = SPFileSyncObjectHelper.CreateSPFile(syncRequestContext, web, parentResourceId, relationshipName, out newETag);
			ULS.SendTraceTag(4796871U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateSpFileAndCheckLength: CreateSPFile succeeded with ETag {0}", new object[] { newETag });
			long length = spfile.Length;
			if (length != 0L)
			{
				string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(relationshipName));
				ULS.SendTraceTag(5825553U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "WARNING Investigation Required : BitsUpload.CreateSpFileAndCheckLength: Encountered NewFile StubFile whose length is > zero. FileId[{0}], FileExtension[{1}], FileETag[{2}], FileLength[{3}]", new object[] { spfile.UniqueId, extension, spfile.ETag, length });
			}
			return spfile;
		}

		// Token: 0x0601F648 RID: 128584 RVA: 0x00ACA2B0 File Offset: 0x00AC84B0
		private static bool IsSuccessfulReplay(SPFile file, SyncChange clientChange, Guid bitsSessionId, string inETag, out SPFileBITSStreamInfo stmInfo)
		{
			stmInfo = null;
			if (file != null && clientChange != null)
			{
				stmInfo = file.LastBITSCommit;
				if (stmInfo != null && stmInfo.BITSSessionID == bitsSessionId && (string.IsNullOrEmpty(inETag) || SyncUtils.CompareETags(inETag, stmInfo.OriginalETag, null)))
				{
					Guid guid;
					return string.Equals(SPResourcePath.GetDecodedUrlOrDefault(clientChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(stmInfo.Name), StringComparison.Ordinal) && (string.IsNullOrEmpty(clientChange.ParentResourceID) || (Guid.TryParse(clientChange.ParentResourceID, out guid) && !(guid != stmInfo.ParentDocId)));
				}
			}
			return false;
		}

		// Token: 0x0601F649 RID: 128585 RVA: 0x00ACA358 File Offset: 0x00AC8558
		private static SPList GetSPList(string syncScope)
		{
			SPWeb web = SPContext.Current.Web;
			Guid guid = SyncUtils.ToGuid(syncScope, "BitsUpload.GetSPList: invalid syncScope");
			SPList listById = web.Lists.GetListById(guid, false);
			if (listById == null)
			{
				throw new SyncResourceNotFoundException("BitsUpload: list not found.");
			}
			if (SPBaseType.DocumentLibrary != listById.BaseType)
			{
				throw new SyncInvalidResourceTypeException("BitsUpload: not a document library.");
			}
			return listById;
		}

		// Token: 0x04019C78 RID: 105592
		private static Guid suppressExtraNGSCFileSyncAuditEventsKillSwitch = new Guid("2b3a9661-dfdd-4768-85cb-967276ff8c1a");

		// Token: 0x04019C79 RID: 105593
		private static Guid addNGSCSyncChunkSizesToAuditEventsKillSwitch = new Guid("31cf7e04-2ea0-4e28-8d64-55af3421e274");

		// Token: 0x04019C7A RID: 105594
		private static readonly Guid InlineUploadThroughSetStreamApiKillSwitch = new Guid("1d4cb9f1-25ac-4e53-8e95-03164a6cbafe");
	}
}
