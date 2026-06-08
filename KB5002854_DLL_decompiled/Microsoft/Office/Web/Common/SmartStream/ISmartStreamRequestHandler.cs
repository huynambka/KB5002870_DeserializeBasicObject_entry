using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.SmartStream;

public interface ISmartStreamRequestHandler
{
	byte[] ReadAt(string streamName, ulong offset, uint amountToRead);

	ulong GetSize(string streamName);

	IEnumerable<ReadAtOutput> BatchedReadAt(IEnumerable<ReadAtInput> readInputs);
}
