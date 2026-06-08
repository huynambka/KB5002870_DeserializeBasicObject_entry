using System;
using System.Collections.Generic;
using System.IO;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library;

internal class CobaltTransientDataBlobPartition<TCobaltBlobType> where TCobaltBlobType : CobaltTransientDataBlob, new()
{
	private TCobaltBlobType m_cobaltBlobObj;

	private readonly byte m_partitionIndex;

	private readonly SPFile m_spFile;

	private readonly DisposalEscrow m_disposalEscrow;

	private SPFileStreamHostBlobStore m_spBackingStore;

	private SPFileStreamStore m_spFileStreamStore;

	private ulong m_hostBlobId = 2uL;

	private static Guid StopDeletingStaleCoauthBlobsKillSwitch = new Guid("025303a7-25a3-48ee-80e0-fbe9c701be45");

	internal CobaltTransientDataBlobPartition(SPFile spFile, DisposalEscrow disposalEscrow)
	{
		m_spFile = spFile;
		m_cobaltBlobObj = null;
		m_disposalEscrow = disposalEscrow;
		TCobaltBlobType val = (TCobaltBlobType)Activator.CreateInstance(typeof(TCobaltBlobType));
		Guid partitionId = val.PartitionId;
		try
		{
			SPFileFragmentPartition fileFragmentPartition = m_spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.ToString("D"));
			m_partitionIndex = fileFragmentPartition.privateToByte();
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Concat("Partition with supplied id", partitionId, " not defined"));
		}
	}

	internal TCobaltBlobType GetCobaltBlob(bool fCreateIfNotExists)
	{
		try
		{
			SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(m_partitionIndex, m_spFile.Web.Site.ContentDatabase.Id);
			m_disposalEscrow.Add(sPFileStreamManager);
			m_spFileStreamStore = sPFileStreamManager.CreateStoreForDoc(m_spFile);
			m_spBackingStore = new SPFileStreamHostBlobStore(m_spFileStreamStore, m_disposalEscrow);
			HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery();
			blobQuery.HostBlobId = m_hostBlobId;
			HostBlobStore.BlobQuery blobQuery2 = blobQuery;
			m_spBackingStore.ExecuteQuery(blobQuery2);
			HostBlobStore.Blob queriedBlob = blobQuery2.QueriedBlob;
			Stream stream = null;
			if (queriedBlob != null)
			{
				stream = new StreamFromBytes(queriedBlob.Data);
				m_disposalEscrow.Add(stream);
			}
			if (stream == null || stream.Length == 0)
			{
				m_cobaltBlobObj = (fCreateIfNotExists ? new TCobaltBlobType() : null);
			}
			else
			{
				m_cobaltBlobObj = new TCobaltBlobType();
				try
				{
					m_cobaltBlobObj.DeserializeBlob(stream);
				}
				catch (Exception)
				{
					DeleteCobaltBlob();
					ULS.SendTraceTag(17363614u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob failed deserialization. Deleting this partition and starting over: {0}", typeof(TCobaltBlobType).ToString());
					return m_cobaltBlobObj;
				}
				if (SPKillSwitch.IsActivated(StopDeletingStaleCoauthBlobsKillSwitch, "1/24/2018", "SNAP_StopDeletingStaleCoauthBlobsKillSwitch"))
				{
					SharedLockBlob sharedLockBlob = m_cobaltBlobObj as SharedLockBlob;
					EditorsTableBlob editorsTableBlob = m_cobaltBlobObj as EditorsTableBlob;
					if (sharedLockBlob != null && sharedLockBlob.CountOfClients() == 0)
					{
						DeleteNonDefaultCobaltBlobPartitions();
						throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater));
					}
					if (editorsTableBlob != null && editorsTableBlob.CountOfClients() == 0)
					{
						DeleteNonDefaultCobaltBlobPartitions();
						throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater));
					}
				}
			}
			if (m_cobaltBlobObj != null)
			{
				ULS.SendTraceTag(17363615u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob read succeeded: {0}", typeof(TCobaltBlobType).ToString());
			}
			else
			{
				ULS.SendTraceTag(17363616u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob not found: {0}", typeof(TCobaltBlobType).ToString());
			}
			return m_cobaltBlobObj;
		}
		catch (ErrorException ex2)
		{
			ULS.SendTraceTag(17363617u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob read failed with bsn={0} with Exception {1}. Callstack: {2}", (m_spFileStreamStore != null) ? m_spFileStreamStore.CurrentStoreBSN : (-1), ex2.ToString(), ex2.StackTrace);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17363618u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Cobalt blob failed to read with exception: {0}. Callstack: {1}", ex3.ToString(), ex3.StackTrace);
			throw new ErrorException(HostServices.MapExceptionToCobaltError(ex3, null));
		}
	}

	internal void WriteCobaltBlob(TCobaltBlobType cobaltBlob)
	{
		try
		{
			using (SPChunkedStream sPChunkedStream = new SPChunkedStream())
			{
				cobaltBlob.OnWriteBlob();
				cobaltBlob.SerializeBlob(sPChunkedStream);
				if (m_spBackingStore == null)
				{
					throw new InvalidOperationException("Cannot overwrite blob that hasn't been fetched yet; can result in data loss");
				}
				HostBlobStore.Update update = m_spBackingStore.CreateUpdate();
				Atom data = Atom.CreateFromStream(sPChunkedStream);
				update.PutBlob(m_hostBlobId, data, BlobChangeFrequency.Frequent);
				update.Commit();
			}
			m_cobaltBlobObj = cobaltBlob;
			ULS.SendTraceTag(17363619u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob write succeeded: {0}", typeof(TCobaltBlobType).ToString());
		}
		catch (ErrorException ex)
		{
			ULS.SendTraceTag(17363648u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob commit failed with bsn={0} with Exception {1}. Callstack: {2}", (m_spFileStreamStore != null) ? m_spFileStreamStore.CurrentStoreBSN : (-1), ex.ToString(), ex.StackTrace);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17363649u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Cobalt blob failed to write with generic exception: {0}. Callstack: {1}", ex2.ToString(), ex2.StackTrace);
			throw new ErrorException(HostServices.MapExceptionToCobaltError(ex2, null));
		}
	}

	internal void DeleteCobaltBlob()
	{
		try
		{
			if (m_spFileStreamStore == null)
			{
				SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(m_partitionIndex, m_spFile.Web.Site.ContentDatabase.Id);
				m_disposalEscrow.Add(sPFileStreamManager);
				m_spFileStreamStore = sPFileStreamManager.CreateStoreForDoc(m_spFile);
			}
			m_spFileStreamStore.DeleteAllBlobs();
			ULS.SendTraceTag(17363650u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt blob delete succeeded: {0}", typeof(TCobaltBlobType).ToString());
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(17363651u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Deleting cobalt blob of type {0} threw error: {1}. ERROR HANDLED and IGNORED. Callstack: {2}", typeof(TCobaltBlobType).ToString(), ex.Message.ToString(), ex.StackTrace);
		}
	}

	private void DeleteAllCobaltBlobsFromPartition(Guid partitionId)
	{
		try
		{
			byte partition = m_spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.ToString("D")).privateToByte();
			SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(partition, m_spFile.Web.Site.ContentDatabase.Id);
			m_disposalEscrow.Add(sPFileStreamManager);
			SPFileStreamStore sPFileStreamStore = sPFileStreamManager.CreateStoreForDoc(m_spFile);
			sPFileStreamStore.DeleteAllBlobs();
			ULS.SendTraceTag(17363652u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Cobalt delete all blobs from partition {0} succeeded: {0}", partitionId.ToString());
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(17363653u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Deleting cobalt blobs in partition {0} threw error: {1}. ERROR HANDLED and IGNORED.", partitionId.ToString(), ex.Message.ToString());
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Concat("Partition with supplied id", partitionId, " not defined"), "partitionId");
		}
	}

	internal void DeleteNonDefaultCobaltBlobPartitions()
	{
		Guid[] array = new Guid[4]
		{
			SPFileFragmentManager.s_Partition1,
			VersioningBlob.VersioningPartitionId,
			EditorsTableBlob.EditorsPartitionId,
			SharedLockBlob.SharedLockBlobPartitionId
		};
		Guid[] array2 = array;
		foreach (Guid guid in array2)
		{
			if (m_cobaltBlobObj != null && guid == m_cobaltBlobObj.PartitionId)
			{
				DeleteCobaltBlob();
			}
			else
			{
				DeleteAllCobaltBlobsFromPartition(guid);
			}
		}
	}
}
