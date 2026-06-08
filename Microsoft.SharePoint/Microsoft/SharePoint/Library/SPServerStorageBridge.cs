using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x02002023 RID: 8227
	internal class SPServerStorageBridge : IServerStorageBridge
	{
		// Token: 0x06014466 RID: 83046 RVA: 0x007D6E8D File Offset: 0x007D508D
		public SPServerStorageBridge(SPFile spfile)
		{
			if (spfile == null)
			{
				throw SPUtility.GetStandardArgumentNullException("spfile");
			}
			this.m_spfile = spfile;
		}

		// Token: 0x06014467 RID: 83047 RVA: 0x007D6EAC File Offset: 0x007D50AC
		void IServerStorageBridge.CompareContentTags(string contentTag1, string contentTag2, bool strictMatch, out int match)
		{
			if (!SPFile.CompareContentTags(contentTag1, contentTag2, strictMatch, out match))
			{
				ULS.SendTraceTag(1802057839U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "CompareContentTags failed for {0} with strict={1}, {2} != {3}.", new object[] { this.m_spfile, strictMatch, contentTag1, contentTag2 });
				match = -3;
			}
			ULS.SendTraceTag(1802057840U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "ContentTag comparison for {0} with strict={1}, {2} == {3} returned {4}.", new object[] { this.m_spfile, strictMatch, contentTag1, contentTag2, match });
		}

		// Token: 0x06014468 RID: 83048 RVA: 0x007D6F48 File Offset: 0x007D5148
		void IServerStorageBridge.GetEtag(out string etag)
		{
			etag = this.m_spfile.ETag;
			ULS.SendTraceTag(1802057841U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetEtag for {0}, {1}.", new object[] { this.m_spfile, etag });
		}

		// Token: 0x06014469 RID: 83049 RVA: 0x007D6F90 File Offset: 0x007D5190
		void IServerStorageBridge.GetContentTagAndDirtyState(out string contentTag, out bool contentTagDirty)
		{
			contentTag = this.m_spfile.ContentTag;
			contentTagDirty = this.m_spfile.ContentTagIsDirty;
			ULS.SendTraceTag(1802057842U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetContentTagAndDirty for {0}: {1},{2}.", new object[] { this.m_spfile, contentTag, contentTagDirty });
		}

		// Token: 0x0601446A RID: 83050 RVA: 0x007D6FF0 File Offset: 0x007D51F0
		void IServerStorageBridge.GetNextContentTag(string contentTagCurrent, out string contentTagNext)
		{
			contentTagNext = this.m_spfile.GetNextContentTag(this.m_spfile.NewDocId, contentTagCurrent);
			ULS.SendTraceTag(1802057843U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "NextContentTag for {0}, {1} -> {2}.", new object[] { this.m_spfile, contentTagCurrent, contentTagNext });
		}

		// Token: 0x0601446B RID: 83051 RVA: 0x007D7048 File Offset: 0x007D5248
		void IServerStorageBridge.GetFileAndMetaDataReadStreams(string etagMatch, out IStreamBridge fileStreamBridge, out IStreamBridge metaDataStreamBridge, out string etag, out string contentTag, out bool contentTagDirty)
		{
			fileStreamBridge = null;
			metaDataStreamBridge = null;
			etag = null;
			contentTag = null;
			contentTagDirty = false;
			using (new SPMonitoredScope("Cobalt: SPServerStorageBridge GetFileAndMetaData", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				if (this.m_spfile.ContentTagIsDirty)
				{
					try
					{
						using (this.m_spfile.OpenBinaryStream())
						{
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1802057844U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Could not clean file {0}. {1}.", new object[] { this.m_spfile, ex });
					}
					this.m_spfile.Dirty();
				}
				contentTagDirty = this.m_spfile.ContentTagIsDirty;
				etag = this.m_spfile.ETag;
				contentTag = this.m_spfile.ContentTag;
				this.m_spfile.SendTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose);
				bool flag = false;
				if (etagMatch != null && (!SPFile.CompareETags(etagMatch, etag, out flag) || !flag))
				{
					ULS.SendTraceTag(1715040622U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "ETag client mismatch for {0}, {1} != {2}", new object[] { this.m_spfile, etag, etagMatch });
					this.m_spfile.Dirty();
					throw new COMException("Client ETag mismatch", -2130575305);
				}
				Stream stream2 = null;
				try
				{
					bool flag2;
					stream2 = this.m_spfile.OpenFFM(etag, contentTag, out flag2);
					contentTagDirty = contentTagDirty || !flag2;
				}
				catch (Exception ex2)
				{
					this.m_spfile.Dirty();
					SPException ex3 = ex2 as SPException;
					if (ex3 != null && ex3.ErrorCode == -2130575339)
					{
						ULS.SendTraceTag(1802057845U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "FFM tag server mismatch for {0}, ETag={1}, ContentTag={2}", new object[] { this.m_spfile, etag, contentTag });
						throw new COMException("FFM tag server mismatch", -2130575305);
					}
					ULS.SendTraceTag(1802057846U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Unknown error for FFM tag server mismatch for {0}, ETag={1}, ContentTag={2}. {3}", new object[] { this.m_spfile, etag, contentTag, ex2 });
					throw;
				}
				if (stream2 != null)
				{
					metaDataStreamBridge = new SPCsiStreamBridge(stream2, true);
				}
				fileStreamBridge = new SPCsiStreamBridge(this.m_spfile, true, true);
			}
		}

		// Token: 0x0601446C RID: 83052 RVA: 0x007D72FC File Offset: 0x007D54FC
		internal static bool IsEmptyString(string str)
		{
			return str == null || str.Length == 0;
		}

		// Token: 0x0601446D RID: 83053 RVA: 0x007D7540 File Offset: 0x007D5740
		void IServerStorageBridge.PutStreams(IStreamBridge fileStreamBridge, IStreamBridge metaDataStreamBridge, string etagMatch, bool fMatchLastFileFragmentId, ulong lastFileFragmentIdMatch, string contentChangeUnit, string clientFileID, string bypassSchemaID, int nLockType, string lockID, int minTimeout, bool createParentFolder, bool fMakeNewVersion, bool fTakeExclusiveLockAsSystemUser, out string etagReturn, out bool fRequiredFieldsIgnored, out string exceptionErrMsg, out uint hrException)
		{
			using (new SPMonitoredScope("Cobalt: SPServerStorageBridge PutStreams", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				Stream fileStream = null;
				Stream metaDataStream = null;
				string etagReturnLocal = null;
				fRequiredFieldsIgnored = false;
				SPFileCollectionAddParameters spfileCollectionAddParameters = null;
				exceptionErrMsg = null;
				etagReturn = null;
				hrException = 0U;
				try
				{
					if (fileStreamBridge != null)
					{
						fileStream = SPStreamOnCsiStreamBridge.GetStream(fileStreamBridge, false);
						fileStreamBridge = null;
					}
					if (metaDataStreamBridge != null)
					{
						metaDataStream = SPStreamOnCsiStreamBridge.GetStream(metaDataStreamBridge, false);
						metaDataStreamBridge = null;
					}
					SPVirusCheckStatus virusCheckStatus = SPVirusCheckStatus.Clean;
					string virusCheckMessage = "";
					object varProperties = null;
					bool syncUpdate = contentChangeUnit != null || clientFileID != null;
					if (syncUpdate)
					{
						this.ConvertSyncParamsToMetaInfo(ref varProperties, contentChangeUnit, clientFileID);
					}
					Guid s_Partition = SPFileFragmentManager.s_Partition0;
					SPFileFragmentPartition[] spPartitions = new SPFileFragmentPartition[1];
					spPartitions[0] = this.m_spfile.FileFragmentManager.GetFileFragmentPartition(s_Partition.ToString("D"));
					SPFileFragmentId spFileFragmentIdToMatch = null;
					if (fMatchLastFileFragmentId)
					{
						spFileFragmentIdToMatch = new SPFileFragmentId(BitConverter.GetBytes(lastFileFragmentIdMatch));
					}
					bool fIsOneNoteFileType = this.FIsOneNoteFileType(this.m_spfile.Name);
					Guid newDocId = (this.m_spfile.Exists ? Guid.Empty : this.m_spfile.NewDocId);
					fRequiredFieldsIgnored = false;
					if (fileStream != null)
					{
						if (fTakeExclusiveLockAsSystemUser)
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								using (SPSite spsite = new SPSite(this.m_spfile.Web.Url))
								{
									using (SPWeb spweb = spsite.OpenWeb())
									{
										spweb.AllowUnsafeUpdates = true;
										SPFile file = spweb.GetFile(this.m_spfile.Url);
										SPFileSaveBinaryParameters spfileSaveBinaryParameters3 = new SPFileSaveBinaryParameters();
										spfileSaveBinaryParameters3.AutoCheckoutOnInvalidData = false;
										spfileSaveBinaryParameters3.CheckRequiredFields = !fIsOneNoteFileType;
										spfileSaveBinaryParameters3.CreateVersion = fMakeNewVersion;
										spfileSaveBinaryParameters3.LockIdMatch = ((bypassSchemaID == Guid.Empty.ToString()) ? null : bypassSchemaID);
										spfileSaveBinaryParameters3.Properties = varProperties;
										spfileSaveBinaryParameters3.FragmentPartitionToCheck = (fMatchLastFileFragmentId ? spPartitions[0] : null);
										spfileSaveBinaryParameters3.FragmentIdToCheck = spFileFragmentIdToMatch;
										spfileSaveBinaryParameters3.FragmentPartitionsToDelete = spPartitions;
										spfileSaveBinaryParameters3.PartitionsToDelete = new HashSet<string>();
										spfileSaveBinaryParameters3.FileFormatMetaInfo = metaDataStream;
										spfileSaveBinaryParameters3.ETagMatch = etagMatch;
										spfileSaveBinaryParameters3.SyncUpdate = syncUpdate;
										spfileSaveBinaryParameters3.NewLockType = SPFile.SPLockType.Exclusive;
										spfileSaveBinaryParameters3.NewLockId = lockID;
										spfileSaveBinaryParameters3.NewLockTimeout = new TimeSpan(0, 3, 0);
										spfileSaveBinaryParameters3.RefreshLock = false;
										spfileSaveBinaryParameters3.RequireWebFilePermissions = true;
										spfileSaveBinaryParameters3.FailIfRequiredCheckout = fIsOneNoteFileType;
										spfileSaveBinaryParameters3.ValidateRequiredFields = false;
										spfileSaveBinaryParameters3.NewDocId = newDocId;
										spfileSaveBinaryParameters3.ThrowOnVirusFound = false;
										file.SaveBinary(fileStream, spfileSaveBinaryParameters3);
										virusCheckMessage = spfileSaveBinaryParameters3.OutVirusCheckMessage;
										virusCheckStatus = spfileSaveBinaryParameters3.OutVirusCheckStatus;
										etagReturnLocal = spfileSaveBinaryParameters3.OutETagNew;
									}
								}
							});
						}
						else
						{
							bool flag = false;
							TimeSpan timeSpan = new TimeSpan(0, minTimeout, 0);
							string text = ((bypassSchemaID == Guid.Empty.ToString() || !SPServerStorageBridge.IsEmptyString(lockID)) ? null : bypassSchemaID);
							try
							{
								SPFileSaveBinaryParameters spfileSaveBinaryParameters = new SPFileSaveBinaryParameters();
								spfileSaveBinaryParameters.AutoCheckoutOnInvalidData = false;
								spfileSaveBinaryParameters.CheckRequiredFields = !fIsOneNoteFileType;
								spfileSaveBinaryParameters.CreateVersion = fMakeNewVersion;
								spfileSaveBinaryParameters.LockIdMatch = text;
								spfileSaveBinaryParameters.Properties = varProperties;
								spfileSaveBinaryParameters.FragmentPartitionToCheck = (fMatchLastFileFragmentId ? spPartitions[0] : null);
								spfileSaveBinaryParameters.FragmentIdToCheck = spFileFragmentIdToMatch;
								spfileSaveBinaryParameters.FragmentPartitionsToDelete = spPartitions;
								spfileSaveBinaryParameters.PartitionsToDelete = new HashSet<string>();
								spfileSaveBinaryParameters.FileFormatMetaInfo = metaDataStream;
								spfileSaveBinaryParameters.ETagMatch = etagMatch;
								spfileSaveBinaryParameters.SyncUpdate = syncUpdate;
								spfileSaveBinaryParameters.NewLockType = (SPFile.SPLockType)nLockType;
								spfileSaveBinaryParameters.NewLockId = lockID;
								spfileSaveBinaryParameters.NewLockTimeout = timeSpan;
								spfileSaveBinaryParameters.RefreshLock = false;
								spfileSaveBinaryParameters.RequireWebFilePermissions = true;
								spfileSaveBinaryParameters.FailIfRequiredCheckout = fIsOneNoteFileType;
								spfileSaveBinaryParameters.ValidateRequiredFields = false;
								spfileSaveBinaryParameters.NewDocId = newDocId;
								spfileSaveBinaryParameters.ThrowOnVirusFound = false;
								this.m_spfile.SaveBinary(fileStream, spfileSaveBinaryParameters);
								virusCheckMessage = spfileSaveBinaryParameters.OutVirusCheckMessage;
								virusCheckStatus = spfileSaveBinaryParameters.OutVirusCheckStatus;
								etagReturnLocal = spfileSaveBinaryParameters.OutETagNew;
							}
							catch (SPFileLockException ex)
							{
								if (!SPServerStorageBridge.IsEmptyString(lockID) && ex.Type == SPFileLockExceptionType.ExclusiveLockExists && ex.LockId == lockID)
								{
									flag = true;
								}
								else
								{
									if (!SPServerStorageBridge.IsEmptyString(lockID) || SPServerStorageBridge.IsEmptyString(bypassSchemaID) || ex.Type != SPFileLockExceptionType.BadLockArguments || ex.LockId == null || !(ex.LockId != bypassSchemaID))
									{
										throw;
									}
									if (this.m_spfile.LockType == SPFile.SPLockType.Exclusive)
									{
										throw SPFileLockException.MakeGenericException(this.m_spfile, SPFileLockExceptionType.ExclusiveLockExists);
									}
									if (this.m_spfile.LockType == SPFile.SPLockType.Shared)
									{
										throw SPFileLockException.MakeGenericException(this.m_spfile, SPFileLockExceptionType.SharedLockExists);
									}
									throw;
								}
							}
							if (flag)
							{
								SPFileSaveBinaryParameters spfileSaveBinaryParameters2 = new SPFileSaveBinaryParameters();
								spfileSaveBinaryParameters2.AutoCheckoutOnInvalidData = false;
								spfileSaveBinaryParameters2.CheckRequiredFields = !fIsOneNoteFileType;
								spfileSaveBinaryParameters2.CreateVersion = fMakeNewVersion;
								spfileSaveBinaryParameters2.LockIdMatch = ((bypassSchemaID == Guid.Empty.ToString()) ? null : bypassSchemaID);
								spfileSaveBinaryParameters2.Properties = varProperties;
								spfileSaveBinaryParameters2.FragmentPartitionToCheck = null;
								spfileSaveBinaryParameters2.FragmentIdToCheck = null;
								spfileSaveBinaryParameters2.FragmentPartitionsToDelete = spPartitions;
								spfileSaveBinaryParameters2.PartitionsToDelete = new HashSet<string>();
								spfileSaveBinaryParameters2.FileFormatMetaInfo = metaDataStream;
								spfileSaveBinaryParameters2.ETagMatch = etagMatch;
								spfileSaveBinaryParameters2.SyncUpdate = syncUpdate;
								spfileSaveBinaryParameters2.NewLockType = (SPFile.SPLockType)nLockType;
								spfileSaveBinaryParameters2.NewLockId = lockID;
								spfileSaveBinaryParameters2.NewLockTimeout = timeSpan;
								spfileSaveBinaryParameters2.RefreshLock = true;
								spfileSaveBinaryParameters2.RequireWebFilePermissions = true;
								spfileSaveBinaryParameters2.FailIfRequiredCheckout = fIsOneNoteFileType;
								spfileSaveBinaryParameters2.ValidateRequiredFields = false;
								spfileSaveBinaryParameters2.NewDocId = newDocId;
								spfileSaveBinaryParameters2.ThrowOnVirusFound = false;
								this.m_spfile.SaveBinary(fileStream, spfileSaveBinaryParameters2);
								virusCheckMessage = spfileSaveBinaryParameters2.OutVirusCheckMessage;
								virusCheckStatus = spfileSaveBinaryParameters2.OutVirusCheckStatus;
								etagReturnLocal = spfileSaveBinaryParameters2.OutETagNew;
							}
						}
					}
					else
					{
						spfileCollectionAddParameters = new SPFileCollectionAddParameters();
						spfileCollectionAddParameters.CheckRequiredFields = false;
						spfileCollectionAddParameters.AutoCheckoutOnInvalidData = false;
						spfileCollectionAddParameters.FailIfRequiredCheckout = fIsOneNoteFileType;
						spfileCollectionAddParameters.SyncUpdate = syncUpdate;
						spfileCollectionAddParameters.Overwrite = false;
						spfileCollectionAddParameters.PropertiesArray = varProperties;
						using (MemoryStream memoryStream = new MemoryStream(new byte[0]))
						{
							this.m_spfile = this.m_spfile.Web.Files.Add(this.m_spfile.Url, memoryStream, spfileCollectionAddParameters);
						}
					}
					SPVirusCheckStatus virusCheckStatus2 = virusCheckStatus;
					if (virusCheckStatus2 != SPVirusCheckStatus.Clean)
					{
						if (virusCheckStatus2 == SPVirusCheckStatus.Cleaned)
						{
							throw new SPException(virusCheckMessage, -2130209275);
						}
						if (virusCheckStatus2 != SPVirusCheckStatus.Timeout)
						{
							throw new SPException(virusCheckMessage, -2130209276);
						}
						throw new SPException(virusCheckMessage, -2130209261);
					}
				}
				catch (Exception ex2)
				{
					hrException = SPServerStorageBridge.hrResultFromException(ex2);
					exceptionErrMsg = ex2.Message;
					string text2 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { hrException });
					ULS.SendTraceTag(1802057847U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "PutStreams fail as HRESULT 0x{0}. {1}", new object[] { text2, ex2 });
					throw;
				}
				finally
				{
					if (spfileCollectionAddParameters != null)
					{
						etagReturnLocal = spfileCollectionAddParameters.OutETag;
					}
					etagReturn = etagReturnLocal;
					fileStream = (Stream)CleanupHelper.CloseOrDispose(fileStream, false);
					metaDataStream = (Stream)CleanupHelper.CloseOrDispose(metaDataStream, false);
					fileStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(fileStreamBridge, true);
					metaDataStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(metaDataStreamBridge, true);
				}
			}
		}

		// Token: 0x0601446E RID: 83054 RVA: 0x007D7DC0 File Offset: 0x007D5FC0
		void IServerStorageBridge.ReleaseSystemExclusiveLock(string lockid, out bool fLockReleased)
		{
			bool fLockReleasedLocal = false;
			using (new SPMonitoredScope("Cobalt: SPServerStorageBridge ReleaseSystemExclusiveLock", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				fLockReleased = false;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(this.m_spfile.Web.Url))
					{
						using (SPWeb spweb = spsite.OpenWeb())
						{
							spweb.AllowUnsafeUpdates = true;
							SPFile file = spweb.GetFile(this.m_spfile.Url);
							file.ReleaseLock(lockid);
							fLockReleasedLocal = true;
						}
					}
				});
			}
			fLockReleased = fLockReleasedLocal;
		}

		// Token: 0x0601446F RID: 83055 RVA: 0x007D7E48 File Offset: 0x007D6048
		void IServerStorageBridge.PutMetaDataStream(IStreamBridge metaDataStreamBridge, string etagMatch, string contentTag)
		{
			using (new SPMonitoredScope("Cobalt: SPServerStorageBridge PutMetadataStream", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				Stream stream = null;
				ULS.SendTraceTag(1802057848U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "PutMetaDataStream: writing new FFM with etagMatch={0} and contentTagMatch={1}.", new object[] { etagMatch, contentTag });
				try
				{
					if (metaDataStreamBridge == null)
					{
						throw SPUtility.GetStandardArgumentException("metaDataStreamBridge");
					}
					stream = SPStreamOnCsiStreamBridge.GetStream(metaDataStreamBridge, false);
					metaDataStreamBridge = null;
					this.m_spfile.SaveFFM(stream, 0, (int)stream.Length, false, etagMatch, contentTag);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1802057849U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "PutMetaDataStream failed with etag/contenttag match={0},{1}. {2}", new object[] { etagMatch, contentTag, ex });
					throw;
				}
				finally
				{
					stream = (Stream)CleanupHelper.CloseOrDispose(stream, false);
					metaDataStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(metaDataStreamBridge, true);
				}
			}
		}

		// Token: 0x06014470 RID: 83056 RVA: 0x007D7F58 File Offset: 0x007D6158
		void IServerStorageBridge.GetExpectedAccess(out uint hrRead, out uint hrWrite)
		{
			using (new SPMonitoredScope("Cobalt: ICsiServerStorageBridge GetExpectedAccess", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				hrRead = 0U;
				hrWrite = 0U;
				try
				{
					SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.Open;
					SPBasePermissions spbasePermissions2 = spbasePermissions | SPBasePermissions.EditListItems;
					if (!this.m_spfile.Exists)
					{
						hrRead = SPWin32ErrorHelper.HresultFromWin32(2U);
						SPList listFromUrl = this.m_spfile.Web.GetListFromUrl(this.m_spfile.Url);
						SPBasePermissions spbasePermissions3 = ((listFromUrl != null) ? listFromUrl.EffectiveBasePermissions : this.m_spfile.Web.RootFolder.EffectiveRawPermissions);
						if ((spbasePermissions3 & spbasePermissions2) != spbasePermissions2)
						{
							hrWrite = SPWin32ErrorHelper.HresultFromWin32(5U);
						}
					}
					else
					{
						if ((this.m_spfile.EffectiveRawPermissions & spbasePermissions) != spbasePermissions)
						{
							hrRead = SPWin32ErrorHelper.HresultFromWin32(5U);
						}
						if ((this.m_spfile.EffectiveRawPermissions & spbasePermissions2) != spbasePermissions2)
						{
							hrWrite = SPWin32ErrorHelper.HresultFromWin32(5U);
						}
					}
					if (hrWrite == 0U && this.FIsOneNoteFileType(this.m_spfile.Name))
					{
						try
						{
							bool flag = !this.m_spfile.RequiresCheckout;
							if (flag)
							{
								SPFieldCollection spfieldCollection = null;
								SPContentType contentType = this.m_spfile.Item.ContentType;
								if (contentType != null)
								{
									spfieldCollection = contentType.Fields;
								}
								else
								{
									SPDocumentLibrary documentLibrary = this.m_spfile.DocumentLibrary;
									if (documentLibrary != null)
									{
										spfieldCollection = documentLibrary.Fields;
									}
								}
								if (spfieldCollection != null)
								{
									foreach (object obj in spfieldCollection)
									{
										SPField spfield = (SPField)obj;
										if ((spfield.Required || spfield.ValidationFormula != null) && this.m_spfile.Item[spfield.InternalName] == null)
										{
											ULS.SendTraceTag(528413U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Column {0} is either Required = {1} or have validation formula '{2}'", new object[] { spfield.Title, spfield.Required, spfield.ValidationFormula });
											flag = false;
											break;
										}
									}
								}
							}
							if (!flag)
							{
								hrWrite = SPWin32ErrorHelper.HresultFromWin32(158U);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(528414U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "An exception was thrown while checking required properties and property validation.{0}", new object[] { ex });
						}
					}
				}
				catch (UnauthorizedAccessException ex2)
				{
					hrRead = SPServerStorageBridge.hrResultFromException(ex2);
					hrWrite = hrRead;
				}
			}
		}

		// Token: 0x06014471 RID: 83057 RVA: 0x007D821C File Offset: 0x007D641C
		void IServerStorageBridge.ExecuteHotStorageRequest(IStreamBridge requestStreamBridge, object[] requestReferences, out IStreamBridge responseStreamBridge, out object[] responseReferences)
		{
			using (new SPMonitoredScope("Cobalt: SPServerStorageBridge ExecuteHotStorageRequest", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				Stream stream = null;
				Stream stream2 = null;
				responseStreamBridge = null;
				responseReferences = null;
				List<IStreamBridge> list = new List<IStreamBridge>();
				try
				{
					using (SPServerStorageBridge.ExecuteHotStorageRequestHelper executeHotStorageRequestHelper = new SPServerStorageBridge.ExecuteHotStorageRequestHelper())
					{
						stream = SPStreamOnCsiStreamBridge.GetStream(requestStreamBridge, false);
						requestStreamBridge = null;
						executeHotStorageRequestHelper.ParseRequestStream(stream, requestReferences);
						executeHotStorageRequestHelper.EncodeResponseStream(this.m_spfile.FileFragmentManager, out stream2, ref list);
					}
					responseStreamBridge = new SPCsiStreamBridge(stream2, true);
					stream2 = null;
					responseReferences = list.ToArray();
					list = null;
				}
				finally
				{
					requestStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(requestStreamBridge, true);
					stream = (Stream)CleanupHelper.CloseOrDispose(stream, false);
					stream2 = (Stream)CleanupHelper.CloseOrDispose(stream2, false);
					if (list != null)
					{
						foreach (IStreamBridge streamBridge in list)
						{
							CleanupHelper.CloseOrDispose(streamBridge, false);
						}
						list.Clear();
						list.TrimExcess();
						list = null;
					}
				}
			}
		}

		// Token: 0x06014472 RID: 83058 RVA: 0x007D8364 File Offset: 0x007D6564
		private bool FIsOneNoteFileType(string path)
		{
			string text = Path.GetExtension(path).ToUpperInvariant();
			return text == ".ONE" || text == ".ONETMP" || text == ".ONETOC2";
		}

		// Token: 0x06014473 RID: 83059 RVA: 0x007D83A4 File Offset: 0x007D65A4
		private void ConvertSyncParamsToMetaInfo(ref object varProperties, string contentChangeUnit, string clientFileID)
		{
			Hashtable hashtable = new Hashtable();
			if (contentChangeUnit != null)
			{
				hashtable.Add("vti_contentchangeunit", contentChangeUnit);
			}
			else
			{
				hashtable.Add("vti_contentchangeunit", string.Empty);
			}
			if (clientFileID != null && clientFileID.Length > 0)
			{
				hashtable.Add("vti_clientid", clientFileID);
			}
			SPUtility.UpdateArrayFromHashtable(ref varProperties, hashtable);
		}

		// Token: 0x06014474 RID: 83060 RVA: 0x007D83F8 File Offset: 0x007D65F8
		public static uint hrResultFromException(Exception e)
		{
			if (e == null)
			{
				return 2147500037U;
			}
			if (e is DirectoryNotFoundException || e is FileNotFoundException)
			{
				return 2147942402U;
			}
			SPException ex = e as SPException;
			if (ex != null)
			{
				return (uint)ex.ErrorCode;
			}
			COMException ex2 = e as COMException;
			if (ex2 != null)
			{
				return (uint)ex2.ErrorCode;
			}
			return (uint)Marshal.GetHRForException(e);
		}

		// Token: 0x06014475 RID: 83061 RVA: 0x007D844C File Offset: 0x007D664C
		void IServerStorageBridge.ExecuteColdStorageRequest(IStreamBridge requestStreamBridge, object[] requestReferences, string thicketFolderName, out IStreamBridge responseStreamBridge, out object[] responseReferences)
		{
			using (new SPMonitoredScope("Cobalt: SPServerStorageBridge ExecuteColdStorageRequest", 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				Stream stream = null;
				Stream stream2 = null;
				responseStreamBridge = null;
				responseReferences = null;
				List<IStreamBridge> list = new List<IStreamBridge>();
				try
				{
					using (SPServerStorageBridge.ExecuteColdStorageRequestHelper executeColdStorageRequestHelper = new SPServerStorageBridge.ExecuteColdStorageRequestHelper(this.m_spfile, thicketFolderName))
					{
						stream = SPStreamOnCsiStreamBridge.GetStream(requestStreamBridge, false);
						requestStreamBridge = null;
						executeColdStorageRequestHelper.ParseRequestStream(stream, requestReferences);
						executeColdStorageRequestHelper.EncodeResponseStream(out stream2, ref list);
					}
					responseStreamBridge = new SPCsiStreamBridge(stream2, true);
					stream2 = null;
					responseReferences = list.ToArray();
					list = null;
				}
				finally
				{
					requestStreamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(requestStreamBridge, true);
					stream = (Stream)CleanupHelper.CloseOrDispose(stream, false);
					stream2 = (Stream)CleanupHelper.CloseOrDispose(stream2, false);
					if (list != null)
					{
						foreach (IStreamBridge streamBridge in list)
						{
							CleanupHelper.CloseOrDispose(streamBridge, false);
						}
						list.Clear();
						list.TrimExcess();
						list = null;
					}
				}
			}
		}

		// Token: 0x06014476 RID: 83062 RVA: 0x007D8590 File Offset: 0x007D6790
		void IServerStorageBridge.CompareEtags(string etagMatch, out bool fMatching)
		{
			fMatching = false;
			SPSite spsite = new SPSite(this.m_spfile.Web.Url);
			SPWeb spweb = spsite.OpenWeb();
			SPFile file = spweb.GetFile(this.m_spfile.Url);
			string etag = file.ETag;
			bool flag = false;
			if (etagMatch != null && SPFile.CompareETags(etagMatch, etag, out flag) && flag)
			{
				fMatching = true;
			}
		}

		// Token: 0x06014477 RID: 83063 RVA: 0x007D85EE File Offset: 0x007D67EE
		void IServerStorageBridge.GetMaximumFileSize(out uint cbMaximumFileSize)
		{
			cbMaximumFileSize = (uint)this.m_spfile.Web.Site.WebApplication.GetMaxFileSizeForExtensionInBytes(null);
		}

		// Token: 0x06014478 RID: 83064 RVA: 0x007D860E File Offset: 0x007D680E
		void IServerStorageBridge.GetFileID(out Guid guidFileID)
		{
			guidFileID = Guid.Empty;
			if (this.m_spfile.Exists)
			{
				guidFileID = this.m_spfile.UniqueId;
			}
		}

		// Token: 0x06014479 RID: 83065 RVA: 0x007D8639 File Offset: 0x007D6839
		void IServerStorageBridge.MarkFileDirty()
		{
			this.m_spfile.Dirty();
		}

		// Token: 0x0400D437 RID: 54327
		private SPFile m_spfile;

		// Token: 0x02002024 RID: 8228
		private class ExecuteHotStorageRequestHelper : IDisposable
		{
			// Token: 0x0601447A RID: 83066 RVA: 0x007D8648 File Offset: 0x007D6848
			private void Clear()
			{
				if (this.m_listSinceIds != null)
				{
					this.m_listSinceIds.Clear();
					this.m_listSinceIds.TrimToSize();
					this.m_listSinceIds = null;
				}
				if (this.m_listBlobIds != null)
				{
					this.m_listBlobIds.Clear();
					this.m_listBlobIds.TrimToSize();
					this.m_listBlobIds = null;
				}
				if (this.m_listBlobTags != null)
				{
					this.m_listBlobTags.Clear();
					this.m_listBlobTags.TrimToSize();
					this.m_listBlobTags = null;
				}
				if (this.m_listBlobTagsLessThan != null)
				{
					this.m_listBlobTagsLessThan.Clear();
					this.m_listBlobTagsLessThan.TrimToSize();
					this.m_listBlobTagsLessThan = null;
				}
				if (this.m_listPutTransactions != null)
				{
					if (this.m_listPutTransactions != null)
					{
						for (int i = this.m_listPutTransactions.Count - 1; i >= 0; i--)
						{
							SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut tokenAndDataToPut = (SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[i];
							if (tokenAndDataToPut.listDataToPut != null)
							{
								for (int j = tokenAndDataToPut.listDataToPut.Count - 1; j >= 0; j--)
								{
									SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut dataToPut = (SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)tokenAndDataToPut.listDataToPut[j];
									dataToPut.stm = (Stream)CleanupHelper.CloseOrDispose(dataToPut.stm, false);
								}
								tokenAndDataToPut.listDataToPut.Clear();
								tokenAndDataToPut.listDataToPut.TrimToSize();
								tokenAndDataToPut.listDataToPut = null;
							}
						}
					}
					this.m_listPutTransactions.Clear();
					this.m_listPutTransactions.TrimToSize();
					this.m_listPutTransactions = null;
				}
				if (this.m_listDeleteAllBelow != null)
				{
					this.m_listDeleteAllBelow.Clear();
					this.m_listDeleteAllBelow.TrimToSize();
					this.m_listDeleteAllBelow = null;
				}
			}

			// Token: 0x0601447B RID: 83067 RVA: 0x007D87D1 File Offset: 0x007D69D1
			void IDisposable.Dispose()
			{
				if (!this.m_disposed)
				{
					this.Clear();
					this.m_disposed = true;
				}
			}

			// Token: 0x0601447C RID: 83068 RVA: 0x007D87E8 File Offset: 0x007D69E8
			public void ParseRequestStream(Stream request, object[] requestReferences)
			{
				this.Clear();
				using (BinaryReader binaryReader = new BinaryReader(request))
				{
					uint num = binaryReader.ReadUInt32();
					if (num != 8U)
					{
						ULS.SendTraceTag(1630875958U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteHotStorageRequestHelper.ParseRequestStream:  Schema version {0} does not match expected version of {1}", new object[] { num, 8 });
						throw new FormatException();
					}
					uint num2 = binaryReader.ReadUInt32();
					if (num2 != 0U)
					{
						this.m_listSinceIds = new ArrayList();
					}
					int num3 = 0;
					while ((long)num3 < (long)((ulong)num2))
					{
						ulong num4 = binaryReader.ReadUInt64();
						byte[] array = new byte[16];
						if (16 != binaryReader.Read(array, 0, 16))
						{
							throw new FormatException();
						}
						Guid guid = new Guid(array);
						SPFileFragmentId spfileFragmentId = new SPFileFragmentId(BitConverter.GetBytes((long)binaryReader.ReadUInt64()));
						bool flag = binaryReader.ReadBoolean();
						this.m_listSinceIds.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId(num4, guid, spfileFragmentId, flag));
						num3++;
					}
					uint num5 = binaryReader.ReadUInt32();
					if (num5 != 0U)
					{
						this.m_listBlobTags = new ArrayList();
					}
					int num6 = 0;
					while ((long)num6 < (long)((ulong)num5))
					{
						ulong num7 = binaryReader.ReadUInt64();
						byte[] array2 = new byte[16];
						if (16 != binaryReader.Read(array2, 0, 16))
						{
							throw new FormatException();
						}
						Guid guid2 = new Guid(array2);
						byte[] array3 = new byte[SPFileFragmentTag.MaxSize];
						for (int i = 20; i < SPFileFragmentTag.MaxSize; i++)
						{
							array3[i] = 0;
						}
						if (20 != binaryReader.Read(array3, 0, 20))
						{
							throw new FormatException();
						}
						this.m_listBlobTags.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTag(num7, guid2, new SPFileFragmentTag(array3)));
						num6++;
					}
					uint num8 = binaryReader.ReadUInt32();
					if (num8 != 0U)
					{
						this.m_listBlobTagsLessThan = new ArrayList();
					}
					int num9 = 0;
					while ((long)num9 < (long)((ulong)num8))
					{
						ulong num10 = binaryReader.ReadUInt64();
						byte[] array4 = new byte[16];
						if (16 != binaryReader.Read(array4, 0, 16))
						{
							throw new FormatException();
						}
						Guid guid3 = new Guid(array4);
						byte[] array5 = new byte[SPFileFragmentTag.MaxSize];
						for (int j = 20; j < SPFileFragmentTag.MaxSize; j++)
						{
							array5[j] = 0;
						}
						if (20 != binaryReader.Read(array5, 0, 20))
						{
							throw new FormatException();
						}
						SPFileFragmentId spfileFragmentId2 = new SPFileFragmentId(BitConverter.GetBytes((long)binaryReader.ReadUInt64()));
						this.m_listBlobTagsLessThan.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTagAndId(num10, guid3, new SPFileFragmentTag(array5), spfileFragmentId2));
						num9++;
					}
					uint num11 = binaryReader.ReadUInt32();
					if (num11 != 0U)
					{
						this.m_listBlobIds = new ArrayList();
					}
					int num12 = 0;
					while ((long)num12 < (long)((ulong)num11))
					{
						ulong num13 = binaryReader.ReadUInt64();
						byte[] array6 = new byte[16];
						if (16 != binaryReader.Read(array6, 0, 16))
						{
							throw new FormatException();
						}
						Guid guid4 = new Guid(array6);
						SPFileFragmentId spfileFragmentId3 = new SPFileFragmentId(BitConverter.GetBytes((long)binaryReader.ReadUInt64()));
						this.m_listBlobIds.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId(num13, guid4, spfileFragmentId3, false));
						num12++;
					}
					uint num14 = binaryReader.ReadUInt32();
					if (num14 != 0U)
					{
						this.m_listPutTransactions = new ArrayList();
					}
					int num15 = 0;
					while ((long)num15 < (long)((ulong)num14))
					{
						ulong num16 = binaryReader.ReadUInt64();
						byte[] array7 = new byte[16];
						if (16 != binaryReader.Read(array7, 0, 16))
						{
							throw new FormatException();
						}
						Guid guid5 = new Guid(array7);
						uint num17 = binaryReader.ReadUInt32();
						ArrayList arrayList = new ArrayList((int)num17);
						try
						{
							int num18 = 0;
							while ((long)num18 < (long)((ulong)num17))
							{
								ulong num19 = binaryReader.ReadUInt64();
								byte[] array8 = new byte[SPFileFragmentTag.MaxSize];
								for (int k = 20; k < SPFileFragmentTag.MaxSize; k++)
								{
									array8[k] = 0;
								}
								if (20 != binaryReader.Read(array8, 0, 20))
								{
									throw new FormatException();
								}
								SPFileFragmentTag spfileFragmentTag = new SPFileFragmentTag(array8);
								ulong num20 = binaryReader.ReadUInt64();
								bool flag2 = binaryReader.ReadBoolean();
								SPFileFragmentId spfileFragmentId4 = null;
								bool flag3;
								if (num19 == 0UL)
								{
									flag3 = num20 != 0UL || flag2;
									if (num20 != 0UL)
									{
										spfileFragmentId4 = new SPFileFragmentId(BitConverter.GetBytes((long)num20));
									}
								}
								else
								{
									flag3 = false;
									spfileFragmentId4 = new SPFileFragmentId(BitConverter.GetBytes((long)num19));
								}
								IStreamBridge streamBridge = null;
								Stream stream = null;
								try
								{
									ulong num21 = binaryReader.ReadUInt64();
									streamBridge = (IStreamBridge)requestReferences[(int)(checked((IntPtr)num21))];
									stream = SPStreamOnCsiStreamBridge.GetStream(streamBridge, false);
									streamBridge = null;
									arrayList.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut(spfileFragmentTag, spfileFragmentId4, stream, flag3));
									stream = null;
								}
								catch
								{
									stream = (Stream)CleanupHelper.CloseOrDispose(stream, false);
									streamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(streamBridge, true);
									throw;
								}
								num18++;
							}
							this.m_listPutTransactions.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut(num16, guid5, arrayList));
							arrayList = null;
						}
						catch
						{
							if (arrayList != null)
							{
								for (int l = arrayList.Count - 1; l >= 0; l--)
								{
									SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut dataToPut = (SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)arrayList[l];
									dataToPut.stm = (Stream)CleanupHelper.CloseOrDispose(dataToPut.stm, false);
								}
								arrayList.Clear();
								arrayList.TrimToSize();
								arrayList = null;
							}
							throw;
						}
						num15++;
					}
					uint num22 = binaryReader.ReadUInt32();
					if (num22 != 0U)
					{
						this.m_listDeleteAllBelow = new ArrayList();
					}
					int num23 = 0;
					while ((long)num23 < (long)((ulong)num22))
					{
						ulong num24 = binaryReader.ReadUInt64();
						byte[] array9 = new byte[16];
						if (16 != binaryReader.Read(array9, 0, 16))
						{
							throw new FormatException();
						}
						Guid guid6 = new Guid(array9);
						ulong num25 = binaryReader.ReadUInt64();
						SPFileFragmentId spfileFragmentId5 = new SPFileFragmentId(BitConverter.GetBytes((long)num25));
						this.m_listDeleteAllBelow.Add(new SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDeleteAllBelow(num24, guid6, spfileFragmentId5));
						num23++;
					}
				}
			}

			// Token: 0x0601447D RID: 83069 RVA: 0x007D8DAC File Offset: 0x007D6FAC
			public void EncodeResponseStream(SPFileFragmentManager fragManager, out Stream responseStream, ref List<IStreamBridge> responseReferenceList)
			{
				responseStream = null;
				responseReferenceList.Clear();
				SPChunkedStream spchunkedStream = new SPChunkedStream();
				BinaryWriter binaryWriter = new BinaryWriter(spchunkedStream);
				binaryWriter.Write(8U);
				uint num = (uint)((this.m_listSinceIds == null) ? 0 : this.m_listSinceIds.Count);
				binaryWriter.Write(num);
				int num2 = 0;
				while ((long)num2 < (long)((ulong)num))
				{
					SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
					SPFileFragmentCollection spfileFragmentCollection2 = null;
					uint num3 = 0U;
					SPFileFragmentPartition fileFragmentPartition = fragManager.GetFileFragmentPartition(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listSinceIds[num2]).partitionId.ToString("D"));
					SPFileFragmentId spfileFragmentId = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listSinceIds[num2]).id;
					bool fGetLabels = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listSinceIds[num2]).fGetLabels;
					int num4 = 0;
					do
					{
						try
						{
							spfileFragmentCollection2 = fragManager.GetAllFragmentsAfterId(fileFragmentPartition, spfileFragmentId);
							num4 = spfileFragmentCollection2.Count;
							foreach (SPFileFragment spfileFragment in spfileFragmentCollection2)
							{
								spfileFragmentCollection.Add(spfileFragment);
							}
							if (num4 > 0)
							{
								spfileFragmentId = spfileFragmentCollection2[num4 - 1].Id;
							}
						}
						catch (Exception ex)
						{
							fragManager.File.Dirty();
							num3 = SPServerStorageBridge.hrResultFromException(ex);
							string text = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { num3 });
							ULS.SendTraceTag(1802057850U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments since fail as HRESULT 0x{0}. {1}", new object[] { text, ex });
							break;
						}
					}
					while ((long)num4 > fragManager.MaxRows);
					binaryWriter.Write(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listSinceIds[num2]).token);
					binaryWriter.Write(num3);
					if (num3 == 0U)
					{
						uint count = (uint)spfileFragmentCollection.Count;
						binaryWriter.Write(count);
						int num5 = 0;
						while ((long)num5 < (long)((ulong)count))
						{
							SPFileFragment spfileFragment2 = spfileFragmentCollection[num5];
							SPFileFragmentId id = spfileFragment2.Id;
							id.WriteToWriter(binaryWriter);
							if (fGetLabels)
							{
								binaryWriter.Write(true);
								spfileFragment2.Tag.WriteToWriter(binaryWriter, 0, 20);
							}
							else
							{
								binaryWriter.Write(false);
							}
							binaryWriter.Write((ulong)((long)responseReferenceList.Count));
							SPCsiStreamBridge spcsiStreamBridge = new SPCsiStreamBridge(spfileFragment2.Data, true);
							responseReferenceList.Add(spcsiStreamBridge);
							num5++;
						}
					}
					num2++;
				}
				uint num6 = (uint)((this.m_listBlobIds == null) ? 0 : this.m_listBlobIds.Count);
				uint num7 = (uint)((this.m_listBlobTags == null) ? 0 : this.m_listBlobTags.Count);
				uint num8 = (uint)((this.m_listBlobTagsLessThan == null) ? 0 : this.m_listBlobTagsLessThan.Count);
				uint num9 = num6 + num7 + num8;
				binaryWriter.Write(num9);
				if (num9 > 0U)
				{
					int num10 = 0;
					while ((long)num10 < (long)((ulong)num9))
					{
						ulong num11 = 0UL;
						uint num12 = 0U;
						SPFileFragment spfileFragment3 = null;
						SPFileFragmentCollection spfileFragmentCollection3 = null;
						try
						{
							if ((long)num10 < (long)((ulong)num6))
							{
								num11 = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listBlobIds[num10]).token;
								num12 = 0U;
								try
								{
									SPFileFragmentId[] array = new SPFileFragmentId[] { ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listBlobIds[num10]).id };
									spfileFragmentCollection3 = fragManager.GetFragmentsById(fragManager.GetFileFragmentPartition(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndId)this.m_listBlobIds[num10]).partitionId.ToString("D")), array);
									if (spfileFragmentCollection3.Count != 1)
									{
										num12 = 2147500037U;
									}
								}
								catch (FileNotFoundException ex2)
								{
									num12 = SPServerStorageBridge.hrResultFromException(ex2);
								}
								catch (Exception ex3)
								{
									fragManager.File.Dirty();
									num12 = SPServerStorageBridge.hrResultFromException(ex3);
									string text2 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { num12 });
									ULS.SendTraceTag(1802058032U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments by id fail as HRESULT 0x{0}. {1}", new object[] { text2, ex3 });
								}
								if (num12 == 0U)
								{
									spfileFragment3 = spfileFragmentCollection3[0];
								}
							}
							else if ((long)num10 < (long)((ulong)(num6 + num7)))
							{
								num11 = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTag)this.m_listBlobTags[(int)((long)num10 - (long)((ulong)num6))]).token;
								num12 = 0U;
								try
								{
									SPFileFragmentTag[] array2 = new SPFileFragmentTag[] { ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTag)this.m_listBlobTags[(int)((long)num10 - (long)((ulong)num6))]).tag };
									spfileFragmentCollection3 = fragManager.GetLatestFragmentsByTag(fragManager.GetFileFragmentPartition(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTag)this.m_listBlobTags[(int)((long)num10 - (long)((ulong)num6))]).partitionId.ToString("D")), array2);
									if (spfileFragmentCollection3.Count != 1)
									{
										num12 = 2147500037U;
									}
								}
								catch (FileNotFoundException ex4)
								{
									num12 = SPServerStorageBridge.hrResultFromException(ex4);
								}
								catch (Exception ex5)
								{
									fragManager.File.Dirty();
									num12 = SPServerStorageBridge.hrResultFromException(ex5);
									string text3 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { num12 });
									ULS.SendTraceTag(1802058033U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments by tag fail as HRESULT 0x{0}. {1}", new object[] { text3, ex5 });
								}
								if (num12 == 0U)
								{
									spfileFragment3 = spfileFragmentCollection3[0];
								}
							}
							else
							{
								num11 = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTagAndId)this.m_listBlobTagsLessThan[(int)((long)num10 - (long)((ulong)num6) - (long)((ulong)num7))]).token;
								num12 = 0U;
								try
								{
									spfileFragmentCollection3 = fragManager.GetAllFragmentsByTag(fragManager.GetFileFragmentPartition(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTagAndId)this.m_listBlobTagsLessThan[(int)((long)num10 - (long)((ulong)num6) - (long)((ulong)num7))]).partitionId.ToString("D")), ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTagAndId)this.m_listBlobTagsLessThan[(int)((long)num10 - (long)((ulong)num6) - (long)((ulong)num7))]).tag);
								}
								catch (Exception ex6)
								{
									fragManager.File.Dirty();
									num12 = SPServerStorageBridge.hrResultFromException(ex6);
									string text4 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { num12 });
									ULS.SendTraceTag(1802058034U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "get fragments by tag less than fail as HRESULT 0x{0}. {1}", new object[] { text4, ex6 });
								}
								if (num12 == 0U)
								{
									spfileFragment3 = null;
									for (int i = 0; i < spfileFragmentCollection3.Count; i++)
									{
										if ((spfileFragment3 == null || spfileFragmentCollection3[i].Id > spfileFragment3.Id) && spfileFragmentCollection3[i].Id < ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndTagAndId)this.m_listBlobTagsLessThan[(int)((long)num10 - (long)((ulong)num6) - (long)((ulong)num7))]).id)
										{
											spfileFragment3 = spfileFragmentCollection3[i];
										}
									}
									if (spfileFragment3 == null)
									{
										num12 = 2147942402U;
									}
								}
							}
							binaryWriter.Write(num11);
							binaryWriter.Write(num12);
							if (num12 == 0U)
							{
								SPFileFragmentId id2 = spfileFragment3.Id;
								binaryWriter.Write((ulong)id2.privateToInt64());
								binaryWriter.Write((ulong)((long)responseReferenceList.Count));
								SPCsiStreamBridge spcsiStreamBridge2 = new SPCsiStreamBridge(spfileFragment3.Data, true);
								responseReferenceList.Add(spcsiStreamBridge2);
							}
						}
						finally
						{
							if (spfileFragment3 != null)
							{
								spfileFragmentCollection3.Remove(spfileFragment3);
							}
							spfileFragmentCollection3 = (SPFileFragmentCollection)CleanupHelper.CloseOrDispose(spfileFragmentCollection3, false);
						}
						num10++;
					}
				}
				uint num13 = (uint)((this.m_listPutTransactions == null) ? 0 : this.m_listPutTransactions.Count);
				binaryWriter.Write(num13);
				if (num13 > 0U)
				{
					int num14 = 0;
					while ((long)num14 < (long)((ulong)num13))
					{
						int count2 = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).listDataToPut.Count;
						ArrayList arrayList = new ArrayList();
						ArrayList arrayList2 = new ArrayList();
						SPFileFragment[] array3 = null;
						try
						{
							SPFileFragmentPartition fileFragmentPartition2 = fragManager.GetFileFragmentPartition(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).partitionId.ToString("D"));
							for (int j = 0; j < count2; j++)
							{
								SPFileFragmentId oldId = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).listDataToPut[j]).oldId;
								SPFileFragmentTag tag = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).listDataToPut[j]).tag;
								Stream stm = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).listDataToPut[j]).stm;
								bool fDoCoherencyCheck = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).listDataToPut[j]).fDoCoherencyCheck;
								SPFileFragment spfileFragment4 = new SPFileFragment(oldId, tag, fileFragmentPartition2, stm, (int)stm.Length, 0);
								((SPServerStorageBridge.ExecuteHotStorageRequestHelper.DataToPut)((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).listDataToPut[j]).stm = null;
								try
								{
									arrayList.Add(spfileFragment4);
									spfileFragment4 = null;
								}
								catch
								{
									spfileFragment4 = (SPFileFragment)CleanupHelper.CloseOrDispose(spfileFragment4, false);
									throw;
								}
								if (fDoCoherencyCheck)
								{
									arrayList2.Add(SPFileFragmentOperation.SaveByTag);
								}
								else
								{
									arrayList2.Add(SPFileFragmentOperation.SaveById);
								}
							}
							array3 = (SPFileFragment[])arrayList.ToArray(typeof(SPFileFragment));
							SPFileFragmentOperation[] array4 = (SPFileFragmentOperation[])arrayList2.ToArray(typeof(SPFileFragmentOperation));
							uint num15 = 0U;
							SPFileFragmentId[] array5 = null;
							try
							{
								array5 = fragManager.SaveFragments(array3, array4);
							}
							catch (Exception ex7)
							{
								fragManager.File.Dirty();
								num15 = SPServerStorageBridge.hrResultFromException(ex7);
								string text5 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { num15 });
								ULS.SendTraceTag(1802058035U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "put fragments fail as HRESULT 0x{0}. {1}", new object[] { text5, ex7 });
							}
							binaryWriter.Write(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDataToPut)this.m_listPutTransactions[num14]).token);
							binaryWriter.Write(num15);
							if (num15 == 0U)
							{
								binaryWriter.Write((uint)array5.Length);
								for (int k = 0; k < array5.Length; k++)
								{
									array5[k].WriteToWriter(binaryWriter);
								}
							}
						}
						finally
						{
							if (array3 != null)
							{
								for (int l = array3.Length - 1; l >= 0; l--)
								{
									array3[l] = (SPFileFragment)CleanupHelper.CloseOrDispose(array3[l], false);
								}
							}
							if (arrayList != null)
							{
								for (int m = arrayList.Count - 1; m >= 0; m--)
								{
									arrayList[m] = CleanupHelper.CloseOrDispose(arrayList[m], false);
								}
								arrayList.Clear();
								arrayList.TrimToSize();
								arrayList = null;
							}
							if (arrayList2 != null)
							{
								arrayList2.Clear();
								arrayList2.TrimToSize();
								arrayList2 = null;
							}
						}
						num14++;
					}
				}
				uint num16 = (uint)((this.m_listDeleteAllBelow == null) ? 0 : this.m_listDeleteAllBelow.Count);
				binaryWriter.Write(num16);
				int num17 = 0;
				while ((long)num17 < (long)((ulong)num16))
				{
					uint num18 = 0U;
					SPFileFragmentPartition fileFragmentPartition3 = fragManager.GetFileFragmentPartition(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDeleteAllBelow)this.m_listDeleteAllBelow[num17]).partitionId.ToString("D"));
					SPFileFragmentId idWaterline = ((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDeleteAllBelow)this.m_listDeleteAllBelow[num17]).idWaterline;
					try
					{
						fragManager.DeleteFragmentsUntilId(fileFragmentPartition3, idWaterline);
					}
					catch (Exception ex8)
					{
						fragManager.File.Dirty();
						num18 = SPServerStorageBridge.hrResultFromException(ex8);
						string text6 = string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[] { num18 });
						ULS.SendTraceTag(1802058036U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "delete fragments Until Id fail as HRESULT 0x{0}", new object[] { text6 });
					}
					binaryWriter.Write(((SPServerStorageBridge.ExecuteHotStorageRequestHelper.TokenAndDeleteAllBelow)this.m_listDeleteAllBelow[num17]).token);
					binaryWriter.Write(num18);
					num17++;
				}
				spchunkedStream.Position = 0L;
				responseStream = spchunkedStream;
			}

			// Token: 0x0400D438 RID: 54328
			private const int csiTagLength = 20;

			// Token: 0x0400D439 RID: 54329
			private const int guidLength = 16;

			// Token: 0x0400D43A RID: 54330
			private const int CURRENT_VERSION = 8;

			// Token: 0x0400D43B RID: 54331
			private bool m_disposed;

			// Token: 0x0400D43C RID: 54332
			private ArrayList m_listSinceIds;

			// Token: 0x0400D43D RID: 54333
			private ArrayList m_listBlobIds;

			// Token: 0x0400D43E RID: 54334
			private ArrayList m_listBlobTags;

			// Token: 0x0400D43F RID: 54335
			private ArrayList m_listBlobTagsLessThan;

			// Token: 0x0400D440 RID: 54336
			private ArrayList m_listPutTransactions;

			// Token: 0x0400D441 RID: 54337
			private ArrayList m_listDeleteAllBelow;

			// Token: 0x02002025 RID: 8229
			private class TokenAndId
			{
				// Token: 0x0601447F RID: 83071 RVA: 0x007D9A7C File Offset: 0x007D7C7C
				public TokenAndId(ulong inToken, Guid inPartId, SPFileFragmentId inId, bool fGetLabels)
				{
					this.token = inToken;
					this.partitionId = inPartId;
					this.id = inId;
					this.fGetLabels = fGetLabels;
				}

				// Token: 0x0400D442 RID: 54338
				public ulong token;

				// Token: 0x0400D443 RID: 54339
				public Guid partitionId;

				// Token: 0x0400D444 RID: 54340
				public SPFileFragmentId id;

				// Token: 0x0400D445 RID: 54341
				public bool fGetLabels;
			}

			// Token: 0x02002026 RID: 8230
			private class TokenAndTag
			{
				// Token: 0x06014480 RID: 83072 RVA: 0x007D9AA1 File Offset: 0x007D7CA1
				public TokenAndTag(ulong inToken, Guid inPartId, SPFileFragmentTag inTag)
				{
					this.token = inToken;
					this.partitionId = inPartId;
					this.tag = inTag;
				}

				// Token: 0x0400D446 RID: 54342
				public ulong token;

				// Token: 0x0400D447 RID: 54343
				public Guid partitionId;

				// Token: 0x0400D448 RID: 54344
				public SPFileFragmentTag tag;
			}

			// Token: 0x02002027 RID: 8231
			private class TokenAndTagAndId
			{
				// Token: 0x06014481 RID: 83073 RVA: 0x007D9ABE File Offset: 0x007D7CBE
				public TokenAndTagAndId(ulong inToken, Guid inPartId, SPFileFragmentTag inTag, SPFileFragmentId id)
				{
					this.token = inToken;
					this.partitionId = inPartId;
					this.tag = inTag;
					this.id = id;
				}

				// Token: 0x0400D449 RID: 54345
				public ulong token;

				// Token: 0x0400D44A RID: 54346
				public Guid partitionId;

				// Token: 0x0400D44B RID: 54347
				public SPFileFragmentTag tag;

				// Token: 0x0400D44C RID: 54348
				public SPFileFragmentId id;
			}

			// Token: 0x02002028 RID: 8232
			private class DataToPut
			{
				// Token: 0x06014482 RID: 83074 RVA: 0x007D9AE3 File Offset: 0x007D7CE3
				public DataToPut(SPFileFragmentTag inTag, SPFileFragmentId inOldId, Stream inStm, bool fDoCoherencyCheckParm)
				{
					this.tag = inTag;
					this.oldId = inOldId;
					this.stm = inStm;
					this.fDoCoherencyCheck = fDoCoherencyCheckParm;
				}

				// Token: 0x0400D44D RID: 54349
				public SPFileFragmentTag tag;

				// Token: 0x0400D44E RID: 54350
				public SPFileFragmentId oldId;

				// Token: 0x0400D44F RID: 54351
				public bool fDoCoherencyCheck;

				// Token: 0x0400D450 RID: 54352
				public Stream stm;
			}

			// Token: 0x02002029 RID: 8233
			private class TokenAndDataToPut
			{
				// Token: 0x06014483 RID: 83075 RVA: 0x007D9B08 File Offset: 0x007D7D08
				public TokenAndDataToPut(ulong inToken, Guid inPartId, ArrayList inListDataToPut)
				{
					this.token = inToken;
					this.partitionId = inPartId;
					this.listDataToPut = inListDataToPut;
				}

				// Token: 0x0400D451 RID: 54353
				public ulong token;

				// Token: 0x0400D452 RID: 54354
				public Guid partitionId;

				// Token: 0x0400D453 RID: 54355
				public ArrayList listDataToPut;
			}

			// Token: 0x0200202A RID: 8234
			private class TokenAndDeleteAllBelow
			{
				// Token: 0x06014484 RID: 83076 RVA: 0x007D9B25 File Offset: 0x007D7D25
				public TokenAndDeleteAllBelow(ulong inToken, Guid inPartId, SPFileFragmentId inIdWaterLine)
				{
					this.token = inToken;
					this.partitionId = inPartId;
					this.idWaterline = inIdWaterLine;
				}

				// Token: 0x0400D454 RID: 54356
				public ulong token;

				// Token: 0x0400D455 RID: 54357
				public Guid partitionId;

				// Token: 0x0400D456 RID: 54358
				public SPFileFragmentId idWaterline;
			}
		}

		// Token: 0x0200202B RID: 8235
		private class ExecuteColdStorageRequestHelper : IDisposable
		{
			// Token: 0x06014485 RID: 83077 RVA: 0x007D9B44 File Offset: 0x007D7D44
			public ExecuteColdStorageRequestHelper(SPFile spfile, string thicketFolderSuffix)
			{
				SPWeb web = spfile.Web;
				string name = spfile.Name;
				int num = name.LastIndexOf('.');
				bool flag = num > 0;
				if (thicketFolderSuffix == null)
				{
					if (flag)
					{
						thicketFolderSuffix = "_" + name.Substring(num + 1).ToUpperInvariant() + "files";
					}
					else
					{
						thicketFolderSuffix = "_thicketfiles";
					}
				}
				string text = (flag ? name.Remove(num) : name) + thicketFolderSuffix;
				text = web.GetWebRelativeUrl(text, spfile.ParentFolder, true, true);
				this.m_spThicketFolder = web.GetFolder(text);
			}

			// Token: 0x06014486 RID: 83078 RVA: 0x007D9BD8 File Offset: 0x007D7DD8
			private void Clear()
			{
				if (this.m_listRequests != null)
				{
					for (int i = this.m_listRequests.Count - 1; i >= 0; i--)
					{
						SPServerStorageBridge.ExecuteColdStorageRequestHelper.TokenAndData tokenAndData = (SPServerStorageBridge.ExecuteColdStorageRequestHelper.TokenAndData)this.m_listRequests[i];
						tokenAndData.stream = (Stream)CleanupHelper.CloseOrDispose(tokenAndData.stream, false);
						tokenAndData.labels.Clear();
						tokenAndData.labels.TrimToSize();
						tokenAndData.labels = null;
					}
					this.m_listRequests.Clear();
					this.m_listRequests.TrimToSize();
					this.m_listRequests = null;
				}
			}

			// Token: 0x06014487 RID: 83079 RVA: 0x007D9C68 File Offset: 0x007D7E68
			void IDisposable.Dispose()
			{
				if (!this.m_disposed)
				{
					this.Clear();
					this.m_disposed = true;
				}
			}

			// Token: 0x06014488 RID: 83080 RVA: 0x007D9C80 File Offset: 0x007D7E80
			private string ConstructBlobFileName(string label, string wzType, bool fFullUrl)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (fFullUrl)
				{
					stringBuilder.Append(this.m_spThicketFolder.Url);
					stringBuilder.Append("/");
				}
				stringBuilder.Append(label);
				stringBuilder.Append(".");
				stringBuilder.Append(wzType);
				return stringBuilder.ToString();
			}

			// Token: 0x06014489 RID: 83081 RVA: 0x007D9CD8 File Offset: 0x007D7ED8
			public void ParseRequestStream(Stream request, object[] requestReferences)
			{
				this.Clear();
				using (BinaryReader binaryReader = new BinaryReader(request))
				{
					uint num = binaryReader.ReadUInt32();
					if (num != 1U)
					{
						ULS.SendTraceTag(929853809U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.ParseRequestStream:  Schema version {0} does not match expected version of {1}", new object[] { num, 1 });
						throw new FormatException();
					}
					uint num2 = binaryReader.ReadUInt32();
					if (num2 != 0U)
					{
						this.m_listRequests = new ArrayList();
					}
					int num3 = 0;
					while ((long)num3 < (long)((ulong)num2))
					{
						ulong num4 = binaryReader.ReadUInt64();
						uint num5 = binaryReader.ReadUInt32();
						uint num6 = binaryReader.ReadUInt32();
						IStreamBridge streamBridge = null;
						Stream stream = null;
						ArrayList arrayList = new ArrayList();
						try
						{
							int num7 = 0;
							while ((long)num7 < (long)((ulong)num6))
							{
								byte[] array = new byte[16];
								if (16 != binaryReader.Read(array, 0, 16))
								{
									ULS.SendTraceTag(929853810U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.ParseRequestStream:  failed to read blob label");
									throw new FormatException();
								}
								uint num8 = binaryReader.ReadUInt32();
								arrayList.Add(new SPServerStorageBridge.ExecuteColdStorageRequestHelper.Label(new Guid(array), num8));
								num7++;
							}
							uint num9 = binaryReader.ReadUInt32();
							byte[] array2 = binaryReader.ReadBytes((int)(num9 * 2U));
							string @string = Encoding.Unicode.GetString(array2);
							if (num5 == 0U)
							{
								ulong num10 = binaryReader.ReadUInt64();
								streamBridge = (IStreamBridge)requestReferences[(int)(checked((IntPtr)num10))];
								stream = SPStreamOnCsiStreamBridge.GetStream(streamBridge, false);
								streamBridge = null;
							}
							this.m_listRequests.Add(new SPServerStorageBridge.ExecuteColdStorageRequestHelper.TokenAndData(num4, num5, num6, arrayList, @string, stream));
							stream = null;
							arrayList = null;
						}
						finally
						{
							streamBridge = (IStreamBridge)CleanupHelper.CloseOrDispose(streamBridge, true);
							stream = (Stream)CleanupHelper.CloseOrDispose(stream, false);
							if (arrayList != null)
							{
								arrayList.Clear();
								arrayList.TrimToSize();
								arrayList = null;
							}
						}
						num3++;
					}
				}
			}

			// Token: 0x0601448A RID: 83082 RVA: 0x007D9ECC File Offset: 0x007D80CC
			public void EncodeResponseStream(out Stream responseStream, ref List<IStreamBridge> responseReferenceList)
			{
				responseStream = null;
				responseReferenceList.Clear();
				SPChunkedStream spchunkedStream = new SPChunkedStream();
				BinaryWriter binaryWriter = new BinaryWriter(spchunkedStream);
				binaryWriter.Write(1U);
				uint num = (uint)((this.m_listRequests == null) ? 0 : this.m_listRequests.Count);
				binaryWriter.Write(num);
				int num2 = 0;
				while ((long)num2 < (long)((ulong)num))
				{
					IntPtr intPtr = IntPtr.Zero;
					uint num3 = 0U;
					SPServerStorageBridge.ExecuteColdStorageRequestHelper.TokenAndData tokenAndData = (SPServerStorageBridge.ExecuteColdStorageRequestHelper.TokenAndData)this.m_listRequests[num2];
					binaryWriter.Write(tokenAndData.token);
					binaryWriter.Write(tokenAndData.cbr);
					try
					{
						switch (tokenAndData.cbr)
						{
						case 0U:
						{
							string text = this.ConstructBlobFileName(((SPServerStorageBridge.ExecuteColdStorageRequestHelper.Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, true);
							SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
							spfileCollectionAddParameters.CreateParentFolder = true;
							spfileCollectionAddParameters.Overwrite = false;
							try
							{
								this.m_spThicketFolder.Files.Add(text, tokenAndData.stream, spfileCollectionAddParameters);
							}
							catch (SPException ex)
							{
								if (ex.ErrorCode != -2147024713 && ex.ErrorCode != -2147024816)
								{
									num3 = (uint)ex.ErrorCode;
								}
							}
							binaryWriter.Write(num3);
							break;
						}
						case 1U:
						{
							string text2 = this.ConstructBlobFileName(((SPServerStorageBridge.ExecuteColdStorageRequestHelper.Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, true);
							SPFile file = this.m_spThicketFolder.Files.Web.GetFile(text2);
							binaryWriter.Write(num3);
							SPCsiStreamBridge spcsiStreamBridge = new SPCsiStreamBridge(file.OpenBinaryStream(), true);
							binaryWriter.Write((ulong)((long)responseReferenceList.Count));
							responseReferenceList.Add(spcsiStreamBridge);
							break;
						}
						case 2U:
						{
							string text3 = this.ConstructBlobFileName(((SPServerStorageBridge.ExecuteColdStorageRequestHelper.Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, true);
							SPFile file2 = this.m_spThicketFolder.Files.Web.GetFile(text3);
							if (!file2.Exists)
							{
								num3 = 2147942402U;
							}
							else
							{
								file2.Delete();
							}
							binaryWriter.Write(num3);
							break;
						}
						case 3U:
							if (this.m_spThicketFolder.Exists)
							{
								Hashtable hashtable = new Hashtable();
								LinkedList<string> linkedList = new LinkedList<string>();
								for (int i = (int)(tokenAndData.nLabels - 1U); i >= 0; i--)
								{
									string text4 = this.ConstructBlobFileName(((SPServerStorageBridge.ExecuteColdStorageRequestHelper.Label)tokenAndData.labels[i]).ToString(), tokenAndData.wzType, false);
									try
									{
										hashtable.Add(text4, true);
									}
									catch (ArgumentException)
									{
									}
								}
								SPFileCollection files = this.m_spThicketFolder.Files;
								int count = files.Count;
								for (int j = 0; j < count; j++)
								{
									string name = files[j].Name;
									if (name.EndsWith(tokenAndData.wzType, StringComparison.OrdinalIgnoreCase) && !hashtable.Contains(name))
									{
										linkedList.AddLast(files[j].Url);
									}
								}
								foreach (string text5 in linkedList)
								{
									try
									{
										files.Web.GetFile(text5).Delete();
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(929853811U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.EncodeResponseStream: Ignoring exception while deleteing files in DeleteAllExcept\n{0}", new object[] { ex2.ToString() });
									}
								}
								if (tokenAndData.nLabels == 0U && this.m_spThicketFolder.ItemCount == 0)
								{
									try
									{
										this.m_spThicketFolder.Delete();
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(1664444517U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.EncodeResponseStream: Ignoring exception while deleteing the empty thicket folder in DeleteAllExcept\n{0}", new object[] { ex3.ToString() });
									}
								}
							}
							binaryWriter.Write(num3);
							break;
						case 4U:
							if (this.m_spThicketFolder != null)
							{
								string text6 = this.ConstructBlobFileName(((SPServerStorageBridge.ExecuteColdStorageRequestHelper.Label)tokenAndData.labels[0]).ToString(), tokenAndData.wzType, true);
								SPFile file3 = this.m_spThicketFolder.Files.Web.GetFile(text6);
								if (!file3.CheckExists())
								{
									num3 = 2147942402U;
								}
							}
							else
							{
								num3 = 2147942402U;
							}
							binaryWriter.Write(num3);
							break;
						default:
							throw new InvalidOperationException();
						}
					}
					catch (Exception ex4)
					{
						num3 = SPServerStorageBridge.hrResultFromException(ex4);
						binaryWriter.Write(num3);
						ULS.SendTraceTag(929853812U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ExecuteColdBlobStoreRequest.EncodeResponseStream: Ignoring exception and passing HResult to response stream\n{0}", new object[] { ex4.ToString() });
						if (intPtr != IntPtr.Zero)
						{
							Marshal.Release(intPtr);
							intPtr = IntPtr.Zero;
						}
					}
					num2++;
				}
				spchunkedStream.Position = 0L;
				responseStream = spchunkedStream;
			}

			// Token: 0x0400D457 RID: 54359
			private const int guidLength = 16;

			// Token: 0x0400D458 RID: 54360
			private const int CURRENT_VERSION = 1;

			// Token: 0x0400D459 RID: 54361
			private bool m_disposed;

			// Token: 0x0400D45A RID: 54362
			private SPFolder m_spThicketFolder;

			// Token: 0x0400D45B RID: 54363
			private ArrayList m_listRequests;

			// Token: 0x0200202C RID: 8236
			public enum ColdBlobRequest
			{
				// Token: 0x0400D45D RID: 54365
				cbrPut,
				// Token: 0x0400D45E RID: 54366
				cbrGet,
				// Token: 0x0400D45F RID: 54367
				cbrDelete,
				// Token: 0x0400D460 RID: 54368
				cbrDeleteAllExcept,
				// Token: 0x0400D461 RID: 54369
				cbrExists
			}

			// Token: 0x0200202D RID: 8237
			private class TokenAndData
			{
				// Token: 0x0601448B RID: 83083 RVA: 0x007DA410 File Offset: 0x007D8610
				public TokenAndData(ulong inToken, uint inCbr, uint inNLabels, ArrayList inLabels, string inWzType, Stream inStream)
				{
					this.token = inToken;
					this.cbr = inCbr;
					this.nLabels = inNLabels;
					this.labels = inLabels;
					this.wzType = inWzType;
					this.stream = inStream;
				}

				// Token: 0x0400D462 RID: 54370
				public ulong token;

				// Token: 0x0400D463 RID: 54371
				public uint cbr;

				// Token: 0x0400D464 RID: 54372
				public uint nLabels;

				// Token: 0x0400D465 RID: 54373
				public ArrayList labels;

				// Token: 0x0400D466 RID: 54374
				public string wzType;

				// Token: 0x0400D467 RID: 54375
				public Stream stream;
			}

			// Token: 0x0200202E RID: 8238
			private class Label
			{
				// Token: 0x0601448C RID: 83084 RVA: 0x007DA445 File Offset: 0x007D8645
				public Label(Guid guid, uint n)
				{
					this.guid = guid;
					this.n = n;
				}

				// Token: 0x0601448D RID: 83085 RVA: 0x007DA45C File Offset: 0x007D865C
				public override string ToString()
				{
					return this.guid.ToString() + ((this.n == 0U) ? "" : ("." + this.n.ToString("X8")));
				}

				// Token: 0x0400D468 RID: 54376
				public Guid guid;

				// Token: 0x0400D469 RID: 54377
				public uint n;
			}
		}
	}
}
