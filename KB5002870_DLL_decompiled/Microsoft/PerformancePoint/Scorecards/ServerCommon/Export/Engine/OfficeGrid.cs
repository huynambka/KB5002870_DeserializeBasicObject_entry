using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class OfficeGrid : IDisposable
{
	private const int maxNumberOfRowsForExportToPowerPoint = 50;

	private const int maxNumberOfColumnsForExportToPowerPoint = 50;

	private const int minPowerPointRowHeight = 190500;

	private const float minPixelsPowerPointColumnWidth = 24f;

	private const float minColumnWidth = 2f;

	private const float minRowHeight = 15f;

	private const float defaultPixelPowerPointTableX = 20f;

	private const float defaultPixelPowerPointTableY = 20f;

	internal const string drawing1FileId = "rId2";

	private const string powerPointHyperlinkReplacementMask = "<!--hlinkClick:{0}-->";

	private const int sparsePopulationThreshold = 2048;

	private const float defaultPixelPowerPointTableVerticalOffset = 1f;

	private const float defaultPixelPowerPointHorizontalPadding = 1.173f;

	private const int numberOfExcelRowsPerXmlFragmentChunk = 500;

	private Graphics oncePerSpreadsheetDeviceContext;

	private List<GridItemReference> sheetGridItems;

	private Rectangle sheetExtents;

	private Dictionary<int, Dictionary<int, float>> sheetCellWidths;

	private Dictionary<int, Dictionary<int, float>> sheetCellWidthsIgnored;

	private Dictionary<int, float> sheetColumnWidths;

	private Dictionary<int, float> sheetRowHeights;

	private readonly Dictionary<string, Font> _cellFontCache = new Dictionary<string, Font>();

	private Font _defaultCellFont = new Font("Arial", 10f);

	private Dictionary<int, int> slideRowHeights;

	private List<string> sheetDataTempFileNames;

	private List<Rectangle> sheetMergedRanges;

	private SpreadsheetMLSharedResourceContainer<SharedString> sheetSharedStrings;

	private int sheetColumnMin;

	private int sheetColumnMax;

	private int sheetRowMin;

	private int sheetRowMax;

	private bool shouldUseSparseColumnPopulation;

	private bool shouldUseSparseRowPopulation;

	private SpreadsheetMLSharedResourceContainer<SharedCellXfs> sheetCellXfs;

	private List<GridItemReference> sheetAllImages;

	private Dictionary<int, Dictionary<int, string>> sheetTabularCellData;

	private ExportFormat officeDocumentExportFormat;

	private List<PackageInstruction> sheetMediaInstructions;

	private StringBuilder slide1PicXmlFragment;

	private string titleOfParts;

	private string sheetName;

	private NameValueCollection sheetHyperlinkInfo;

	public List<GridItemReference> SheetGridItems => sheetGridItems;

	public Rectangle SheetExtents => sheetExtents;

	public Dictionary<int, float> SheetColumnWidths => sheetColumnWidths;

	public Dictionary<int, float> SheetRowHeights => sheetRowHeights;

	public List<Rectangle> SheetMergedRanges => sheetMergedRanges;

	public int SheetColumnMin => sheetColumnMin;

	public int SheetColumnMax => sheetColumnMax;

	public int SheetRowMin => sheetRowMin;

	public int SheetRowMax => sheetRowMax;

	public bool ShouldUseSparseColumnPopulation => shouldUseSparseColumnPopulation;

	public bool ShouldUseSparseRowPopulation => shouldUseSparseRowPopulation;

	public List<GridItemReference> SheetAllImages => sheetAllImages;

	public Dictionary<int, Dictionary<int, string>> SheetTabularCellData => sheetTabularCellData;

	public List<PackageInstruction> SheetMediaInstructions => sheetMediaInstructions;

	public XmlTempFilePackageInstruction Sheet1Xml => CreateSheet1Xml(this);

	public XmlDocPackageInstruction Slide1Xml => CreateSlide1Xml(this);

	public XmlDocPackageInstruction AppXml
	{
		get
		{
			XmlDocument document = CreateAppXml(titleOfParts);
			XmlDocPackageInstruction xmlDocPackageInstruction = new XmlDocPackageInstruction(document);
			xmlDocPackageInstruction.TargetUri = new Uri("/docProps/app.xml", UriKind.Relative);
			return xmlDocPackageInstruction;
		}
	}

	public XmlDocPackageInstruction StylesXml => CreateStylesXml(SheetCellXfs);

	public XmlDocPackageInstruction SharedStringsXml => CreateSharedStringsXml(SheetSharedStrings);

	public XmlDocPackageInstruction WorkbookXml
	{
		get
		{
			XmlDocument document = CreateWorkbookXml(sheetName);
			XmlDocPackageInstruction xmlDocPackageInstruction = new XmlDocPackageInstruction(document);
			xmlDocPackageInstruction.TargetUri = new Uri("/xl/workbook.xml", UriKind.Relative);
			return xmlDocPackageInstruction;
		}
	}

	internal SpreadsheetMLSharedResourceContainer<SharedCellXfs> SheetCellXfs => sheetCellXfs;

	internal SpreadsheetMLSharedResourceContainer<SharedString> SheetSharedStrings => sheetSharedStrings;

	internal NameValueCollection SheetHyperlinkInfo => sheetHyperlinkInfo;

	internal int FirstHyperlinkRelationshipId
	{
		get
		{
			if (sheetMediaInstructions == null)
			{
				return 2;
			}
			return sheetMediaInstructions.Count + 2;
		}
	}

	public OfficeGrid(PrimitiveGrid grid, ExportFormat exportFormat)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		if (grid == null)
		{
			throw new ArgumentException();
		}
		sheetGridItems = new List<GridItemReference>(NativeExport.ExtractGridItems(grid));
		sheetExtents = NativeExport.DetermineExtents(sheetGridItems);
		officeDocumentExportFormat = exportFormat;
		if (ExportFormat.PowerPoint == officeDocumentExportFormat && (sheetExtents.Height > 50 || sheetExtents.Width > 50))
		{
			string text = ServerCommonResources.GetString("ErrorGridTooLargeForExportToPowerPoint");
			throw new BpmException(text, (Exception)new GridTooLargeForExportToPowerPointException(text), (ErrorCode)20402);
		}
		titleOfParts = grid.TitleOfParts;
		sheetName = grid.SheetName;
		sheetCellWidths = new Dictionary<int, Dictionary<int, float>>();
		sheetCellWidthsIgnored = new Dictionary<int, Dictionary<int, float>>();
		sheetColumnWidths = new Dictionary<int, float>();
		sheetRowHeights = new Dictionary<int, float>();
		slideRowHeights = new Dictionary<int, int>();
		sheetDataTempFileNames = new List<string>();
		sheetMergedRanges = new List<Rectangle>();
		sheetSharedStrings = new SpreadsheetMLSharedResourceContainer<SharedString>();
		sheetColumnMin = sheetExtents.Left;
		sheetColumnMax = sheetExtents.Right;
		sheetRowMin = sheetExtents.Top;
		sheetRowMax = sheetExtents.Bottom;
		shouldUseSparseColumnPopulation = sheetColumnMax - sheetColumnMin > 2048;
		shouldUseSparseRowPopulation = sheetRowMax - sheetRowMin > 2048;
		sheetCellXfs = new SpreadsheetMLSharedResourceContainer<SharedCellXfs>();
		sheetAllImages = new List<GridItemReference>();
		sheetTabularCellData = new Dictionary<int, Dictionary<int, string>>();
		sheetHyperlinkInfo = new NameValueCollection();
		string text2 = sheetColumnMin.ToString(CultureInfo.InvariantCulture) + ":" + sheetColumnMax.ToString(CultureInfo.InvariantCulture);
		Dictionary<int, Dictionary<int, List<GridItemReference>>> dictionary = new Dictionary<int, Dictionary<int, List<GridItemReference>>>();
		foreach (GridItemReference sheetGridItem in sheetGridItems)
		{
			if (sheetGridItem != null)
			{
				int top = sheetGridItem.Range.Top;
				int left = sheetGridItem.Range.Left;
				if (!dictionary.ContainsKey(top))
				{
					dictionary.Add(top, new Dictionary<int, List<GridItemReference>>());
				}
				if (!dictionary[top].ContainsKey(left))
				{
					dictionary[top].Add(left, new List<GridItemReference>());
				}
				dictionary[top][left].Add(sheetGridItem);
			}
		}
		List<CellPreprocessInstruction> list = new List<CellPreprocessInstruction>();
		if (!shouldUseSparseRowPopulation && !shouldUseSparseColumnPopulation)
		{
			foreach (GridItemReference sheetGridItem2 in sheetGridItems)
			{
				CellRange cellRange = null;
				if (sheetGridItem2 != null && sheetGridItem2.UnderlyingElement != null)
				{
					if (sheetGridItem2.UnderlyingElement is GridDisplayElementRendering)
					{
						cellRange = ((GridDisplayElementRendering)sheetGridItem2.UnderlyingElement).Range;
					}
					else if (sheetGridItem2.UnderlyingElement is RowHeader)
					{
						RowHeader rowHeader = (RowHeader)sheetGridItem2.UnderlyingElement;
						cellRange = rowHeader.Range;
					}
					else if (sheetGridItem2.UnderlyingElement is CellRange)
					{
						cellRange = (CellRange)sheetGridItem2.UnderlyingElement;
					}
				}
				if (cellRange == null)
				{
					continue;
				}
				if (cellRange.Format != null && cellRange.Format.BackColor != null)
				{
					for (int i = sheetGridItem2.Range.Top; i <= sheetGridItem2.Range.Bottom; i++)
					{
						for (int j = sheetGridItem2.Range.Left; j <= sheetGridItem2.Range.Right; j++)
						{
							list.Add(new FillInstruction
							{
								RowIndex = i,
								ColumnIndex = j,
								BackgroundColor = null,
								ForegroundColor = cellRange.Format.BackColor.A.ToString("X2", CultureInfo.InvariantCulture) + cellRange.Format.BackColor.R.ToString("X2", CultureInfo.InvariantCulture) + cellRange.Format.BackColor.G.ToString("X2", CultureInfo.InvariantCulture) + cellRange.Format.BackColor.B.ToString("X2", CultureInfo.InvariantCulture),
								PatternType = "solid"
							});
						}
					}
				}
				if (cellRange.Format != null && cellRange.Format.FontInfo != null)
				{
					for (int k = sheetGridItem2.Range.Top; k <= sheetGridItem2.Range.Bottom; k++)
					{
						for (int l = sheetGridItem2.Range.Left; l <= sheetGridItem2.Range.Right; l++)
						{
							FontInstruction fontInstruction = new FontInstruction
							{
								RowIndex = k,
								ColumnIndex = l,
								FontInfo = cellRange.Format.FontInfo,
								FontColor = null
							};
							if (cellRange.Format.ForeColor != null)
							{
								fontInstruction.FontColor = cellRange.Format.ForeColor.A.ToString("X2", CultureInfo.InvariantCulture) + cellRange.Format.ForeColor.R.ToString("X2", CultureInfo.InvariantCulture) + cellRange.Format.ForeColor.G.ToString("X2", CultureInfo.InvariantCulture) + cellRange.Format.ForeColor.B.ToString("X2", CultureInfo.InvariantCulture);
							}
							list.Add(fontInstruction);
						}
					}
				}
				if (!string.IsNullOrEmpty(cellRange.BorderLineStyle))
				{
					for (int m = sheetGridItem2.Range.Top; m <= sheetGridItem2.Range.Bottom; m++)
					{
						list.Add(CreateBorderJuncture(m, sheetGridItem2.Range.Left, 3, cellRange.BorderLineStyle, cellRange.BorderColor));
						list.Add(CreateBorderJuncture(m, sheetGridItem2.Range.Right, 1, cellRange.BorderLineStyle, cellRange.BorderColor));
					}
					for (int n = sheetGridItem2.Range.Left; n <= sheetGridItem2.Range.Right; n++)
					{
						if (ExportFormat.PowerPoint == officeDocumentExportFormat)
						{
							if (sheetGridItem2.Range.Top > sheetExtents.Top)
							{
								list.Add(CreateBorderJuncture(sheetGridItem2.Range.Top - 1, n, 2, cellRange.BorderLineStyle, cellRange.BorderColor));
							}
							list.Add(CreateBorderJuncture(sheetGridItem2.Range.Top, n, 2, cellRange.BorderLineStyle, cellRange.BorderColor));
							if (sheetGridItem2.Range.Bottom < sheetExtents.Bottom)
							{
								list.Add(CreateBorderJuncture(sheetGridItem2.Range.Bottom + 1, n, 0, cellRange.BorderLineStyle, cellRange.BorderColor));
							}
						}
						list.Add(CreateBorderJuncture(sheetGridItem2.Range.Top, n, 0, cellRange.BorderLineStyle, cellRange.BorderColor));
						list.Add(CreateBorderJuncture(sheetGridItem2.Range.Bottom, n, 2, cellRange.BorderLineStyle, cellRange.BorderColor));
					}
				}
				if (cellRange.Format == null)
				{
					continue;
				}
				for (int num = sheetGridItem2.Range.Top; num <= sheetGridItem2.Range.Bottom; num++)
				{
					for (int num2 = sheetGridItem2.Range.Left; num2 <= sheetGridItem2.Range.Right; num2++)
					{
						list.Add(new AlignmentInstruction
						{
							RowIndex = num,
							ColumnIndex = num2,
							Horizontal = cellRange.Format.HorizontalAlignment,
							Vertical = cellRange.Format.VerticalAlignment
						});
					}
				}
			}
		}
		Dictionary<int, Dictionary<int, List<CellPreprocessInstruction>>> dictionary2 = new Dictionary<int, Dictionary<int, List<CellPreprocessInstruction>>>();
		foreach (CellPreprocessInstruction item in list)
		{
			if (!dictionary2.ContainsKey(item.RowIndex))
			{
				dictionary2.Add(item.RowIndex, new Dictionary<int, List<CellPreprocessInstruction>>());
			}
			if (!dictionary2[item.RowIndex].ContainsKey(item.ColumnIndex))
			{
				dictionary2[item.RowIndex].Add(item.ColumnIndex, new List<CellPreprocessInstruction>());
			}
			dictionary2[item.RowIndex][item.ColumnIndex].Add(item);
		}
		using (new RevertToSelfHelper(revert: true))
		{
			sheetDataTempFileNames = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<sheetData>");
			for (int num3 = sheetRowMin; num3 <= sheetRowMax; num3++)
			{
				Dictionary<int, List<GridItemReference>> dictionary3 = null;
				if (dictionary.ContainsKey(num3))
				{
					dictionary3 = dictionary[num3];
				}
				Dictionary<int, List<CellPreprocessInstruction>> dictionary4 = null;
				if (dictionary2.ContainsKey(num3))
				{
					dictionary4 = dictionary2[num3];
				}
				if (dictionary3 == null && dictionary4 == null)
				{
					continue;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				if (dictionary3 != null)
				{
					if (shouldUseSparseColumnPopulation)
					{
						foreach (int key in dictionary[num3].Keys)
						{
							string cellXml = null;
							string tabularCellXml = null;
							CreateCell(dictionary3, dictionary4, num3, key, ref cellXml, ref tabularCellXml);
							stringBuilder2.AppendLine(cellXml);
							AddTabularCellData(num3, key, tabularCellXml);
						}
					}
					else
					{
						for (int num4 = sheetColumnMin; num4 <= sheetColumnMax; num4++)
						{
							string cellXml2 = null;
							string tabularCellXml2 = null;
							CreateCell(dictionary3, dictionary4, num3, num4, ref cellXml2, ref tabularCellXml2);
							stringBuilder2.AppendLine(cellXml2);
							AddTabularCellData(num3, num4, tabularCellXml2);
						}
					}
				}
				else if (dictionary4 != null)
				{
					if (shouldUseSparseColumnPopulation)
					{
						foreach (int key2 in dictionary[num3].Keys)
						{
							string excelAlphaCoordinates = NativeExport.GetExcelAlphaCoordinates(num3, key2);
							string text3 = CreateCellStyleReference(num3, key2, null, dictionary4);
							stringBuilder2.AppendLine("<c r=\"" + excelAlphaCoordinates + "\" " + text3 + "/>");
							if (ExportFormat.PowerPoint == officeDocumentExportFormat)
							{
								string data = CreateTabularCellXml(null, num3, key2, dictionary4, isAMergedRangeAnchor: false);
								AddTabularCellData(num3, key2, data);
							}
						}
					}
					else
					{
						for (int num5 = sheetColumnMin; num5 <= sheetColumnMax; num5++)
						{
							string excelAlphaCoordinates2 = NativeExport.GetExcelAlphaCoordinates(num3, num5);
							string text4 = CreateCellStyleReference(num3, num5, null, dictionary4);
							stringBuilder2.AppendLine("<c r=\"" + excelAlphaCoordinates2 + "\" " + text4 + "/>");
							if (ExportFormat.PowerPoint == officeDocumentExportFormat)
							{
								string data2 = CreateTabularCellXml(null, num3, num5, dictionary4, isAMergedRangeAnchor: false);
								AddTabularCellData(num3, num5, data2);
							}
						}
					}
				}
				string text5 = null;
				if (sheetRowHeights != null && sheetRowHeights.ContainsKey(num3))
				{
					float num6 = sheetRowHeights[num3];
					if (num6 > 15f)
					{
						text5 = " ht=\"" + ConvertToSpreadsheetMlFriendlyDecimal(num6) + "\" customHeight=\"1\"";
					}
				}
				stringBuilder.AppendLine("<row r=\"" + num3.ToString(CultureInfo.InvariantCulture) + "\" spans=\"" + text2 + "\"" + text5 + ">");
				stringBuilder.Append(stringBuilder2);
				stringBuilder.AppendLine("</row>");
				if (officeDocumentExportFormat == ExportFormat.Excel && num3 > (sheetDataTempFileNames.Count + 1) * 500)
				{
					string translatedTempFolderPath = ExportHelper.GetTranslatedTempFolderPath(Guid.NewGuid().ToString("n"));
					StreamWriter streamWriter = new StreamWriter(translatedTempFolderPath);
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					sheetDataTempFileNames.Add(translatedTempFolderPath);
					stringBuilder = new StringBuilder();
				}
			}
			stringBuilder.AppendLine("</sheetData>");
			if (officeDocumentExportFormat == ExportFormat.Excel)
			{
				string translatedTempFolderPath2 = ExportHelper.GetTranslatedTempFolderPath(Guid.NewGuid().ToString("n"));
				StreamWriter streamWriter2 = new StreamWriter(translatedTempFolderPath2);
				streamWriter2.Write(stringBuilder.ToString());
				streamWriter2.Flush();
				streamWriter2.Close();
				sheetDataTempFileNames.Add(translatedTempFolderPath2);
			}
		}
		Dictionary<int, Dictionary<int, int>> dictionary5 = new Dictionary<int, Dictionary<int, int>>();
		foreach (Rectangle sheetMergedRange in sheetMergedRanges)
		{
			int top2 = sheetMergedRange.Top;
			int left2 = sheetMergedRange.Left;
			int num7 = sheetMergedRange.Width + 1;
			if (num7 <= 1)
			{
				continue;
			}
			if (!dictionary5.ContainsKey(top2))
			{
				dictionary5.Add(top2, new Dictionary<int, int>());
			}
			if (dictionary5[top2].ContainsKey(left2))
			{
				int num8 = dictionary5[top2][left2];
				if (num8 < num7)
				{
					dictionary5[top2].Remove(left2);
					dictionary5[top2].Add(left2, num7);
				}
			}
			else
			{
				dictionary5[top2].Add(left2, num7);
			}
		}
		Dictionary<int, float> dictionary6 = new Dictionary<int, float>();
		foreach (int key3 in sheetCellWidths.Keys)
		{
			foreach (int key4 in sheetCellWidths[key3].Keys)
			{
				float num9 = sheetCellWidths[key3][key4];
				if (!dictionary5.ContainsKey(key3) || !dictionary5[key3].ContainsKey(key4) || dictionary5[key3][key4] <= 1)
				{
					if (!dictionary6.ContainsKey(key4))
					{
						dictionary6.Add(key4, num9);
					}
					else if (dictionary6[key4] < num9)
					{
						dictionary6.Remove(key4);
						dictionary6.Add(key4, num9);
					}
				}
			}
		}
		sheetColumnWidths = new Dictionary<int, float>();
		int num10 = -1;
		for (int num11 = sheetExtents.Right; num11 >= sheetExtents.Left; num11--)
		{
			float num12 = CalculateColumnWidth(sheetCellWidths, dictionary5, dictionary6, sheetExtents, num11);
			if (num12 > 0f)
			{
				sheetColumnWidths.Add(num11, num12);
				if (-1 == num10 || num10 < num11)
				{
					num10 = num11;
				}
			}
		}
		if (sheetAllImages != null)
		{
			foreach (GridItemReference sheetAllImage in sheetAllImages)
			{
				if (sheetAllImage == null || sheetAllImage.UnderlyingElement == null || !(sheetAllImage.UnderlyingElement is ImageRendering { IsEmpty: false } imageRendering))
				{
					continue;
				}
				int top3 = sheetAllImage.Range.Top;
				if (sheetRowHeights.ContainsKey(top3))
				{
					float num13 = NativeExport.EstimatePixelsFromExcelRowHeight(sheetRowHeights[top3]);
					if (imageRendering.ImageHeight < num13)
					{
						imageRendering.VerticalPixelOffset = (num13 - imageRendering.ImageHeight) / 2f;
					}
				}
			}
		}
		for (int num14 = SheetExtents.Top; num14 <= SheetExtents.Bottom; num14++)
		{
			int num15 = 190500;
			if (SheetRowHeights != null && SheetRowHeights.ContainsKey(num14))
			{
				float excelRowHeight = SheetRowHeights[num14];
				float num16 = NativeExport.EstimatePixelsFromExcelRowHeight(excelRowHeight);
				num15 = Convert.ToInt32(num16 * 9525f);
			}
			if (num15 < 190500)
			{
				num15 = 190500;
			}
			slideRowHeights.Add(num14, num15);
		}
		sheetMediaInstructions = null;
		slide1PicXmlFragment = null;
		CreateMediaInstructions(exportFormat, sheetAllImages, sheetExtents, sheetRowHeights, slideRowHeights, sheetColumnWidths, ref sheetMediaInstructions, ref slide1PicXmlFragment);
		sheetHyperlinkInfo = ExtractHyperlinkInfo(sheetGridItems);
	}

	private void AddTabularCellData(int row, int column, string data)
	{
		if (officeDocumentExportFormat == ExportFormat.PowerPoint)
		{
			if (sheetTabularCellData == null)
			{
				sheetTabularCellData = new Dictionary<int, Dictionary<int, string>>();
			}
			if (!sheetTabularCellData.ContainsKey(row))
			{
				sheetTabularCellData.Add(row, new Dictionary<int, string>());
			}
			if (sheetTabularCellData[row].ContainsKey(column))
			{
				sheetTabularCellData[row].Remove(column);
			}
			sheetTabularCellData[row].Add(column, data);
		}
	}

	private static float CalculateColumnWidth(Dictionary<int, Dictionary<int, float>> sheetCellWidths, Dictionary<int, Dictionary<int, int>> indexOfHorizontalSpans, Dictionary<int, float> columnWidthsAccommodatingLeaves, Rectangle sheetExtents, int columnIndex)
	{
		if (sheetCellWidths == null || indexOfHorizontalSpans == null || columnWidthsAccommodatingLeaves == null)
		{
			return 0f;
		}
		float num = 0f;
		for (int num2 = sheetExtents.Bottom; num2 >= sheetExtents.Top; num2--)
		{
			int num3 = 1;
			if (indexOfHorizontalSpans.ContainsKey(num2) && indexOfHorizontalSpans[num2].ContainsKey(columnIndex))
			{
				num3 = indexOfHorizontalSpans[num2][columnIndex];
			}
			if (num3 > 1 && sheetCellWidths.ContainsKey(num2) && sheetCellWidths[num2].ContainsKey(columnIndex))
			{
				float num4 = 0f;
				float num5 = 0f;
				for (int i = columnIndex; i < columnIndex + num3; i++)
				{
					float num6 = 0f;
					if (columnWidthsAccommodatingLeaves.ContainsKey(i))
					{
						num6 = columnWidthsAccommodatingLeaves[i];
					}
					if (i == columnIndex)
					{
						num4 = num6;
					}
					num5 += num6;
				}
				if (num5 < sheetCellWidths[num2][columnIndex])
				{
					float num7 = num4 + sheetCellWidths[num2][columnIndex] - num5;
					if (num7 > 0f && (0f == num || num < num7))
					{
						num = num7;
						if (columnWidthsAccommodatingLeaves.ContainsKey(columnIndex))
						{
							columnWidthsAccommodatingLeaves.Remove(columnIndex);
						}
						columnWidthsAccommodatingLeaves.Add(columnIndex, num);
					}
				}
			}
		}
		if (num > 0f)
		{
			return num;
		}
		if (columnWidthsAccommodatingLeaves.ContainsKey(columnIndex))
		{
			return columnWidthsAccommodatingLeaves[columnIndex];
		}
		return 0f;
	}

	private static string ConvertToSpreadsheetMlFriendlyDecimal(float value)
	{
		return value.ToString(new CultureInfo(1033));
	}

	private static string ConvertToSpreadsheetMlFriendlyDecimal(decimal value)
	{
		return value.ToString(new CultureInfo(1033));
	}

	private static XmlDocument CreateAppXml(string titleOfParts)
	{
		XmlElement xmlElement = new XmlDocument().CreateElement("lpstr");
		xmlElement.InnerText = titleOfParts;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-16\" standalone=\"yes\"?>");
		stringBuilder.Append("<Properties xmlns=\"http://schemas.openxmlformats.org/officeDocument/2006/extended-properties\" ");
		stringBuilder.AppendLine("xmlns:vt=\"http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes\">");
		stringBuilder.AppendLine("<Application>Microsoft Excel</Application>");
		stringBuilder.AppendLine("<DocSecurity>0</DocSecurity>");
		stringBuilder.AppendLine("<ScaleCrop>false</ScaleCrop>");
		stringBuilder.AppendLine("<HeadingPairs>");
		stringBuilder.AppendLine("<vt:vector size=\"2\" baseType=\"variant\"><vt:variant><vt:lpstr>Worksheets</vt:lpstr></vt:variant><vt:variant><vt:i4>1</vt:i4></vt:variant></vt:vector>");
		stringBuilder.AppendLine("</HeadingPairs>");
		stringBuilder.Append("<TitlesOfParts><vt:vector size=\"1\" baseType=\"lpstr\">");
		stringBuilder.Append("<vt:lpstr>");
		stringBuilder.Append(xmlElement.InnerXml);
		stringBuilder.AppendLine("</vt:lpstr>");
		stringBuilder.AppendLine("</vt:vector></TitlesOfParts>");
		stringBuilder.AppendLine("<Company>Microsoft</Company>");
		stringBuilder.AppendLine("<LinksUpToDate>false</LinksUpToDate>");
		stringBuilder.AppendLine("<SharedDoc>false</SharedDoc>");
		stringBuilder.AppendLine("<HyperlinksChanged>false</HyperlinksChanged>");
		stringBuilder.AppendLine("<AppVersion>12.0000</AppVersion>");
		stringBuilder.AppendLine("</Properties>");
		XmlDocument xmlDocument = new XmlDocument();
		using XmlReader reader = XmlReader.Create(new StringReader(stringBuilder.ToString().Normalize()));
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	private static BorderJuncture CreateBorderJuncture(int row, int column, int juncture, string borderStyle, string borderColor)
	{
		BorderJuncture borderJuncture = new BorderJuncture();
		borderJuncture.BorderLineStyle = borderStyle;
		borderJuncture.BorderColor = borderColor;
		borderJuncture.Juncture = juncture;
		borderJuncture.RowIndex = row;
		borderJuncture.ColumnIndex = column;
		return borderJuncture;
	}

	private void CreateCell(Dictionary<int, List<GridItemReference>> rowItems, Dictionary<int, List<CellPreprocessInstruction>> rowPreprocessInstructions, int rowIndex, int columnIndex, ref string cellXml, ref string tabularCellXml)
	{
		bool flag = true;
		string excelAlphaCoordinates = NativeExport.GetExcelAlphaCoordinates(rowIndex, columnIndex);
		List<GridItemReference> list = null;
		if (rowItems.ContainsKey(columnIndex))
		{
			list = rowItems[columnIndex];
		}
		object obj = null;
		string text = null;
		string text2 = null;
		GridFontInfo val = null;
		float num = 0f;
		float num2 = 0f;
		bool isAMergedRangeAnchor = false;
		string hyperlinkUrl = null;
		GridCellNumericFormat gridCellNumericFormat = null;
		if (list != null)
		{
			foreach (GridItemReference item in list)
			{
				if (item == null)
				{
					continue;
				}
				if (!GridCellNumericFormat.IsNullOrEmpty(item.NumericFormat))
				{
					gridCellNumericFormat = item.NumericFormat;
					if (item.UnderlyingElement is NumericRendering)
					{
						gridCellNumericFormat.IsGridDisplayElementVarianceOrScore = ((NumericRendering)item.UnderlyingElement).IsGridDisplayElementVarianceOrScore;
					}
				}
				if (item.UnderlyingElement == null)
				{
					continue;
				}
				CellRange cellRange = null;
				if (item.UnderlyingElement is ImageRendering)
				{
					sheetAllImages.Add(item);
					ImageRendering imageRendering = (ImageRendering)item.UnderlyingElement;
					float num3 = NativeExport.EstimateExcelRowHeight(imageRendering.ImageHeight);
					float num4 = NativeExport.EstimateExcelColumnWidth(imageRendering.ImageWidth);
					if (num < num3)
					{
						num = num3;
					}
					if (num2 < num4)
					{
						num2 = num4;
					}
				}
				else if (item.UnderlyingElement is NumericRendering)
				{
					NumericRendering numericRendering = (NumericRendering)item.UnderlyingElement;
					cellRange = numericRendering.Range;
					obj = numericRendering.NumericValue;
					text = numericRendering.DisplayValue;
					text2 = numericRendering.DisplayValue;
				}
				else
				{
					if (item.UnderlyingElement is TextRendering)
					{
						TextRendering textRendering = (TextRendering)item.UnderlyingElement;
						cellRange = textRendering.Range;
					}
					else if (item.UnderlyingElement is RowHeader)
					{
						RowHeader rowHeader = (RowHeader)item.UnderlyingElement;
						cellRange = rowHeader.Range;
					}
					else if (item.UnderlyingElement is CellRange)
					{
						cellRange = (CellRange)item.UnderlyingElement;
					}
					if (cellRange != null && !string.IsNullOrEmpty(cellRange.Text))
					{
						obj = cellRange.Text;
						text = cellRange.Text;
					}
					if (cellRange != null && !string.IsNullOrEmpty(cellRange.Hyperlink))
					{
						hyperlinkUrl = cellRange.Hyperlink;
					}
				}
				if (cellRange != null && cellRange.IsSpillOver)
				{
					flag = false;
				}
				if (cellRange != null && cellRange.Format != null && cellRange.Format.FontInfo != null)
				{
					val = cellRange.Format.FontInfo;
				}
				if (cellRange != null && cellRange.IsMerged && (item.Range.Height > 0 || item.Range.Width > 0))
				{
					sheetMergedRanges.Add(item.Range);
					isAMergedRangeAnchor = true;
				}
			}
		}
		string excelNumericFormat = null;
		bool isPercentage = false;
		if (!string.IsNullOrEmpty(text2) && obj != null && obj is decimal)
		{
			NativeExport.ApproximateExcelNumericFormat(text2, gridCellNumericFormat, ref excelNumericFormat, ref isPercentage);
		}
		string text3 = CreateCellStyleReference(rowIndex, columnIndex, excelNumericFormat, rowPreprocessInstructions);
		cellXml = null;
		if (obj != null)
		{
			if (obj is decimal)
			{
				cellXml = "<c r=\"" + excelAlphaCoordinates + "\" " + text3 + "><v>" + ConvertToSpreadsheetMlFriendlyDecimal((decimal)obj) + "</v></c>";
			}
			else if (obj is string)
			{
				SharedString child = new SharedString((string)obj);
				int num5 = sheetSharedStrings.RegisterResource(child);
				cellXml = "<c r=\"" + excelAlphaCoordinates + "\" " + text3 + " t=\"s\"><v>" + num5.ToString(CultureInfo.InvariantCulture) + "</v></c>";
			}
		}
		if (string.IsNullOrEmpty(cellXml))
		{
			cellXml = "<c r=\"" + excelAlphaCoordinates + "\" " + text3 + "/>";
		}
		float num6 = 15f;
		float num7 = 2f;
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				SizeF empty = SizeF.Empty;
				if (val == null)
				{
					empty = MeasureString(text, _defaultCellFont);
				}
				else
				{
					try
					{
						empty = MeasureString(text, GetCellFont(val));
					}
					catch
					{
						empty = MeasureString(text, _defaultCellFont);
					}
				}
				num6 = NativeExport.EstimateExcelRowHeight(empty.Height);
				num7 = NativeExport.EstimateExcelColumnWidth(empty.Width);
			}
			catch (Win32Exception)
			{
				oncePerSpreadsheetDeviceContext = null;
				num6 = 15f;
				num7 = NativeExport.EstimateExcelColumnWidth(Convert.ToSingle(text.Length) * 7f);
			}
			catch
			{
				num6 = 15f;
				num7 = 2f;
			}
		}
		if (num6 < num)
		{
			num6 = num;
		}
		if (num7 < num2)
		{
			num7 = num2;
		}
		if (num6 < 15f)
		{
			num6 = 15f;
		}
		if (num7 < 2f)
		{
			num7 = 2f;
		}
		if (!sheetRowHeights.ContainsKey(rowIndex))
		{
			sheetRowHeights.Add(rowIndex, num6);
		}
		else
		{
			float num8 = sheetRowHeights[rowIndex];
			if (num8 < num6)
			{
				sheetRowHeights.Remove(rowIndex);
				if (!sheetRowHeights.ContainsKey(rowIndex))
				{
					sheetRowHeights.Add(rowIndex, num6);
				}
			}
		}
		if (flag)
		{
			if (!sheetCellWidths.ContainsKey(rowIndex))
			{
				sheetCellWidths.Add(rowIndex, new Dictionary<int, float>());
			}
			if (sheetCellWidths[rowIndex].ContainsKey(columnIndex))
			{
				float num9 = sheetCellWidths[rowIndex][columnIndex];
				if (num9 < num7)
				{
					sheetCellWidths[rowIndex].Remove(columnIndex);
					sheetCellWidths[rowIndex].Add(columnIndex, num7);
				}
			}
			else
			{
				sheetCellWidths[rowIndex].Add(columnIndex, num7);
			}
		}
		else
		{
			if (!sheetCellWidthsIgnored.ContainsKey(rowIndex))
			{
				sheetCellWidthsIgnored.Add(rowIndex, new Dictionary<int, float>());
			}
			if (sheetCellWidthsIgnored[rowIndex].ContainsKey(columnIndex))
			{
				float num10 = sheetCellWidthsIgnored[rowIndex][columnIndex];
				if (num10 < num7)
				{
					sheetCellWidthsIgnored[rowIndex].Remove(columnIndex);
					sheetCellWidthsIgnored[rowIndex].Add(columnIndex, num7);
				}
			}
			else
			{
				sheetCellWidthsIgnored[rowIndex].Add(columnIndex, num7);
			}
		}
		tabularCellXml = null;
		if (ExportFormat.PowerPoint == officeDocumentExportFormat)
		{
			tabularCellXml = CreateTabularCellXml(text, rowIndex, columnIndex, rowPreprocessInstructions, isAMergedRangeAnchor, hyperlinkUrl);
		}
	}

	private Font GetCellFont(GridFontInfo gridFontInfo)
	{
		string key = ((object)gridFontInfo).ToString();
		if (!_cellFontCache.ContainsKey(key))
		{
			_cellFontCache.Add(key, gridFontInfo.CreateFont());
		}
		return _cellFontCache[key];
	}

	private string CreateCellStyleReference(int rowIndex, int columnIndex, string numericFormat, Dictionary<int, List<CellPreprocessInstruction>> rowPreprocessInstructions)
	{
		List<CellPreprocessInstruction> list = new List<CellPreprocessInstruction>();
		if (rowPreprocessInstructions != null && rowPreprocessInstructions.ContainsKey(columnIndex) && rowPreprocessInstructions[columnIndex] != null)
		{
			list.AddRange(rowPreprocessInstructions[columnIndex]);
		}
		if (!string.IsNullOrEmpty(numericFormat))
		{
			NumericFormatInstruction numericFormatInstruction = new NumericFormatInstruction();
			numericFormatInstruction.RowIndex = rowIndex;
			numericFormatInstruction.ColumnIndex = columnIndex;
			numericFormatInstruction.NumericFormat = numericFormat;
			list.Add(numericFormatInstruction);
		}
		int num = 0;
		if (list.Count > 0)
		{
			SharedCellXfs sharedCellXfs = new SharedCellXfs(list);
			if (!sharedCellXfs.IsEmpty)
			{
				num = sheetCellXfs.RegisterResource(sharedCellXfs);
				num++;
			}
		}
		string result = string.Empty;
		if (num != 0)
		{
			result = " s=\"" + num.ToString(CultureInfo.InvariantCulture) + "\" ";
		}
		return result;
	}

	private static void CreateMediaInstructions(ExportFormat exportFormat, List<GridItemReference> sheetAllImages, Rectangle extents, Dictionary<int, float> sheetRowHeights, Dictionary<int, int> slideRowHeights, Dictionary<int, float> sheetColumnWidths, ref List<PackageInstruction> mediaInstructions, ref StringBuilder slide1PicXmlFragment)
	{
		mediaInstructions = new List<PackageInstruction>();
		slide1PicXmlFragment = new StringBuilder();
		if (sheetAllImages == null || sheetAllImages.Count < 1)
		{
			return;
		}
		int num = 1;
		string text = null;
		switch (exportFormat)
		{
		case ExportFormat.Excel:
			num = 1;
			text = "xl";
			break;
		case ExportFormat.PowerPoint:
			num = 2;
			text = "ppt";
			break;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
		stringBuilder.Append("<xdr:wsDr xmlns:xdr=\"http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing\" ");
		stringBuilder.AppendLine("xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\">");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, byte[]> dictionary2 = new Dictionary<string, byte[]>();
		Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
		Dictionary<int, ImageRendering> dictionary4 = new Dictionary<int, ImageRendering>();
		int num2 = 0;
		foreach (GridItemReference sheetAllImage in sheetAllImages)
		{
			if (sheetAllImage.UnderlyingElement is ImageRendering { IsEmpty: false } imageRendering)
			{
				num2++;
				int num3 = sheetAllImage.Range.Left;
				if (num3 > 0)
				{
					num3--;
				}
				int num4 = sheetAllImage.Range.Top;
				if (num4 > 0)
				{
					num4--;
				}
				int num5 = num3;
				int num6 = num4;
				int num7 = 0;
				int num8 = Convert.ToInt32(imageRendering.VerticalPixelOffset * 9525f);
				int num9 = Convert.ToInt32(imageRendering.ImageWidth * 9525f);
				int num10 = Convert.ToInt32(imageRendering.ImageHeight * 9525f) + num8;
				string text2 = null;
				if (imageRendering.ImageBytes != null)
				{
					text2 = Guid.NewGuid().ToString("n");
					dictionary2.Add(text2, imageRendering.ImageBytes);
				}
				else
				{
					text2 = imageRendering.ImageFileName.ToUpperInvariant();
				}
				string text3 = null;
				if (!dictionary.ContainsKey(text2))
				{
					string value = "rId" + (dictionary.Count + num).ToString(CultureInfo.InvariantCulture);
					dictionary.Add(text2, value);
				}
				text3 = dictionary[text2];
				if (!dictionary3.ContainsKey(num2) && !dictionary4.ContainsKey(num2))
				{
					dictionary3.Add(num2, text2);
					dictionary4.Add(num2, imageRendering);
				}
				stringBuilder.AppendLine("<xdr:twoCellAnchor editAs=\"oneCell\">");
				stringBuilder.AppendLine("<xdr:from>");
				stringBuilder.AppendLine("<xdr:col>" + num3.ToString(CultureInfo.InvariantCulture) + "</xdr:col>");
				stringBuilder.AppendLine("<xdr:colOff>" + num7.ToString(CultureInfo.InvariantCulture) + "</xdr:colOff>");
				stringBuilder.AppendLine("<xdr:row>" + num4.ToString(CultureInfo.InvariantCulture) + "</xdr:row>");
				stringBuilder.AppendLine("<xdr:rowOff>" + num8.ToString(CultureInfo.InvariantCulture) + "</xdr:rowOff>");
				stringBuilder.AppendLine("</xdr:from>");
				stringBuilder.AppendLine("<xdr:to>");
				stringBuilder.AppendLine("<xdr:col>" + num5.ToString(CultureInfo.InvariantCulture) + "</xdr:col>");
				stringBuilder.AppendLine("<xdr:colOff>" + num9.ToString(CultureInfo.InvariantCulture) + "</xdr:colOff>");
				stringBuilder.AppendLine("<xdr:row>" + num6.ToString(CultureInfo.InvariantCulture) + "</xdr:row>");
				stringBuilder.AppendLine("<xdr:rowOff>" + num10.ToString(CultureInfo.InvariantCulture) + "</xdr:rowOff>");
				stringBuilder.AppendLine("</xdr:to>");
				stringBuilder.AppendLine("<xdr:pic>");
				stringBuilder.AppendLine("<xdr:nvPicPr>");
				stringBuilder.AppendLine("<xdr:cNvPr id=\"" + num2.ToString(CultureInfo.InvariantCulture) + "\" name=\"" + Guid.NewGuid().ToString("n") + "\"/>");
				stringBuilder.AppendLine("<xdr:cNvPicPr><a:picLocks/></xdr:cNvPicPr>");
				stringBuilder.AppendLine("</xdr:nvPicPr>");
				stringBuilder.AppendLine("<xdr:blipFill>");
				stringBuilder.AppendLine("<a:blip xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" r:embed=\"" + text3 + "\"/>");
				stringBuilder.AppendLine("<a:stretch><a:fillRect/></a:stretch>");
				stringBuilder.AppendLine("</xdr:blipFill>");
				stringBuilder.AppendLine("<xdr:spPr>");
				stringBuilder.AppendLine("<a:xfrm>");
				stringBuilder.AppendLine("<a:off x=\"0\" y=\"0\"/>");
				stringBuilder.AppendLine("<a:ext cx=\"0\" cy=\"0\"/>");
				stringBuilder.AppendLine("</a:xfrm>");
				stringBuilder.AppendLine("<a:prstGeom prst=\"rect\"><a:avLst/></a:prstGeom>");
				stringBuilder.AppendLine("</xdr:spPr>");
				stringBuilder.AppendLine("</xdr:pic>");
				stringBuilder.AppendLine("<xdr:clientData/>");
				stringBuilder.AppendLine("</xdr:twoCellAnchor>");
			}
		}
		stringBuilder.AppendLine("</xdr:wsDr>");
		slide1PicXmlFragment = new StringBuilder();
		if (ExportFormat.PowerPoint == exportFormat && sheetRowHeights != null && sheetColumnWidths != null)
		{
			Dictionary<int, float> dictionary5 = new Dictionary<int, float>();
			for (int i = extents.Left; i <= extents.Right; i++)
			{
				float num11 = 0f;
				if (i > extents.Left)
				{
					num11 += dictionary5[i - 1];
					float num12 = 24f;
					if (sheetColumnWidths.ContainsKey(i - 1))
					{
						num12 = NativeExport.EstimatePixelsFromExcelColumnWidth(sheetColumnWidths[i - 1]);
						num12 *= 1.173f;
						if (num12 < 24f)
						{
							num12 = 24f;
						}
					}
					num11 += num12;
				}
				dictionary5.Add(i, num11);
			}
			Dictionary<int, int> dictionary6 = new Dictionary<int, int>();
			for (int j = extents.Top; j <= extents.Bottom; j++)
			{
				int num13 = 0;
				if (j == extents.Top)
				{
					num13 = Convert.ToInt32(200025f);
				}
				else if (j > extents.Top)
				{
					num13 += dictionary6[j - 1];
					int num14 = 190500;
					if (slideRowHeights != null && slideRowHeights.ContainsKey(j - 1))
					{
						num14 = slideRowHeights[j - 1];
						if (num14 < 190500)
						{
							num14 = 190500;
						}
					}
					num13 += num14;
				}
				dictionary6.Add(j, num13);
			}
			foreach (int key in dictionary3.Keys)
			{
				string text4 = dictionary3[key];
				ImageRendering imageRendering2 = dictionary4[key];
				string text5 = dictionary[text4];
				int num15 = Convert.ToInt32(imageRendering2.ImageHeight * 9525f);
				int num16 = Convert.ToInt32(imageRendering2.ImageWidth * 9525f);
				int num17 = 0;
				try
				{
					num17 = Convert.ToInt32((20f + dictionary5[imageRendering2.Column]) * 9525f);
				}
				catch
				{
				}
				int num18 = 0;
				try
				{
					num18 = dictionary6[imageRendering2.Row] + Convert.ToInt32(imageRendering2.VerticalPixelOffset * 9525f);
				}
				catch
				{
				}
				slide1PicXmlFragment.AppendLine("      <p:pic>");
				slide1PicXmlFragment.AppendLine("        <p:nvPicPr>");
				slide1PicXmlFragment.AppendLine("          <p:cNvPr id=\"" + (key + 1).ToString(CultureInfo.InvariantCulture) + "\" name=\"Picture " + (key + 1).ToString(CultureInfo.InvariantCulture) + "\" descr=\"" + text4 + "\" />");
				slide1PicXmlFragment.AppendLine("          <p:cNvPicPr>");
				slide1PicXmlFragment.AppendLine("            <a:picLocks noChangeAspect=\"1\" />");
				slide1PicXmlFragment.AppendLine("          </p:cNvPicPr>");
				slide1PicXmlFragment.AppendLine("          <p:nvPr />");
				slide1PicXmlFragment.AppendLine("        </p:nvPicPr>");
				slide1PicXmlFragment.AppendLine("        <p:blipFill>");
				slide1PicXmlFragment.AppendLine("          <a:blip r:embed=\"" + text5 + "\" />");
				slide1PicXmlFragment.AppendLine("          <a:stretch>");
				slide1PicXmlFragment.AppendLine("            <a:fillRect />");
				slide1PicXmlFragment.AppendLine("          </a:stretch>");
				slide1PicXmlFragment.AppendLine("        </p:blipFill>");
				slide1PicXmlFragment.AppendLine("        <p:spPr>");
				slide1PicXmlFragment.AppendLine("          <a:xfrm>");
				slide1PicXmlFragment.AppendLine("            <a:off x=\"" + num17.ToString(CultureInfo.InvariantCulture) + "\" y=\"" + num18.ToString(CultureInfo.InvariantCulture) + "\" />");
				slide1PicXmlFragment.AppendLine("            <a:ext cx=\"" + num16 + "\" cy=\"" + num15 + "\" />");
				slide1PicXmlFragment.AppendLine("          </a:xfrm>");
				slide1PicXmlFragment.AppendLine("          <a:prstGeom prst=\"rect\">");
				slide1PicXmlFragment.AppendLine("            <a:avLst />");
				slide1PicXmlFragment.AppendLine("          </a:prstGeom>");
				slide1PicXmlFragment.AppendLine("        </p:spPr>");
				slide1PicXmlFragment.AppendLine("      </p:pic>");
			}
		}
		if (exportFormat == ExportFormat.Excel)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(new StringReader(stringBuilder.ToString())))
			{
				xmlDocument.Load(reader);
			}
			XmlDocPackageInstruction xmlDocPackageInstruction = new XmlDocPackageInstruction(xmlDocument, "application/vnd.openxmlformats-officedocument.drawing+xml", createNew: true);
			xmlDocPackageInstruction.TargetUri = new Uri("/xl/drawings/drawing1.xml", UriKind.Relative);
			mediaInstructions.Add(xmlDocPackageInstruction);
		}
		int num19 = 1;
		foreach (string key2 in dictionary.Keys)
		{
			string sharedImageId = dictionary[key2];
			byte[] array = null;
			if (dictionary2.ContainsKey(key2))
			{
				array = dictionary2[key2];
			}
			else
			{
				using (new RevertToSelfHelper(revert: true))
				{
					FileInfo fileInfo = new FileInfo(key2);
					int num20 = Convert.ToInt32(fileInfo.Length);
					array = new byte[num20];
					FileStream fileStream = new FileStream(key2, FileMode.Open, FileAccess.Read);
					fileStream.Read(array, 0, num20);
					fileStream.Close();
				}
			}
			string text6 = null;
			string text7 = "/" + text + "/media/image" + num19.ToString(CultureInfo.InvariantCulture);
			num19++;
			text6 = "image/gif";
			text7 += ".gif";
			MediaPackageInstruction mediaPackageInstruction = new MediaPackageInstruction(array, text6);
			mediaPackageInstruction.TargetUri = new Uri(text7, UriKind.Relative);
			mediaPackageInstruction.SharedImageId = sharedImageId;
			mediaInstructions.Add(mediaPackageInstruction);
		}
	}

	private static XmlDocPackageInstruction CreateSharedStringsXml(SpreadsheetMLSharedResourceContainer<SharedString> sharedStrings)
	{
		if (sharedStrings == null)
		{
			return null;
		}
		int num = 0;
		for (int i = 0; i < sharedStrings.Count; i++)
		{
			num += sharedStrings.GetRegistrationCount(sharedStrings[i]);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-16\" standalone=\"yes\"?>");
		stringBuilder.Append("<sst xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" ");
		stringBuilder.Append("count=\"" + num.ToString(CultureInfo.InvariantCulture) + "\" ");
		stringBuilder.AppendLine("uniqueCount=\"" + sharedStrings.Count.ToString(CultureInfo.InvariantCulture) + "\">");
		for (int j = 0; j < sharedStrings.Count; j++)
		{
			XmlElement xmlElement = new XmlDocument().CreateElement("t");
			xmlElement.InnerText = sharedStrings[j].StringValue;
			_ = sharedStrings[j];
			stringBuilder.AppendLine("<si>");
			stringBuilder.Append("<t xml:space=\"preserve\">");
			stringBuilder.Append(xmlElement.InnerXml);
			stringBuilder.AppendLine("</t>");
			stringBuilder.AppendLine("</si>");
		}
		stringBuilder.AppendLine("</sst>");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(stringBuilder.ToString().Normalize())))
		{
			xmlDocument.Load(reader);
		}
		XmlDocPackageInstruction xmlDocPackageInstruction = new XmlDocPackageInstruction(xmlDocument);
		xmlDocPackageInstruction.TargetUri = new Uri("/xl/sharedStrings.xml", UriKind.Relative);
		return xmlDocPackageInstruction;
	}

	private static XmlTempFilePackageInstruction CreateSheet1Xml(OfficeGrid officeGrid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
		stringBuilder.AppendLine("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
		stringBuilder.Append("<dimension ref=\"");
		stringBuilder.Append(NativeExport.GetExcelAlphaCoordinates(officeGrid.SheetExtents));
		stringBuilder.AppendLine("\"/>");
		stringBuilder.AppendLine("<sheetViews>");
		stringBuilder.AppendLine("<sheetView tabSelected=\"1\" workbookViewId=\"0\">");
		stringBuilder.AppendLine("</sheetView>");
		stringBuilder.AppendLine("</sheetViews>");
		stringBuilder.AppendLine("<sheetFormatPr defaultRowHeight=\"15\"/>");
		stringBuilder.AppendLine("<cols>");
		if (officeGrid.ShouldUseSparseColumnPopulation)
		{
			foreach (int key in officeGrid.SheetColumnWidths.Keys)
			{
				float num = officeGrid.SheetColumnWidths[key];
				if (num < 2f)
				{
					num = 2f;
				}
				string text = ConvertToSpreadsheetMlFriendlyDecimal(num);
				stringBuilder.AppendLine("<col min=\"" + key.ToString(CultureInfo.InvariantCulture) + "\" max=\"" + key.ToString(CultureInfo.InvariantCulture) + "\" width=\"" + text + "\" bestFit=\"1\" customWidth=\"1\"/>");
			}
		}
		else
		{
			for (int i = officeGrid.SheetColumnMin; i <= officeGrid.SheetColumnMax; i++)
			{
				float num2 = 2f;
				if (officeGrid.SheetColumnWidths.ContainsKey(i))
				{
					num2 = officeGrid.SheetColumnWidths[i];
				}
				if (num2 < 2f)
				{
					num2 = 2f;
				}
				string text2 = ConvertToSpreadsheetMlFriendlyDecimal(num2);
				stringBuilder.AppendLine("<col min=\"" + i.ToString(CultureInfo.InvariantCulture) + "\" max=\"" + i.ToString(CultureInfo.InvariantCulture) + "\" width=\"" + text2 + "\" bestFit=\"1\" customWidth=\"1\"/>");
			}
		}
		stringBuilder.AppendLine("</cols>");
		string text3 = null;
		using (new RevertToSelfHelper(revert: true))
		{
			text3 = ExportHelper.GetTranslatedTempFolderPath(Guid.NewGuid().ToString("n"));
			StreamWriter streamWriter = new StreamWriter(text3);
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Flush();
			streamWriter.Close();
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		if (officeGrid.SheetMergedRanges.Count > 0)
		{
			stringBuilder2.AppendLine("<mergeCells count=\"" + officeGrid.SheetMergedRanges.Count.ToString(CultureInfo.InvariantCulture) + "\">");
			foreach (Rectangle sheetMergedRange in officeGrid.SheetMergedRanges)
			{
				stringBuilder2.AppendLine("<mergeCell ref=\"" + NativeExport.GetExcelAlphaCoordinates(sheetMergedRange) + "\"/>");
			}
			stringBuilder2.AppendLine("</mergeCells>");
		}
		stringBuilder2.AppendLine("<pageMargins left=\"0.7\" right=\"0.7\" top=\"0.75\" bottom=\"0.75\" header=\"0.3\" footer=\"0.3\"/>");
		if (officeGrid.SheetAllImages != null && officeGrid.SheetAllImages.Count > 0)
		{
			stringBuilder2.AppendLine("<drawing r:id=\"rId2\"/>");
		}
		stringBuilder2.AppendLine("</worksheet>");
		string text4 = null;
		using (new RevertToSelfHelper(revert: true))
		{
			text4 = ExportHelper.GetTranslatedTempFolderPath(Guid.NewGuid().ToString("n"));
			StreamWriter streamWriter2 = new StreamWriter(text4);
			streamWriter2.Write(stringBuilder2.ToString());
			streamWriter2.Flush();
			streamWriter2.Close();
		}
		List<string> list = new List<string>();
		list.Add(text3);
		if (officeGrid.sheetDataTempFileNames != null)
		{
			list.AddRange(officeGrid.sheetDataTempFileNames);
		}
		list.Add(text4);
		XmlTempFilePackageInstruction xmlTempFilePackageInstruction = new XmlTempFilePackageInstruction(list.ToArray());
		xmlTempFilePackageInstruction.TargetUri = new Uri("/xl/worksheets/sheet1.xml", UriKind.Relative);
		return xmlTempFilePackageInstruction;
	}

	private static XmlDocPackageInstruction CreateSlide1Xml(OfficeGrid officeGrid)
	{
		Dictionary<int, Dictionary<int, string>> dictionary = officeGrid.SheetTabularCellData;
		Rectangle[] array = new Rectangle[0];
		if (officeGrid.SheetMergedRanges != null)
		{
			array = officeGrid.SheetMergedRanges.ToArray();
			for (int i = 0; i < array.GetLength(0); i++)
			{
				int height = array[i].Height + 1;
				int width = array[i].Width + 1;
				ref Rectangle reference = ref array[i];
				reference = new Rectangle(array[i].X, array[i].Y, width, height);
			}
			for (int j = 0; j < array.GetLength(0) - 1; j++)
			{
				for (int k = j + 1; k < array.GetLength(0); k++)
				{
					if (array[k].Height * array[k].Width > array[j].Height * array[j].Width)
					{
						Rectangle rectangle = array[j];
						ref Rectangle reference2 = ref array[j];
						reference2 = array[k];
						array[k] = rectangle;
					}
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-16\" standalone=\"yes\"?>");
		stringBuilder.Append("<p:sld xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" ");
		stringBuilder.Append("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" ");
		stringBuilder.AppendLine("xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\">");
		stringBuilder.AppendLine("  <p:cSld>");
		stringBuilder.AppendLine("    <p:spTree>");
		stringBuilder.AppendLine("      <p:nvGrpSpPr>");
		stringBuilder.AppendLine("        <p:cNvPr id=\"1\" name=\"\" />");
		stringBuilder.AppendLine("        <p:cNvGrpSpPr />");
		stringBuilder.AppendLine("        <p:nvPr />");
		stringBuilder.AppendLine("      </p:nvGrpSpPr>");
		stringBuilder.AppendLine("      <p:grpSpPr>");
		stringBuilder.AppendLine("        <a:xfrm>");
		stringBuilder.AppendLine("          <a:off x=\"0\" y=\"0\" />");
		stringBuilder.AppendLine("          <a:ext cx=\"0\" cy=\"0\" />");
		stringBuilder.AppendLine("          <a:chOff x=\"0\" y=\"0\" />");
		stringBuilder.AppendLine("          <a:chExt cx=\"0\" cy=\"0\" />");
		stringBuilder.AppendLine("        </a:xfrm>");
		stringBuilder.AppendLine("      </p:grpSpPr>");
		stringBuilder.AppendLine("      <p:graphicFrame>");
		stringBuilder.AppendLine("        <p:nvGraphicFramePr>");
		stringBuilder.AppendLine("          <p:cNvPr id=\"4\" name=\"Table 3\" />");
		stringBuilder.AppendLine("          <p:cNvGraphicFramePr>");
		stringBuilder.AppendLine("            <a:graphicFrameLocks noGrp=\"1\" />");
		stringBuilder.AppendLine("          </p:cNvGraphicFramePr>");
		stringBuilder.AppendLine("          <p:nvPr />");
		stringBuilder.AppendLine("        </p:nvGraphicFramePr>");
		stringBuilder.AppendLine("        <p:xfrm>");
		int num = Convert.ToInt32(190500f);
		int num2 = Convert.ToInt32(190500f);
		stringBuilder.AppendLine("          <a:off x=\"" + num.ToString(CultureInfo.InvariantCulture) + "\" y=\"" + num2.ToString(CultureInfo.InvariantCulture) + "\" />");
		stringBuilder.AppendLine("          <a:ext cx=\"4876801\" cy=\"1455420\" />");
		stringBuilder.AppendLine("        </p:xfrm>");
		stringBuilder.AppendLine("        <a:graphic>");
		stringBuilder.AppendLine("          <a:graphicData uri=\"http://schemas.openxmlformats.org/drawingml/2006/table\">");
		stringBuilder.AppendLine("            <a:tbl>");
		stringBuilder.AppendLine("              <a:tblPr>");
		stringBuilder.AppendLine("                <a:tableStyleId>{5C22544A-7EE6-4342-B048-85BDC9FD1C3A}</a:tableStyleId>");
		stringBuilder.AppendLine("              </a:tblPr>");
		stringBuilder.AppendLine("              <a:tblGrid>");
		for (int l = officeGrid.SheetExtents.Left; l <= officeGrid.SheetExtents.Right; l++)
		{
			int num3 = 228600;
			if (officeGrid.SheetColumnWidths.ContainsKey(l))
			{
				float num4 = officeGrid.SheetColumnWidths[l];
				float num5 = num4 * 7f;
				num3 = Convert.ToInt32(num5 * 9525f);
			}
			if (num3 < 228600)
			{
				num3 = 228600;
			}
			stringBuilder.AppendLine("<a:gridCol w=\"" + num3.ToString(CultureInfo.InvariantCulture) + "\" />");
		}
		stringBuilder.AppendLine("              </a:tblGrid>");
		for (int m = officeGrid.SheetExtents.Top; m <= officeGrid.SheetExtents.Bottom; m++)
		{
			int num6 = 190500;
			if (officeGrid.slideRowHeights != null && officeGrid.slideRowHeights.ContainsKey(m))
			{
				num6 = officeGrid.slideRowHeights[m];
				if (num6 < 190500)
				{
					num6 = 190500;
				}
			}
			stringBuilder.AppendLine("              <a:tr h=\"" + num6.ToString(CultureInfo.InvariantCulture) + "\">");
			for (int n = officeGrid.SheetExtents.Left; n <= officeGrid.SheetExtents.Right; n++)
			{
				stringBuilder.AppendLine("                <a:tc" + GetMergedRangeXml(m, n, array) + ">");
				if (dictionary.ContainsKey(m) && dictionary[m].ContainsKey(n))
				{
					stringBuilder.Append(dictionary[m][n]);
				}
				else
				{
					stringBuilder.AppendLine("  <a:txBody>");
					stringBuilder.AppendLine("    <a:bodyPr />");
					stringBuilder.AppendLine("    <a:lstStyle />");
					stringBuilder.AppendLine("    <a:p />");
					stringBuilder.AppendLine("  </a:txBody>");
					stringBuilder.AppendLine("  <a:tcPr anchor=\"ctr\">");
					stringBuilder.AppendLine("    <a:lnL w=\"12700\" cap=\"flat\" cmpd=\"sng\" algn=\"ctr\">");
					stringBuilder.AppendLine("      <a:noFill />");
					stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
					stringBuilder.AppendLine("      <a:round />");
					stringBuilder.AppendLine("      <a:headEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("      <a:tailEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("    </a:lnL>");
					stringBuilder.AppendLine("    <a:lnR w=\"12700\" cap=\"flat\" cmpd=\"sng\" algn=\"ctr\">");
					stringBuilder.AppendLine("      <a:noFill />");
					stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
					stringBuilder.AppendLine("      <a:round />");
					stringBuilder.AppendLine("      <a:headEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("      <a:tailEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("    </a:lnR>");
					stringBuilder.AppendLine("    <a:lnT w=\"12700\" cap=\"flat\" cmpd=\"sng\" algn=\"ctr\">");
					stringBuilder.AppendLine("      <a:noFill />");
					stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
					stringBuilder.AppendLine("      <a:round />");
					stringBuilder.AppendLine("      <a:headEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("      <a:tailEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("    </a:lnT>");
					stringBuilder.AppendLine("    <a:lnB w=\"12700\" cap=\"flat\" cmpd=\"sng\" algn=\"ctr\">");
					stringBuilder.AppendLine("      <a:noFill />");
					stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
					stringBuilder.AppendLine("      <a:round />");
					stringBuilder.AppendLine("      <a:headEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("      <a:tailEnd type=\"none\" w=\"med\" len=\"med\" />");
					stringBuilder.AppendLine("    </a:lnB>");
					stringBuilder.AppendLine("    <a:lnTlToBr w=\"12700\" cmpd=\"sng\">");
					stringBuilder.AppendLine("      <a:noFill />");
					stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
					stringBuilder.AppendLine("    </a:lnTlToBr>");
					stringBuilder.AppendLine("    <a:lnBlToTr w=\"12700\" cmpd=\"sng\">");
					stringBuilder.AppendLine("      <a:noFill />");
					stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
					stringBuilder.AppendLine("    </a:lnBlToTr>");
					stringBuilder.AppendLine("    <a:solidFill>");
					stringBuilder.AppendLine("      <a:schemeClr val=\"bg1\" />");
					stringBuilder.AppendLine("    </a:solidFill>");
					stringBuilder.AppendLine("  </a:tcPr>");
				}
				stringBuilder.AppendLine("                </a:tc>");
			}
			stringBuilder.AppendLine("              </a:tr>");
		}
		stringBuilder.AppendLine("            </a:tbl>");
		stringBuilder.AppendLine("          </a:graphicData>");
		stringBuilder.AppendLine("        </a:graphic>");
		stringBuilder.AppendLine("      </p:graphicFrame>");
		stringBuilder.AppendLine(officeGrid.slide1PicXmlFragment.ToString());
		stringBuilder.AppendLine("    </p:spTree>");
		stringBuilder.AppendLine("  </p:cSld>");
		stringBuilder.AppendLine("  <p:clrMapOvr>");
		stringBuilder.AppendLine("    <a:masterClrMapping />");
		stringBuilder.AppendLine("  </p:clrMapOvr>");
		stringBuilder.AppendLine("</p:sld>");
		string text = stringBuilder.ToString();
		if (officeGrid.SheetHyperlinkInfo != null)
		{
			int num7 = officeGrid.FirstHyperlinkRelationshipId;
			foreach (string key in officeGrid.SheetHyperlinkInfo.Keys)
			{
				string text3 = "rId" + num7.ToString(CultureInfo.InvariantCulture);
				num7++;
				string text4 = key;
				int num8 = text4.IndexOf(":", StringComparison.Ordinal);
				if (num8 > 0)
				{
					text4 = text4.Substring(0, num8);
				}
				string oldValue = string.Format(CultureInfo.InvariantCulture, "<!--hlinkClick:{0}-->", new object[1] { text4 });
				string newValue = "<a:hlinkClick r:id=\"" + text3 + "\" />";
				text = text.Replace(oldValue, newValue);
			}
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(text.Normalize())))
		{
			xmlDocument.Load(reader);
		}
		XmlDocPackageInstruction xmlDocPackageInstruction = new XmlDocPackageInstruction(xmlDocument);
		xmlDocPackageInstruction.TargetUri = new Uri("/ppt/slides/slide1.xml", UriKind.Relative);
		return xmlDocPackageInstruction;
	}

	private static XmlDocPackageInstruction CreateStylesXml(SpreadsheetMLSharedResourceContainer<SharedCellXfs> sharedCellXfs)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected I4, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected I4, but got Unknown
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Invalid comparison between I4 and Unknown
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Invalid comparison between I4 and Unknown
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Invalid comparison between I4 and Unknown
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Invalid comparison between I4 and Unknown
		if (sharedCellXfs == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		SpreadsheetMLSharedResourceContainer<SharedBorder> spreadsheetMLSharedResourceContainer = new SpreadsheetMLSharedResourceContainer<SharedBorder>();
		SpreadsheetMLSharedResourceContainer<SharedFont> spreadsheetMLSharedResourceContainer2 = new SpreadsheetMLSharedResourceContainer<SharedFont>();
		SpreadsheetMLSharedResourceContainer<SharedNumericFormat> spreadsheetMLSharedResourceContainer3 = new SpreadsheetMLSharedResourceContainer<SharedNumericFormat>();
		SpreadsheetMLSharedResourceContainer<SharedFill> spreadsheetMLSharedResourceContainer4 = new SpreadsheetMLSharedResourceContainer<SharedFill>();
		spreadsheetMLSharedResourceContainer4.RegisterResource(new SharedFill("gray125", null, null));
		stringBuilder.AppendLine("<cellXfs count=\"" + (sharedCellXfs.Count + 1).ToString(CultureInfo.InvariantCulture) + "\">");
		stringBuilder.AppendLine("<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" />");
		for (int i = 0; i < sharedCellXfs.Count; i++)
		{
			SharedCellXfs sharedCellXfs2 = sharedCellXfs[i];
			int num = 0;
			if (sharedCellXfs2.Fill != null)
			{
				num = spreadsheetMLSharedResourceContainer4.RegisterResource(sharedCellXfs2.Fill);
				num++;
			}
			int num2 = 0;
			if (sharedCellXfs2.Font != null)
			{
				num2 = spreadsheetMLSharedResourceContainer2.RegisterResource(sharedCellXfs2.Font);
				num2++;
			}
			int num3 = 0;
			if (sharedCellXfs2.Border != null)
			{
				num3 = spreadsheetMLSharedResourceContainer.RegisterResource(sharedCellXfs2.Border);
				num3++;
			}
			int num4 = 0;
			if (sharedCellXfs2.NumericFormat != null)
			{
				num4 = spreadsheetMLSharedResourceContainer3.RegisterResource(sharedCellXfs2.NumericFormat);
				num4++;
			}
			string text = null;
			string text2 = null;
			if (sharedCellXfs2.Alignment != null)
			{
				HorizontalAlignments horizontal = sharedCellXfs2.Alignment.Horizontal;
				switch (horizontal - 1)
				{
				case 1:
					text = "center";
					break;
				case 0:
					text = "left";
					break;
				case 2:
					text = "right";
					break;
				}
				VerticalAlignments vertical = sharedCellXfs2.Alignment.Vertical;
				switch (vertical - 1)
				{
				case 2:
					text2 = "bottom";
					break;
				case 1:
					text2 = "center";
					break;
				case 0:
					text2 = "top";
					break;
				}
			}
			stringBuilder.Append("<xf numFmtId=\"" + num4.ToString(CultureInfo.InvariantCulture) + "\" fontId=\"" + num2.ToString(CultureInfo.InvariantCulture) + "\" fillId=\"" + num.ToString(CultureInfo.InvariantCulture) + "\" borderId=\"" + num3.ToString(CultureInfo.InvariantCulture) + "\" xfId=\"0\"");
			if (num4 != 0)
			{
				stringBuilder.Append(" applyNumberFormat=\"1\"");
			}
			if (num2 != 0)
			{
				stringBuilder.Append(" applyFont=\"1\"");
			}
			if (num != 0)
			{
				stringBuilder.Append(" applyFill=\"1\"");
			}
			if (num3 != 0)
			{
				stringBuilder.Append(" applyBorder=\"1\"");
			}
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(" applyAlignment=\"1\"");
			}
			stringBuilder.AppendLine(">");
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append("<alignment");
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(" horizontal=\"" + text + "\"");
				}
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append(" vertical=\"" + text2 + "\"");
				}
				stringBuilder.AppendLine(" />");
			}
			stringBuilder.AppendLine("</xf>");
		}
		stringBuilder.AppendLine("</cellXfs>");
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine("<numFmts count=\"" + (spreadsheetMLSharedResourceContainer3.Count + 1).ToString(CultureInfo.InvariantCulture) + "\">");
		for (int j = 0; j < spreadsheetMLSharedResourceContainer3.Count; j++)
		{
			XmlElement xmlElement = new XmlDocument().CreateElement("nf");
			xmlElement.InnerText = spreadsheetMLSharedResourceContainer3[j].NumericFormat;
			string text3 = xmlElement.InnerXml.Replace("\"", "&quot;");
			stringBuilder2.AppendLine("<numFmt numFmtId=\"" + (j + 1).ToString(CultureInfo.InvariantCulture) + "\" formatCode=\"" + text3 + "\" />");
		}
		stringBuilder2.AppendLine("</numFmts>");
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendLine("<fills count=\"" + (spreadsheetMLSharedResourceContainer4.Count + 1).ToString(CultureInfo.InvariantCulture) + "\">");
		stringBuilder3.AppendLine("<fill><patternFill patternType=\"none\" /></fill>");
		for (int k = 0; k < spreadsheetMLSharedResourceContainer4.Count; k++)
		{
			string text4 = spreadsheetMLSharedResourceContainer4[k].PatternType;
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "solid";
			}
			string foregroundColor = spreadsheetMLSharedResourceContainer4[k].ForegroundColor;
			foregroundColor = ((!string.IsNullOrEmpty(foregroundColor)) ? ("rgb=\"" + foregroundColor + "\"") : "indexed=\"64\"");
			string backgroundColor = spreadsheetMLSharedResourceContainer4[k].BackgroundColor;
			backgroundColor = ((!string.IsNullOrEmpty(backgroundColor)) ? ("rgb=\"" + backgroundColor + "\"") : "indexed=\"64\"");
			stringBuilder3.AppendLine("<fill>");
			stringBuilder3.AppendLine("<patternFill patternType=\"" + text4 + "\">");
			stringBuilder3.AppendLine("<fgColor " + foregroundColor + " /> ");
			stringBuilder3.AppendLine("<bgColor " + backgroundColor + " /> ");
			stringBuilder3.AppendLine("</patternFill>");
			stringBuilder3.AppendLine("</fill>");
		}
		stringBuilder3.AppendLine("</fills>");
		StringBuilder stringBuilder4 = new StringBuilder();
		stringBuilder4.AppendLine("<borders count=\"" + (spreadsheetMLSharedResourceContainer.Count + 1).ToString(CultureInfo.InvariantCulture) + "\">");
		stringBuilder4.AppendLine("<border><left /><right /><top /><bottom /><diagonal /></border>");
		for (int l = 0; l < spreadsheetMLSharedResourceContainer.Count; l++)
		{
			stringBuilder4.AppendLine("<border>");
			SharedBorder sharedBorder = spreadsheetMLSharedResourceContainer[l];
			int[] array = new int[4] { 3, 1, 0, 2 };
			int[] array2 = array;
			foreach (int num5 in array2)
			{
				string text5 = "top";
				switch (num5)
				{
				case 0:
					text5 = "top";
					break;
				case 1:
					text5 = "right";
					break;
				case 2:
					text5 = "bottom";
					break;
				case 3:
					text5 = "left";
					break;
				}
				string text6 = sharedBorder.Colors[num5];
				text6 = ((!string.IsNullOrEmpty(text6)) ? ("rgb=\"" + text6 + "\"") : "indexed=\"64\"");
				if (string.IsNullOrEmpty(sharedBorder.Styles[num5]))
				{
					stringBuilder4.AppendLine("<" + text5 + " />");
					continue;
				}
				stringBuilder4.AppendLine("<" + text5 + " style=\"" + sharedBorder.Styles[num5] + "\">");
				stringBuilder4.AppendLine("<color " + text6 + " />");
				stringBuilder4.AppendLine("</" + text5 + ">");
			}
			stringBuilder4.AppendLine("<diagonal />");
			stringBuilder4.AppendLine("</border>");
		}
		stringBuilder4.AppendLine("</borders>");
		StringBuilder stringBuilder5 = new StringBuilder();
		stringBuilder5.AppendLine("<fonts count=\"" + (spreadsheetMLSharedResourceContainer2.Count + 1).ToString(CultureInfo.InvariantCulture) + "\">");
		stringBuilder5.AppendLine("<font><sz val=\"11\"/><color theme=\"1\"/><name val=\"Calibri\"/><family val=\"2\"/><scheme val=\"minor\"/></font>");
		for (int n = 0; n < spreadsheetMLSharedResourceContainer2.Count; n++)
		{
			stringBuilder5.AppendLine("<font>");
			if (spreadsheetMLSharedResourceContainer2[n].FontInfo != null)
			{
				if (1 == (int)spreadsheetMLSharedResourceContainer2[n].FontInfo.Bold)
				{
					stringBuilder5.AppendLine("<b/>");
				}
				if (1 == (int)spreadsheetMLSharedResourceContainer2[n].FontInfo.Italic)
				{
					stringBuilder5.AppendLine("<i/>");
				}
				if (1 == (int)spreadsheetMLSharedResourceContainer2[n].FontInfo.Strikeout)
				{
					stringBuilder5.AppendLine("<strike/>");
				}
				if (1 == (int)spreadsheetMLSharedResourceContainer2[n].FontInfo.Underline)
				{
					stringBuilder5.AppendLine("<u/>");
				}
				if (spreadsheetMLSharedResourceContainer2[n].FontInfo.SizeInPoints > 0f)
				{
					string text7 = ConvertToSpreadsheetMlFriendlyDecimal(spreadsheetMLSharedResourceContainer2[n].FontInfo.SizeInPoints);
					stringBuilder5.AppendLine("<sz val=\"" + text7 + "\"/>");
				}
				if (!string.IsNullOrEmpty(spreadsheetMLSharedResourceContainer2[n].FontColor))
				{
					stringBuilder5.AppendLine("<color rgb=\"" + spreadsheetMLSharedResourceContainer2[n].FontColor + "\" />");
				}
				if (!string.IsNullOrEmpty(spreadsheetMLSharedResourceContainer2[n].FontInfo.FamilyName))
				{
					stringBuilder5.AppendLine("<name val=\"" + spreadsheetMLSharedResourceContainer2[n].FontInfo.FamilyName + "\"/>");
				}
			}
			stringBuilder5.AppendLine("</font>");
		}
		stringBuilder5.AppendLine("</fonts>");
		StringBuilder stringBuilder6 = new StringBuilder();
		stringBuilder6.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?>");
		stringBuilder6.AppendLine("<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
		stringBuilder6.AppendLine(stringBuilder2.ToString());
		stringBuilder6.AppendLine(stringBuilder5.ToString());
		stringBuilder6.AppendLine(stringBuilder3.ToString());
		stringBuilder6.AppendLine(stringBuilder4.ToString());
		stringBuilder6.AppendLine("<cellStyleXfs count=\"1\">");
		stringBuilder6.AppendLine("<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" />");
		stringBuilder6.AppendLine("</cellStyleXfs>");
		stringBuilder6.AppendLine(stringBuilder.ToString());
		stringBuilder6.AppendLine("<cellStyles count=\"1\">");
		stringBuilder6.AppendLine("<cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\" />");
		stringBuilder6.AppendLine("</cellStyles>");
		stringBuilder6.AppendLine("<dxfs count=\"0\" />");
		stringBuilder6.AppendLine("<tableStyles count=\"0\" defaultTableStyle=\"TableStyleMedium9\" defaultPivotStyle=\"PivotStyleLight16\" />");
		stringBuilder6.AppendLine("</styleSheet>");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(stringBuilder6.ToString())))
		{
			xmlDocument.Load(reader);
		}
		XmlDocPackageInstruction xmlDocPackageInstruction = new XmlDocPackageInstruction(xmlDocument);
		xmlDocPackageInstruction.TargetUri = new Uri("/xl/styles.xml", UriKind.Relative);
		return xmlDocPackageInstruction;
	}

	private static string CreateTabularBorderXml(string elementName, string borderStyle, string borderColor)
	{
		if (string.IsNullOrEmpty(borderStyle))
		{
			borderColor = null;
		}
		else if (borderColor == null)
		{
			borderColor = "000000";
		}
		else if (borderColor.Length == 8)
		{
			borderColor = borderColor.Substring(2);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("    <" + elementName + " w=\"12700\" cap=\"flat\" cmpd=\"sng\" algn=\"ctr\">");
		if (string.IsNullOrEmpty(borderColor))
		{
			stringBuilder.AppendLine("      <a:noFill />");
		}
		else
		{
			stringBuilder.AppendLine("  <a:solidFill>");
			stringBuilder.AppendLine("    <a:srgbClr val=\"" + borderColor + "\" />");
			stringBuilder.AppendLine("  </a:solidFill>");
		}
		stringBuilder.AppendLine("      <a:prstDash val=\"solid\" />");
		stringBuilder.AppendLine("      <a:round />");
		stringBuilder.AppendLine("      <a:headEnd type=\"none\" w=\"med\" len=\"med\" />");
		stringBuilder.AppendLine("      <a:tailEnd type=\"none\" w=\"med\" len=\"med\" />");
		stringBuilder.AppendLine("    </" + elementName + ">");
		return stringBuilder.ToString();
	}

	private static string CreateTabularCellXml(string text, int rowIndex, int columnIndex, Dictionary<int, List<CellPreprocessInstruction>> rowPreprocessInstructions, bool isAMergedRangeAnchor)
	{
		return CreateTabularCellXml(text, rowIndex, columnIndex, rowPreprocessInstructions, isAMergedRangeAnchor, null);
	}

	private static string CreateTabularCellXml(string text, int rowIndex, int columnIndex, Dictionary<int, List<CellPreprocessInstruction>> rowPreprocessInstructions, bool isAMergedRangeAnchor, string hyperlinkUrl)
	{
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected I4, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Invalid comparison between I4 and Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Invalid comparison between I4 and Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Invalid comparison between I4 and Unknown
		AlignmentInstruction alignmentInstruction = null;
		FillInstruction fillInstruction = null;
		FontInstruction fontInstruction = null;
		string[] array = new string[4];
		string[] array2 = new string[4];
		string text2 = null;
		string text3 = null;
		if (rowPreprocessInstructions != null && rowPreprocessInstructions.ContainsKey(columnIndex))
		{
			foreach (CellPreprocessInstruction item in rowPreprocessInstructions[columnIndex])
			{
				AlignmentInstruction alignmentInstruction2 = item as AlignmentInstruction;
				FillInstruction fillInstruction2 = item as FillInstruction;
				FontInstruction fontInstruction2 = item as FontInstruction;
				BorderJuncture borderJuncture = item as BorderJuncture;
				if (alignmentInstruction2 != null)
				{
					alignmentInstruction = alignmentInstruction2;
				}
				else if (fillInstruction2 != null)
				{
					fillInstruction = fillInstruction2;
				}
				else if (fontInstruction2 != null)
				{
					fontInstruction = fontInstruction2;
				}
				else if (borderJuncture != null && borderJuncture.Juncture >= 0 && borderJuncture.Juncture <= 3 && !string.IsNullOrEmpty(borderJuncture.BorderLineStyle))
				{
					array[borderJuncture.Juncture] = borderJuncture.BorderColor;
					array2[borderJuncture.Juncture] = borderJuncture.BorderLineStyle;
					text2 = borderJuncture.BorderColor;
					text3 = borderJuncture.BorderLineStyle;
				}
			}
		}
		if (isAMergedRangeAnchor && string.IsNullOrEmpty(array2[1]) && !string.IsNullOrEmpty(text3))
		{
			array[1] = text2;
			array2[1] = text3;
		}
		string text4 = null;
		if (!string.IsNullOrEmpty(text))
		{
			XmlElement xmlElement = new XmlDocument().CreateElement("textElement");
			xmlElement.InnerText = text;
			text4 = xmlElement.InnerXml;
			if (text4 != null && string.IsNullOrEmpty(text4.Trim()))
			{
				text4 = null;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(text4))
		{
			stringBuilder.AppendLine("<a:txBody>");
			stringBuilder.AppendLine("  <a:bodyPr />");
			stringBuilder.AppendLine("  <a:lstStyle />");
			stringBuilder.AppendLine("  <a:p>");
			stringBuilder.AppendLine("    <a:endParaRPr lang=\"en-US\" sz=\"825\" b=\"1\" kern=\"1200\" dirty=\"0\">");
			stringBuilder.AppendLine("      <a:solidFill>");
			stringBuilder.AppendLine("        <a:srgbClr val=\"000000\" />");
			stringBuilder.AppendLine("      </a:solidFill>");
			stringBuilder.AppendLine("      <a:latin typeface=\"Tahoma\" />");
			stringBuilder.AppendLine("      <a:ea typeface=\"+mn-ea\" />");
			stringBuilder.AppendLine("      <a:cs typeface=\"Tahoma\" />");
			stringBuilder.AppendLine("    </a:endParaRPr>");
			stringBuilder.AppendLine("  </a:p>");
			stringBuilder.AppendLine("</a:txBody>");
		}
		else
		{
			string text5 = null;
			if (alignmentInstruction != null)
			{
				HorizontalAlignments horizontal = alignmentInstruction.Horizontal;
				switch (horizontal - 1)
				{
				case 1:
					text5 = " algn=\"ctr\"";
					break;
				case 0:
					text5 = " algn=\"l\"";
					break;
				case 2:
					text5 = " algn=\"r\"";
					break;
				}
			}
			string text6 = null;
			string text7 = null;
			string text8 = null;
			string text9 = null;
			string text10 = null;
			string text11 = null;
			int num = 0;
			if (fontInstruction != null)
			{
				if (fontInstruction.FontInfo != null)
				{
					num = Convert.ToInt32(fontInstruction.FontInfo.SizeInPoints * 100f);
					text7 = fontInstruction.FontInfo.FamilyName;
					if (1 == (int)fontInstruction.FontInfo.Bold)
					{
						text8 = " b=\"1\"";
					}
					if (1 == (int)fontInstruction.FontInfo.Italic)
					{
						text9 = " i=\"1\"";
					}
					if (1 == (int)fontInstruction.FontInfo.Underline)
					{
						text10 = " u=\"sng\"";
					}
				}
				text11 = fontInstruction.FontColor;
				if (text11 != null && text11.Length == 8)
				{
					text11 = text11.Substring(2);
				}
			}
			if (num <= 0)
			{
				num = 1100;
			}
			text6 = " sz=\"" + num.ToString(CultureInfo.InvariantCulture) + "\"";
			stringBuilder.AppendLine("  <a:txBody>");
			stringBuilder.AppendLine("    <a:bodyPr />");
			stringBuilder.AppendLine("    <a:lstStyle />");
			stringBuilder.AppendLine("    <a:p>");
			stringBuilder.AppendLine("      <a:pPr " + text5 + " />");
			stringBuilder.AppendLine("      <a:r>");
			stringBuilder.AppendLine("        <a:rPr lang=\"en-US\" " + text6 + text8 + text9 + text10 + " dirty=\"0\" smtClean=\"0\">");
			if (!string.IsNullOrEmpty(text11))
			{
				stringBuilder.AppendLine("          <a:solidFill>");
				stringBuilder.AppendLine("            <a:srgbClr val=\"" + text11 + "\" />");
				stringBuilder.AppendLine("          </a:solidFill>");
			}
			if (!string.IsNullOrEmpty(text7))
			{
				stringBuilder.AppendLine("          <a:latin typeface=\"" + text7 + "\" />");
				stringBuilder.AppendLine("          <a:cs typeface=\"" + text7 + "\" />");
			}
			if (!string.IsNullOrEmpty(hyperlinkUrl))
			{
				string text12 = string.Format(CultureInfo.InvariantCulture, "<!--hlinkClick:{0}-->", new object[1] { NativeExport.GetExcelAlphaCoordinates(rowIndex, columnIndex) });
				stringBuilder.AppendLine("          " + text12);
			}
			stringBuilder.AppendLine("        </a:rPr>");
			stringBuilder.AppendLine("        <a:t>" + text4 + "</a:t>");
			stringBuilder.AppendLine("      </a:r>");
			stringBuilder.AppendLine("      <a:endParaRPr lang=\"en-US\" " + text6 + text8 + text9 + text10 + " dirty=\"0\">");
			if (!string.IsNullOrEmpty(text11))
			{
				stringBuilder.AppendLine("        <a:solidFill>");
				stringBuilder.AppendLine("          <a:srgbClr val=\"" + text11 + "\" />");
				stringBuilder.AppendLine("        </a:solidFill>");
			}
			if (!string.IsNullOrEmpty(text7))
			{
				stringBuilder.AppendLine("          <a:latin typeface=\"" + text7 + "\" />");
				stringBuilder.AppendLine("          <a:cs typeface=\"" + text7 + "\" />");
			}
			stringBuilder.AppendLine("      </a:endParaRPr>");
			stringBuilder.AppendLine("    </a:p>");
			stringBuilder.AppendLine("  </a:txBody>");
		}
		string text13 = null;
		if (fillInstruction != null)
		{
			text13 = fillInstruction.ForegroundColor;
			if (text13 != null && text13.Length == 8)
			{
				text13 = text13.Substring(2);
			}
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		int num2 = 0;
		int num3 = 0;
		stringBuilder2.AppendLine("  <a:tcPr marL=\"27432\" marR=\"27432\" marT=\"" + num2.ToString(CultureInfo.InvariantCulture) + "\" marB=\"" + num3.ToString(CultureInfo.InvariantCulture) + "\" anchor=\"ctr\">");
		stringBuilder2.Append(CreateTabularBorderXml("a:lnL", array2[3], array[3]));
		stringBuilder2.Append(CreateTabularBorderXml("a:lnR", array2[1], array[1]));
		stringBuilder2.Append(CreateTabularBorderXml("a:lnT", array2[0], array[0]));
		stringBuilder2.Append(CreateTabularBorderXml("a:lnB", array2[2], array[2]));
		stringBuilder2.AppendLine("    <a:lnTlToBr w=\"12700\" cmpd=\"sng\">");
		stringBuilder2.AppendLine("      <a:noFill />");
		stringBuilder2.AppendLine("      <a:prstDash val=\"solid\" />");
		stringBuilder2.AppendLine("    </a:lnTlToBr>");
		stringBuilder2.AppendLine("    <a:lnBlToTr w=\"12700\" cmpd=\"sng\">");
		stringBuilder2.AppendLine("      <a:noFill />");
		stringBuilder2.AppendLine("      <a:prstDash val=\"solid\" />");
		stringBuilder2.AppendLine("    </a:lnBlToTr>");
		stringBuilder2.AppendLine("    <a:solidFill>");
		if (string.IsNullOrEmpty(text13))
		{
			stringBuilder2.AppendLine("      <a:schemeClr val=\"bg1\" />");
		}
		else
		{
			stringBuilder2.AppendLine("  <a:srgbClr val=\"" + text13 + "\" />");
		}
		stringBuilder2.AppendLine("    </a:solidFill>");
		stringBuilder2.AppendLine("  </a:tcPr>");
		return string.Concat(stringBuilder, "\r\n", stringBuilder2);
	}

	private static XmlDocument CreateWorkbookXml(string sheetName)
	{
		if (sheetName != null)
		{
			sheetName = sheetName.Replace("\"", " ");
			sheetName = sheetName.Replace("/", " ");
			sheetName = sheetName.Replace("[", " ");
			sheetName = sheetName.Replace("]", " ");
			sheetName = sheetName.Replace(":", " ");
			sheetName = sheetName.Replace("?", " ");
			sheetName = sheetName.Replace("*", " ");
			if (sheetName.Length > 31)
			{
				sheetName = sheetName.Substring(0, 31);
			}
		}
		XmlElement xmlElement = new XmlDocument().CreateElement("sheet");
		xmlElement.SetAttribute("name", sheetName);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-16\" standalone=\"yes\"?>");
		stringBuilder.Append("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" ");
		stringBuilder.AppendLine("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
		stringBuilder.AppendLine("<fileVersion appName=\"xl\" lastEdited=\"4\" lowestEdited=\"4\" rupBuild=\"4505\"/>");
		stringBuilder.AppendLine("<workbookPr defaultThemeVersion=\"124226\"/>");
		stringBuilder.AppendLine("<bookViews><workbookView xWindow=\"120\" yWindow=\"60\" windowWidth=\"18960\" windowHeight=\"14130\"/></bookViews>");
		stringBuilder.AppendLine("<sheets>");
		stringBuilder.Append("<sheet name=\"");
		stringBuilder.Append(xmlElement.Attributes["name"].InnerXml);
		stringBuilder.AppendLine("\" sheetId=\"3\" r:id=\"rId1\"/>");
		stringBuilder.AppendLine("</sheets>");
		stringBuilder.AppendLine("<calcPr calcId=\"124519\"/>");
		stringBuilder.AppendLine("</workbook>");
		XmlDocument xmlDocument = new XmlDocument();
		using XmlReader reader = XmlReader.Create(new StringReader(stringBuilder.ToString().Normalize()));
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	private static NameValueCollection ExtractHyperlinkInfo(List<GridItemReference> allGridItems)
	{
		try
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			foreach (GridItemReference allGridItem in allGridItems)
			{
				CellRange cellRange = null;
				if (allGridItem != null && allGridItem.UnderlyingElement != null)
				{
					if (allGridItem.UnderlyingElement is GridDisplayElementRendering)
					{
						cellRange = ((GridDisplayElementRendering)allGridItem.UnderlyingElement).Range;
					}
					else if (allGridItem.UnderlyingElement is RowHeader)
					{
						RowHeader rowHeader = (RowHeader)allGridItem.UnderlyingElement;
						cellRange = rowHeader.Range;
					}
					else if (allGridItem.UnderlyingElement is CellRange)
					{
						cellRange = (CellRange)allGridItem.UnderlyingElement;
					}
				}
				if (cellRange != null && !string.IsNullOrEmpty(cellRange.Hyperlink))
				{
					Rectangle coordinates = NativeExport.ConvertCoordinatesToRectangle(cellRange.Coordinates);
					string excelAlphaCoordinates = NativeExport.GetExcelAlphaCoordinates(coordinates);
					try
					{
						nameValueCollection.Remove(excelAlphaCoordinates);
					}
					catch
					{
					}
					nameValueCollection.Set(excelAlphaCoordinates, cellRange.Hyperlink);
				}
			}
			return nameValueCollection;
		}
		catch
		{
			return new NameValueCollection();
		}
	}

	private static string GetMergedRangeXml(int row, int column, Rectangle[] mergedRanges)
	{
		if (mergedRanges == null)
		{
			return null;
		}
		Rectangle rectangle = Rectangle.Empty;
		bool flag = false;
		for (int i = 0; i < mergedRanges.Length; i++)
		{
			Rectangle rectangle2 = mergedRanges[i];
			if (rectangle2.Contains(column, row))
			{
				rectangle = rectangle2;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return null;
		}
		bool flag2 = rectangle.Top == row;
		bool flag3 = rectangle.Left == column;
		StringBuilder stringBuilder = new StringBuilder();
		if (rectangle.Height > 1)
		{
			if (flag2)
			{
				stringBuilder.Append(" rowSpan=\"" + rectangle.Height.ToString(CultureInfo.InvariantCulture) + "\"");
			}
			else
			{
				stringBuilder.Append(" vMerge=\"1\"");
			}
		}
		if (rectangle.Width > 1)
		{
			if (flag3)
			{
				stringBuilder.Append(" gridSpan=\"" + rectangle.Width.ToString(CultureInfo.InvariantCulture) + "\"");
			}
			else
			{
				stringBuilder.Append(" hMerge=\"1\"");
			}
		}
		string text = stringBuilder.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text + " ";
	}

	private SizeF MeasureString(string text, string fontFamily, float fontSize)
	{
		if (oncePerSpreadsheetDeviceContext == null)
		{
			oncePerSpreadsheetDeviceContext = new Control().CreateGraphics();
		}
		Font font = new Font(fontFamily, fontSize);
		return oncePerSpreadsheetDeviceContext.MeasureString(text, font);
	}

	private SizeF MeasureString(string text, Font font)
	{
		if (oncePerSpreadsheetDeviceContext == null)
		{
			oncePerSpreadsheetDeviceContext = new Control().CreateGraphics();
		}
		return oncePerSpreadsheetDeviceContext.MeasureString(text, font);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _defaultCellFont != null)
		{
			_defaultCellFont.Dispose();
			_defaultCellFont = null;
		}
	}
}
