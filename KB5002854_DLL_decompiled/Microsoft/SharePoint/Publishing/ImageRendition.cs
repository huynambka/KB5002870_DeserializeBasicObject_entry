using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Publishing.WebControls;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "CB63161F-1F15-446F-9BA9-AF89AE03CD45", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Name = "ImageRendition")]
public class ImageRendition
{
	internal const string RenditionIdQueryName = "RenditionID";

	internal const string RenditionWidthQueryName = "Width";

	internal const string RenditionHeightQueryName = "Height";

	internal const string RenditionGroupQueryName = "Group";

	internal const int NoRenditionId = -1;

	internal const int MaxDimension = 2048;

	internal const string DisplayFullNameProperty = "DisplayFullName";

	internal const string DisplaySizeProperty = "DisplaySize";

	internal const string CssStyleProperty = "CssStyle";

	internal static Dictionary<string, bool> ImageExtensions = PopupateExtensions();

	private double renditionRatio;

	private int storedVersion;

	private int storedWidth;

	private int storedHeight;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public string Name { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public string Group { get; set; }

	[ClientCallableProperty(SetProperty = false, ReturnThisObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public int Id { get; internal set; }

	[ClientCallableProperty(Internal = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal int IdCsom
	{
		get
		{
			return Id;
		}
		set
		{
			Id = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public int Width { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public int Height { get; set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[DataMember]
	public int Version { get; private set; }

	internal double Ratio
	{
		get
		{
			if (renditionRatio == 0.0 && Width > 0 && Height > 0)
			{
				renditionRatio = CalculateRatio(Width, Height);
			}
			return renditionRatio;
		}
	}

	internal string DisplayFullName => string.Format(CultureInfo.CurrentCulture, Resources.GetString("ImageRenditionNameAndSize"), new object[2] { Name, DisplaySize });

	internal string DisplaySize
	{
		get
		{
			if (Height > 0 && Width > 0)
			{
				return string.Format(CultureInfo.CurrentCulture, Resources.GetString("ManageImageRenditionsSizeWidthHeight"), new object[2] { Width, Height });
			}
			if (Width > 0)
			{
				return string.Format(CultureInfo.CurrentCulture, Resources.GetString("ManageImageRenditionsSizeWidth"), new object[1] { Width });
			}
			return string.Format(CultureInfo.CurrentCulture, Resources.GetString("ManageImageRenditionsSizeHeight"), new object[1] { Height });
		}
	}

	internal string CssStyle
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Width > 0)
			{
				stringBuilder.Append("width: ");
				stringBuilder.Append(Width.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("px;");
			}
			if (Height > 0)
			{
				stringBuilder.Append("height: ");
				stringBuilder.Append(Height.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("px;");
			}
			return stringBuilder.ToString();
		}
	}

	public bool IsValid
	{
		get
		{
			if (!string.IsNullOrEmpty(Name) && (Width > 0 || Height > 0) && Width <= 2048)
			{
				return Height <= 2048;
			}
			return false;
		}
	}

	private static Dictionary<string, bool> PopupateExtensions()
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
		foreach (string imageFileExtension in MediaWebPart.ImageFileExtensions)
		{
			dictionary["." + imageFileExtension] = false;
		}
		foreach (string transparentImageFileExtension in MediaWebPart.TransparentImageFileExtensions)
		{
			dictionary["." + transparentImageFileExtension] = true;
		}
		return dictionary;
	}

	internal void SaveCurrentValuesAsStored()
	{
		storedVersion = Version;
		storedWidth = Width;
		storedHeight = Height;
	}

	internal void IncrementVersionIfChanged()
	{
		bool flag = Width != storedWidth || Height != storedHeight;
		Version = (flag ? checked(storedVersion + 1) : storedVersion);
	}

	internal static string GetPropertyValue(object rendition, string property)
	{
		if (!(rendition is ImageRendition imageRendition))
		{
			throw new ArgumentException(property);
		}
		return property switch
		{
			"DisplayFullName" => imageRendition.DisplayFullName, 
			"DisplaySize" => imageRendition.DisplaySize, 
			"CssStyle" => imageRendition.CssStyle, 
			_ => throw new ArgumentException(property), 
		};
	}

	internal void ValidateOrThrow()
	{
		if (!IsValid)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidRendition"));
		}
	}

	internal static double CalculateRatio(int width, int height)
	{
		if (width <= 0 || height <= 0)
		{
			return 0.0;
		}
		return Math.Round(Convert.ToDouble(width) / Convert.ToDouble(height), 2, MidpointRounding.AwayFromZero);
	}

	internal virtual Stream GetImageStream(SPFile file)
	{
		if (file == null)
		{
			return null;
		}
		return file.OpenBinaryStream();
	}

	internal virtual Stream GenerateRendition(SPFile file, string sourceExtension)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("file", file.Url);
		dictionary.Add("id", Id);
		dictionary.Add("version", Version);
		dictionary.Add("width", Width);
		dictionary.Add("height", Height);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GenerateRendition", TaggingUtilities.ReserveTag(8730696u), TaggingUtilities.ReserveTag(8730697u), TaggingUtilities.ReserveTag(8730698u), (SPLogType)1, dictionary);
		MemoryStream memoryStream = null;
		try
		{
			using Stream stream = GetImageStream(file);
			using Image image = Image.FromStream(stream);
			int width = image.Width;
			int height = image.Height;
			ImageCroppingSizes imageCroppingSizes = ImageCroppingSizes.ReadFromFile(this, file, width, height);
			int width2 = ((Width > 0) ? Width : (checked(imageCroppingSizes.CropWidth * Height) / imageCroppingSizes.CropHeight));
			int height2 = ((Height > 0) ? Height : (checked(Width * imageCroppingSizes.CropHeight) / imageCroppingSizes.CropWidth));
			ImageFormat outputFormat = GetOutputFormat(sourceExtension);
			using Bitmap bitmap = new Bitmap(width2, height2, PixelFormat.Format32bppArgb);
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
				graphics.DrawImage(image, new Rectangle(0, 0, width2, height2), new Rectangle(imageCroppingSizes.CropStartX, imageCroppingSizes.CropStartY, imageCroppingSizes.CropWidth, imageCroppingSizes.CropHeight), GraphicsUnit.Pixel);
			}
			memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, outputFormat);
			ULS.SendTraceTag(3539608u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "FeatureUsageEvent: Image rendition was generated successfully for {0} using rendition ID:'{1}', Version:{2}, Width:{3}, Height:{4}.", file.Url, Id, Version, Width, Height);
			memoryStream.Position = 0L;
			sPReliabilityMonitor.Success();
			return memoryStream;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8730699u), ex, dictionary);
			ULS.SendExceptionTag(1341133u, ULSCat.msoulscat_CMS_Caching, ex, "Exception generating image rendition for {0} using rendition ID:'{1}', Version:{2}, Width:{3}, Height:{4}.", file.Url, Id, Version, Width, Height);
			memoryStream?.Dispose();
			throw;
		}
	}

	internal static ImageFormat GetOutputFormat(string sourceExtension)
	{
		if (!string.IsNullOrEmpty(sourceExtension) && ImageExtensions.TryGetValue(sourceExtension, out var value) && value)
		{
			return ImageFormat.Png;
		}
		return ImageFormat.Jpeg;
	}
}
