using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class ImageInfo
{
	private string m_OldName;

	private string m_NewName;

	private string m_CssUrl;

	private string m_hashOverride;

	private List<ThemingAnnotations.RecolorImageAttribute> m_RecolorTable;

	private ISPTheme m_Theme;

	private SPFolder m_OutputFolder;

	private Bitmap m_OriginalImage;

	private Bitmap m_RecoloredImage;

	private ImageFormat m_ImageFormat;

	private StringBuilder m_Hash;

	private int m_Detached;

	public string NewName => m_NewName;

	internal string OldName => m_OldName;

	public int DetachedCount
	{
		get
		{
			return ++m_Detached;
		}
		set
		{
			if (m_Detached == 0)
			{
				m_Hash.Append('#');
				m_Hash.Append(value);
				m_Hash.Append('#');
			}
			m_Detached = value;
		}
	}

	internal List<ThemingAnnotations.RecolorImageAttribute> Rules => m_RecolorTable;

	public ImageInfo(string name, string cssUrl, ISPTheme theme, SPFolder outputFolder)
	{
		m_OldName = name;
		m_CssUrl = cssUrl;
		m_RecolorTable = new List<ThemingAnnotations.RecolorImageAttribute>();
		m_Hash = new StringBuilder();
		m_Theme = theme;
		m_OutputFolder = outputFolder;
	}

	public void AddRule(ThemingAnnotations.RecolorImageAttribute recolorInfo)
	{
		if ((recolorInfo.themeColor != null || ((recolorInfo.lightThemeColor != null || recolorInfo.lightColor != null) && (recolorInfo.darkThemeColor != null || recolorInfo.darkColor != null))) && (recolorInfo.themeColor == null || m_Theme.GetThemeShadeByNameOrNull(recolorInfo.themeColor, fixContrast: true).HasValue) && (recolorInfo.lightThemeColor == null || m_Theme.GetThemeShadeByNameOrNull(recolorInfo.lightThemeColor, fixContrast: true).HasValue) && (recolorInfo.darkThemeColor == null || m_Theme.GetThemeShadeByNameOrNull(recolorInfo.darkThemeColor, fixContrast: true).HasValue))
		{
			m_RecolorTable.Add(recolorInfo);
			m_Hash.Append(GetHash(recolorInfo));
		}
	}

	public string GenerateImage()
	{
		GenerateNewName();
		if (m_RecolorTable.Count != 0 && OpenImage())
		{
			foreach (ThemingAnnotations.RecolorImageAttribute item in m_RecolorTable)
			{
				ProcessImage(item);
			}
			CloseImage();
		}
		return m_NewName;
	}

	internal string GetServerRelativeOldName(SPWeb web)
	{
		if (m_OldName.StartsWith(SPUtility.ContextImagesRoot, StringComparison.OrdinalIgnoreCase) || m_OldName.StartsWith(SPUtility.LocalizedContextImagesRoot, StringComparison.OrdinalIgnoreCase))
		{
			return m_OldName;
		}
		if (m_CssUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return new Uri(new Uri("http://server" + m_CssUrl), m_OldName).AbsolutePath;
		}
		return new Uri(web.GetFullUrlFromUrl(m_CssUrl), m_OldName).AbsolutePath;
	}

	private void GenerateNewName()
	{
		m_NewName = GetServerRelativeOldName(m_OutputFolder.ParentWeb.Site.RootWeb);
	}

	private bool OpenImage()
	{
		bool result = true;
		Stream stream = null;
		try
		{
			stream = ThemingUtils.OpenImage(m_NewName, m_OutputFolder, ThemingFileType.Image);
			m_OriginalImage = (Bitmap)Image.FromStream(stream);
			m_ImageFormat = m_OriginalImage.RawFormat;
		}
		catch
		{
			m_NewName = m_OldName;
			result = false;
			ULS.SendTraceTag(1681485434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to open {0} for theming.", m_OldName);
		}
		finally
		{
			stream?.Dispose();
		}
		return result;
	}

	private void ProcessImage(ThemingAnnotations.RecolorImageAttribute ria)
	{
		if (!string.IsNullOrEmpty(ria.hashOverride))
		{
			m_hashOverride = ria.hashOverride;
		}
		if (ria.themeColor != null)
		{
			ImageProcessor.RecolorImage(m_OriginalImage, ref m_RecoloredImage, ImageOperations.Monotone, ria, m_Theme);
		}
		else
		{
			ImageProcessor.RecolorImage(m_OriginalImage, ref m_RecoloredImage, ImageOperations.Duotone, ria, m_Theme);
		}
	}

	private void CloseImage()
	{
		Stream stream = new MemoryStream();
		if (ImageFormat.Gif.Guid == m_ImageFormat.Guid)
		{
			m_ImageFormat = ImageFormat.Png;
			m_NewName += ".png";
		}
		if (ImageFormat.Png.Guid == m_ImageFormat.Guid)
		{
			Stream stream2 = new MemoryStream();
			m_RecoloredImage.Save(stream2, m_ImageFormat);
			stream2.Seek(0L, SeekOrigin.Begin);
			PngUtil.RemoveChunks(stream2, stream, new PngChunkType[4]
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
			m_RecoloredImage.Save(stream, m_ImageFormat);
		}
		string extraHashMaterial = (string.IsNullOrEmpty(m_hashOverride) ? m_Hash.ToString() : m_hashOverride);
		string text = SPUrlUtility.CombineUrl(m_OutputFolder.ServerRelativeUrl, ThmxTheme.GetUniqueNameFromUrl(m_NewName, extraHashMaterial, maintainExtension: true, useFileName: true, m_OutputFolder.ParentWeb.Site.CompatibilityLevel >= 15));
		SPFile sPFile = m_OutputFolder.ParentWeb.GetFile(text);
		if (sPFile != null && sPFile.Exists)
		{
			sPFile.SaveBinary(stream);
		}
		else
		{
			sPFile = m_OutputFolder.Files.Add(text, stream);
		}
		if (sPFile.DocumentLibrary != null && sPFile.Item.ParentList.ForceCheckout)
		{
			sPFile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
		}
		m_NewName = SPHttpUtility.UrlPathEncode(sPFile.Name, allowHashParameter: true, encodeUnicodeCharacters: true) + "?ctag";
		stream.Dispose();
		if (m_OriginalImage != null)
		{
			m_OriginalImage.Dispose();
		}
		if (m_RecoloredImage != null)
		{
			m_RecoloredImage.Dispose();
		}
	}

	private string GetHash(ThemingAnnotations.RecolorImageAttribute ria)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}:{4}:{5}:{6}:{7}", (ria.method != null) ? ria.method : string.Empty, (ria.themeColor != null) ? ThemingColors.GetColorString(m_Theme.GetThemeShadeByName(ria.themeColor), crunch: false) : string.Empty, (ria.lightColor != null) ? ria.lightColor : string.Empty, (ria.darkColor != null) ? ria.darkColor : string.Empty, (ria.lightThemeColor != null) ? ThemingColors.GetColorString(m_Theme.GetThemeShadeByName(ria.lightThemeColor), crunch: false) : string.Empty, (ria.darkThemeColor != null) ? ThemingColors.GetColorString(m_Theme.GetThemeShadeByName(ria.darkThemeColor), crunch: false) : string.Empty, (!ria.includeRectangle.IsEmpty) ? ria.includeRectangle.ToString() : string.Empty, (!ria.excludeRectangle.IsEmpty) ? ria.excludeRectangle.ToString() : string.Empty);
	}

	internal static void ResizeCompressAndSaveImage(Image source, Stream outputStream, ImageFormat outputFormat, int targetSize, int compression, int width)
	{
		int width2 = source.Width;
		int height = source.Height;
		int height2 = width * height / width2;
		using Bitmap bitmap = new Bitmap(width, height2, PixelFormat.Format32bppArgb);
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
			graphics.DrawImage(source, 0, 0, width, height2);
		}
		if (compression >= 0)
		{
			ImageCodecInfo encoder = GetEncoder(ImageFormat.Jpeg);
			if (encoder == null)
			{
				return;
			}
			System.Drawing.Imaging.Encoder quality = System.Drawing.Imaging.Encoder.Quality;
			EncoderParameters encoderParameters = new EncoderParameters(1);
			EncoderParameter encoderParameter = new EncoderParameter(quality, compression);
			encoderParameters.Param[0] = encoderParameter;
			bitmap.Save(outputStream, encoder, encoderParameters);
			if (targetSize > 0)
			{
				targetSize *= 1024;
				while (compression <= 90 && outputStream.Length < targetSize)
				{
					outputStream.SetLength(0L);
					compression += 5;
					encoderParameter = new EncoderParameter(quality, compression);
					encoderParameters.Param[0] = encoderParameter;
					bitmap.Save(outputStream, encoder, encoderParameters);
				}
				if (outputStream.Length > targetSize)
				{
					outputStream.SetLength(0L);
					compression -= 5;
					encoderParameter = new EncoderParameter(quality, compression);
					encoderParameters.Param[0] = encoderParameter;
					bitmap.Save(outputStream, encoder, encoderParameters);
				}
			}
		}
		else
		{
			bitmap.Save(outputStream, outputFormat);
		}
	}

	private static ImageCodecInfo GetEncoder(ImageFormat format)
	{
		ImageCodecInfo[] imageDecoders = ImageCodecInfo.GetImageDecoders();
		ImageCodecInfo[] array = imageDecoders;
		foreach (ImageCodecInfo imageCodecInfo in array)
		{
			if (imageCodecInfo.FormatID == format.Guid)
			{
				return imageCodecInfo;
			}
		}
		return null;
	}
}
