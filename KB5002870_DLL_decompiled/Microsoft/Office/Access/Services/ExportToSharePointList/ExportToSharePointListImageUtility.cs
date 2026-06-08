using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal static class ExportToSharePointListImageUtility
{
	internal static string GetImageFileNameWithExtension(DataTableIdentifier tableIdentifier, int imageID, byte[] imageData)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ExportImageData, "GetImageFileExtension");
		string imageFileName = GetImageFileName(tableIdentifier, imageID);
		string text = ResolveImageExtensionFromImageData(imageData);
		monitoredScopeToLogResponseData.AppendNote("ImageFileExtension", text);
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { imageFileName, text });
	}

	internal static string GetImageFileName(DataTableIdentifier tableIdentifier, int imageID)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { tableIdentifier.TableName, imageID });
	}

	internal static string ResolveImageExtensionFromImageData(byte[] imageData)
	{
		try
		{
			using MemoryStream stream = new MemoryStream(imageData);
			Image image = Image.FromStream(stream);
			return GetFileExtensionForImageFormat(image.RawFormat);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095424u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ExecuteImageExport. Unable to load image data as Image object and figure out the image type.");
			return "bin";
		}
	}

	internal static string GetFileExtensionForImageFormat(ImageFormat imageFormat)
	{
		string text;
		try
		{
			text = ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo x) => x.FormatID == imageFormat.Guid).FilenameExtension.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries).First().Trim('*')
				.ToLowerInvariant();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095425u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ExecuteImageExport. Failed to resolve image extension using ImageCodecInfo. Falling back to ImageFormat.ToString.");
			text = imageFormat.ToString().ToLowerInvariant();
		}
		return text.Trim('.');
	}
}
