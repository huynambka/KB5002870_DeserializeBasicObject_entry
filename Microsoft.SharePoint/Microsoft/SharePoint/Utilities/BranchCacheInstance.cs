using System;
using BranchCache;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010DA RID: 4314
	internal class BranchCacheInstance
	{
		// Token: 0x0600ADA3 RID: 44451 RVA: 0x0045CAA5 File Offset: 0x0045ACA5
		private BranchCacheInstance(DisposalEscrow disposalEscrow)
		{
			this.m_hashGenerator = new HashGenerator(this.MinSizeInBytesToHash);
			if (this.m_hashGenerator != null)
			{
				disposalEscrow.Add(this.m_hashGenerator);
			}
			this.m_disposalEscrow = disposalEscrow;
		}

		// Token: 0x0600ADA4 RID: 44452 RVA: 0x0045CAE8 File Offset: 0x0045ACE8
		public static CellStorageConfig.AllocateHashesDelegate CreateHashGenerationDelegate(DisposalEscrow disposalEscrow)
		{
			BranchCacheInstance branchCacheInstance;
			return BranchCacheInstance.CreateHashGenerationDelegate(disposalEscrow, out branchCacheInstance);
		}

		// Token: 0x0600ADA5 RID: 44453 RVA: 0x0045CB1C File Offset: 0x0045AD1C
		internal static CellStorageConfig.AllocateHashesDelegate CreateHashGenerationDelegate(DisposalEscrow disposalEscrow, out BranchCacheInstance instance)
		{
			instance = null;
			if (BranchCacheInstance.s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_DISABLED)
			{
				return null;
			}
			if (BranchCacheInstance.s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE)
			{
				using (BranchCacheInstance.s_lock.AcquireWriterLock())
				{
					if (BranchCacheInstance.s_statusAttempts > 0L && (BranchCacheInstance.s_timeInTicksOfRetry == 0L || DateTime.UtcNow.Ticks < BranchCacheInstance.s_timeInTicksOfRetry))
					{
						return null;
					}
					BranchCacheInstance.s_statusAttempts += 1L;
					BranchCacheInstance.s_timeInTicksOfRetry = 0L;
				}
			}
			instance = new BranchCacheInstance(disposalEscrow);
			if (instance.m_hashGenerator != null && BranchCacheInstance.s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE)
			{
				BranchCacheInstance instanceT = instance;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					BranchCacheInstance.s_hashingStatus = instanceT.m_hashGenerator.GetHashingStatus();
				});
				if (BranchCacheInstance.s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE && BranchCacheInstance.s_statusAttempts <= 10L)
				{
					BranchCacheInstance.s_timeInTicksOfRetry = DateTime.UtcNow.Ticks + 300000000L;
				}
				ULS.SendTraceTag(17363654U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "BranchCache: GetHashingStatus returned {0} on attempt {1} retry : {2}", new object[]
				{
					BranchCacheInstance.s_hashingStatus,
					BranchCacheInstance.s_statusAttempts,
					BranchCacheInstance.s_timeInTicksOfRetry != 0L
				});
			}
			if (BranchCacheInstance.s_hashingStatus != PeerDistStatus.PEERDIST_STATUS_AVAILABLE)
			{
				return null;
			}
			ULS.SendTraceTag(17363655U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "BranchCache: Hashing Active, Delegate created.");
			return new CellStorageConfig.AllocateHashesDelegate(instance.CalculateHash);
		}

		// Token: 0x0600ADA6 RID: 44454 RVA: 0x0045CCD8 File Offset: 0x0045AED8
		public DataElementHashes CalculateHash(Atom data, ArrayGuid cellSchemaId)
		{
			if (cellSchemaId != GenericFda.SchemaId)
			{
				return null;
			}
			if (data.Length < this.MinSizeInBytesToHash)
			{
				return null;
			}
			SPChunkedStream output = new SPChunkedStream(512);
			bool hashGenerated = false;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				hashGenerated = this.m_hashGenerator.GenerateHashForData(new StreamFromBytes(data, default(PositiveInt), false), output);
			});
			DataElementHashes dataElementHashes = null;
			if (hashGenerated)
			{
				DisposableAtomFromStream disposableAtomFromStream = new DisposableAtomFromStream(output);
				this.m_disposalEscrow.Add(disposableAtomFromStream);
				dataElementHashes = new DataElementHashes
				{
					new DataElementHash(HashingScheme.WindowsBranchCache, disposableAtomFromStream)
				};
				ULS.SendTraceTag(17363656U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx, "BranchCache: Hashing success for element size {0}, hashsize {1}.", new object[] { data.Length, output.Length });
			}
			else
			{
				output.Dispose();
				ULS.SendTraceTag(17363657U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx, "BranchCache: Hashing failed for element size {0}.", new object[] { data.Length });
			}
			return dataElementHashes;
		}

		// Token: 0x040063AD RID: 25517
		public long MinSizeInBytesToHash = 1024L;

		// Token: 0x040063AE RID: 25518
		private static long s_timeInTicksOfRetry;

		// Token: 0x040063AF RID: 25519
		private static long s_statusAttempts;

		// Token: 0x040063B0 RID: 25520
		private static SPReaderWriterLock s_lock = new SPReaderWriterLock("BranchCacheInit");

		// Token: 0x040063B1 RID: 25521
		private static PeerDistStatus s_hashingStatus = PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE;

		// Token: 0x040063B2 RID: 25522
		private HashGenerator m_hashGenerator;

		// Token: 0x040063B3 RID: 25523
		private DisposalEscrow m_disposalEscrow;
	}
}
