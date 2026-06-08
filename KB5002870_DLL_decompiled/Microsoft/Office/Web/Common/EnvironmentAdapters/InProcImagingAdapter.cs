using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public abstract class InProcImagingAdapter : IImagingAdapter
{
	public ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId)
	{
		return ImagingAPI_Internal.ProcessImage(imageStream, maxDefaultDimension, maxWebFriendlyDimension, adjustOrientation, logId);
	}

	public ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId)
	{
		return ImagingAPI_Internal.GetValidatedImage(imageBytes, croppingRectangle, logId);
	}

	public byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId)
	{
		return ImagingAPI_Internal.TransformImage(inStream, resizeWidth, resizeHeight, format, logId);
	}
}
