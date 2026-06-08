using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class ImageExtractionUtil
{
	private const string ULSPrefix = "ImageExtractionUtil::";

	private static readonly ImageFormat DefaultPreviewImageFormat = ImageFormat.Png;

	private static readonly ImageFormat[] ImagePropertySupportedFormats = new ImageFormat[5]
	{
		ImageFormat.Bmp,
		ImageFormat.Gif,
		ImageFormat.Jpeg,
		ImageFormat.Png,
		ImageFormat.Tiff
	};

	private static readonly Lazy<ImageCodecInfo> DefaultPreviewImageCodec = new Lazy<ImageCodecInfo>(() => ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo info) => info.FormatID == DefaultPreviewImageFormat.Guid));

	internal static PreviewImage GetPreviewImage(Stream sourceStream, PreviewImageConstraint previewImageConstraint, PreviewImageResolution resolution, bool shouldExtractImageMetadata, bool cropImage)
	{
		if (sourceStream == null)
		{
			throw new ArgumentNullException("sourceStream");
		}
		Image image;
		try
		{
			image = Image.FromStream(sourceStream);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5837255u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "ImageExtractionUtil::Failed to create image from stream. Details: {0}", ex);
			sourceStream.Dispose();
			throw;
		}
		sourceStream.Position = 0L;
		PreviewImage result = new PreviewImage
		{
			PreviewImageFormat = ImageFormat.Png,
			PreviewImageSize = Size.Empty
		};
		using (image)
		{
			if (CheckImage(image, previewImageConstraint))
			{
				return ProducePreviewImage(sourceStream, image, result, shouldExtractImageMetadata, resolution);
			}
			if (cropImage)
			{
				using Image image2 = CropImage(image, previewImageConstraint);
				if (image2 != null)
				{
					return ProducePreviewImage(sourceStream, image2, result, shouldExtractImageMetadata, resolution);
				}
			}
		}
		sourceStream.Dispose();
		return result;
	}

	private static void RotateImageBasedOnExif(Image image)
	{
		int num = 1;
		try
		{
			if (Array.IndexOf(image.PropertyIdList, 274) <= -1)
			{
				return;
			}
			num = image.GetPropertyItem(274).Value[0];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9273809u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Getting orientation failed with {0}", "ImageExtractionUtil::", ex);
		}
		switch (num)
		{
		case 2:
			image.RotateFlip(RotateFlipType.RotateNoneFlipX);
			break;
		case 3:
			image.RotateFlip(RotateFlipType.Rotate180FlipNone);
			break;
		case 4:
			image.RotateFlip(RotateFlipType.Rotate180FlipX);
			break;
		case 5:
			image.RotateFlip(RotateFlipType.Rotate90FlipX);
			break;
		case 6:
			image.RotateFlip(RotateFlipType.Rotate90FlipNone);
			break;
		case 7:
			image.RotateFlip(RotateFlipType.Rotate270FlipX);
			break;
		case 8:
			image.RotateFlip(RotateFlipType.Rotate270FlipNone);
			break;
		}
		if (num != 1)
		{
			image.RemovePropertyItem(274);
		}
	}

	private static PreviewImage ProducePreviewImage(Stream sourceStream, Image sourceImage, PreviewImage result, bool shouldExtractImageMetadata, PreviewImageResolution resolution)
	{
		ImageCodecInfo imageCodecInfo = GetImageCodecInfo(sourceImage, out result.PreviewImageFormat);
		ULS.SendTraceTag(5837256u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Source image format is {1}", "ImageExtractionUtil::", PreviewGenerationUtils.GetMimeType(sourceImage.RawFormat));
		if (shouldExtractImageMetadata)
		{
			result.SourceImageProperties = GetImageProperties(sourceImage);
		}
		RotateImageBasedOnExif(sourceImage);
		GetPreviewImageStream(sourceStream, sourceImage, imageCodecInfo, out result.PreviewImageStream, out result.PreviewImageSize, resolution);
		ULS.SendTraceTag(5837257u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Preview image. Type:{1}, Size:{2}, Height:{3}, Width:{4}", "ImageExtractionUtil::", result.PreviewImageFormat, result.PreviewImageStream.Length, result.PreviewImageSize.Height, result.PreviewImageSize.Width);
		return result;
	}

	private static Image CropImage(Image sourceImage, PreviewImageConstraint previewImageConstraint)
	{
		Size size = default(Size);
		if (sourceImage.Width >= sourceImage.Height)
		{
			size.Height = sourceImage.Size.Height;
			size.Width = (int)Math.Ceiling((double)sourceImage.Height / 0.5);
			if (previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth && size.Width < 300 && sourceImage.Width >= 300)
			{
				size.Width = 300;
			}
			if (size.Width > sourceImage.Width)
			{
				size.Width = sourceImage.Width;
			}
		}
		else
		{
			size.Height = (int)(2.0 * (double)sourceImage.Width);
			size.Width = sourceImage.Width;
			if (size.Height > sourceImage.Height)
			{
				size.Height = sourceImage.Height;
			}
		}
		ULS.SendTraceTag(7878542u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Cropped image size would be width:{1}, height:{2}. Constraint is: {3}", "ImageExtractionUtil::", size.Width, size.Height, previewImageConstraint);
		if ((previewImageConstraint == PreviewImageConstraint.AspectRatio || previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth) && !PreviewGenerationUtils.DoesImageFitSizeAndAspectRatio(size, previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth))
		{
			ULS.SendTraceTag(7878543u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Cropping won't produce a valid image", "ImageExtractionUtil::");
			return null;
		}
		ULS.SendTraceTag(7878544u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Cropping image", "ImageExtractionUtil::");
		return DoCropImage(sourceImage, size.Height, size.Width);
	}

	private static Image DoCropImage(Image image, int height, int width)
	{
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
		return bitmap;
	}

	private static void GetPreviewImageStream(Stream sourceStream, Image sourceImage, ImageCodecInfo imageCodec, out Stream resultImageStream, out Size resultImageSize, PreviewImageResolution resolution)
	{
		int previewWidth;
		int previewHeight;
		if (sourceImage.Width < 300 || resolution == PreviewImageResolution.Original)
		{
			previewWidth = sourceImage.Width;
			previewHeight = sourceImage.Height;
		}
		else
		{
			PreviewGenerationUtils.GetPreviewDimensions(sourceImage, PreviewStreamConstants.GetPreviewMaxWidthFromResolution(resolution), out previewWidth, out previewHeight);
		}
		if (sourceImage.Width == previewWidth && sourceImage.RawFormat.Guid == imageCodec.FormatID)
		{
			ULS.SendTraceTag(5837258u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}The image does not need scaling", "ImageExtractionUtil::");
			resultImageStream = sourceStream;
			resultImageSize = sourceImage.Size;
		}
		else
		{
			ULS.SendTraceTag(5837259u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Scaling the image to ({1},{2})", "ImageExtractionUtil::", previewWidth, previewHeight);
			ScaleImageToDimensions(sourceImage, previewWidth, previewHeight, imageCodec, out resultImageStream, out resultImageSize);
			sourceStream.Dispose();
		}
	}

	private static bool CheckImage(Image sourceImage, PreviewImageConstraint previewImageConstraint)
	{
		bool flag = previewImageConstraint == PreviewImageConstraint.AspectRatio || previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth;
		if (sourceImage == null)
		{
			ULS.SendTraceTag(5837260u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ImageExtractionUtil::Can't deserialize image from stream, returning null");
			return false;
		}
		if (flag && !PreviewGenerationUtils.DoesImageFitSizeAndAspectRatio(sourceImage.Size, previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth))
		{
			ULS.SendTraceTag(5837261u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ImageExtractionUtil::Image does not fit dimensions (width:{0}, height:{1})", sourceImage.Size.Width, sourceImage.Size.Height);
			return false;
		}
		return true;
	}

	private static void ScaleImageToDimensions(Image sourceImage, int previewWidth, int previewHeight, ImageCodecInfo imageCodec, out Stream resultImageStream, out Size resultImageSize)
	{
		using Bitmap bitmap = new Bitmap(previewWidth, previewHeight);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.DrawImage(sourceImage, 0, 0, bitmap.Width, bitmap.Height);
		}
		resultImageStream = new SPChunkedStream(65536);
		EncoderParameter encoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 65L);
		EncoderParameters encoderParameters = new EncoderParameters(1);
		encoderParameters.Param[0] = encoderParameter;
		bitmap.Save(resultImageStream, imageCodec, encoderParameters);
		resultImageStream.Position = 0L;
		resultImageSize = bitmap.Size;
	}

	internal static ImageCodecInfo GetImageCodecInfo(Image candidateImage, out ImageFormat format)
	{
		if (candidateImage == null)
		{
			throw new ArgumentException("Image parameter should not be null.");
		}
		ImageCodecInfo imageCodecInfo = GetImageCodecInfo(candidateImage.RawFormat);
		if (candidateImage.RawFormat.Equals(ImageFormat.Bmp) || candidateImage.RawFormat.Equals(ImageFormat.Tiff) || candidateImage.RawFormat.Equals(ImageFormat.Gif) || candidateImage.RawFormat.Equals(ImageFormat.Png) || imageCodecInfo == null)
		{
			if (imageCodecInfo == null)
			{
				ULS.SendTraceTag(4796433u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "ImageExtractionUtil::Could not find image codec for image format {0}, will use the default codec", candidateImage.RawFormat);
			}
			imageCodecInfo = DefaultPreviewImageCodec.Value;
			format = DefaultPreviewImageFormat;
		}
		else
		{
			format = candidateImage.RawFormat;
		}
		return imageCodecInfo;
	}

	private static ImageCodecInfo GetImageCodecInfo(ImageFormat format)
	{
		return ImageCodecInfo.GetImageEncoders().FirstOrDefault((ImageCodecInfo info) => info.FormatID == format.Guid);
	}

	private static ImageProperties GetImageProperties(Image image)
	{
		ImageProperties result = default(ImageProperties);
		if (!ImagePropertySupportedFormats.Contains(image.RawFormat))
		{
			return result;
		}
		PropertyItem[] propertyItems = image.PropertyItems;
		foreach (PropertyItem propertyItem in propertyItems)
		{
			if (propertyItem.Id != 36867)
			{
				continue;
			}
			string text = Encoding.ASCII.GetString(propertyItem.Value, 0, propertyItem.Len);
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				char[] trimChars = new char[1];
				text = text2.TrimEnd(trimChars);
				if (DateTime.TryParseExact(text, "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
				{
					result.DatePictureTaken = result2;
				}
			}
		}
		return result;
	}
}
