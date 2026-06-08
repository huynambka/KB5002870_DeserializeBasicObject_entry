using System;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class GetVectorDiagramAsyncResult : AsyncResult
{
	private VectorDiagramRequestContract requestContract;

	private VectorDiagram outputDiagram;

	internal VectorDiagram Diagram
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

	internal VectorDiagramRequestContract RequestContract => requestContract;

	internal GetVectorDiagramAsyncResult(VectorDiagramRequestContract request, AsyncCallback callback, object state)
		: base(callback, state)
	{
		requestContract = request;
	}
}
