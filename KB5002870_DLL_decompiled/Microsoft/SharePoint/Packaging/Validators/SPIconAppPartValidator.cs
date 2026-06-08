using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class SPIconAppPartValidator : IAppPartValidator
{
	private static Guid bmpGuid = ImageFormat.Bmp.Guid;

	private static Guid pngGuid = ImageFormat.Png.Guid;

	private static Guid jpegGuid = ImageFormat.Jpeg.Guid;

	private static Guid gifGuid = ImageFormat.Gif.Guid;

	public bool IsValid(SPAppPart appPart, out string[] validationErrors)
	{
		List<string> list = new List<string>(4);
		bool result = true;
		using (Bitmap bitmap = new Bitmap(appPart.GetStream()))
		{
			if (bitmap.Height != 96)
			{
				ULS.SendTraceTag(2109982u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsValid: icon has invalid height. Expected '{0}', Actual '{1}'.", 96, bitmap.Height);
				string item = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconHeightWrongSize", 96, bitmap.Height);
				list.Add(item);
				result = false;
			}
			if (bitmap.Width != 96)
			{
				ULS.SendTraceTag(2109983u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsValid: icon has invalid width. Expected '{0}', Actual '{1}'.", 96, bitmap.Width);
				string item2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconWidthWrongSize", 96, bitmap.Width);
				list.Add(item2);
				result = false;
			}
			if (!IsSupportedFormat(bitmap, out var _, out var errorMessage))
			{
				list.Add(errorMessage);
				result = false;
			}
		}
		validationErrors = list.ToArray();
		return result;
	}

	internal static bool IsSupportedFormat(Bitmap bitmap, out IconFormat imageType, out string errorMessage)
	{
		Guid guid = bitmap.RawFormat.Guid;
		ULS.SendTraceTag(2109985u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconAppPartValidator: IsSupportedFormat: image raw format is '{0}'.", guid);
		if (guid == pngGuid)
		{
			errorMessage = null;
			imageType = IconFormat.PNG;
			return true;
		}
		if (guid == jpegGuid)
		{
			errorMessage = null;
			imageType = IconFormat.JPEG;
			return true;
		}
		if (guid == bmpGuid)
		{
			errorMessage = null;
			imageType = IconFormat.BMP;
			return true;
		}
		if (guid == gifGuid)
		{
			imageType = IconFormat.GIF;
			int gifFrameCount = GetGifFrameCount(bitmap);
			if (gifFrameCount == 1)
			{
				errorMessage = null;
				return true;
			}
			ULS.SendTraceTag(2109986u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsSupportedFormat: the icon is an animated gif with '{0}' frames. This is not supported.", gifFrameCount);
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconUnsupportedAnimatedGif");
			return false;
		}
		ULS.SendTraceTag(2109987u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsSupportedFormat: image format '{0}' is an unsupported format.", guid);
		imageType = IconFormat.Invalid;
		errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconUnsupportedFormat");
		return false;
	}

	private static int GetGifFrameCount(Bitmap bitmap)
	{
		FrameDimension dimension = new FrameDimension(bitmap.FrameDimensionsList[0]);
		int frameCount = bitmap.GetFrameCount(dimension);
		ULS.SendTraceTag(2110016u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconAppPartValidator: GetGifFrameCount: current gif has '{0}' frames.", frameCount);
		return frameCount;
	}
}
