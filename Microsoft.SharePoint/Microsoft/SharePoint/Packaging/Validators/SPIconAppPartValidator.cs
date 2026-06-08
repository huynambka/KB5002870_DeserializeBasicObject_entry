using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DBE RID: 7614
	internal class SPIconAppPartValidator : IAppPartValidator
	{
		// Token: 0x06012D15 RID: 77077 RVA: 0x00738054 File Offset: 0x00736254
		public bool IsValid(SPAppPart appPart, out string[] validationErrors)
		{
			List<string> list = new List<string>(4);
			bool flag = true;
			using (Bitmap bitmap = new Bitmap(appPart.GetStream()))
			{
				if (bitmap.Height != 96)
				{
					ULS.SendTraceTag(2109982U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsValid: icon has invalid height. Expected '{0}', Actual '{1}'.", new object[] { 96, bitmap.Height });
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconHeightWrongSize", new object[] { 96, bitmap.Height });
					list.Add(@string);
					flag = false;
				}
				if (bitmap.Width != 96)
				{
					ULS.SendTraceTag(2109983U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsValid: icon has invalid width. Expected '{0}', Actual '{1}'.", new object[] { 96, bitmap.Width });
					string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconWidthWrongSize", new object[] { 96, bitmap.Width });
					list.Add(string2);
					flag = false;
				}
				IconFormat iconFormat;
				string text;
				if (!SPIconAppPartValidator.IsSupportedFormat(bitmap, out iconFormat, out text))
				{
					list.Add(text);
					flag = false;
				}
			}
			validationErrors = list.ToArray();
			return flag;
		}

		// Token: 0x06012D16 RID: 77078 RVA: 0x007381C4 File Offset: 0x007363C4
		internal static bool IsSupportedFormat(Bitmap bitmap, out IconFormat imageType, out string errorMessage)
		{
			Guid guid = bitmap.RawFormat.Guid;
			ULS.SendTraceTag(2109985U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconAppPartValidator: IsSupportedFormat: image raw format is '{0}'.", new object[] { guid });
			if (guid == SPIconAppPartValidator.pngGuid)
			{
				errorMessage = null;
				imageType = IconFormat.PNG;
				return true;
			}
			if (guid == SPIconAppPartValidator.jpegGuid)
			{
				errorMessage = null;
				imageType = IconFormat.JPEG;
				return true;
			}
			if (guid == SPIconAppPartValidator.bmpGuid)
			{
				errorMessage = null;
				imageType = IconFormat.BMP;
				return true;
			}
			if (!(guid == SPIconAppPartValidator.gifGuid))
			{
				ULS.SendTraceTag(2109987U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsSupportedFormat: image format '{0}' is an unsupported format.", new object[] { guid });
				imageType = IconFormat.Invalid;
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconUnsupportedFormat", new object[0]);
				return false;
			}
			imageType = IconFormat.GIF;
			int gifFrameCount = SPIconAppPartValidator.GetGifFrameCount(bitmap);
			if (gifFrameCount == 1)
			{
				errorMessage = null;
				return true;
			}
			ULS.SendTraceTag(2109986U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPIconAppPartValidator: IsSupportedFormat: the icon is an animated gif with '{0}' frames. This is not supported.", new object[] { gifFrameCount });
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageIconUnsupportedAnimatedGif", new object[0]);
			return false;
		}

		// Token: 0x06012D17 RID: 77079 RVA: 0x007382E8 File Offset: 0x007364E8
		private static int GetGifFrameCount(Bitmap bitmap)
		{
			FrameDimension frameDimension = new FrameDimension(bitmap.FrameDimensionsList[0]);
			int frameCount = bitmap.GetFrameCount(frameDimension);
			ULS.SendTraceTag(2110016U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconAppPartValidator: GetGifFrameCount: current gif has '{0}' frames.", new object[] { frameCount });
			return frameCount;
		}

		// Token: 0x0400C595 RID: 50581
		private static Guid bmpGuid = ImageFormat.Bmp.Guid;

		// Token: 0x0400C596 RID: 50582
		private static Guid pngGuid = ImageFormat.Png.Guid;

		// Token: 0x0400C597 RID: 50583
		private static Guid jpegGuid = ImageFormat.Jpeg.Guid;

		// Token: 0x0400C598 RID: 50584
		private static Guid gifGuid = ImageFormat.Gif.Guid;
	}
}
