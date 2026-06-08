using System;
using System.Collections.Generic;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPReadOnlyHostBlobStore : SPHostBlobStore
{
	private HostBlobStore m_hostBlobStore;

	private SPFileInfo m_fileInfo;

	private bool m_initedFromNativeCode;

	public override bool NewFile => m_fileInfo.fileExists == 0;

	public override CobaltFilePartition.Schema SourceFileSchema => ((SPFileStreamSchema)m_fileInfo.streamSchema).GetCobaltFileSchema();

	public override HostBlobStoreSchema SourceHostBlobStoreSchema => ((SPFileStreamSchema)m_fileInfo.streamSchema).GetHostBlobStoreSchema();

	public override bool SourceCellSchemaIsGenericFda => ((SPFileStreamSchema)m_fileInfo.streamSchema).GetCellSchemaIsGenericFda();

	public override SPFileStreamSchema SourceCellSchema => ((SPFileStreamSchema)m_fileInfo.streamSchema).GetCellSchema();

	public override int HistoricalVersion => m_fileInfo.histVersion;

	public override SPFileLevel Level => (SPFileLevel)m_fileInfo.level;

	public override Guid DocumentId => m_fileInfo.docId;

	public override Guid SiteId => m_fileInfo.siteId;

	public override ulong CurrentStreamLength => (ulong)m_fileInfo.oldStreamLen;

	public override SqlSession SqlSession => null;

	public override bool InitedFromNativeCode => m_initedFromNativeCode;

	public override bool SiteHasSiteKeyEnabled => SPUtility.GetBoolFromVariantBool(m_fileInfo.siteHasSiteKeyEnabled);

	public override ConciseFileStateInfo ConciseFileStateInfo => ConciseFileInfo.Get(SqlSession, ref m_fileInfo).GetConciseFileStateInfo(PartitionDefinition.Content);

	public override ArrayGuid UniqueId => m_fileInfo.docId;

	public override SupportedQueriesFlags SupportedQueries => m_hostBlobStore.SupportedQueries;

	public override bool MultiSessionUpdatesSupported => false;

	public override HostBlobStoreIds HostBlobStoreIds
	{
		get
		{
			ulong currentStoreBsn = GetCurrentStoreBsn(TransactionContext.Normal);
			ulong currentStoreBsn2 = GetCurrentStoreBsn(TransactionContext.MultiSession);
			return new HostBlobStoreIds(currentStoreBsn, currentStoreBsn2);
		}
	}

	public SPReadOnlyHostBlobStore(HostBlobStore hostBlobStore, SPFileInfo fileInfo, bool initedFromNativeCode)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		m_hostBlobStore = hostBlobStore;
		m_fileInfo = fileInfo;
		m_initedFromNativeCode = initedFromNativeCode;
	}

	public override void ConfigureDisposal(DisposalEscrow disposalEscrow)
	{
		throw new NotImplementedException();
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		m_hostBlobStore.ExecuteQuery(queries);
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		throw new NotImplementedException();
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		throw new NotImplementedException();
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		throw new NotImplementedException();
	}

	public override void RefreshCoherentView()
	{
		m_hostBlobStore.RefreshCoherentView();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return m_hostBlobStore.GetMetrics();
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext = TransactionContext.Normal)
	{
		if (transactionContext != TransactionContext.Normal)
		{
			throw new NotSupportedException("SPReadOnlyHostBlobStore does not support updates persisting across runtime sessions.");
		}
		return m_hostBlobStore.CurrentStoreBsn;
	}
}
