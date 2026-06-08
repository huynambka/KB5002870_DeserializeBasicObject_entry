using System;
using Cobalt.Base.IO;

namespace Cobalt;

public class BinaryProtocolReaderNew : ProtocolReaderNew
{
	private readonly CobaltStream _stream;

	private readonly uint _binaryCellRequestId;

	public static BinaryProtocolReaderNew Create(CobaltStream stream, uint binaryCellRequestId)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		return new BinaryProtocolReaderNew(stream, binaryCellRequestId);
	}

	private BinaryProtocolReaderNew(CobaltStream stream, uint binaryCellRequestId)
	{
		_stream = stream;
		_binaryCellRequestId = binaryCellRequestId;
	}

	public override void ReadRequestBatchOutput(RequestBatch requestBatch, RequestIdTracker requestIdTracker, bool createRequestsIfNecessary = false)
	{
		if (requestBatch == null)
		{
			throw new ArgumentNullException("requestBatch");
		}
		if (requestIdTracker == null)
		{
			throw new ArgumentNullException("requestIdTracker");
		}
		BinaryProtocol.DeserializeRoundtripOutput(requestBatch, requestIdTracker, BinaryProtocolReader.CreateInstance(_stream), createRequestsIfNecessary, _binaryCellRequestId);
	}
}
