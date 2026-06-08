using System;

namespace Microsoft.Office.Web.Common.RequestPipe;

public interface ICorrelatableWorker
{
	Guid CorrelationGuid { get; }
}
