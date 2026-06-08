using System;

namespace Cobalt;

public abstract class ProtocolWriterNew
{
	public virtual void WriteRequestBatchInputStart(RequestBatch requestBatch)
	{
		throw new NotImplementedException();
	}

	public virtual void WriteRequestBatchInputEnd(RequestBatch requestBatch)
	{
		throw new NotImplementedException();
	}

	public abstract void WriteRequestBatchOutputStart(RequestBatch requestBatch, RequestIdTracker requestIdTracker, Predicate<Request> requestFilter = null, Predicate<DataElement> dataElementFilter = null, bool registerForEvents = true);

	public abstract void WriteRequestBatchOutputEnd(RequestBatch requestBatch, RequestIdTracker idTracker, bool requestBatchDeserializedSuccessfully, ProtocolVersion protocolVersion, Error highLevelError);
}
