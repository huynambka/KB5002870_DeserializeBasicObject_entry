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

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F0 RID: 6640
	internal class MetroPreviewImageExtractor : IPreviewImageExtractionResult, IDisposable
	{
		// Token: 0x06010BB7 RID: 68535 RVA: 0x006791FC File Offset: 0x006773FC
		private static IEnumerable<Blip> ExtractBlips(OpenXmlElement element)
		{
			Blip blip = element as Blip;
			if (blip != null)
			{
				yield return blip;
			}
			foreach (OpenXmlElement childElement in element.ChildElements)
			{
				foreach (Blip childBlip in MetroPreviewImageExtractor.ExtractBlips(childElement))
				{
					yield return childBlip;
				}
			}
			yield break;
		}

		// Token: 0x06010BB8 RID: 68536 RVA: 0x0067921C File Offset: 0x0067741C
		private static IEnumerable<Blip> ExtractNonPowerViewBlips(OpenXmlElement element)
		{
			List<Blip> list = new List<Blip>();
			IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture> enumerable = MetroPreviewImageExtractor.ExtractPictures(element);
			foreach (DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture picture in enumerable)
			{
				ULS.SendTraceTag(6431010U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Found picture on sheet", new object[] { "MetroPreviewImageExtractor::" });
				if (picture.NonVisualPictureProperties != null && picture.NonVisualPictureProperties.NonVisualDrawingProperties != null)
				{
					string text = picture.NonVisualPictureProperties.NonVisualDrawingProperties.Description;
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(6431011U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Picture has description {1}", new object[] { "MetroPreviewImageExtractor::", text });
						if (text.ToLowerInvariant().Equals("power view"))
						{
							ULS.SendTraceTag(6431040U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Skipping picture with description {1}", new object[] { "MetroPreviewImageExtractor::", text });
							continue;
						}
					}
				}
				else
				{
					ULS.SendTraceTag(6431041U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Found picture with no non visual properties", new object[] { "MetroPreviewImageExtractor::" });
				}
				IEnumerable<Blip> enumerable2 = MetroPreviewImageExtractor.ExtractBlips(picture);
				list.AddRange(enumerable2.ToList<Blip>());
			}
			return list;
		}

		// Token: 0x06010BB9 RID: 68537 RVA: 0x00679600 File Offset: 0x00677800
		private static IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture> ExtractPictures(OpenXmlElement element)
		{
			DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture blip = element as DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture;
			if (blip != null)
			{
				yield return blip;
			}
			foreach (OpenXmlElement childElement in element.ChildElements)
			{
				foreach (DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture childBlip in MetroPreviewImageExtractor.ExtractPictures(childElement))
				{
					yield return childBlip;
				}
			}
			yield break;
		}

		// Token: 0x06010BBA RID: 68538 RVA: 0x00679860 File Offset: 0x00677A60
		private static IEnumerable<ImagePart> ExtractImageParts(IEnumerable<Blip> blips, Func<string, ImagePart> referenceResolver)
		{
			foreach (Blip blip in blips)
			{
				if (blip.Embed == null || blip.Embed.Value == null)
				{
					ULS.SendTraceTag(4543971U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Encountered invalid Blip: {0}", new object[] { blip });
				}
				else
				{
					ImagePart imagePart = referenceResolver(blip.Embed.Value);
					if (imagePart == null)
					{
						ULS.SendTraceTag(4544000U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Could not resolve the image part for blip: {0}", new object[] { blip });
					}
					else
					{
						yield return imagePart;
					}
				}
			}
			yield break;
		}

		// Token: 0x06010BBB RID: 68539 RVA: 0x00679884 File Offset: 0x00677A84
		private static ImagePart ResolveImagePart(OpenXmlPartContainer openXmlPartContainer, string blipRef)
		{
			ImagePart imagePart;
			try
			{
				imagePart = openXmlPartContainer.GetPartById(blipRef) as ImagePart;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4544001U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Exception when resolving an image part: {0}, exception: {1}", new object[]
				{
					blipRef,
					ex.GetType()
				});
				imagePart = null;
			}
			return imagePart;
		}

		// Token: 0x06010BBC RID: 68540 RVA: 0x006798E4 File Offset: 0x00677AE4
		private static PresentationDocument OpenPresentationDocument(Stream stream)
		{
			PresentationDocument presentationDocument;
			using (new SPMonitoredScope("PresentationDocument.Open", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				presentationDocument = PresentationDocument.Open(stream, false);
			}
			return presentationDocument;
		}

		// Token: 0x06010BBD RID: 68541 RVA: 0x0067992C File Offset: 0x00677B2C
		private static WordprocessingDocument OpenWordprocessingDocument(Stream stream)
		{
			WordprocessingDocument wordprocessingDocument;
			using (new SPMonitoredScope("WordprocessingDocument.Open", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				wordprocessingDocument = WordprocessingDocument.Open(stream, false);
			}
			return wordprocessingDocument;
		}

		// Token: 0x06010BBE RID: 68542 RVA: 0x00679974 File Offset: 0x00677B74
		private static SpreadsheetDocument OpenSpreadsheetDocument(Stream stream)
		{
			SpreadsheetDocument spreadsheetDocument;
			using (new SPMonitoredScope("SpreadsheetDocument.Open", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				spreadsheetDocument = SpreadsheetDocument.Open(stream, false);
			}
			return spreadsheetDocument;
		}

		// Token: 0x06010BBF RID: 68543 RVA: 0x006799D4 File Offset: 0x00677BD4
		private static IEnumerable<ImagePart> ExtractImagesFromPowerPoint(PresentationDocument presentationDocument, List<string> slideIds)
		{
			IEnumerable<ImagePart> enumerable4;
			using (new SPMonitoredScope("PresentationDocument.ExtractImages", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				IEnumerable<ImagePart> enumerable = Enumerable.Empty<ImagePart>();
				foreach (SlidePart slidePart in presentationDocument.PresentationPart.SlideParts)
				{
					Slide slide = slidePart.Slide;
					if (slide == null || (slide.Show != null && !slide.Show))
					{
						ULS.SendTraceTag(4580185U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Skipping invalid or hidden slide");
					}
					else
					{
						IEnumerable<Blip> enumerable2 = MetroPreviewImageExtractor.ExtractBlips(slide);
						SlidePart sp = slidePart;
						IEnumerable<ImagePart> enumerable3 = MetroPreviewImageExtractor.ExtractImageParts(enumerable2, (string embedRef) => MetroPreviewImageExtractor.ResolveImagePart(sp, embedRef));
						enumerable = enumerable.Concat<ImagePart>(enumerable3);
					}
				}
				if (presentationDocument.PresentationPart.Presentation != null)
				{
					if (presentationDocument.PresentationPart.Presentation.SlideIdList != null)
					{
						using (IEnumerator<OpenXmlElement> enumerator2 = presentationDocument.PresentationPart.Presentation.SlideIdList.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								OpenXmlElement openXmlElement = enumerator2.Current;
								SlideId slideId = openXmlElement as SlideId;
								if (slideId != null)
								{
									slideIds.Add(slideId.Id);
								}
								else
								{
									ULS.SendTraceTag(6295556U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Unexpected type of element in SlideIdList:{0}", new object[] { (openXmlElement == null) ? "<null>" : openXmlElement.GetType().Name });
								}
							}
							goto IL_01A0;
						}
					}
					ULS.SendTraceTag(6295557U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::No SlideId list in the presentation element");
				}
				else
				{
					ULS.SendTraceTag(6295558U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::No presentation element in the presentation document");
				}
				IL_01A0:
				ULS.SendTraceTag(6295559U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Number of slides extracted:{0}", new object[] { slideIds.Count });
				enumerable4 = enumerable;
			}
			return enumerable4;
		}

		// Token: 0x06010BC0 RID: 68544 RVA: 0x00679C2C File Offset: 0x00677E2C
		private static IEnumerable<ImagePart> ExtractImagesFromWord(WordprocessingDocument wordprocessingDocument)
		{
			IEnumerable<ImagePart> enumerable3;
			using (new SPMonitoredScope("WordprocessingDocument.ExtractImages", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				IEnumerable<Blip> enumerable = MetroPreviewImageExtractor.ExtractBlips(wordprocessingDocument.MainDocumentPart.Document);
				IEnumerable<ImagePart> enumerable2 = MetroPreviewImageExtractor.ExtractImageParts(enumerable, (string embedRef) => MetroPreviewImageExtractor.ResolveImagePart(wordprocessingDocument.MainDocumentPart, embedRef));
				ULS.SendTraceTag(4544005U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Image extraction from Word finished");
				enumerable3 = enumerable2;
			}
			return enumerable3;
		}

		// Token: 0x06010BC1 RID: 68545 RVA: 0x00679CE0 File Offset: 0x00677EE0
		private static IEnumerable<ImagePart> ExtractImagesFromExcel(SpreadsheetDocument spreadsheetDocument)
		{
			IEnumerable<ImagePart> enumerable4;
			using (new SPMonitoredScope("SpreadsheetDocument.ExtractImages", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				IEnumerable<ImagePart> enumerable = Enumerable.Empty<ImagePart>();
				WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
				foreach (Sheet sheet in workbookPart.Workbook.Descendants<Sheet>())
				{
					ULS.SendTraceTag(5619932U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Parsing worksheet {1} for images", new object[] { "MetroPreviewImageExtractor::", "<PII sheetPart.Name>" });
					if (!string.IsNullOrEmpty(sheet.State) && (sheet.State == SheetStateValues.Hidden || sheet.State == SheetStateValues.VeryHidden))
					{
						ULS.SendTraceTag(5619933U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Skipping sheet with state {1}", new object[] { "MetroPreviewImageExtractor::", sheet.State });
					}
					else
					{
						ULS.SendTraceTag(5619934U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Sheet has state {1}", new object[]
						{
							"MetroPreviewImageExtractor::",
							string.IsNullOrEmpty(sheet.State) ? "not set" : sheet.State
						});
						WorksheetPart worksheetPart = workbookPart.GetPartById(sheet.Id) as WorksheetPart;
						if (worksheetPart != null && worksheetPart.DrawingsPart != null && worksheetPart.DrawingsPart.WorksheetDrawing != null)
						{
							IEnumerable<Blip> enumerable2 = MetroPreviewImageExtractor.ExtractNonPowerViewBlips(worksheetPart.DrawingsPart.WorksheetDrawing);
							IEnumerable<ImagePart> enumerable3 = MetroPreviewImageExtractor.ExtractImageParts(enumerable2, (string embedRef) => MetroPreviewImageExtractor.ResolveImagePart(worksheetPart.DrawingsPart, embedRef));
							enumerable = enumerable.Concat<ImagePart>(enumerable3);
						}
					}
				}
				ULS.SendTraceTag(5619935U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Image extraction from Excel finished");
				enumerable4 = enumerable;
			}
			return enumerable4;
		}

		// Token: 0x06010BC2 RID: 68546 RVA: 0x00679F10 File Offset: 0x00678110
		private static Image GetImageFromImagePart(ImagePart imagePart)
		{
			try
			{
				Stream stream = imagePart.GetStream(FileMode.Open);
				if (stream == null)
				{
					return null;
				}
				if (stream.Length > (long)PreviewGenerationUtils.MaxEmbeddedImageStreamLength)
				{
					ULS.SendTraceTag(5248851U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::The stream length {0} exceeds the maximum length {1}", new object[]
					{
						stream.Length,
						PreviewGenerationUtils.MaxEmbeddedImageStreamLength
					});
					return null;
				}
				return Image.FromStream(stream, false, false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4544006U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Exception when reading an image from stream. Image part:{0}, exception: {1}", new object[]
				{
					"<PII imagePart.Uri>",
					ex.GetType()
				});
			}
			return null;
		}

		// Token: 0x06010BC3 RID: 68547 RVA: 0x00679FD0 File Offset: 0x006781D0
		private ImagePart SelectBestImagePart(IEnumerable<ImagePart> imageParts)
		{
			long num = 0L;
			int num2 = 0;
			ImagePart imagePart = null;
			foreach (ImagePart imagePart2 in imageParts)
			{
				num2++;
				Size imageSize = this.GetImageSize(imagePart2);
				if (imageSize.IsEmpty)
				{
					ULS.SendTraceTag(5248850U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Failed to extract an image size for image part:{0}", new object[] { "<PII imagePart.Uri>" });
				}
				else if (!PreviewGenerationUtils.DoesImageFitSizeAndAspectRatio(imageSize, true))
				{
					ULS.SendTraceTag(4544008U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Skipping an image because of width or aspect ratio or maximum resolution, width:{0}, height:{1}", new object[] { imageSize.Width, imageSize.Height });
				}
				else
				{
					ULS.SendTraceTag(4580186U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Considering an image, width:{0}, height:{1}", new object[] { imageSize.Width, imageSize.Height });
					long num3 = (long)(imageSize.Width * imageSize.Height);
					if (imagePart == null || num3 > num)
					{
						imagePart = imagePart2;
						num = num3;
					}
				}
			}
			ULS.SendTraceTag(5837249U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::Number of images considered: {0}", new object[] { num2 });
			return imagePart;
		}

		// Token: 0x06010BC4 RID: 68548 RVA: 0x0067A14C File Offset: 0x0067834C
		private Size GetImageSize(ImagePart imagePart)
		{
			Size size;
			using (Image imageFromImagePart = MetroPreviewImageExtractor.GetImageFromImagePart(imagePart))
			{
				if (imageFromImagePart == null)
				{
					size = Size.Empty;
				}
				else
				{
					size = imageFromImagePart.Size;
				}
			}
			return size;
		}

		// Token: 0x06010BC5 RID: 68549 RVA: 0x0067A190 File Offset: 0x00678390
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
			IEnumerable<ImagePart> enumerable;
			switch (algorithm)
			{
			case PreviewGenerationAlgorithm.PGA_Word:
			{
				WordprocessingDocument wordprocessingDocument = MetroPreviewImageExtractor.OpenWordprocessingDocument(stream);
				openXmlPackage = wordprocessingDocument;
				enumerable = MetroPreviewImageExtractor.ExtractImagesFromWord(wordprocessingDocument);
				break;
			}
			case PreviewGenerationAlgorithm.PGA_Powerpoint:
			{
				PresentationDocument presentationDocument = MetroPreviewImageExtractor.OpenPresentationDocument(stream);
				openXmlPackage = presentationDocument;
				enumerable = MetroPreviewImageExtractor.ExtractImagesFromPowerPoint(presentationDocument, this.slideIds);
				break;
			}
			case PreviewGenerationAlgorithm.PGA_Excel:
			{
				SpreadsheetDocument spreadsheetDocument = MetroPreviewImageExtractor.OpenSpreadsheetDocument(stream);
				openXmlPackage = spreadsheetDocument;
				enumerable = MetroPreviewImageExtractor.ExtractImagesFromExcel(spreadsheetDocument);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException("algorithm");
			}
			using (openXmlPackage)
			{
				ImagePart imagePart = this.SelectBestImagePart(enumerable);
				if (imagePart == null)
				{
					ULS.SendTraceTag(5248855U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "MetroPreviewImageExtractor::Could not find candidate image part");
				}
				else
				{
					using (Stream stream2 = imagePart.GetStream(FileMode.Open))
					{
						SPChunkedStream spchunkedStream = new SPChunkedStream((int)stream2.Length);
						stream2.CopyTo(spchunkedStream);
						spchunkedStream.Position = 0L;
						PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(spchunkedStream, PreviewImageConstraint.AspectRatioAndWidth, resolution, false, false);
						this.previewImageFormat = previewImage.PreviewImageFormat;
						this.previewImageStream = previewImage.PreviewImageStream;
						this.previewImageSize = previewImage.PreviewImageSize;
					}
				}
			}
		}

		// Token: 0x06010BC6 RID: 68550 RVA: 0x0067A2F4 File Offset: 0x006784F4
		internal static IPreviewImageExtractionResult ExtractPreviewImage(Stream stream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution)
		{
			IPreviewImageExtractionResult previewImageExtractionResult;
			using (new SPMonitoredScope("MetroPreviewImageExtractor", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				previewImageExtractionResult = new MetroPreviewImageExtractor(stream, algorithm, resolution);
			}
			return previewImageExtractionResult;
		}

		// Token: 0x170052EC RID: 21228
		// (get) Token: 0x06010BC7 RID: 68551 RVA: 0x0067A33C File Offset: 0x0067853C
		public Stream PreviewImageStream
		{
			get
			{
				return this.previewImageStream;
			}
		}

		// Token: 0x170052ED RID: 21229
		// (get) Token: 0x06010BC8 RID: 68552 RVA: 0x0067A344 File Offset: 0x00678544
		public ImageFormat PreviewImageFormat
		{
			get
			{
				return this.previewImageFormat;
			}
		}

		// Token: 0x170052EE RID: 21230
		// (get) Token: 0x06010BC9 RID: 68553 RVA: 0x0067A34C File Offset: 0x0067854C
		public Size PreviewImageSize
		{
			get
			{
				return this.previewImageSize;
			}
		}

		// Token: 0x170052EF RID: 21231
		// (get) Token: 0x06010BCA RID: 68554 RVA: 0x0067A354 File Offset: 0x00678554
		public string[] SlideIds
		{
			get
			{
				return this.slideIds.ToArray();
			}
		}

		// Token: 0x06010BCB RID: 68555 RVA: 0x0067A364 File Offset: 0x00678564
		private static Stream GetPreviewImage(Stream stream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution, out IList<string> slideIDs, out string previewMetadataPropertyValue)
		{
			Stream stream3;
			using (IPreviewImageExtractionResult previewImageExtractionResult = MetroPreviewImageExtractor.ExtractPreviewImage(stream, algorithm, resolution))
			{
				slideIDs = previewImageExtractionResult.SlideIds;
				Stream stream2 = previewImageExtractionResult.PreviewImageStream;
				if (stream2 == null || stream2.Length > 10485760L)
				{
					if (stream2 == null)
					{
						ULS.SendTraceTag(5619936U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewImageExtractor::No preview image extracted");
					}
					else
					{
						ULS.SendTraceTag(5619937U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::Skipping too big preview image, length: {0}", new object[] { stream2.Length });
					}
					previewMetadataPropertyValue = null;
					stream3 = null;
				}
				else
				{
					string mimeType = PreviewGenerationUtils.GetMimeType(previewImageExtractionResult.PreviewImageFormat);
					stream3 = SPDocumentPreviewData.CreateDocumentPreviewStream(stream2, mimeType, previewImageExtractionResult.PreviewImageSize.Height, previewImageExtractionResult.PreviewImageSize.Width, PreviewImageSource.ImageSourceExtraction, out previewMetadataPropertyValue);
				}
			}
			return stream3;
		}

		// Token: 0x06010BCC RID: 68556 RVA: 0x0067A440 File Offset: 0x00678640
		public static Stream ExtractDocumentPreviewFromStream(Stream contentStream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution, out IList<string> slideIDs, out string previewMetadataPropertyValue)
		{
			Stream stream = null;
			try
			{
				stream = MetroPreviewImageExtractor.GetPreviewImage(contentStream, algorithm, resolution, out slideIDs, out previewMetadataPropertyValue);
			}
			catch (OpenXmlPackageException ex)
			{
				ULS.SendTraceTag(5619938U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "MetroPreviewImageExtractor::There was an exception opening the document. Error:{0}", new object[] { ex.GetType() });
				slideIDs = new List<string>();
				previewMetadataPropertyValue = null;
			}
			return stream;
		}

		// Token: 0x06010BCD RID: 68557 RVA: 0x0067A4A4 File Offset: 0x006786A4
		public static Stream ExtractDocumentPreviewFromStream(Stream contentStream, PreviewGenerationAlgorithm algorithm, PreviewImageResolution resolution, out string previewMetadataPropertyValue)
		{
			IList<string> list;
			return MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(contentStream, algorithm, resolution, out list, out previewMetadataPropertyValue);
		}

		// Token: 0x06010BCE RID: 68558 RVA: 0x0067A4BC File Offset: 0x006786BC
		public void Dispose()
		{
			if (this.previewImageStream != null)
			{
				this.previewImageStream.Dispose();
			}
		}

		// Token: 0x0400ABA3 RID: 43939
		private const int MaxPreviewImageByteLength = 10485760;

		// Token: 0x0400ABA4 RID: 43940
		private const string PowerViewDescription = "power view";

		// Token: 0x0400ABA5 RID: 43941
		private const string logPrefix = "MetroPreviewImageExtractor::";

		// Token: 0x0400ABA6 RID: 43942
		private readonly Stream previewImageStream;

		// Token: 0x0400ABA7 RID: 43943
		private readonly Size previewImageSize;

		// Token: 0x0400ABA8 RID: 43944
		private readonly ImageFormat previewImageFormat;

		// Token: 0x0400ABA9 RID: 43945
		private readonly List<string> slideIds = new List<string>();
	}
}
