using System.ServiceModel;
using Microsoft.Office.Web.Common.ServiceDefinitions;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[ServiceContract]
public interface IImagingService
{
	[OperationContract]
	ProcessImageInfo ProcessImage(byte[] image, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, RemoteCorrelationData correlation, string logId);

	[OperationContract]
	ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, RemoteCorrelationData correlation, string logId);

	[OperationContract]
	byte[] TransformImage(byte[] inImage, uint resizeWidth, uint resizeHeight, string format, RemoteCorrelationData correlation, string logId);
}
