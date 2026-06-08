using System;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class GetRasterDiagramAsyncResult : AsyncResult
{
	private RasterDiagramRequestContract requestContract;

	private RasterDiagram outputDiagram;

	internal RasterDiagram Diagram
	{
		get
		{
			return outputDiagram;
		}
		set
		{
			outputDiagram = value;
		}
	}

	internal RasterDiagramRequestContract RequestContract => requestContract;

	internal GetRasterDiagramAsyncResult(RasterDiagramRequestContract request, AsyncCallback callback, object state)
		: base(callback, state)
	{
		requestContract = request;
	}
}
