using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class ExcelPreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
{
	internal enum PreviewEntityType
	{
		Chart,
		PivotTable,
		Table
	}

	internal class PreviewEntity
	{
		private readonly PreviewEntityType previewEntityType;

		private readonly string previewEntityName;

		public PreviewEntityType PreviewEntityType => previewEntityType;

		public string PreviewEntityName => previewEntityName;

		public PreviewEntity(PreviewEntityType previewEntityType, string previewEntityName)
		{
			this.previewEntityType = previewEntityType;
			this.previewEntityName = previewEntityName;
		}
	}

	private const int MaxEntitiesExtracted = 3;

	private const int MinEntitiesExtracted = 1;

	private const string ULSPrefix = "ExcelPreviewAlternateStreamProvider::";

	public static readonly byte Version = 3;

	private readonly IRemotePreviewService service;

	private readonly HttpContext httpContext;

	public ExcelPreviewAlternateStreamProvider()
	{
		service = new MonitoredWrapperPreviewService(new ExcelWACService());
		httpContext = HttpContext.Current;
	}

	internal Stream GetPreviewEntityFromRemotePreviewService(ISPFileAlternateStreamSource source, string previewEntityName, PreviewEntityType previewEntityType, PreviewImageResolution resolution, out string previewMetadataPropertyValue)
	{
		string text = previewEntityType switch
		{
			PreviewEntityType.Chart => "Charts", 
			PreviewEntityType.PivotTable => "PivotTables", 
			PreviewEntityType.Table => "Tables", 
			_ => throw new ArgumentOutOfRangeException("previewEntityType"), 
		};
		string text2 = (PreviewGenerationUtils.IsSearchDocVizExcelImprovementsEnabled() ? HttpUtility.UrlEncode("$format=image&$width=1024") : HttpUtility.UrlEncode("$format=image&$width=300"));
		string[] array = new string[2]
		{
			HttpUtility.UrlEncode(string.Format(CultureInfo.InvariantCulture, "Model/{0}('{1}')", new object[2] { text, previewEntityName })),
			text2
		};
		ULS.SendTraceTag(5579788u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Calling webservice with arguments {1}, {2}", "ExcelPreviewAlternateStreamProvider::", array[0], array[1]);
		return PreviewGenerationUtils.QueryRemotePreviewService(service, httpContext, source, checkAspectRatio: true, PreviewGenerationUtils.IsSearchDocVizExcelImprovementsEnabled(), resolution, out previewMetadataPropertyValue, array);
	}

	internal static string GetChartName(WorksheetPart worksheetPart)
	{
		if (worksheetPart.DrawingsPart != null && worksheetPart.DrawingsPart.WorksheetDrawing != null)
		{
			IEnumerable<GraphicFrame> source = worksheetPart.DrawingsPart.WorksheetDrawing.Descendants<GraphicFrame>();
			return (from graphFrame in source
				let chartRefs = graphFrame.Descendants<ChartReference>().FirstOrDefault()
				where chartRefs != null
				let nonVisualGraphicFrameProperties = graphFrame.NonVisualGraphicFrameProperties
				where nonVisualGraphicFrameProperties != null
				let nonVisualDrawingProperties = nonVisualGraphicFrameProperties.NonVisualDrawingProperties
				where nonVisualDrawingProperties != null
				select nonVisualDrawingProperties.Name).FirstOrDefault();
		}
		return null;
	}

	internal static string GetPivotTableName(WorksheetPart worksheetPart)
	{
		foreach (PivotTablePart pivotTablePart in worksheetPart.PivotTableParts)
		{
			if (pivotTablePart.PivotTableDefinition == null)
			{
				ULS.SendTraceTag(4571212u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "{0}Unexpected excel schema, no pivot table name.", "ExcelPreviewAlternateStreamProvider::");
			}
			else if (!string.IsNullOrEmpty(pivotTablePart.PivotTableDefinition.Name.Value))
			{
				return pivotTablePart.PivotTableDefinition.Name.Value;
			}
		}
		return null;
	}

	internal static string GetTableName(WorksheetPart worksheetPart)
	{
		foreach (TableDefinitionPart tableDefinitionPart in worksheetPart.TableDefinitionParts)
		{
			if (tableDefinitionPart.Table == null)
			{
				ULS.SendTraceTag(4571213u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "{0}Unexpected excel schema, no table name.", "ExcelPreviewAlternateStreamProvider::");
			}
			else if (!string.IsNullOrEmpty(tableDefinitionPart.Table.Name.Value))
			{
				return tableDefinitionPart.Table.Name.Value;
			}
		}
		return null;
	}

	private static string FindEntityOfType(SpreadsheetDocument document, PreviewEntityType previewEntityType)
	{
		WorkbookPart workbookPart = document.WorkbookPart;
		foreach (Sheet item in workbookPart.Workbook.Descendants<Sheet>())
		{
			ULS.SendTraceTag(5579789u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Parsing sheet {1}.", "ExcelPreviewAlternateStreamProvider::", "<PII sheetPart.Name>");
			if (!string.IsNullOrEmpty(item.State) && ((SheetStateValues)item.State == SheetStateValues.Hidden || (SheetStateValues)item.State == SheetStateValues.VeryHidden))
			{
				ULS.SendTraceTag(5579790u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Skipping sheet with state {1}.", "ExcelPreviewAlternateStreamProvider::", item.State);
				continue;
			}
			ULS.SendTraceTag(5579791u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Sheet has state {1}.", "ExcelPreviewAlternateStreamProvider::", string.IsNullOrEmpty(item.State) ? "not set" : ((string)item.State));
			if (workbookPart.GetPartById(item.Id) is ChartsheetPart)
			{
				ULS.SendTraceTag(5579792u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}ChartsheetPart found, returning sheet name {1}.", "ExcelPreviewAlternateStreamProvider::", "<PII sheetPart.Name>");
				return item.Name;
			}
			if (workbookPart.GetPartById(item.Id) is WorksheetPart worksheetPart)
			{
				switch (previewEntityType)
				{
				case PreviewEntityType.Chart:
				{
					string tableName = GetChartName(worksheetPart);
					if (!string.IsNullOrEmpty(tableName))
					{
						return tableName;
					}
					break;
				}
				case PreviewEntityType.PivotTable:
				{
					string tableName = GetPivotTableName(worksheetPart);
					if (!string.IsNullOrEmpty(tableName))
					{
						return tableName;
					}
					break;
				}
				case PreviewEntityType.Table:
				{
					string tableName = GetTableName(worksheetPart);
					if (!string.IsNullOrEmpty(tableName))
					{
						return tableName;
					}
					break;
				}
				default:
					throw new ArgumentOutOfRangeException("previewEntityType");
				}
			}
			ULS.SendTraceTag(5579793u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}No element of type {1} found on sheet {2}.", "ExcelPreviewAlternateStreamProvider::", previewEntityType, "<PII sheetPart.Name>");
		}
		return null;
	}

	internal static PreviewEntity[] FindPreviewEntities(SpreadsheetDocument document)
	{
		int num = ((!PreviewGenerationUtils.IsSearchDocVizExcelImprovementsEnabled()) ? 1 : 3);
		int num2 = 0;
		PreviewEntityType[] array = new PreviewEntityType[3]
		{
			PreviewEntityType.Chart,
			PreviewEntityType.PivotTable,
			PreviewEntityType.Table
		};
		PreviewEntity[] array2 = new PreviewEntity[num];
		for (int i = 0; i < array.Length; i++)
		{
			if (num2 >= num)
			{
				break;
			}
			string previewEntityName;
			if ((previewEntityName = FindEntityOfType(document, array[i])) != null)
			{
				ULS.SendTraceTag(5579794u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Found preview entity of type [{1}] named [{2}].", "ExcelPreviewAlternateStreamProvider::", array[i].ToString(), "<PII foundName>");
				array2[num2++] = new PreviewEntity(array[i], previewEntityName);
			}
		}
		return array2;
	}

	public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
		{
			GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}
		else
		{
			GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}
	}

	private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (httpContext == null)
		{
			throw new InvalidOperationException("httpContext is null. Cannot get preview");
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex) != 0)
		{
			throw new NotSupportedException();
		}
		if (resolutionFromStreamIndex != PreviewImageResolution.Original)
		{
			PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
			return;
		}
		string eTag;
		string contentTag;
		using Stream stream = PreviewGenerationUtils.OpenBinaryStream(source, out eTag, out contentTag);
		using SpreadsheetDocument document = SpreadsheetDocument.Open(stream, isEditable: false);
		string previewMetadataPropertyValue;
		Stream stream2 = MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(stream, PreviewGenerationAlgorithm.PGA_Excel, PreviewImageResolution.Original, out previewMetadataPropertyValue);
		if (stream2 == null)
		{
			ULS.SendTraceTag(6324304u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Falling back to WAC as no image was extracted from the document", "ExcelPreviewAlternateStreamProvider::");
			PreviewEntity[] array = FindPreviewEntities(document);
			Exception ex = null;
			for (int i = 0; i < array.Length; i++)
			{
				PreviewEntity previewEntity = array[i];
				if (previewEntity != null)
				{
					ULS.SendTraceTag(7878538u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Preview entity: {1}.", "ExcelPreviewAlternateStreamProvider::", "<PII previewEntity.PreviewEntityName>");
					try
					{
						stream2 = GetPreviewEntityFromRemotePreviewService(source, previewEntity.PreviewEntityName, previewEntity.PreviewEntityType, PreviewImageResolution.Original, out previewMetadataPropertyValue);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(7878539u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, ex2.GetType().ToString());
						ex = ex2;
					}
					if (stream2 != null)
					{
						ULS.SendTraceTag(5619930u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Stream with length {1} returned from attempt {2}", "ExcelPreviewAlternateStreamProvider::", stream.Length, i);
						break;
					}
				}
			}
			if (ex != null && stream2 == null)
			{
				ULS.SendTraceTag(7878540u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Rethrowing last exception {1}.", "ExcelPreviewAlternateStreamProvider::", ex.GetType());
				throw ex;
			}
		}
		else
		{
			ULS.SendTraceTag(5309268u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}No chart, pivot table or table found in the document.", "ExcelPreviewAlternateStreamProvider::");
		}
		Dictionary<object, object> propChanges;
		if (stream2 == null)
		{
			ULS.SendTraceTag(5619931u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ExcelPreviewAlternateStreamProvider::Failed to retrieve a stream from document. Returning nothing.");
			stream2 = new SPChunkedStream();
			propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(0, new KeyValuePair<int, string>(0, null));
		}
		else
		{
			stream2.Position = 0L;
			propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>(0, null));
		}
		using (stream2)
		{
			alternateStreamWriter(streamIndex, stream2, propChanges, contentTag);
		}
	}

	private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (httpContext == null)
		{
			throw new InvalidOperationException("httpContext is null. Cannot get preview");
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		if (imageIndexFromStreamIndex != 0)
		{
			throw new NotSupportedException();
		}
		string eTag;
		string contentTag;
		using Stream stream = PreviewGenerationUtils.OpenBinaryStream(source, out eTag, out contentTag);
		using SpreadsheetDocument document = SpreadsheetDocument.Open(stream, isEditable: false);
		Dictionary<object, object> propChanges = null;
		string previewMetadataPropertyValue;
		Stream stream2 = MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(stream, PreviewGenerationAlgorithm.PGA_Excel, resolutionFromStreamIndex, out previewMetadataPropertyValue);
		if (stream2 == null)
		{
			ULS.SendTraceTag(9273798u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Falling back to WAC as no image was extracted from the document", "ExcelPreviewAlternateStreamProvider::");
			PreviewEntity[] array = FindPreviewEntities(document);
			Exception ex = null;
			for (int i = 0; i < array.Length; i++)
			{
				PreviewEntity previewEntity = array[i];
				if (previewEntity != null)
				{
					ULS.SendTraceTag(9273799u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Preview entity: {1}.", "ExcelPreviewAlternateStreamProvider::", "<PII previewEntity.PreviewEntityName>");
					try
					{
						stream2 = GetPreviewEntityFromRemotePreviewService(source, previewEntity.PreviewEntityName, previewEntity.PreviewEntityType, resolutionFromStreamIndex, out previewMetadataPropertyValue);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(9273800u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, ex2.GetType().ToString());
						ex = ex2;
					}
					if (stream2 != null)
					{
						ULS.SendTraceTag(9273801u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Stream with length {1} returned from attempt {2}", "ExcelPreviewAlternateStreamProvider::", stream.Length, i);
						break;
					}
				}
			}
			if (ex != null && stream2 == null)
			{
				ULS.SendTraceTag(9273802u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Rethrowing last exception {1}.", "ExcelPreviewAlternateStreamProvider::", ex);
				throw ex;
			}
		}
		if (stream2 == null)
		{
			ULS.SendTraceTag(9273803u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ExcelPreviewAlternateStreamProvider::Failed to retrieve a stream from document. Returning nothing.");
			stream2 = new SPChunkedStream();
			propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(0, new KeyValuePair<int, string>(0, null));
		}
		else
		{
			stream2.Position = 0L;
			if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
			{
				propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, previewMetadataPropertyValue));
			}
		}
		using (stream2)
		{
			alternateStreamWriter(streamIndex, stream2, propChanges, contentTag);
		}
	}
}
