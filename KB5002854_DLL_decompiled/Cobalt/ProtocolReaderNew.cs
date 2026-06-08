using System;

namespace Cobalt;

public abstract class ProtocolReaderNew
{
	public virtual void ReadRequestBatchInputStart(RequestBatch requestBatch)
	{
		throw new NotImplementedException();
	}

	public virtual void ReadRequestBatchInputEnd(RequestBatch requestBatch)
	{
		throw new NotImplementedException();
	}

	public abstract void ReadRequestBatchOutput(RequestBatch requestBatch, RequestIdTracker requestIdTracker, bool createRequestsIfNecessary = false);
}
