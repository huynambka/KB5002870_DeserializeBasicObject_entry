using System;
using System.Collections.Generic;
using System.IO;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x020010DE RID: 4318
	internal class CobaltTransientDataBlobPartition<TCobaltBlobType> where TCobaltBlobType : CobaltTransientDataBlob, new()
	{
		// Token: 0x0600ADBC RID: 44476 RVA: 0x0045D430 File Offset: 0x0045B630
		internal CobaltTransientDataBlobPartition(SPFile spFile, DisposalEscrow disposalEscrow)
		{
			this.m_spFile = spFile;
			this.m_cobaltBlobObj = default(TCobaltBlobType);
			this.m_disposalEscrow = disposalEscrow;
			TCobaltBlobType tcobaltBlobType = (TCobaltBlobType)((object)Activator.CreateInstance(typeof(TCobaltBlobType)));
			Guid partitionId = tcobaltBlobType.PartitionId;
			try
			{
				SPFileFragmentPartition fileFragmentPartition = this.m_spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.ToString("D"));
				this.m_partitionIndex = fileFragmentPartition.privateToByte();
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException("Partition with supplied id" + partitionId + " not defined");
			}
		}

		// Token: 0x0600ADBD RID: 44477 RVA: 0x0045D4E0 File Offset: 0x0045B6E0
		internal TCobaltBlobType GetCobaltBlob(bool fCreateIfNotExists)
		{
			TCobaltBlobType cobaltBlobObj;
			try
			{
				SPFileStreamManager spfileStreamManager = new SPFileStreamManager(this.m_partitionIndex, this.m_spFile.Web.Site.ContentDatabase.Id, null);
				this.m_disposalEscrow.Add(spfileStreamManager);
				this.m_spFileStreamStore = spfileStreamManager.CreateStoreForDoc(this.m_spFile, null);
				this.m_spBackingStore = new SPFileStreamHostBlobStore(this.m_spFileStreamStore, this.m_disposalEscrow, null, null);
				HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery
				{
					HostBlobId = this.m_hostBlobId
				};
				this.m_spBackingStore.ExecuteQuery(new StoreQuery[] { blobQuery });
				HostBlobStore.Blob queriedBlob = blobQuery.QueriedBlob;
				Stream stream = null;
				if (queriedBlob != null)
				{
					stream = new StreamFromBytes(queriedBlob.Data, default(PositiveInt), false);
					this.m_disposalEscrow.Add(stream);
				}
				if (stream == null || stream.Length == 0L)
				{
					this.m_cobaltBlobObj = (fCreateIfNotExists ? new TCobaltBlobType() : default(TCobaltBlobType));
				}
				else
				{
					this.m_cobaltBlobObj = new TCobaltBlobType();
					try
					{
						this.m_cobaltBlobObj.DeserializeBlob(stream);
					}
					catch (Exception)
					{
						this.DeleteCobaltBlob();
						ULS.SendTraceTag(17363614U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob failed deserialization. Deleting this partition and starting over: {0}", new object[] { typeof(TCobaltBlobType).ToString() });
						return this.m_cobaltBlobObj;
					}
					if (SPKillSwitch.IsActivated(CobaltTransientDataBlobPartition<TCobaltBlobType>.StopDeletingStaleCoauthBlobsKillSwitch, "1/24/2018", "SNAP_StopDeletingStaleCoauthBlobsKillSwitch"))
					{
						SharedLockBlob sharedLockBlob = this.m_cobaltBlobObj as SharedLockBlob;
						EditorsTableBlob editorsTableBlob = this.m_cobaltBlobObj as EditorsTableBlob;
						if (sharedLockBlob != null && sharedLockBlob.CountOfClients() == 0)
						{
							this.DeleteNonDefaultCobaltBlobPartitions();
							throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, 0U), 0U);
						}
						if (editorsTableBlob != null && editorsTableBlob.CountOfClients() == 0)
						{
							this.DeleteNonDefaultCobaltBlobPartitions();
							throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, 0U), 0U);
						}
					}
				}
				if (this.m_cobaltBlobObj != null)
				{
					ULS.SendTraceTag(17363615U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob read succeeded: {0}", new object[] { typeof(TCobaltBlobType).ToString() });
				}
				else
				{
					ULS.SendTraceTag(17363616U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob not found: {0}", new object[] { typeof(TCobaltBlobType).ToString() });
				}
				cobaltBlobObj = this.m_cobaltBlobObj;
			}
			catch (ErrorException ex)
			{
				ULS.SendTraceTag(17363617U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob read failed with bsn={0} with Exception {1}. Callstack: {2}", new object[]
				{
					(this.m_spFileStreamStore != null) ? this.m_spFileStreamStore.CurrentStoreBSN : (-1L),
					ex.ToString(),
					ex.StackTrace
				});
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17363618U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Cobalt blob failed to read with exception: {0}. Callstack: {1}", new object[]
				{
					ex2.ToString(),
					ex2.StackTrace
				});
				throw new ErrorException(HostServices.MapExceptionToCobaltError(ex2, null), 0U);
			}
			return cobaltBlobObj;
		}

		// Token: 0x0600ADBE RID: 44478 RVA: 0x0045D848 File Offset: 0x0045BA48
		internal void WriteCobaltBlob(TCobaltBlobType cobaltBlob)
		{
			try
			{
				using (SPChunkedStream spchunkedStream = new SPChunkedStream())
				{
					cobaltBlob.OnWriteBlob();
					cobaltBlob.SerializeBlob(spchunkedStream);
					if (this.m_spBackingStore == null)
					{
						throw new InvalidOperationException("Cannot overwrite blob that hasn't been fetched yet; can result in data loss");
					}
					HostBlobStore.Update update = this.m_spBackingStore.CreateUpdate(null, null);
					Atom atom = Atom.CreateFromStream(spchunkedStream);
					update.PutBlob(this.m_hostBlobId, atom, BlobChangeFrequency.Frequent, BlobTag.General);
					update.Commit();
				}
				this.m_cobaltBlobObj = cobaltBlob;
				ULS.SendTraceTag(17363619U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob write succeeded: {0}", new object[] { typeof(TCobaltBlobType).ToString() });
			}
			catch (ErrorException ex)
			{
				ULS.SendTraceTag(17363648U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob commit failed with bsn={0} with Exception {1}. Callstack: {2}", new object[]
				{
					(this.m_spFileStreamStore != null) ? this.m_spFileStreamStore.CurrentStoreBSN : (-1L),
					ex.ToString(),
					ex.StackTrace
				});
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17363649U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Cobalt blob failed to write with generic exception: {0}. Callstack: {1}", new object[]
				{
					ex2.ToString(),
					ex2.StackTrace
				});
				throw new ErrorException(HostServices.MapExceptionToCobaltError(ex2, null), 0U);
			}
		}

		// Token: 0x0600ADBF RID: 44479 RVA: 0x0045D9C8 File Offset: 0x0045BBC8
		internal void DeleteCobaltBlob()
		{
			try
			{
				if (this.m_spFileStreamStore == null)
				{
					SPFileStreamManager spfileStreamManager = new SPFileStreamManager(this.m_partitionIndex, this.m_spFile.Web.Site.ContentDatabase.Id, null);
					this.m_disposalEscrow.Add(spfileStreamManager);
					this.m_spFileStreamStore = spfileStreamManager.CreateStoreForDoc(this.m_spFile, null);
				}
				this.m_spFileStreamStore.DeleteAllBlobs(true);
				ULS.SendTraceTag(17363650U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob delete succeeded: {0}", new object[] { typeof(TCobaltBlobType).ToString() });
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(17363651U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Deleting cobalt blob of type {0} threw error: {1}. ERROR HANDLED and IGNORED. Callstack: {2}", new object[]
				{
					typeof(TCobaltBlobType).ToString(),
					ex.Message.ToString(),
					ex.StackTrace
				});
			}
		}

		// Token: 0x0600ADC0 RID: 44480 RVA: 0x0045DAD4 File Offset: 0x0045BCD4
		private void DeleteAllCobaltBlobsFromPartition(Guid partitionId)
		{
			try
			{
				byte b = this.m_spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.ToString("D")).privateToByte();
				SPFileStreamManager spfileStreamManager = new SPFileStreamManager(b, this.m_spFile.Web.Site.ContentDatabase.Id, null);
				this.m_disposalEscrow.Add(spfileStreamManager);
				SPFileStreamStore spfileStreamStore = spfileStreamManager.CreateStoreForDoc(this.m_spFile, null);
				spfileStreamStore.DeleteAllBlobs(true);
				ULS.SendTraceTag(17363652U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt delete all blobs from partition {0} succeeded: {0}", new object[] { partitionId.ToString() });
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(17363653U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Deleting cobalt blobs in partition {0} threw error: {1}. ERROR HANDLED and IGNORED.", new object[]
				{
					partitionId.ToString(),
					ex.Message.ToString()
				});
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException("Partition with supplied id" + partitionId + " not defined", "partitionId");
			}
		}

		// Token: 0x0600ADC1 RID: 44481 RVA: 0x0045DC0C File Offset: 0x0045BE0C
		internal void DeleteNonDefaultCobaltBlobPartitions()
		{
			Guid[] array = new Guid[]
			{
				SPFileFragmentManager.s_Partition1,
				VersioningBlob.VersioningPartitionId,
				EditorsTableBlob.EditorsPartitionId,
				SharedLockBlob.SharedLockBlobPartitionId
			};
			foreach (Guid guid in array)
			{
				if (this.m_cobaltBlobObj != null && guid == this.m_cobaltBlobObj.PartitionId)
				{
					this.DeleteCobaltBlob();
				}
				else
				{
					this.DeleteAllCobaltBlobsFromPartition(guid);
				}
			}
		}

		// Token: 0x040063BF RID: 25535
		private TCobaltBlobType m_cobaltBlobObj;

		// Token: 0x040063C0 RID: 25536
		private readonly byte m_partitionIndex;

		// Token: 0x040063C1 RID: 25537
		private readonly SPFile m_spFile;

		// Token: 0x040063C2 RID: 25538
		private readonly DisposalEscrow m_disposalEscrow;

		// Token: 0x040063C3 RID: 25539
		private SPFileStreamHostBlobStore m_spBackingStore;

		// Token: 0x040063C4 RID: 25540
		private SPFileStreamStore m_spFileStreamStore;

		// Token: 0x040063C5 RID: 25541
		private ulong m_hostBlobId = 2UL;

		// Token: 0x040063C6 RID: 25542
		private static Guid StopDeletingStaleCoauthBlobsKillSwitch = new Guid("025303a7-25a3-48ee-80e0-fbe9c701be45");
	}
}
