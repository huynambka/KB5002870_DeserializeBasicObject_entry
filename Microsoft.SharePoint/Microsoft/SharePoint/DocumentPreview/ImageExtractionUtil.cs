using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A0C RID: 6668
	internal class ImageExtractionUtil
	{
		// Token: 0x06010C67 RID: 68711 RVA: 0x0067D8A4 File Offset: 0x0067BAA4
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
				ULS.SendTraceTag(5837255U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "ImageExtractionUtil::Failed to create image from stream. Details: {0}", new object[] { ex });
				sourceStream.Dispose();
				throw;
			}
			sourceStream.Position = 0L;
			PreviewImage previewImage = new PreviewImage
			{
				PreviewImageFormat = ImageFormat.Png,
				PreviewImageSize = Size.Empty
			};
			using (image)
			{
				bool flag = ImageExtractionUtil.CheckImage(image, previewImageConstraint);
				if (flag)
				{
					return ImageExtractionUtil.ProducePreviewImage(sourceStream, image, previewImage, shouldExtractImageMetadata, resolution);
				}
				if (cropImage)
				{
					using (Image image3 = ImageExtractionUtil.CropImage(image, previewImageConstraint))
					{
						if (image3 != null)
						{
							return ImageExtractionUtil.ProducePreviewImage(sourceStream, image3, previewImage, shouldExtractImageMetadata, resolution);
						}
					}
				}
			}
			sourceStream.Dispose();
			return previewImage;
		}

		// Token: 0x06010C68 RID: 68712 RVA: 0x0067D9AC File Offset: 0x0067BBAC
		private static void RotateImageBasedOnExif(Image image)
		{
			int num = 1;
			try
			{
				if (Array.IndexOf<int>(image.PropertyIdList, 274) <= -1)
				{
					return;
				}
				num = (int)image.GetPropertyItem(274).Value[0];
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9273809U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Getting orientation failed with {0}", new object[] { "ImageExtractionUtil::", ex });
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

		// Token: 0x06010C69 RID: 68713 RVA: 0x0067DA9C File Offset: 0x0067BC9C
		private static PreviewImage ProducePreviewImage(Stream sourceStream, Image sourceImage, PreviewImage result, bool shouldExtractImageMetadata, PreviewImageResolution resolution)
		{
			ImageCodecInfo imageCodecInfo = ImageExtractionUtil.GetImageCodecInfo(sourceImage, out result.PreviewImageFormat);
			ULS.SendTraceTag(5837256U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Source image format is {1}", new object[]
			{
				"ImageExtractionUtil::",
				PreviewGenerationUtils.GetMimeType(sourceImage.RawFormat)
			});
			if (shouldExtractImageMetadata)
			{
				result.SourceImageProperties = ImageExtractionUtil.GetImageProperties(sourceImage);
			}
			ImageExtractionUtil.RotateImageBasedOnExif(sourceImage);
			ImageExtractionUtil.GetPreviewImageStream(sourceStream, sourceImage, imageCodecInfo, out result.PreviewImageStream, out result.PreviewImageSize, resolution);
			ULS.SendTraceTag(5837257U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Preview image. Type:{1}, Size:{2}, Height:{3}, Width:{4}", new object[]
			{
				"ImageExtractionUtil::",
				result.PreviewImageFormat,
				result.PreviewImageStream.Length,
				result.PreviewImageSize.Height,
				result.PreviewImageSize.Width
			});
			return result;
		}

		// Token: 0x06010C6A RID: 68714 RVA: 0x0067DB88 File Offset: 0x0067BD88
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
			ULS.SendTraceTag(7878542U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Cropped image size would be width:{1}, height:{2}. Constraint is: {3}", new object[] { "ImageExtractionUtil::", size.Width, size.Height, previewImageConstraint });
			bool flag = previewImageConstraint == PreviewImageConstraint.AspectRatio || previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth;
			if (flag && !PreviewGenerationUtils.DoesImageFitSizeAndAspectRatio(size, previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth))
			{
				ULS.SendTraceTag(7878543U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Cropping won't produce a valid image", new object[] { "ImageExtractionUtil::" });
				return null;
			}
			ULS.SendTraceTag(7878544U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Cropping image", new object[] { "ImageExtractionUtil::" });
			return ImageExtractionUtil.DoCropImage(sourceImage, size.Height, size.Width);
		}

		// Token: 0x06010C6B RID: 68715 RVA: 0x0067DD3C File Offset: 0x0067BF3C
		private static Image DoCropImage(Image image, int height, int width)
		{
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
			}
			return bitmap;
		}

		// Token: 0x06010C6C RID: 68716 RVA: 0x0067DD90 File Offset: 0x0067BF90
		private static void GetPreviewImageStream(Stream sourceStream, Image sourceImage, ImageCodecInfo imageCodec, out Stream resultImageStream, out Size resultImageSize, PreviewImageResolution resolution)
		{
			int width;
			int height;
			if (sourceImage.Width < 300 || resolution == PreviewImageResolution.Original)
			{
				width = sourceImage.Width;
				height = sourceImage.Height;
			}
			else
			{
				PreviewGenerationUtils.GetPreviewDimensions(sourceImage, PreviewStreamConstants.GetPreviewMaxWidthFromResolution(resolution), out width, out height);
			}
			if (sourceImage.Width == width && sourceImage.RawFormat.Guid == imageCodec.FormatID)
			{
				ULS.SendTraceTag(5837258U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}The image does not need scaling", new object[] { "ImageExtractionUtil::" });
				resultImageStream = sourceStream;
				resultImageSize = sourceImage.Size;
				return;
			}
			ULS.SendTraceTag(5837259U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Scaling the image to ({1},{2})", new object[] { "ImageExtractionUtil::", width, height });
			ImageExtractionUtil.ScaleImageToDimensions(sourceImage, width, height, imageCodec, out resultImageStream, out resultImageSize);
			sourceStream.Dispose();
		}

		// Token: 0x06010C6D RID: 68717 RVA: 0x0067DE74 File Offset: 0x0067C074
		private static bool CheckImage(Image sourceImage, PreviewImageConstraint previewImageConstraint)
		{
			bool flag = previewImageConstraint == PreviewImageConstraint.AspectRatio || previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth;
			if (sourceImage == null)
			{
				ULS.SendTraceTag(5837260U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ImageExtractionUtil::Can't deserialize image from stream, returning null");
				return false;
			}
			if (flag && !PreviewGenerationUtils.DoesImageFitSizeAndAspectRatio(sourceImage.Size, previewImageConstraint == PreviewImageConstraint.AspectRatioAndWidth))
			{
				ULS.SendTraceTag(5837261U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ImageExtractionUtil::Image does not fit dimensions (width:{0}, height:{1})", new object[]
				{
					sourceImage.Size.Width,
					sourceImage.Size.Height
				});
				return false;
			}
			return true;
		}

		// Token: 0x06010C6E RID: 68718 RVA: 0x0067DF0C File Offset: 0x0067C10C
		private static void ScaleImageToDimensions(Image sourceImage, int previewWidth, int previewHeight, ImageCodecInfo imageCodec, out Stream resultImageStream, out Size resultImageSize)
		{
			using (Bitmap bitmap = new Bitmap(previewWidth, previewHeight))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.DrawImage(sourceImage, 0, 0, bitmap.Width, bitmap.Height);
				}
				resultImageStream = new SPChunkedStream(65536);
				EncoderParameter encoderParameter = new EncoderParameter(global::System.Drawing.Imaging.Encoder.Quality, 65L);
				EncoderParameters encoderParameters = new EncoderParameters(1);
				encoderParameters.Param[0] = encoderParameter;
				bitmap.Save(resultImageStream, imageCodec, encoderParameters);
				resultImageStream.Position = 0L;
				resultImageSize = bitmap.Size;
			}
		}

		// Token: 0x06010C6F RID: 68719 RVA: 0x0067DFC0 File Offset: 0x0067C1C0
		internal static ImageCodecInfo GetImageCodecInfo(Image candidateImage, out ImageFormat format)
		{
			if (candidateImage == null)
			{
				throw new ArgumentException("Image parameter should not be null.");
			}
			ImageCodecInfo imageCodecInfo = ImageExtractionUtil.GetImageCodecInfo(candidateImage.RawFormat);
			if (candidateImage.RawFormat.Equals(ImageFormat.Bmp) || candidateImage.RawFormat.Equals(ImageFormat.Tiff) || candidateImage.RawFormat.Equals(ImageFormat.Gif) || candidateImage.RawFormat.Equals(ImageFormat.Png) || imageCodecInfo == null)
			{
				if (imageCodecInfo == null)
				{
					ULS.SendTraceTag(4796433U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "ImageExtractionUtil::Could not find image codec for image format {0}, will use the default codec", new object[] { candidateImage.RawFormat });
				}
				imageCodecInfo = ImageExtractionUtil.DefaultPreviewImageCodec.Value;
				format = ImageExtractionUtil.DefaultPreviewImageFormat;
			}
			else
			{
				format = candidateImage.RawFormat;
			}
			return imageCodecInfo;
		}

		// Token: 0x06010C70 RID: 68720 RVA: 0x0067E09C File Offset: 0x0067C29C
		private static ImageCodecInfo GetImageCodecInfo(ImageFormat format)
		{
			return ImageCodecInfo.GetImageEncoders().FirstOrDefault<ImageCodecInfo>((ImageCodecInfo info) => info.FormatID == format.Guid);
		}

		// Token: 0x06010C71 RID: 68721 RVA: 0x0067E0CC File Offset: 0x0067C2CC
		private static ImageProperties GetImageProperties(Image image)
		{
			ImageProperties imageProperties = default(ImageProperties);
			if (!ImageExtractionUtil.ImagePropertySupportedFormats.Contains(image.RawFormat))
			{
				return imageProperties;
			}
			foreach (PropertyItem propertyItem in image.PropertyItems)
			{
				if (propertyItem.Id == 36867)
				{
					string text = Encoding.ASCII.GetString(propertyItem.Value, 0, propertyItem.Len);
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = text;
						char[] array = new char[1];
						text = text2.TrimEnd(array);
						DateTime dateTime;
						if (DateTime.TryParseExact(text, "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
						{
							imageProperties.DatePictureTaken = dateTime;
						}
					}
				}
			}
			return imageProperties;
		}

		// Token: 0x0400AC02 RID: 44034
		private const string ULSPrefix = "ImageExtractionUtil::";

		// Token: 0x0400AC03 RID: 44035
		private static readonly ImageFormat DefaultPreviewImageFormat = ImageFormat.Png;

		// Token: 0x0400AC04 RID: 44036
		private static readonly ImageFormat[] ImagePropertySupportedFormats = new ImageFormat[]
		{
			ImageFormat.Bmp,
			ImageFormat.Gif,
			ImageFormat.Jpeg,
			ImageFormat.Png,
			ImageFormat.Tiff
		};

		// Token: 0x0400AC05 RID: 44037
		private static readonly Lazy<ImageCodecInfo> DefaultPreviewImageCodec = new Lazy<ImageCodecInfo>(() => ImageCodecInfo.GetImageEncoders().First<ImageCodecInfo>((ImageCodecInfo info) => info.FormatID == ImageExtractionUtil.DefaultPreviewImageFormat.Guid));
	}
}
