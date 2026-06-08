using System;
using System.ServiceModel;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[ServiceContract]
public interface IVisioGraphicsService
{
	[FaultContract(typeof(VisioGraphicsServiceFault))]
	[OperationContract(AsyncPattern = true)]
	IAsyncResult BeginGetRasterDiagram(RasterDiagramRequestContract rasterDiagramRequestContract, AsyncCallback callback, object asyncState);

	[FaultContract(typeof(VisioGraphicsServiceFault))]
	[OperationContract(AsyncPattern = true)]
	IAsyncResult BeginGetVectorDiagram(VectorDiagramRequestContract vectorDiagramRequest, AsyncCallback callback, object asyncState);

	RasterDiagram EndGetRasterDiagram(IAsyncResult asyncResult);

	VectorDiagram EndGetVectorDiagram(IAsyncResult asyncResult);

	[FaultContract(typeof(VisioGraphicsServiceFault))]
	[OperationContract]
	RasterPageResponse GetRasterPage(RasterPageRequest rasterPageRequestContract);

	[FaultContract(typeof(VisioGraphicsServiceFault))]
	[OperationContract]
	RasterPageItemResponse GetRasterPageItem(RasterPageItemRequest rasterPageItemRequestContract);

	[FaultContract(typeof(VisioGraphicsServiceFault))]
	[OperationContract]
	string SaveComments(Uri fileUrl, string commentData, string fileGuid);
}
