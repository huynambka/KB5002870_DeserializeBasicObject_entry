using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021D1 RID: 8657
	internal class ImageInfo
	{
		// Token: 0x0601544D RID: 87117 RVA: 0x00830D22 File Offset: 0x0082EF22
		public ImageInfo(string name, string cssUrl, ISPTheme theme, SPFolder outputFolder)
		{
			this.m_OldName = name;
			this.m_CssUrl = cssUrl;
			this.m_RecolorTable = new List<ThemingAnnotations.RecolorImageAttribute>();
			this.m_Hash = new StringBuilder();
			this.m_Theme = theme;
			this.m_OutputFolder = outputFolder;
		}

		// Token: 0x1700651E RID: 25886
		// (get) Token: 0x0601544E RID: 87118 RVA: 0x00830D5D File Offset: 0x0082EF5D
		public string NewName
		{
			get
			{
				return this.m_NewName;
			}
		}

		// Token: 0x1700651F RID: 25887
		// (get) Token: 0x0601544F RID: 87119 RVA: 0x00830D65 File Offset: 0x0082EF65
		internal string OldName
		{
			get
			{
				return this.m_OldName;
			}
		}

		// Token: 0x17006520 RID: 25888
		// (get) Token: 0x06015450 RID: 87120 RVA: 0x00830D70 File Offset: 0x0082EF70
		// (set) Token: 0x06015451 RID: 87121 RVA: 0x00830D8E File Offset: 0x0082EF8E
		public int DetachedCount
		{
			get
			{
				return ++this.m_Detached;
			}
			set
			{
				if (this.m_Detached == 0)
				{
					this.m_Hash.Append('#');
					this.m_Hash.Append(value);
					this.m_Hash.Append('#');
				}
				this.m_Detached = value;
			}
		}

		// Token: 0x06015452 RID: 87122 RVA: 0x00830DC8 File Offset: 0x0082EFC8
		public void AddRule(ThemingAnnotations.RecolorImageAttribute recolorInfo)
		{
			if (recolorInfo.themeColor == null && ((recolorInfo.lightThemeColor == null && recolorInfo.lightColor == null) || (recolorInfo.darkThemeColor == null && recolorInfo.darkColor == null)))
			{
				return;
			}
			if ((recolorInfo.themeColor != null && this.m_Theme.GetThemeShadeByNameOrNull(recolorInfo.themeColor, true) == null) || (recolorInfo.lightThemeColor != null && this.m_Theme.GetThemeShadeByNameOrNull(recolorInfo.lightThemeColor, true) == null) || (recolorInfo.darkThemeColor != null && this.m_Theme.GetThemeShadeByNameOrNull(recolorInfo.darkThemeColor, true) == null))
			{
				return;
			}
			this.m_RecolorTable.Add(recolorInfo);
			this.m_Hash.Append(this.GetHash(recolorInfo));
		}

		// Token: 0x17006521 RID: 25889
		// (get) Token: 0x06015453 RID: 87123 RVA: 0x00830E8A File Offset: 0x0082F08A
		internal List<ThemingAnnotations.RecolorImageAttribute> Rules
		{
			get
			{
				return this.m_RecolorTable;
			}
		}

		// Token: 0x06015454 RID: 87124 RVA: 0x00830E94 File Offset: 0x0082F094
		public string GenerateImage()
		{
			this.GenerateNewName();
			if (this.m_RecolorTable.Count != 0 && this.OpenImage())
			{
				foreach (ThemingAnnotations.RecolorImageAttribute recolorImageAttribute in this.m_RecolorTable)
				{
					this.ProcessImage(recolorImageAttribute);
				}
				this.CloseImage();
			}
			return this.m_NewName;
		}

		// Token: 0x06015455 RID: 87125 RVA: 0x00830F10 File Offset: 0x0082F110
		internal string GetServerRelativeOldName(SPWeb web)
		{
			string text;
			if (this.m_OldName.StartsWith(SPUtility.ContextImagesRoot, StringComparison.OrdinalIgnoreCase) || this.m_OldName.StartsWith(SPUtility.LocalizedContextImagesRoot, StringComparison.OrdinalIgnoreCase))
			{
				text = this.m_OldName;
			}
			else if (this.m_CssUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = new Uri(new Uri("http://server" + this.m_CssUrl), this.m_OldName).AbsolutePath;
			}
			else
			{
				text = new Uri(web.GetFullUrlFromUrl(this.m_CssUrl), this.m_OldName).AbsolutePath;
			}
			return text;
		}

		// Token: 0x06015456 RID: 87126 RVA: 0x00830FA5 File Offset: 0x0082F1A5
		private void GenerateNewName()
		{
			this.m_NewName = this.GetServerRelativeOldName(this.m_OutputFolder.ParentWeb.Site.RootWeb);
		}

		// Token: 0x06015457 RID: 87127 RVA: 0x00830FC8 File Offset: 0x0082F1C8
		private bool OpenImage()
		{
			bool flag = true;
			Stream stream = null;
			try
			{
				stream = ThemingUtils.OpenImage(this.m_NewName, this.m_OutputFolder, ThemingFileType.Image);
				this.m_OriginalImage = (Bitmap)Image.FromStream(stream);
				this.m_ImageFormat = this.m_OriginalImage.RawFormat;
			}
			catch
			{
				this.m_NewName = this.m_OldName;
				flag = false;
				ULS.SendTraceTag(1681485434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to open {0} for theming.", new object[] { this.m_OldName });
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
			}
			return flag;
		}

		// Token: 0x06015458 RID: 87128 RVA: 0x00831074 File Offset: 0x0082F274
		private void ProcessImage(ThemingAnnotations.RecolorImageAttribute ria)
		{
			if (!string.IsNullOrEmpty(ria.hashOverride))
			{
				this.m_hashOverride = ria.hashOverride;
			}
			if (ria.themeColor != null)
			{
				ImageProcessor.RecolorImage(this.m_OriginalImage, ref this.m_RecoloredImage, ImageOperations.Monotone, ria, this.m_Theme);
				return;
			}
			ImageProcessor.RecolorImage(this.m_OriginalImage, ref this.m_RecoloredImage, ImageOperations.Duotone, ria, this.m_Theme);
		}

		// Token: 0x06015459 RID: 87129 RVA: 0x008310D8 File Offset: 0x0082F2D8
		private void CloseImage()
		{
			Stream stream = new MemoryStream();
			if (ImageFormat.Gif.Guid == this.m_ImageFormat.Guid)
			{
				this.m_ImageFormat = ImageFormat.Png;
				this.m_NewName += ".png";
			}
			if (ImageFormat.Png.Guid == this.m_ImageFormat.Guid)
			{
				Stream stream2 = new MemoryStream();
				this.m_RecoloredImage.Save(stream2, this.m_ImageFormat);
				stream2.Seek(0L, SeekOrigin.Begin);
				PngUtil.RemoveChunks(stream2, stream, new PngChunkType[]
				{
					PngChunkType.cHRM,
					PngChunkType.gAMA,
					PngChunkType.iCCP,
					PngChunkType.sRGB
				});
				stream2.Dispose();
			}
			else
			{
				this.m_RecoloredImage.Save(stream, this.m_ImageFormat);
			}
			string text = (string.IsNullOrEmpty(this.m_hashOverride) ? this.m_Hash.ToString() : this.m_hashOverride);
			string text2 = SPUrlUtility.CombineUrl(this.m_OutputFolder.ServerRelativeUrl, ThmxTheme.GetUniqueNameFromUrl(this.m_NewName, text, true, true, new bool?(this.m_OutputFolder.ParentWeb.Site.CompatibilityLevel >= 15)));
			SPFile spfile = this.m_OutputFolder.ParentWeb.GetFile(text2);
			if (spfile != null && spfile.Exists)
			{
				spfile.SaveBinary(stream);
			}
			else
			{
				spfile = this.m_OutputFolder.Files.Add(text2, stream);
			}
			if (spfile.DocumentLibrary != null && spfile.Item.ParentList.ForceCheckout)
			{
				spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			}
			this.m_NewName = SPHttpUtility.UrlPathEncode(spfile.Name, true, true) + "?ctag";
			stream.Dispose();
			if (this.m_OriginalImage != null)
			{
				this.m_OriginalImage.Dispose();
			}
			if (this.m_RecoloredImage != null)
			{
				this.m_RecoloredImage.Dispose();
			}
		}

		// Token: 0x0601545A RID: 87130 RVA: 0x008312C8 File Offset: 0x0082F4C8
		private string GetHash(ThemingAnnotations.RecolorImageAttribute ria)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}:{4}:{5}:{6}:{7}", new object[]
			{
				(ria.method != null) ? ria.method : string.Empty,
				(ria.themeColor != null) ? ThemingColors.GetColorString(this.m_Theme.GetThemeShadeByName(ria.themeColor), false) : string.Empty,
				(ria.lightColor != null) ? ria.lightColor : string.Empty,
				(ria.darkColor != null) ? ria.darkColor : string.Empty,
				(ria.lightThemeColor != null) ? ThemingColors.GetColorString(this.m_Theme.GetThemeShadeByName(ria.lightThemeColor), false) : string.Empty,
				(ria.darkThemeColor != null) ? ThemingColors.GetColorString(this.m_Theme.GetThemeShadeByName(ria.darkThemeColor), false) : string.Empty,
				(!ria.includeRectangle.IsEmpty) ? ria.includeRectangle.ToString() : string.Empty,
				(!ria.excludeRectangle.IsEmpty) ? ria.excludeRectangle.ToString() : string.Empty
			});
		}

		// Token: 0x0601545B RID: 87131 RVA: 0x00831400 File Offset: 0x0082F600
		internal static void ResizeCompressAndSaveImage(Image source, Stream outputStream, ImageFormat outputFormat, int targetSize, int compression, int width)
		{
			int width2 = source.Width;
			int height = source.Height;
			int num = width * height / width2;
			using (Bitmap bitmap = new Bitmap(width, num, PixelFormat.Format32bppArgb))
			{
				if (outputFormat == ImageFormat.Png)
				{
					bitmap.MakeTransparent();
				}
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics.SmoothingMode = SmoothingMode.HighQuality;
					graphics.CompositingQuality = CompositingQuality.HighQuality;
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					graphics.Clear(Color.Transparent);
					graphics.DrawImage(source, 0, 0, width, num);
				}
				if (compression >= 0)
				{
					ImageCodecInfo encoder = ImageInfo.GetEncoder(ImageFormat.Jpeg);
					if (encoder != null)
					{
						global::System.Drawing.Imaging.Encoder quality = global::System.Drawing.Imaging.Encoder.Quality;
						EncoderParameters encoderParameters = new EncoderParameters(1);
						EncoderParameter encoderParameter = new EncoderParameter(quality, (long)compression);
						encoderParameters.Param[0] = encoderParameter;
						bitmap.Save(outputStream, encoder, encoderParameters);
						if (targetSize > 0)
						{
							targetSize *= 1024;
							while (compression <= 90 && outputStream.Length < (long)targetSize)
							{
								outputStream.SetLength(0L);
								compression += 5;
								encoderParameter = new EncoderParameter(quality, (long)compression);
								encoderParameters.Param[0] = encoderParameter;
								bitmap.Save(outputStream, encoder, encoderParameters);
							}
							if (outputStream.Length > (long)targetSize)
							{
								outputStream.SetLength(0L);
								compression -= 5;
								encoderParameter = new EncoderParameter(quality, (long)compression);
								encoderParameters.Param[0] = encoderParameter;
								bitmap.Save(outputStream, encoder, encoderParameters);
							}
						}
					}
				}
				else
				{
					bitmap.Save(outputStream, outputFormat);
				}
			}
		}

		// Token: 0x0601545C RID: 87132 RVA: 0x008315B8 File Offset: 0x0082F7B8
		private static ImageCodecInfo GetEncoder(ImageFormat format)
		{
			ImageCodecInfo[] imageDecoders = ImageCodecInfo.GetImageDecoders();
			foreach (ImageCodecInfo imageCodecInfo in imageDecoders)
			{
				if (imageCodecInfo.FormatID == format.Guid)
				{
					return imageCodecInfo;
				}
			}
			return null;
		}

		// Token: 0x0400DCC6 RID: 56518
		private string m_OldName;

		// Token: 0x0400DCC7 RID: 56519
		private string m_NewName;

		// Token: 0x0400DCC8 RID: 56520
		private string m_CssUrl;

		// Token: 0x0400DCC9 RID: 56521
		private string m_hashOverride;

		// Token: 0x0400DCCA RID: 56522
		private List<ThemingAnnotations.RecolorImageAttribute> m_RecolorTable;

		// Token: 0x0400DCCB RID: 56523
		private ISPTheme m_Theme;

		// Token: 0x0400DCCC RID: 56524
		private SPFolder m_OutputFolder;

		// Token: 0x0400DCCD RID: 56525
		private Bitmap m_OriginalImage;

		// Token: 0x0400DCCE RID: 56526
		private Bitmap m_RecoloredImage;

		// Token: 0x0400DCCF RID: 56527
		private ImageFormat m_ImageFormat;

		// Token: 0x0400DCD0 RID: 56528
		private StringBuilder m_Hash;

		// Token: 0x0400DCD1 RID: 56529
		private int m_Detached;
	}
}
