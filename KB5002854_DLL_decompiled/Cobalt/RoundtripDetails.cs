using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public class RoundtripDetails
{
	public RequestBatch RequestBatch { get; private set; }

	public ulong InitialFileSize { get; private set; }

	public ulong ResultingFileSize { get; private set; }

	public string FileExtension { get; private set; }

	public IEnumerable<Request> Requests
	{
		get
		{
			if (RequestBatch == null)
			{
				return Enumerable.Empty<Request>();
			}
			return RequestBatch.Requests;
		}
	}

	public RoundtripDetails(RequestBatch requestBatch, ulong initialFileSize, ulong resultingFileSize, string fileExtension)
	{
		RequestBatch = requestBatch;
		InitialFileSize = initialFileSize;
		ResultingFileSize = resultingFileSize;
		FileExtension = fileExtension;
	}
}
