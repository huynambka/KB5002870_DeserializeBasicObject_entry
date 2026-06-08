using System.IO;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class Imaging
{
	public static byte[] TransformImage(Stream inStream, uint resizeWidth, uint resizeHeight, string format, string logId)
	{
		return HostEnvironment.ImagingAdapter.TransformImage(inStream, resizeWidth, resizeHeight, format, logId);
	}

	public static ProcessImageInfo ProcessImage(Stream imageStream, double maxDefaultDimension, double maxWebFriendlyDimension, bool adjustOrientation, string logId)
	{
		return HostEnvironment.ImagingAdapter.ProcessImage(imageStream, maxDefaultDimension, maxWebFriendlyDimension, adjustOrientation, logId);
	}

	public static ValidatedImageInfo GetValidatedImage(byte[] imageBytes, string logId)
	{
		return HostEnvironment.ImagingAdapter.GetValidatedImage(imageBytes, null, logId);
	}

	public static ValidatedImageInfo GetValidatedImage(byte[] imageBytes, CroppingRectangle croppingRectangle, string logId)
	{
		return HostEnvironment.ImagingAdapter.GetValidatedImage(imageBytes, croppingRectangle, logId);
	}

	public static byte[] ConvertStreamToByteArray(Stream stream)
	{
		return ConvertStreamToByteArray(stream, 0L);
	}

	public static byte[] ConvertStreamToByteArray(Stream stream, long maxBytesToRead)
	{
		if (stream == null)
		{
			return null;
		}
		if (maxBytesToRead > 0 && stream.Length > maxBytesToRead)
		{
			return null;
		}
		byte[] array = new byte[stream.Length];
		if (stream.CanSeek)
		{
			stream.Seek(0L, SeekOrigin.Begin);
		}
		for (int i = 0; i < stream.Length; i = checked(i + stream.Read(array, i, (int)stream.Length - i)))
		{
		}
		return array;
	}
}
