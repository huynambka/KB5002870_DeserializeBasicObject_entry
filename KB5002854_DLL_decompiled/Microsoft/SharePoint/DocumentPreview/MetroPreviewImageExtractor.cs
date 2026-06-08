using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class MetroPreviewImageExtractor : IPreviewImageExtractionResult, IDisposable
{
	private const int MaxPreviewImageByteLength = 10485760;

	private const string PowerViewDescription = "power view";

	private const string logPrefix = "MetroPreviewImageExtractor::";

	private readonly Stream previewImageStream;

	private readonly Size previewImageSize;

	private readonly ImageFormat previewImageFormat;

	private readonly List<string> slideIds = new List<string>();

	public Stream PreviewImageStream => previewImageStream;

	public ImageFormat PreviewImageFormat => previewImageFormat;

	public Size PreviewImageSize => previewImageSize;

	public string[] SlideIds => slideIds.ToArray();

	private static IEnumerable<Blip> ExtractBlips(OpenXmlElement element)
	{
		if (element is Blip blip)
		{
			yield return blip;
		}
		foreach (OpenXmlElement childElement in element.ChildElements)
		{
			foreach (Blip item in ExtractBlips(childElement))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<Blip> ExtractNonPowerViewBlips(OpenXmlElement element)
	{
		List<Blip> list = new List<Blip>();
		IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture> enumerable = ExtractPictures(element);
		foreach (DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture item in enumerable)
		{
			ULS.SendTraceTag(6431010u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Found picture on sheet", "MetroPreviewImageExtractor::");
			if (item.NonVisualPictureProperties != null && item.NonVisualPictureProperties.NonVisualDrawingProperties != null)
			{
				string text = item.NonVisualPictureProperties.NonVisualDrawingProperties.Description;
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(6431011u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Picture has description {1}", "MetroPreviewImageExtractor::", text);
					if (text.ToLowerInvariant().Equals("power view"))
					{
						ULS.SendTraceTag(6431040u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Skipping picture with description {1}", "MetroPreviewImageExtractor::", text);
						continue;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(6431041u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Found picture with no non visual properties", "MetroPreviewImageExtractor::");
			}
			IEnumerable<Blip> source = ExtractBlips(item);
			list.AddRange(source.ToList());
		}
		return list;
	}

	private static IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture> ExtractPictures(OpenXmlElement element)
	{
		if (element is DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture blip)
		{
			yield return blip;
		}
		foreach (OpenXmlElement childElement in element.ChildElements)
		{
			foreach (DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture item in ExtractPictures(childElement))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<ImagePart> ExtractImageParts(IEnumerable<Blip> blips, Func<string, ImagePart> referenceResolver)
	{
		foreach (Blip blip in blips)
		{
			if (blip.Embed == null || blip.Embed.Value == null)
			{
				ULS.SendTraceTag(4543971u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Encountered invalid Blip: {0}", blip);
				continue;
			}
			ImagePart imagePart = referenceResolver(blip.Embed.Value);
			if (imagePart == null)
			{
				ULS.SendTraceTag(4544000u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Could not resolve the image part for blip: {0}", blip);
			}
			else
			{
				yield return imagePart;
			}
		}
	}

	private static ImagePart ResolveImagePart(OpenXmlPartContainer openXmlPartContainer, string blipRef)
	{
		try
		{
			return openXmlPartContainer.GetPartById(blipRef) as ImagePart;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4544001u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Exception when resolving an image part: {0}, exception: {1}", blipRef, ex.GetType());
			return null;
		}
	}

	private static PresentationDocument OpenPresentationDocument(Stream stream)
	{
		using (new SPMonitoredScope("PresentationDocument.Open", TraceSeverity.Medium))
		{
			return PresentationDocument.Open(stream, isEditable: false);
		}
	}

	private static WordprocessingDocument OpenWordprocessingDocument(Stream stream)
	{
		using (new SPMonitoredScope("WordprocessingDocument.Open", TraceSeverity.Medium))
		{
			return WordprocessingDocument.Open(stream, isEditable: false);
		}
	}

	private static SpreadsheetDocument OpenSpreadsheetDocument(Stream stream)
	{
		using (new SPMonitoredScope("SpreadsheetDocument.Open", TraceSeverity.Medium))
		{
			return SpreadsheetDocument.Open(stream, isEditable: false);
		}
	}

	private static IEnumerable<ImagePart> ExtractImagesFromPowerPoint(PresentationDocument presentationDocument, List<string> slideIds)
	{
		using (new SPMonitoredScope("PresentationDocument.ExtractImages", TraceSeverity.Medium))
		{
			IEnumerable<ImagePart> enumerable = Enumerable.Empty<ImagePart>();
			foreach (SlidePart slidePart in presentationDocument.PresentationPart.SlideParts)
			{
				Slide slide = slidePart.Slide;
				if (slide == null || (slide.Show != null && !slide.Show))
				{
					ULS.SendTraceTag(4580185u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Skipping invalid or hidden slide");
					continue;
				}
				IEnumerable<Blip> blips = ExtractBlips(slide);
				SlidePart sp = slidePart;
				IEnumerable<ImagePart> second = ExtractImageParts(blips, (string embedRef) => ResolveImagePart(sp, embedRef));
				enumerable = enumerable.Concat(second);
			}
			if (presentationDocument.PresentationPart.Presentation != null)
			{
				if (presentationDocument.PresentationPart.Presentation.SlideIdList != null)
				{
					foreach (OpenXmlElement slideId2 in presentationDocument.PresentationPart.Presentation.SlideIdList)
					{
						if (slideId2 is SlideId slideId)
						{
							slideIds.Add(slideId.Id);
							continue;
						}
						ULS.SendTraceTag(6295556u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Unexpected type of element in SlideIdList:{0}", (slideId2 == null) ? "<null>" : slideId2.GetType().Name);
					}
				}
				else
				{
					ULS.SendTraceTag(6295557u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::No SlideId list in the presentation element");
				}
			}
			else
			{
				ULS.SendTraceTag(6295558u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::No presentation element in the presentation document");
			}
			ULS.SendTraceTag(6295559u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Number of slides extracted:{0}", slideIds.Count);
			return enumerable;
		}
	}

	private static IEnumerable<ImagePart> ExtractImagesFromWord(WordprocessingDocument wordprocessingDocument)
	{
		using (new SPMonitoredScope("WordprocessingDocument.ExtractImages", TraceSeverity.Medium))
		{
			IEnumerable<Blip> blips = ExtractBlips(wordprocessingDocument.MainDocumentPart.Document);
			IEnumerable<ImagePart> result = ExtractImageParts(blips, (string embedRef) => ResolveImagePart(wordprocessingDocument.MainDocumentPart, embedRef));
			ULS.SendTraceTag(4544005u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Image extraction from Word finished");
			return result;
		}
	}

	private static IEnumerable<ImagePart> ExtractImagesFromExcel(SpreadsheetDocument spreadsheetDocument)
	{
		using (new SPMonitoredScope("SpreadsheetDocument.ExtractImages", TraceSeverity.Medium))
		{
			IEnumerable<ImagePart> enumerable = Enumerable.Empty<ImagePart>();
			WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
			foreach (Sheet item in workbookPart.Workbook.Descendants<Sheet>())
			{
				ULS.SendTraceTag(5619932u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Parsing worksheet {1} for images", "MetroPreviewImageExtractor::", "<PII sheetPart.Name>");
				if (!string.IsNullOrEmpty(item.State) && ((SheetStateValues)item.State == SheetStateValues.Hidden || (SheetStateValues)item.State == SheetStateValues.VeryHidden))
				{
					ULS.SendTraceTag(5619933u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Skipping sheet with state {1}", "MetroPreviewImageExtractor::", item.State);
					continue;
				}
				ULS.SendTraceTag(5619934u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Sheet has state {1}", "MetroPreviewImageExtractor::", string.IsNullOrEmpty(item.State) ? "not set" : ((string)item.State));
				WorksheetPart worksheetPart = workbookPart.GetPartById(item.Id) as WorksheetPart;
				if (worksheetPart != null && worksheetPart.DrawingsPart != null && worksheetPart.DrawingsPart.WorksheetDrawing != null)
				{
					IEnumerable<Blip> blips = ExtractNonPowerViewBlips(worksheetPart.DrawingsPart.WorksheetDrawing);
					IEnumerable<ImagePart> second = ExtractImageParts(blips, (string embedRef) => ResolveImagePart(worksheetPart.DrawingsPart, embedRef));
					enumerable = enumerable.Concat(second);
				}
			}
			ULS.SendTraceTag(5619935u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Image extraction from Excel finished");
			return enumerable;
		}
	}

	private static Image GetImageFromImagePart(ImagePart imagePart)
	{
		try
		{
			Stream stream = imagePart.GetStream(FileMode.Open);
			if (stream == null)
			{
				return null;
			}
			if (stream.Length > PreviewGenerationUtils.MaxEmbeddedImageStreamLength)
			{
				ULS.SendTraceTag(5248851u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::The stream length {0} exceeds the maximum length {1}", stream.Length, PreviewGenerationUtils.MaxEmbeddedImageStreamLength);
				return null;
			}
			return Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4544006u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Exception when reading an image from stream. Image part:{0}, exception: {1}", "<PII imagePart.Uri>", ex.GetType());
		}
		return null;
	}

	private ImagePart SelectBestImagePart(IEnumerable<ImagePart> imageParts)
	{
		long num = 0L;
		int num2 = 0;
		ImagePart imagePart = null;
		foreach (ImagePart imagePart2 in imageParts)
		{
			num2++;
			Size imageSize = GetImageSize(imagePart2);
			if (imageSize.IsEmpty)
			{
				ULS.SendTraceTag(5248850u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Failed to extract an image size for image part:{0}", "<PII imagePart.Uri>");
				continue;
			}
			if (!PreviewGenerationUtils.DoesImageFitSizeAndAspectRatio(imageSize, checkMinimumWidth: true))
			{
				ULS.SendTraceTag(4544008u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Skipping an image because of width or aspect ratio or maximum resolution, width:{0}, height:{1}", imageSize.Width, imageSize.Height);
				continue;
			}
			ULS.SendTraceTag(4580186u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Considering an image, width:{0}, height:{1}", imageSize.Width, imageSize.Height);
			long num3 = imageSize.Width * imageSize.Height;
			if (imagePart == null || num3 > num)
			{
				imagePart = imagePart2;
				num = num3;
			}
		}
		ULS.SendTraceTag(5837249u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Number of images considered: {0}", num2);
		return imagePart;
	}

	private Size GetImageSize(ImagePart imagePart)
	{
		using Image image = GetImageFromImagePart(imagePart);
		return image?.Size ?? Size.Empty;
	}

	private MetroPreviewImageExtractor(Stream stream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (algorithm != PreviewGenerationAlgorithm.PGA_Powerpoint && algorithm != PreviewGenerationAlgorithm.PGA_Word && algorithm != PreviewGenerationAlgorithm.PGA_Excel)
		{
			throw new ArgumentOutOfRangeException("algorithm");
		}
		OpenXmlPackage openXmlPackage;
		IEnumerable<ImagePart> imageParts;
		switch (algorithm)
		{
		case PreviewGenerationAlgorithm.PGA_Word:
		{
			WordprocessingDocument wordprocessingDocument = OpenWordprocessingDocument(stream);
			openXmlPackage = wordprocessingDocument;
			imageParts = ExtractImagesFromWord(wordprocessingDocument);
			break;
		}
		case PreviewGenerationAlgorithm.PGA_Powerpoint:
		{
			PresentationDocument presentationDocument = OpenPresentationDocument(stream);
			openXmlPackage = presentationDocument;
			imageParts = ExtractImagesFromPowerPoint(presentationDocument, slideIds);
			break;
		}
		case PreviewGenerationAlgorithm.PGA_Excel:
		{
			SpreadsheetDocument spreadsheetDocument = OpenSpreadsheetDocument(stream);
			openXmlPackage = spreadsheetDocument;
			imageParts = ExtractImagesFromExcel(spreadsheetDocument);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("algorithm");
		}
		using (openXmlPackage)
		{
			ImagePart imagePart = SelectBestImagePart(imageParts);
			if (imagePart == null)
			{
				ULS.SendTraceTag(5248855u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Could not find candidate image part");
				return;
			}
			using Stream stream2 = imagePart.GetStream(FileMode.Open);
			SPChunkedStream sPChunkedStream = new SPChunkedStream((int)stream2.Length);
			stream2.CopyTo(sPChunkedStream);
			sPChunkedStream.Position = 0L;
			PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(sPChunkedStream, PreviewImageConstraint.AspectRatioAndWidth, resolution, shouldExtractImageMetadata: false, cropImage: false);
			previewImageFormat = previewImage.PreviewImageFormat;
			previewImageStream = previewImage.PreviewImageStream;
			previewImageSize = previewImage.PreviewImageSize;
		}
	}

	internal static IPreviewImageExtractionResult ExtractPreviewImage(Stream stream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution)
	{
		using (new SPMonitoredScope("MetroPreviewImageExtractor", TraceSeverity.Medium))
		{
			return new MetroPreviewImageExtractor(stream, algorithm, resolution);
		}
	}

	private static Stream GetPreviewImage(Stream stream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution, out IList<string> slideIDs, out string previewMetadataPropertyValue)
	{
		using IPreviewImageExtractionResult previewImageExtractionResult = ExtractPreviewImage(stream, algorithm, resolution);
		slideIDs = previewImageExtractionResult.SlideIds;
		Stream stream2 = previewImageExtractionResult.PreviewImageStream;
		if (stream2 == null || stream2.Length > 10485760)
		{
			if (stream2 == null)
			{
				ULS.SendTraceTag(5619936u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::No preview image extracted");
			}
			else
			{
				ULS.SendTraceTag(5619937u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Skipping too big preview image, length: {0}", stream2.Length);
			}
			previewMetadataPropertyValue = null;
			return null;
		}
		string mimeType = PreviewGenerationUtils.GetMimeType(previewImageExtractionResult.PreviewImageFormat);
		return SPDocumentPreviewData.CreateDocumentPreviewStream(stream2, mimeType, previewImageExtractionResult.PreviewImageSize.Height, previewImageExtractionResult.PreviewImageSize.Width, PreviewImageSource.ImageSourceExtraction, out previewMetadataPropertyValue);
	}

	public static Stream ExtractDocumentPreviewFromStream(Stream contentStream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution, out IList<string> slideIDs, out string previewMetadataPropertyValue)
	{
		Stream result = null;
		try
		{
			result = GetPreviewImage(contentStream, algorithm, resolution, out slideIDs, out previewMetadataPropertyValue);
		}
		catch (OpenXmlPackageException ex)
		{
			ULS.SendTraceTag(5619938u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::There was an exception opening the document. Error:{0}", ex.GetType());
			slideIDs = new List<string>();
			previewMetadataPropertyValue = null;
		}
		return result;
	}

	public static Stream ExtractDocumentPreviewFromStream(Stream contentStream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution, out string previewMetadataPropertyValue)
	{
		IList<string> slideIDs;
		return ExtractDocumentPreviewFromStream(contentStream, algorithm, resolution, out slideIDs, out previewMetadataPropertyValue);
	}

	public void Dispose()
	{
		if (previewImageStream != null)
		{
			previewImageStream.Dispose();
		}
	}
}
