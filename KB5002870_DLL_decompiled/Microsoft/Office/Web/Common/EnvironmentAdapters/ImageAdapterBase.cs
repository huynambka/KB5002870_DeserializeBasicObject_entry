using System;
using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class ImageAdapterBase : IImagingAdapter
{
	public virtual ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId)
	{
		throw new NotImplementedException();
	}

	public virtual ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId)
	{
		throw new NotImplementedException();
	}

	public virtual byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId)
	{
		throw new NotImplementedException();
	}
}
