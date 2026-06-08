using System;
using System.IO;

namespace Microsoft.AnalysisServices.Streaming.Workbook;

public interface IShadowWorkbook : IDisposable
{
	long Size { get; }

	PublishingStatus Status { get; }

	Stream GetWorkbookStream();
}
