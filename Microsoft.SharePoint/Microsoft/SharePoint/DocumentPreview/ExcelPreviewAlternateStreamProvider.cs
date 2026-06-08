using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019EC RID: 6636
	internal class ExcelPreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
	{
		// Token: 0x06010B9E RID: 68510 RVA: 0x00677ECC File Offset: 0x006760CC
		public ExcelPreviewAlternateStreamProvider()
		{
			this.service = new MonitoredWrapperPreviewService(new ExcelWACService());
			this.httpContext = HttpContext.Current;
		}

		// Token: 0x06010B9F RID: 68511 RVA: 0x00677EF0 File Offset: 0x006760F0
		internal Stream GetPreviewEntityFromRemotePreviewService(ISPFileAlternateStreamSource source, string previewEntityName, ExcelPreviewAlternateStreamProvider.PreviewEntityType previewEntityType, PreviewImageResolution resolution, out string previewMetadataPropertyValue)
		{
			string text;
			switch (previewEntityType)
			{
			case ExcelPreviewAlternateStreamProvider.PreviewEntityType.Chart:
				text = "Charts";
				break;
			case ExcelPreviewAlternateStreamProvider.PreviewEntityType.PivotTable:
				text = "PivotTables";
				break;
			case ExcelPreviewAlternateStreamProvider.PreviewEntityType.Table:
				text = "Tables";
				break;
			default:
				throw new ArgumentOutOfRangeException("previewEntityType");
			}
			string text2 = (PreviewGenerationUtils.IsSearchDocVizExcelImprovementsEnabled() ? HttpUtility.UrlEncode("$format=image&$width=1024") : HttpUtility.UrlEncode("$format=image&$width=300"));
			string[] array = new string[]
			{
				HttpUtility.UrlEncode(string.Format(CultureInfo.InvariantCulture, "Model/{0}('{1}')", new object[] { text, previewEntityName })),
				text2
			};
			ULS.SendTraceTag(5579788U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Calling webservice with arguments {1}, {2}", new object[]
			{
				"ExcelPreviewAlternateStreamProvider::",
				array[0],
				array[1]
			});
			return PreviewGenerationUtils.QueryRemotePreviewService(this.service, this.httpContext, source, true, PreviewGenerationUtils.IsSearchDocVizExcelImprovementsEnabled(), resolution, out previewMetadataPropertyValue, array);
		}

		// Token: 0x06010BA0 RID: 68512 RVA: 0x006783A0 File Offset: 0x006765A0
		internal static string GetChartName(WorksheetPart worksheetPart)
		{
			if (worksheetPart.DrawingsPart != null && worksheetPart.DrawingsPart.WorksheetDrawing != null)
			{
				IEnumerable<GraphicFrame> enumerable = worksheetPart.DrawingsPart.WorksheetDrawing.Descendants<GraphicFrame>();
				return (from graphFrame in enumerable
					let chartRefs = graphFrame.Descendants<ChartReference>().FirstOrDefault<ChartReference>()
					where chartRefs != null
					let nonVisualGraphicFrameProperties = graphFrame.NonVisualGraphicFrameProperties
					where nonVisualGraphicFrameProperties != null
					let nonVisualDrawingProperties = nonVisualGraphicFrameProperties.NonVisualDrawingProperties
					where nonVisualDrawingProperties != null
					select nonVisualDrawingProperties.Name).FirstOrDefault<StringValue>();
			}
			return null;
		}

		// Token: 0x06010BA1 RID: 68513 RVA: 0x006784D4 File Offset: 0x006766D4
		internal static string GetPivotTableName(WorksheetPart worksheetPart)
		{
			foreach (PivotTablePart pivotTablePart in worksheetPart.PivotTableParts)
			{
				if (pivotTablePart.PivotTableDefinition == null)
				{
					ULS.SendTraceTag(4571212U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "{0}Unexpected excel schema, no pivot table name.", new object[] { "ExcelPreviewAlternateStreamProvider::" });
				}
				else if (!string.IsNullOrEmpty(pivotTablePart.PivotTableDefinition.Name.Value))
				{
					return pivotTablePart.PivotTableDefinition.Name.Value;
				}
			}
			return null;
		}

		// Token: 0x06010BA2 RID: 68514 RVA: 0x00678578 File Offset: 0x00676778
		internal static string GetTableName(WorksheetPart worksheetPart)
		{
			foreach (TableDefinitionPart tableDefinitionPart in worksheetPart.TableDefinitionParts)
			{
				if (tableDefinitionPart.Table == null)
				{
					ULS.SendTraceTag(4571213U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "{0}Unexpected excel schema, no table name.", new object[] { "ExcelPreviewAlternateStreamProvider::" });
				}
				else if (!string.IsNullOrEmpty(tableDefinitionPart.Table.Name.Value))
				{
					return tableDefinitionPart.Table.Name.Value;
				}
			}
			return null;
		}

		// Token: 0x06010BA3 RID: 68515 RVA: 0x0067861C File Offset: 0x0067681C
		private static string FindEntityOfType(SpreadsheetDocument document, ExcelPreviewAlternateStreamProvider.PreviewEntityType previewEntityType)
		{
			WorkbookPart workbookPart = document.WorkbookPart;
			foreach (Sheet sheet in workbookPart.Workbook.Descendants<Sheet>())
			{
				ULS.SendTraceTag(5579789U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Parsing sheet {1}.", new object[] { "ExcelPreviewAlternateStreamProvider::", "<PII sheetPart.Name>" });
				if (!string.IsNullOrEmpty(sheet.State) && (sheet.State == SheetStateValues.Hidden || sheet.State == SheetStateValues.VeryHidden))
				{
					ULS.SendTraceTag(5579790U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Skipping sheet with state {1}.", new object[] { "ExcelPreviewAlternateStreamProvider::", sheet.State });
				}
				else
				{
					ULS.SendTraceTag(5579791U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Sheet has state {1}.", new object[]
					{
						"ExcelPreviewAlternateStreamProvider::",
						string.IsNullOrEmpty(sheet.State) ? "not set" : sheet.State
					});
					ChartsheetPart chartsheetPart = workbookPart.GetPartById(sheet.Id) as ChartsheetPart;
					if (chartsheetPart != null)
					{
						ULS.SendTraceTag(5579792U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}ChartsheetPart found, returning sheet name {1}.", new object[] { "ExcelPreviewAlternateStreamProvider::", "<PII sheetPart.Name>" });
						return sheet.Name;
					}
					WorksheetPart worksheetPart = workbookPart.GetPartById(sheet.Id) as WorksheetPart;
					if (worksheetPart != null)
					{
						switch (previewEntityType)
						{
						case ExcelPreviewAlternateStreamProvider.PreviewEntityType.Chart:
						{
							string text = ExcelPreviewAlternateStreamProvider.GetChartName(worksheetPart);
							if (!string.IsNullOrEmpty(text))
							{
								return text;
							}
							break;
						}
						case ExcelPreviewAlternateStreamProvider.PreviewEntityType.PivotTable:
						{
							string text = ExcelPreviewAlternateStreamProvider.GetPivotTableName(worksheetPart);
							if (!string.IsNullOrEmpty(text))
							{
								return text;
							}
							break;
						}
						case ExcelPreviewAlternateStreamProvider.PreviewEntityType.Table:
						{
							string text = ExcelPreviewAlternateStreamProvider.GetTableName(worksheetPart);
							if (!string.IsNullOrEmpty(text))
							{
								return text;
							}
							break;
						}
						default:
							throw new ArgumentOutOfRangeException("previewEntityType");
						}
					}
					ULS.SendTraceTag(5579793U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}No element of type {1} found on sheet {2}.", new object[] { "ExcelPreviewAlternateStreamProvider::", previewEntityType, "<PII sheetPart.Name>" });
				}
			}
			return null;
		}

		// Token: 0x06010BA4 RID: 68516 RVA: 0x00678894 File Offset: 0x00676A94
		internal static ExcelPreviewAlternateStreamProvider.PreviewEntity[] FindPreviewEntities(SpreadsheetDocument document)
		{
			int num = (PreviewGenerationUtils.IsSearchDocVizExcelImprovementsEnabled() ? 3 : 1);
			int num2 = 0;
			ExcelPreviewAlternateStreamProvider.PreviewEntityType[] array = new ExcelPreviewAlternateStreamProvider.PreviewEntityType[]
			{
				ExcelPreviewAlternateStreamProvider.PreviewEntityType.Chart,
				ExcelPreviewAlternateStreamProvider.PreviewEntityType.PivotTable,
				ExcelPreviewAlternateStreamProvider.PreviewEntityType.Table
			};
			ExcelPreviewAlternateStreamProvider.PreviewEntity[] array2 = new ExcelPreviewAlternateStreamProvider.PreviewEntity[num];
			int num3 = 0;
			while (num3 < array.Length && num2 < num)
			{
				string text;
				if ((text = ExcelPreviewAlternateStreamProvider.FindEntityOfType(document, array[num3])) != null)
				{
					ULS.SendTraceTag(5579794U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Found preview entity of type [{1}] named [{2}].", new object[]
					{
						"ExcelPreviewAlternateStreamProvider::",
						array[num3].ToString(),
						"<PII foundName>"
					});
					array2[num2++] = new ExcelPreviewAlternateStreamProvider.PreviewEntity(array[num3], text);
				}
				num3++;
			}
			return array2;
		}

		// Token: 0x06010BA5 RID: 68517 RVA: 0x00678947 File Offset: 0x00676B47
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				this.GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
				return;
			}
			this.GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010BA6 RID: 68518 RVA: 0x0067896C File Offset: 0x00676B6C
		private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (this.httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview");
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			if (resolutionFromStreamIndex != PreviewImageResolution.Original)
			{
				PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				return;
			}
			string text;
			string text2;
			using (Stream stream = PreviewGenerationUtils.OpenBinaryStream(source, out text, out text2))
			{
				using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(stream, false))
				{
					string text3;
					Stream stream2 = MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(stream, PreviewGenerationAlgorithm.PGA_Excel, PreviewImageResolution.Original, out text3);
					if (stream2 == null)
					{
						ULS.SendTraceTag(6324304U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Falling back to WAC as no image was extracted from the document", new object[] { "ExcelPreviewAlternateStreamProvider::" });
						ExcelPreviewAlternateStreamProvider.PreviewEntity[] array = ExcelPreviewAlternateStreamProvider.FindPreviewEntities(spreadsheetDocument);
						Exception ex = null;
						for (int i = 0; i < array.Length; i++)
						{
							ExcelPreviewAlternateStreamProvider.PreviewEntity previewEntity = array[i];
							if (previewEntity != null)
							{
								ULS.SendTraceTag(7878538U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Preview entity: {1}.", new object[] { "ExcelPreviewAlternateStreamProvider::", "<PII previewEntity.PreviewEntityName>" });
								try
								{
									stream2 = this.GetPreviewEntityFromRemotePreviewService(source, previewEntity.PreviewEntityName, previewEntity.PreviewEntityType, PreviewImageResolution.Original, out text3);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(7878539U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, ex2.GetType().ToString());
									ex = ex2;
								}
								if (stream2 != null)
								{
									ULS.SendTraceTag(5619930U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Stream with length {1} returned from attempt {2}", new object[] { "ExcelPreviewAlternateStreamProvider::", stream.Length, i });
									break;
								}
							}
						}
						if (ex != null && stream2 == null)
						{
							ULS.SendTraceTag(7878540U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Rethrowing last exception {1}.", new object[]
							{
								"ExcelPreviewAlternateStreamProvider::",
								ex.GetType()
							});
							throw ex;
						}
					}
					else
					{
						ULS.SendTraceTag(5309268U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}No chart, pivot table or table found in the document.", new object[] { "ExcelPreviewAlternateStreamProvider::" });
					}
					Dictionary<object, object> dictionary;
					if (stream2 == null)
					{
						ULS.SendTraceTag(5619931U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ExcelPreviewAlternateStreamProvider::Failed to retrieve a stream from document. Returning nothing.");
						stream2 = new SPChunkedStream();
						dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(0), new KeyValuePair<int, string>[]
						{
							new KeyValuePair<int, string>(0, null)
						});
					}
					else
					{
						stream2.Position = 0L;
						dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
						{
							new KeyValuePair<int, string>(0, null)
						});
					}
					using (stream2)
					{
						alternateStreamWriter(streamIndex, stream2, dictionary, text2);
					}
				}
			}
		}

		// Token: 0x06010BA7 RID: 68519 RVA: 0x00678C84 File Offset: 0x00676E84
		private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (this.httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview");
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			string text;
			string text2;
			using (Stream stream = PreviewGenerationUtils.OpenBinaryStream(source, out text, out text2))
			{
				using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(stream, false))
				{
					Dictionary<object, object> dictionary = null;
					string text3;
					Stream stream2 = MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(stream, PreviewGenerationAlgorithm.PGA_Excel, resolutionFromStreamIndex, out text3);
					if (stream2 == null)
					{
						ULS.SendTraceTag(9273798U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Falling back to WAC as no image was extracted from the document", new object[] { "ExcelPreviewAlternateStreamProvider::" });
						ExcelPreviewAlternateStreamProvider.PreviewEntity[] array = ExcelPreviewAlternateStreamProvider.FindPreviewEntities(spreadsheetDocument);
						Exception ex = null;
						for (int i = 0; i < array.Length; i++)
						{
							ExcelPreviewAlternateStreamProvider.PreviewEntity previewEntity = array[i];
							if (previewEntity != null)
							{
								ULS.SendTraceTag(9273799U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Preview entity: {1}.", new object[] { "ExcelPreviewAlternateStreamProvider::", "<PII previewEntity.PreviewEntityName>" });
								try
								{
									stream2 = this.GetPreviewEntityFromRemotePreviewService(source, previewEntity.PreviewEntityName, previewEntity.PreviewEntityType, resolutionFromStreamIndex, out text3);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(9273800U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, ex2.GetType().ToString());
									ex = ex2;
								}
								if (stream2 != null)
								{
									ULS.SendTraceTag(9273801U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Stream with length {1} returned from attempt {2}", new object[] { "ExcelPreviewAlternateStreamProvider::", stream.Length, i });
									break;
								}
							}
						}
						if (ex != null && stream2 == null)
						{
							ULS.SendTraceTag(9273802U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Rethrowing last exception {1}.", new object[] { "ExcelPreviewAlternateStreamProvider::", ex });
							throw ex;
						}
					}
					if (stream2 == null)
					{
						ULS.SendTraceTag(9273803U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ExcelPreviewAlternateStreamProvider::Failed to retrieve a stream from document. Returning nothing.");
						stream2 = new SPChunkedStream();
						dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(0), new KeyValuePair<int, string>[]
						{
							new KeyValuePair<int, string>(0, null)
						});
					}
					else
					{
						stream2.Position = 0L;
						if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
						{
							dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
							{
								new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, text3)
							});
						}
					}
					using (stream2)
					{
						alternateStreamWriter(streamIndex, stream2, dictionary, text2);
					}
				}
			}
		}

		// Token: 0x0400AB90 RID: 43920
		private const int MaxEntitiesExtracted = 3;

		// Token: 0x0400AB91 RID: 43921
		private const int MinEntitiesExtracted = 1;

		// Token: 0x0400AB92 RID: 43922
		private const string ULSPrefix = "ExcelPreviewAlternateStreamProvider::";

		// Token: 0x0400AB93 RID: 43923
		public static readonly byte Version = 3;

		// Token: 0x0400AB94 RID: 43924
		private readonly IRemotePreviewService service;

		// Token: 0x0400AB95 RID: 43925
		private readonly HttpContext httpContext;

		// Token: 0x020019ED RID: 6637
		internal enum PreviewEntityType
		{
			// Token: 0x0400AB9E RID: 43934
			Chart,
			// Token: 0x0400AB9F RID: 43935
			PivotTable,
			// Token: 0x0400ABA0 RID: 43936
			Table
		}

		// Token: 0x020019EE RID: 6638
		internal class PreviewEntity
		{
			// Token: 0x06010BB0 RID: 68528 RVA: 0x00678F6C File Offset: 0x0067716C
			public PreviewEntity(ExcelPreviewAlternateStreamProvider.PreviewEntityType previewEntityType, string previewEntityName)
			{
				this.previewEntityType = previewEntityType;
				this.previewEntityName = previewEntityName;
			}

			// Token: 0x170052E6 RID: 21222
			// (get) Token: 0x06010BB1 RID: 68529 RVA: 0x00678F82 File Offset: 0x00677182
			public ExcelPreviewAlternateStreamProvider.PreviewEntityType PreviewEntityType
			{
				get
				{
					return this.previewEntityType;
				}
			}

			// Token: 0x170052E7 RID: 21223
			// (get) Token: 0x06010BB2 RID: 68530 RVA: 0x00678F8A File Offset: 0x0067718A
			public string PreviewEntityName
			{
				get
				{
					return this.previewEntityName;
				}
			}

			// Token: 0x0400ABA1 RID: 43937
			private readonly ExcelPreviewAlternateStreamProvider.PreviewEntityType previewEntityType;

			// Token: 0x0400ABA2 RID: 43938
			private readonly string previewEntityName;
		}
	}
}
