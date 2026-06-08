using System.Collections.Generic;

namespace Cobalt.BlobStorage;

public abstract class StoreReader
{
	public ulong CurrentStoreBsn => GetCurrentStoreBsn(TransactionContext.Normal);

	public abstract void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal);

	public void ExecuteQuery(params StoreQuery[] queries)
	{
		ExecuteQuery(queries, TransactionContext.Normal);
	}

	public abstract ulong GetCurrentStoreBsn(TransactionContext transactionContext);
}
