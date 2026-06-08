using System;
using System.Collections.Generic;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal abstract class SPHostBlobStore : HostBlobStore, IHostBlobStoreUpdateCallback
{
	public abstract bool NewFile { get; }

	public abstract CobaltFilePartition.Schema SourceFileSchema { get; }

	public abstract HostBlobStoreSchema SourceHostBlobStoreSchema { get; }

	public abstract bool SourceCellSchemaIsGenericFda { get; }

	public abstract SPFileStreamSchema SourceCellSchema { get; }

	public abstract int HistoricalVersion { get; }

	public abstract SPFileLevel Level { get; }

	public abstract Guid DocumentId { get; }

	public abstract Guid SiteId { get; }

	public abstract ulong CurrentStreamLength { get; }

	public abstract SqlSession SqlSession { get; }

	public abstract bool InitedFromNativeCode { get; }

	public abstract bool SiteHasSiteKeyEnabled { get; }

	public abstract ConciseFileStateInfo ConciseFileStateInfo { get; }

	public override bool MultiSessionUpdatesSupported => false;

	public abstract void ConfigureDisposal(DisposalEscrow disposalEscrow);

	internal virtual SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag)
	{
		throw new NotImplementedException();
	}

	internal virtual BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag)
	{
		throw new NotImplementedException();
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		throw new NotImplementedException();
	}

	public override void RefreshCoherentView()
	{
		throw new NotImplementedException();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		throw new NotImplementedException();
	}

	public virtual ulong GetTargetBlobSize(BlobChangeFrequency freq)
	{
		throw new NotImplementedException();
	}

	public virtual ulong AllocateBsn(TransactionContext transactionContext)
	{
		throw new NotImplementedException();
	}

	public virtual ulong GetStartBsn(TransactionContext transactionContext)
	{
		throw new NotImplementedException();
	}
}
