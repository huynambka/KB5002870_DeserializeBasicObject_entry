namespace Microsoft.Office.InfoPath.Server.Util;

internal static class ImageUtils
{
	private static readonly byte[] BMP_HEADER = new byte[2] { 66, 77 };

	private static readonly byte[] GIF_HEADER = new byte[4] { 71, 73, 70, 56 };

	private static readonly byte[] JPEG_HEADER = new byte[3] { 255, 216, 255 };

	private static readonly byte[] JPEG2000_HEADER = new byte[23]
	{
		0, 0, 0, 12, 106, 80, 32, 32, 13, 10,
		135, 10, 0, 0, 0, 20, 102, 116, 121, 112,
		106, 112, 50
	};

	private static readonly byte[] JPEGXR_HEADER = new byte[3] { 73, 73, 188 };

	private static readonly byte[] PNG_HEADER = new byte[16]
	{
		137, 80, 78, 71, 13, 10, 26, 10, 0, 0,
		0, 13, 73, 72, 68, 82
	};

	private static readonly byte[] RIFF_HEADER = new byte[4] { 82, 73, 70, 70 };

	private static readonly byte[] TIFF_HEADER = new byte[4] { 73, 73, 42, 0 };

	private static string BMP_CONTENT_TYPE = "image/bmp";

	private static string GIF_CONTENT_TYPE = "image/gif";

	private static string JPEG_CONTENT_TYPE = "image/jpeg";

	private static string JPEG_2000_CONTENT_TYPE = "image/jp2";

	private static string JPEG_XR_CONTENT_TYPE = "image/vnd.ms-photo";

	private static string PNG_CONTENT_TYPE = "image/png";

	private static string TIFF_CONTENT_TYPE = "image/tiff";

	private static string WEBP_CONTENT_TYPE = "image/webp";

	private static string GENERIC_CONTENT_TYPE = "application/octet-stream";

	internal static ImageFileFormat DetectImageType(byte[] stream)
	{
		ImageFileFormat imageFileFormat = ImageFileFormat.UNSUPPORTED;
		if (GenericUtils.ByteArrayStartsWith(stream, JPEG_HEADER))
		{
			return ImageFileFormat.JPEG;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, BMP_HEADER))
		{
			return ImageFileFormat.BMP;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, GIF_HEADER))
		{
			return ImageFileFormat.GIF;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, PNG_HEADER))
		{
			return ImageFileFormat.PNG;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, TIFF_HEADER))
		{
			return ImageFileFormat.TIFF;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, JPEGXR_HEADER))
		{
			return ImageFileFormat.JPEG_XR;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, JPEG2000_HEADER))
		{
			return ImageFileFormat.JPEG_2000;
		}
		if (GenericUtils.ByteArrayStartsWith(stream, RIFF_HEADER))
		{
			if (IsWebpFile(stream))
			{
				return ImageFileFormat.WEBP;
			}
			return ImageFileFormat.UNSUPPORTED;
		}
		return ImageFileFormat.UNSUPPORTED;
	}

	internal static string GetContentType(ImageFileFormat format)
	{
		string empty = string.Empty;
		return format switch
		{
			ImageFileFormat.BMP => BMP_CONTENT_TYPE, 
			ImageFileFormat.GIF => GIF_CONTENT_TYPE, 
			ImageFileFormat.JPEG => JPEG_CONTENT_TYPE, 
			ImageFileFormat.JPEG_2000 => JPEG_2000_CONTENT_TYPE, 
			ImageFileFormat.JPEG_XR => JPEG_XR_CONTENT_TYPE, 
			ImageFileFormat.PNG => PNG_CONTENT_TYPE, 
			ImageFileFormat.TIFF => TIFF_CONTENT_TYPE, 
			ImageFileFormat.WEBP => WEBP_CONTENT_TYPE, 
			_ => GENERIC_CONTENT_TYPE, 
		};
	}

	internal static string GetContentType(byte[] stream)
	{
		ImageFileFormat format = DetectImageType(stream);
		return GetContentType(format);
	}

	private static bool IsWebpFile(byte[] stream)
	{
		if (stream[8] == 87 && stream[9] == 69 && stream[10] == 66 && stream[11] == 80)
		{
			return true;
		}
		return false;
	}
}
