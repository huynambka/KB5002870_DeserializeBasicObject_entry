using System;
using System.Collections.Generic;
using System.IO;
using Cobalt.StreamObjects;

namespace Cobalt;

public class BinaryProtocolWriterNew : ProtocolWriterNew
{
	private readonly Stream _outputStream;

	private StreamObjectWriter _streamObjectWriter;

	private Predicate<Request> _requestFilter;

	private Predicate<DataElement> _dataElementFilter;

	public BinaryProtocolWriterNew(Stream outputStream)
	{
		if (outputStream == null)
		{
			throw new ArgumentNullException("outputStream");
		}
		_outputStream = outputStream;
	}

	public override void WriteRequestBatchOutputStart(RequestBatch requestBatch, RequestIdTracker requestIdTracker, Predicate<Request> requestFilter = null, Predicate<DataElement> dataElementFilter = null, bool registerForEvents = true)
	{
		_streamObjectWriter = BinaryProtocol.SerializeRoundtripOutputStart(new BinaryProtocolWriter(ProtocolVersion.FssHttpB, _outputStream));
		_requestFilter = requestFilter;
		_dataElementFilter = dataElementFilter;
		if (registerForEvents)
		{
			CellRequestBatchOption cellRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<CellRequestBatchOption>();
			if (cellRequestBatchOption != null)
			{
				DataElementCollection responseDataElementCollection = cellRequestBatchOption.Output.ResponseDataElementCollection;
				responseDataElementCollection.OnDataElementsAdded = (DataElementCollection.DataElementsAdded)Delegate.Combine(responseDataElementCollection.OnDataElementsAdded, new DataElementCollection.DataElementsAdded(WriteDataElements));
			}
		}
	}

	public override void WriteRequestBatchOutputEnd(RequestBatch requestBatch, RequestIdTracker idTracker, bool requestBatchDeserializedSuccessfully, ProtocolVersion protocolVersion, Error highLevelError)
	{
		BinaryProtocol.SerializeRoundtripOutputEnd(_streamObjectWriter, requestBatch, idTracker, _requestFilter);
		_streamObjectWriter = null;
		_requestFilter = null;
		_dataElementFilter = null;
	}

	public void WriteDataElements(IEnumerable<DataElement> dataElements)
	{
		BinaryProtocol.SerializeRoundtripOutputContinue(_streamObjectWriter, dataElements, _dataElementFilter);
	}
}
