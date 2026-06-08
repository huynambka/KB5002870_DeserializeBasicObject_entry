using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IImagingAdapter
{
	ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId);

	ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId);

	byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId);
}
