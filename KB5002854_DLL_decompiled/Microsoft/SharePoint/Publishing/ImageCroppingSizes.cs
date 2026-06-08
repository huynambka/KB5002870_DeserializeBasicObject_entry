using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal class ImageCroppingSizes
{
	private const string RenditionPropertyName = "PublishingImageRendition";

	internal int SourceImageWidth;

	internal int SourceImageHeight;

	internal int CropStartX;

	internal int CropStartY;

	internal int CropWidth;

	internal int CropHeight;

	internal void WriteToFile(ImageRendition rendition, SPFile file)
	{
		try
		{
			string propertyName = GetPropertyName(rendition);
			string value = SerializeSizes(rendition, this);
			file.Properties[propertyName] = value;
			file.Update();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1382148u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception writting the rendition customization into file {0}.", file.Url);
			throw;
		}
	}

	internal static ImageCroppingSizes ReadFromFile(ImageRendition rendition, SPFile file, int currentWidth, int currentHeight)
	{
		try
		{
			ImageCroppingSizes imageCroppingSizes = null;
			string propertyName = GetPropertyName(rendition);
			string text = (string)file.Properties[propertyName];
			if (!string.IsNullOrEmpty(text))
			{
				imageCroppingSizes = ParseSizes(rendition, text);
			}
			if (imageCroppingSizes != null && (imageCroppingSizes.SourceImageHeight != currentHeight || imageCroppingSizes.SourceImageWidth != currentWidth))
			{
				imageCroppingSizes = null;
			}
			return imageCroppingSizes ?? GetDefaultSizes(rendition, currentWidth, currentHeight);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1382149u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception reading the rendition customization from file {0} for rendition {1}.", file.Url, rendition.Id);
			throw;
		}
	}

	private static ImageCroppingSizes GetDefaultSizes(ImageRendition rendition, int sourceWidth, int sourceHeight)
	{
		int num = ((rendition.Width > 0) ? rendition.Width : (checked(sourceWidth * rendition.Height) / sourceHeight));
		int num2 = ((rendition.Height > 0) ? rendition.Height : (checked(rendition.Width * sourceHeight) / sourceWidth));
		int num3 = 0;
		int num4 = 0;
		if (rendition.Width > 0 && rendition.Height > 0)
		{
			float num5 = (float)sourceWidth / (float)num;
			float num6 = (float)sourceHeight / (float)num2;
			if (num6 > num5)
			{
				num4 = checked(sourceHeight - unchecked(checked(num2 * sourceWidth) / num)) / 2;
			}
			else if (num6 < num5)
			{
				num3 = checked(sourceWidth - unchecked(checked(num * sourceHeight) / num2)) / 2;
			}
		}
		ImageCroppingSizes imageCroppingSizes = new ImageCroppingSizes();
		imageCroppingSizes.SourceImageWidth = sourceWidth;
		imageCroppingSizes.SourceImageHeight = sourceHeight;
		imageCroppingSizes.CropStartX = num3;
		imageCroppingSizes.CropStartY = num4;
		checked
		{
			imageCroppingSizes.CropWidth = sourceWidth - num3 * 2;
			imageCroppingSizes.CropHeight = sourceHeight - num4 * 2;
			return imageCroppingSizes;
		}
	}

	private static ImageCroppingSizes ParseSizes(ImageRendition rendition, string customization)
	{
		string[] array = customization.Split(';');
		if (array.Length < 7)
		{
			return null;
		}
		if (!int.TryParse(array[0], NumberStyles.Integer, CultureInfo.CurrentCulture, out var result) || result != rendition.Version)
		{
			return null;
		}
		ImageCroppingSizes imageCroppingSizes = new ImageCroppingSizes();
		bool flag = true;
		flag &= int.TryParse(array[1], NumberStyles.Integer, CultureInfo.CurrentCulture, out imageCroppingSizes.SourceImageWidth);
		flag &= int.TryParse(array[2], NumberStyles.Integer, CultureInfo.CurrentCulture, out imageCroppingSizes.SourceImageHeight);
		flag &= int.TryParse(array[3], NumberStyles.Integer, CultureInfo.CurrentCulture, out imageCroppingSizes.CropStartX);
		flag &= int.TryParse(array[4], NumberStyles.Integer, CultureInfo.CurrentCulture, out imageCroppingSizes.CropStartY);
		flag &= int.TryParse(array[5], NumberStyles.Integer, CultureInfo.CurrentCulture, out imageCroppingSizes.CropWidth);
		if (!(flag & int.TryParse(array[6], NumberStyles.Integer, CultureInfo.CurrentCulture, out imageCroppingSizes.CropHeight)))
		{
			return null;
		}
		return imageCroppingSizes;
	}

	private static string SerializeSizes(ImageRendition rendition, ImageCroppingSizes sizes)
	{
		StringBuilder stringBuilder = new StringBuilder(10);
		stringBuilder.Append(rendition.Version.ToString(CultureInfo.CurrentCulture));
		stringBuilder.Append(";");
		stringBuilder.Append(sizes.SourceImageWidth.ToString(CultureInfo.CurrentCulture));
		stringBuilder.Append(";");
		stringBuilder.Append(sizes.SourceImageHeight.ToString(CultureInfo.CurrentCulture));
		stringBuilder.Append(";");
		stringBuilder.Append(sizes.CropStartX.ToString(CultureInfo.CurrentCulture));
		stringBuilder.Append(";");
		stringBuilder.Append(sizes.CropStartY.ToString(CultureInfo.CurrentCulture));
		stringBuilder.Append(";");
		stringBuilder.Append(sizes.CropWidth.ToString(CultureInfo.CurrentCulture));
		stringBuilder.Append(";");
		stringBuilder.Append(sizes.CropHeight.ToString(CultureInfo.CurrentCulture));
		return stringBuilder.ToString();
	}

	private static string GetPropertyName(ImageRendition rendition)
	{
		return "PublishingImageRendition" + rendition.Id;
	}
}
