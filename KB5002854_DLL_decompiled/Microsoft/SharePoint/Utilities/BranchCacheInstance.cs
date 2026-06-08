using System;
using BranchCache;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class BranchCacheInstance
{
	public long MinSizeInBytesToHash = 1024L;

	private static long s_timeInTicksOfRetry;

	private static long s_statusAttempts;

	private static SPReaderWriterLock s_lock = new SPReaderWriterLock("BranchCacheInit");

	private static PeerDistStatus s_hashingStatus = PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE;

	private HashGenerator m_hashGenerator;

	private DisposalEscrow m_disposalEscrow;

	private BranchCacheInstance(DisposalEscrow disposalEscrow)
	{
		m_hashGenerator = new HashGenerator(MinSizeInBytesToHash);
		if (m_hashGenerator != null)
		{
			disposalEscrow.Add(m_hashGenerator);
		}
		m_disposalEscrow = disposalEscrow;
	}

	public static CellStorageConfig.AllocateHashesDelegate CreateHashGenerationDelegate(DisposalEscrow disposalEscrow)
	{
		BranchCacheInstance instance;
		return CreateHashGenerationDelegate(disposalEscrow, out instance);
	}

	internal static CellStorageConfig.AllocateHashesDelegate CreateHashGenerationDelegate(DisposalEscrow disposalEscrow, out BranchCacheInstance instance)
	{
		instance = null;
		if (s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_DISABLED)
		{
			return null;
		}
		if (s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE)
		{
			using (s_lock.AcquireWriterLock())
			{
				if (s_statusAttempts > 0 && (s_timeInTicksOfRetry == 0 || DateTime.UtcNow.Ticks < s_timeInTicksOfRetry))
				{
					return null;
				}
				s_statusAttempts++;
				s_timeInTicksOfRetry = 0L;
			}
		}
		instance = new BranchCacheInstance(disposalEscrow);
		if (instance.m_hashGenerator != null && s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE)
		{
			BranchCacheInstance instanceT = instance;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				s_hashingStatus = instanceT.m_hashGenerator.GetHashingStatus();
			});
			if (s_hashingStatus == PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE && s_statusAttempts <= 10)
			{
				s_timeInTicksOfRetry = DateTime.UtcNow.Ticks + 300000000;
			}
			ULS.SendTraceTag(17363654u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "BranchCache: GetHashingStatus returned {0} on attempt {1} retry : {2}", s_hashingStatus, s_statusAttempts, s_timeInTicksOfRetry != 0);
		}
		if (s_hashingStatus != PeerDistStatus.PEERDIST_STATUS_AVAILABLE)
		{
			return null;
		}
		ULS.SendTraceTag(17363655u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "BranchCache: Hashing Active, Delegate created.");
		return instance.CalculateHash;
	}

	public DataElementHashes CalculateHash(Atom data, ArrayGuid cellSchemaId)
	{
		if (cellSchemaId != GenericFda.SchemaId)
		{
			return null;
		}
		if (data.Length < MinSizeInBytesToHash)
		{
			return null;
		}
		SPChunkedStream output = new SPChunkedStream(512);
		bool hashGenerated = false;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			hashGenerated = m_hashGenerator.GenerateHashForData(new StreamFromBytes(data), output);
		});
		DataElementHashes result = null;
		if (hashGenerated)
		{
			DisposableAtomFromStream disposableAtomFromStream = new DisposableAtomFromStream(output);
			m_disposalEscrow.Add(disposableAtomFromStream);
			DataElementHashes dataElementHashes = new DataElementHashes();
			dataElementHashes.Add(new DataElementHash(HashingScheme.WindowsBranchCache, disposableAtomFromStream));
			result = dataElementHashes;
			ULS.SendTraceTag(17363656u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx, "BranchCache: Hashing success for element size {0}, hashsize {1}.", data.Length, output.Length);
		}
		else
		{
			output.Dispose();
			ULS.SendTraceTag(17363657u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx, "BranchCache: Hashing failed for element size {0}.", data.Length);
		}
		return result;
	}
}
