using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Xml;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public static class NativeExport
{
	private const int minExcelColumn = 1;

	private const int maxExcelColumn = 16384;

	private const int minExcelRow = 1;

	private const int maxExcelRow = 1048576;

	private const int notFound = -1;

	public static byte[] ExportToOfficeDocument(ExportFormat exportFormat, RelatedInfo relatedInfo, byte[] image, string title)
	{
		try
		{
			PrimitiveGrid primitiveGrid = new PrimitiveGrid();
			if (image != null)
			{
				MemoryStream memoryStream = new MemoryStream(image);
				Image image2 = Image.FromStream(memoryStream);
				memoryStream.Close();
				ImageRendering imageRendering = new ImageRendering();
				imageRendering.Row = 1;
				if (relatedInfo != null && relatedInfo.RelatedInfoText != null && relatedInfo.RelatedInfoText.AllKeys != null && relatedInfo.RelatedInfoText.AllKeys.GetLength(0) > 0)
				{
					imageRendering.Row = relatedInfo.RelatedInfoText.AllKeys.GetLength(0) + 2;
				}
				imageRendering.Column = 2;
				imageRendering.ImageBytes = image;
				imageRendering.ImageHeight = image2.Size.Height;
				imageRendering.ImageWidth = image2.Size.Width;
				imageRendering.PaddedRowHeight = image2.Size.Height;
				imageRendering.Range = new CellRange();
				imageRendering.Range.Coordinates = imageRendering.Row.ToString(CultureInfo.InvariantCulture) + "," + imageRendering.Column.ToString(CultureInfo.InvariantCulture) + "," + imageRendering.Row.ToString(CultureInfo.InvariantCulture) + "," + imageRendering.Column.ToString(CultureInfo.InvariantCulture);
				imageRendering.Range.IsSpillOver = true;
				GridCellRendering gridCellRendering = new GridCellRendering();
				gridCellRendering.ColumnLeafItemId = imageRendering.Column;
				gridCellRendering.Elements = new GridDisplayElementRendering[1] { imageRendering };
				gridCellRendering.RowHeaderId = imageRendering.Row;
				primitiveGrid.Cells.Add(gridCellRendering);
			}
			primitiveGrid.GridHeaders = ConvertRelatedInfoToCells(relatedInfo, exportFormat, 4);
			primitiveGrid.SheetName = title;
			primitiveGrid.TitleOfParts = title;
			return ExportToOfficeDocument(exportFormat, primitiveGrid);
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	public static byte[] ExportToOfficeDocument(ExportFormat exportFormat, RelatedInfo relatedInfo, IExportModel exportModel, DataTable filterTable, bool filterMode, DictionaryWrapper<string, string> clientViewState)
	{
		try
		{
			PrimitiveGrid primitiveGrid = null;
			string[] tempFileCleanupLog = null;
			GridFactory.CreateGridFromScorecard(exportFormat, exportModel, relatedInfo, ref primitiveGrid, ref tempFileCleanupLog, filterTable, filterMode, clientViewState);
			return ExportToOfficeDocument(exportFormat, primitiveGrid, tempFileCleanupLog);
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	public static byte[] ExportToOfficeDocument(ExportFormat exportFormat, RelatedInfo relatedInfo, IExportModel exportModel, GridViewData currentGridViewData, DataTable filterTable, bool filterMode, DictionaryWrapper<string, string> clientViewState)
	{
		try
		{
			PrimitiveGrid primitiveGrid = null;
			string[] tempFileCleanupLog = null;
			GridFactory.CreateGridFromScorecard(exportFormat, exportModel, relatedInfo, currentGridViewData, ref primitiveGrid, ref tempFileCleanupLog, filterTable, filterMode, clientViewState);
			return ExportToOfficeDocument(exportFormat, primitiveGrid, tempFileCleanupLog);
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	public static byte[] ExportToOfficeDocument(ExportFormat exportFormat, List<GridCellRendering> cells, string title)
	{
		try
		{
			PrimitiveGrid primitiveGrid = new PrimitiveGrid(cells);
			primitiveGrid.SheetName = title;
			primitiveGrid.TitleOfParts = title;
			return ExportToOfficeDocument(exportFormat, primitiveGrid);
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	public static byte[] ExportToOfficeDocument(ExportFormat exportFormat, PrimitiveGrid grid)
	{
		return ExportToOfficeDocument(exportFormat, grid, null);
	}

	private static byte[] ExportToOfficeDocument(ExportFormat exportFormat, PrimitiveGrid grid, string[] tempFileCleanupLog)
	{
		XmlTempFilePackageInstruction xmlTempFilePackageInstruction = null;
		List<string> list = new List<string>();
		try
		{
			if (grid == null)
			{
				return null;
			}
			if (tempFileCleanupLog != null)
			{
				list.AddRange(tempFileCleanupLog);
			}
			OfficeGrid officeGrid = new OfficeGrid(grid, exportFormat);
			byte[] result = null;
			if (ExportFormat.PowerPoint == exportFormat)
			{
				XmlDocPackageInstruction slide1Xml = officeGrid.Slide1Xml;
				List<PackageInstruction> list2 = new List<PackageInstruction>();
				list2.Add(slide1Xml);
				list2.AddRange(officeGrid.SheetMediaInstructions);
				result = ExportToPowerPoint(list2.ToArray(), officeGrid.SheetHyperlinkInfo, officeGrid.FirstHyperlinkRelationshipId);
			}
			else if (exportFormat == ExportFormat.Excel)
			{
				xmlTempFilePackageInstruction = officeGrid.Sheet1Xml;
				XmlDocPackageInstruction appXml = officeGrid.AppXml;
				XmlDocPackageInstruction workbookXml = officeGrid.WorkbookXml;
				XmlDocPackageInstruction sharedStringsXml = officeGrid.SharedStringsXml;
				XmlDocPackageInstruction stylesXml = officeGrid.StylesXml;
				List<PackageInstruction> list3 = new List<PackageInstruction>();
				list3.Add(appXml);
				list3.Add(workbookXml);
				list3.AddRange(officeGrid.SheetMediaInstructions);
				list3.Add(xmlTempFilePackageInstruction);
				list3.Add(sharedStringsXml);
				list3.Add(stylesXml);
				result = ExportToExcel(list3.ToArray(), officeGrid.SheetHyperlinkInfo);
			}
			return result;
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
		finally
		{
			if (xmlTempFilePackageInstruction != null && xmlTempFilePackageInstruction.TempFilePaths != null)
			{
				list.AddRange(xmlTempFilePackageInstruction.TempFilePaths);
			}
			SafeCleanup(list);
		}
	}

	public static CellRange[] ConvertRelatedInfoToCells(RelatedInfo relatedInfo)
	{
		return ConvertRelatedInfoToCells(relatedInfo, ExportFormat.Excel, 4);
	}

	public static CellRange[] ConvertRelatedInfoToCells(RelatedInfo relatedInfo, ExportFormat exportFormat, int relatedInfoValueColumnSpan)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		List<CellRange> list = new List<CellRange>();
		if (relatedInfo != null && relatedInfo.RelatedInfoText != null && relatedInfo.RelatedInfoText.AllKeys != null)
		{
			if (relatedInfoValueColumnSpan < 4)
			{
				relatedInfoValueColumnSpan = 4;
			}
			int num = 1;
			string[] allKeys = relatedInfo.RelatedInfoText.AllKeys;
			foreach (string text in allKeys)
			{
				CellRange cellRange = new CellRange();
				cellRange.Coordinates = num.ToString(CultureInfo.InvariantCulture) + ",1," + num.ToString(CultureInfo.InvariantCulture) + ",1";
				cellRange.Text = text + ":";
				list.Add(cellRange);
				CellRange cellRange2 = new CellRange();
				cellRange2.Coordinates = num.ToString(CultureInfo.InvariantCulture) + ",2," + num.ToString(CultureInfo.InvariantCulture) + "," + relatedInfoValueColumnSpan.ToString(CultureInfo.InvariantCulture);
				cellRange2.Text = relatedInfo.RelatedInfoText[text];
				cellRange2.Format = new GridFormatInfo();
				cellRange2.Format.FontInfo = new GridFontInfo();
				cellRange2.Format.FontInfo.Bold = (Trinary)1;
				cellRange2.IsMerged = true;
				cellRange2.IsSpillOver = true;
				if (relatedInfo.RelatedInfoLinks != null && !string.IsNullOrEmpty(relatedInfo.RelatedInfoLinks[text]))
				{
					cellRange2.Hyperlink = relatedInfo.RelatedInfoLinks[text];
					cellRange2.Format.ForeColor = new GridColor(Color.Blue);
					cellRange2.Format.FontInfo.Underline = (Trinary)1;
					cellRange2.Format.HorizontalAlignment = (HorizontalAlignments)1;
				}
				list.Add(cellRange2);
				num++;
			}
		}
		return list.ToArray();
	}

	internal static void ApproximateExcelNumericFormat(string numericFormatBasis, GridCellNumericFormat numericFormatApplicationSettings, ref string excelNumericFormat, ref bool isPercentage)
	{
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Invalid comparison between Unknown and I4
		try
		{
			if (numericFormatApplicationSettings != null && !numericFormatApplicationSettings.IsGridDisplayElementVarianceOrScore && numericFormatApplicationSettings.CellOverrideFormatSettings != null)
			{
				if (!string.IsNullOrEmpty(numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextLeft))
				{
					numericFormatBasis = numericFormatBasis.Remove(0, numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextLeft.Length);
				}
				if (!string.IsNullOrEmpty(numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextRight))
				{
					numericFormatBasis = numericFormatBasis.Remove(numericFormatBasis.Length - numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextRight.Length);
				}
			}
			excelNumericFormat = null;
			isPercentage = false;
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			if (currentUICulture == null)
			{
				return;
			}
			NumberFormatInfo numberFormat = currentUICulture.NumberFormat;
			if (!string.IsNullOrEmpty(numericFormatBasis))
			{
				Dictionary<int, CultureInfo> dictionary = new Dictionary<int, CultureInfo>();
				dictionary.Add(currentUICulture.LCID, currentUICulture);
				if (!dictionary.ContainsKey(CultureInfo.CurrentCulture.LCID))
				{
					dictionary.Add(CultureInfo.CurrentCulture.LCID, CultureInfo.CurrentCulture);
				}
				if (!dictionary.ContainsKey(1033))
				{
					dictionary.Add(1033, new CultureInfo(1033));
				}
				if (!dictionary.ContainsKey(1031))
				{
					dictionary.Add(1031, new CultureInfo(1031));
				}
				new List<CultureInfo>();
				foreach (CultureInfo value in dictionary.Values)
				{
					int num = numericFormatBasis.LastIndexOf(value.NumberFormat.NumberDecimalSeparator, StringComparison.Ordinal);
					int num2 = numericFormatBasis.LastIndexOf(value.NumberFormat.NumberGroupSeparator, StringComparison.Ordinal);
					if (-1 != num && -1 != num2 && num2 < num)
					{
						numberFormat = value.NumberFormat;
						break;
					}
				}
			}
			string text = null;
			string text2 = null;
			int num3 = 0;
			if (!string.IsNullOrEmpty(numericFormatBasis))
			{
				QueryResult.ExtractQueryResultEmbeddedSymbols(numericFormatBasis, numberFormat, ref text, ref text2);
				if (!string.IsNullOrEmpty(text2))
				{
					num3 = text2.Length;
				}
				text = EscapeSymbolText(text);
				text2 = EscapeSymbolText(text2);
			}
			bool flag = numberFormat.NumberNegativePattern != 0;
			if (numericFormatApplicationSettings != null && numericFormatApplicationSettings.CellOverrideFormatSettings != null)
			{
				flag = (int)numericFormatApplicationSettings.CellOverrideFormatSettings.NegativeSymbol == 0;
			}
			else if (numericFormatBasis.Substring(0, 1) == "(" && numericFormatBasis.Substring(numericFormatBasis.Length - 1) == ")")
			{
				flag = false;
			}
			bool flag2 = false;
			isPercentage = false;
			if (!string.IsNullOrEmpty(numericFormatBasis))
			{
				flag2 = numericFormatBasis.Contains(numberFormat.CurrencySymbol);
				isPercentage = numericFormatBasis.Contains(numberFormat.PercentSymbol);
			}
			else if (numericFormatApplicationSettings != null)
			{
				flag2 = numericFormatApplicationSettings.IsMoneyKpiType;
				isPercentage = numericFormatApplicationSettings.IsPercentKpiType;
			}
			bool flag3 = numberFormat.CurrencyPositivePattern % 2 == 0;
			bool flag4 = numberFormat.PercentPositivePattern <= 1;
			int num4 = 0;
			if (numericFormatBasis != null && -1 != numericFormatBasis.IndexOf(numberFormat.NumberDecimalSeparator, StringComparison.Ordinal))
			{
				int num5 = numericFormatBasis.LastIndexOf(numberFormat.NumberDecimalSeparator, StringComparison.Ordinal);
				if (-1 != num5 && num5 < numericFormatBasis.Length - 1)
				{
					num4 = numericFormatBasis.Length - 1 - num5 - num3;
					if (isPercentage && flag4)
					{
						num4--;
					}
				}
			}
			excelNumericFormat = string.Empty;
			if (string.Compare(text, "\\+\\+", StringComparison.Ordinal) != 0)
			{
				int[] numberGroupSizes = numberFormat.NumberGroupSizes;
				foreach (int totalWidth in numberGroupSizes)
				{
					if (!string.IsNullOrEmpty(excelNumericFormat))
					{
						excelNumericFormat = "," + excelNumericFormat;
					}
					excelNumericFormat = string.Empty.PadRight(totalWidth, '#') + excelNumericFormat;
				}
				if (!string.IsNullOrEmpty(excelNumericFormat))
				{
					excelNumericFormat = "," + excelNumericFormat;
				}
				excelNumericFormat = "#" + excelNumericFormat;
				if (excelNumericFormat.Length > 1)
				{
					excelNumericFormat = excelNumericFormat.Substring(0, excelNumericFormat.Length - 1) + "0";
				}
				else
				{
					excelNumericFormat = "0";
				}
				if (num4 > 0)
				{
					excelNumericFormat += ".";
					excelNumericFormat += string.Empty.PadRight(num4, '0');
				}
			}
			if (numericFormatApplicationSettings != null && !numericFormatApplicationSettings.IsGridDisplayElementVarianceOrScore && numericFormatApplicationSettings.CellOverrideFormatSettings != null && (!string.IsNullOrEmpty(numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextLeft) || !string.IsNullOrEmpty(numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextRight)))
			{
				excelNumericFormat = text + excelNumericFormat + text2;
				excelNumericFormat = EscapeSymbolText(numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextLeft) + excelNumericFormat + EscapeSymbolText(numericFormatApplicationSettings.CellOverrideFormatSettings.AdditionalTextRight);
			}
			else
			{
				if (flag2)
				{
					if (flag3)
					{
						excelNumericFormat = numberFormat.CurrencySymbol + excelNumericFormat;
					}
					else
					{
						excelNumericFormat += numberFormat.CurrencySymbol;
					}
				}
				if (isPercentage)
				{
					if (flag4)
					{
						excelNumericFormat += numberFormat.PercentSymbol;
					}
					else
					{
						excelNumericFormat = numberFormat.PercentSymbol + excelNumericFormat;
					}
				}
				excelNumericFormat = text + excelNumericFormat + text2;
			}
			if (string.Compare(text, "\\+\\+", StringComparison.Ordinal) == 0)
			{
				excelNumericFormat = excelNumericFormat + ";" + excelNumericFormat + ";" + excelNumericFormat;
			}
			else if (!flag)
			{
				excelNumericFormat = excelNumericFormat + "_);" + excelNumericFormat;
			}
		}
		catch
		{
			excelNumericFormat = null;
			isPercentage = false;
		}
	}

	internal static Rectangle ConvertCoordinatesToRectangle(string coordinates)
	{
		try
		{
			int[] array = new int[4];
			string[] array2 = coordinates.Split(",".ToCharArray());
			if (array2.GetLength(0) != 4)
			{
				throw new ArgumentException();
			}
			for (int i = 0; i < 4; i++)
			{
				array[i] = Convert.ToInt32(array2[i], CultureInfo.InvariantCulture);
				if (array[i] < 1)
				{
					array[i] = 1;
				}
			}
			int num = array[1];
			if (num > array[3])
			{
				num = array[3];
			}
			int num2 = Math.Abs(array[3] - array[1]);
			int num3 = array[0];
			if (num3 > array[2])
			{
				num3 = array[2];
			}
			int num4 = Math.Abs(array[2] - array[0]);
			if (num < 1)
			{
				num = 1;
			}
			if (num > 16384)
			{
				num = 16384;
			}
			if (num3 < 1)
			{
				num3 = 1;
			}
			if (num3 > 1048576)
			{
				num3 = 1048576;
			}
			int num5 = 16384 - num;
			if (num2 > num5)
			{
				num2 = num5;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			int num6 = 1048576 - num3;
			if (num4 > num6)
			{
				num4 = num6;
			}
			if (num4 < 0)
			{
				num4 = 0;
			}
			return new Rectangle(num, num3, num2, num4);
		}
		catch
		{
			return Rectangle.Empty;
		}
	}

	internal static Rectangle DetermineExtents(List<GridItemReference> gridItems)
	{
		if (gridItems == null)
		{
			return Rectangle.Empty;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (GridItemReference gridItem in gridItems)
		{
			if (gridItem.Range.IsEmpty)
			{
				continue;
			}
			if (num == 0 || num2 == 0 || num3 == 0 || num4 == 0)
			{
				num = gridItem.Range.Left;
				num2 = gridItem.Range.Right;
				num3 = gridItem.Range.Top;
				num4 = gridItem.Range.Bottom;
				continue;
			}
			if (num > gridItem.Range.Left)
			{
				num = gridItem.Range.Left;
			}
			if (num2 < gridItem.Range.Right)
			{
				num2 = gridItem.Range.Right;
			}
			if (num3 > gridItem.Range.Top)
			{
				num3 = gridItem.Range.Top;
			}
			if (num4 < gridItem.Range.Bottom)
			{
				num4 = gridItem.Range.Bottom;
			}
		}
		return new Rectangle(num, num3, num2 - num, num4 - num3);
	}

	internal static float EstimateExcelColumnWidth(float pixels)
	{
		return pixels * 0.16765f;
	}

	internal static float EstimateExcelRowHeight(float pixels)
	{
		return pixels * 0.75f;
	}

	internal static float EstimatePixelsFromExcelColumnWidth(float excelColumnWidth)
	{
		return excelColumnWidth / 0.16765f;
	}

	internal static float EstimatePixelsFromExcelRowHeight(float excelRowHeight)
	{
		return excelRowHeight / 0.75f;
	}

	internal static GridItemReference[] ExtractGridItems(PrimitiveGrid grid)
	{
		if (grid == null)
		{
			return new GridItemReference[0];
		}
		List<GridItemReference> list = new List<GridItemReference>();
		if (grid.Cells != null)
		{
			foreach (GridCellRendering cell in grid.Cells)
			{
				if (cell == null || cell.Elements == null)
				{
					continue;
				}
				GridDisplayElementRendering[] elements = cell.Elements;
				foreach (GridDisplayElementRendering gridDisplayElementRendering in elements)
				{
					if (gridDisplayElementRendering != null && gridDisplayElementRendering.Range != null)
					{
						GridItemReference gridItemReference = new GridItemReference();
						gridItemReference.NumericFormat = cell.NumericFormat;
						gridItemReference.Range = ConvertCoordinatesToRectangle(gridDisplayElementRendering.Range.Coordinates);
						gridItemReference.UnderlyingElement = gridDisplayElementRendering;
						if (!gridItemReference.Range.IsEmpty)
						{
							list.Add(gridItemReference);
						}
					}
				}
			}
		}
		ExtractGridItems(grid.ColumnHeaders, list);
		if (grid.RowHeaders != null)
		{
			RowHeader[] rowHeaders = grid.RowHeaders;
			foreach (RowHeader rowHeader in rowHeaders)
			{
				if (rowHeader != null && rowHeader.Range != null)
				{
					GridItemReference gridItemReference2 = new GridItemReference();
					gridItemReference2.Range = ConvertCoordinatesToRectangle(rowHeader.Range.Coordinates);
					gridItemReference2.UnderlyingElement = rowHeader;
					if (!gridItemReference2.Range.IsEmpty)
					{
						list.Add(gridItemReference2);
					}
				}
			}
		}
		if (grid.GridHeaders != null)
		{
			CellRange[] gridHeaders = grid.GridHeaders;
			foreach (CellRange cellRange in gridHeaders)
			{
				if (cellRange != null)
				{
					GridItemReference gridItemReference3 = new GridItemReference();
					gridItemReference3.Range = ConvertCoordinatesToRectangle(cellRange.Coordinates);
					gridItemReference3.UnderlyingElement = cellRange;
					if (!gridItemReference3.Range.IsEmpty)
					{
						list.Add(gridItemReference3);
					}
				}
			}
		}
		return list.ToArray();
	}

	private static void ExtractGridItems(ColumnHeaderNode[] columnHeaders, List<GridItemReference> items)
	{
		if (columnHeaders == null || items == null)
		{
			return;
		}
		foreach (ColumnHeaderNode columnHeaderNode in columnHeaders)
		{
			if (columnHeaderNode == null)
			{
				continue;
			}
			if (columnHeaderNode.ChildHeaderGrouping != null)
			{
				GridItemReference gridItemReference = new GridItemReference();
				gridItemReference.Range = ConvertCoordinatesToRectangle(columnHeaderNode.ChildHeaderGrouping.Coordinates);
				gridItemReference.UnderlyingElement = columnHeaderNode.ChildHeaderGrouping;
				if (!gridItemReference.Range.IsEmpty)
				{
					items.Add(gridItemReference);
				}
			}
			if (columnHeaderNode.Range != null)
			{
				GridItemReference gridItemReference2 = new GridItemReference();
				gridItemReference2.Range = ConvertCoordinatesToRectangle(columnHeaderNode.Range.Coordinates);
				gridItemReference2.UnderlyingElement = columnHeaderNode.Range;
				if (!gridItemReference2.Range.IsEmpty)
				{
					items.Add(gridItemReference2);
				}
			}
			ExtractGridItems(columnHeaderNode.Children, items);
		}
	}

	internal static string GetExcelAlphaColumn(int column)
	{
		if (column < 1)
		{
			column = 1;
		}
		if (column > 16384)
		{
			column = 16384;
		}
		string text = string.Empty;
		int[] array = new int[3]
		{
			column / 676,
			column % 676 / 26,
			column % 26
		};
		for (int num = array.GetLength(0) - 1; num > 0; num--)
		{
			if (array[num] < 1)
			{
				int num2 = num - 1;
				array[num] = 26;
				array[num2]--;
			}
		}
		int num3 = 0;
		num3 = ((column <= 702) ? ((column > 26) ? 1 : 2) : 0);
		for (int i = num3; i < array.GetLength(0); i++)
		{
			text += Convert.ToChar(Convert.ToByte(array[i] + 64));
		}
		return text;
	}

	internal static string GetExcelAlphaCoordinates(Rectangle coordinates)
	{
		int top = coordinates.Top;
		int bottom = coordinates.Bottom;
		int left = coordinates.Left;
		int right = coordinates.Right;
		return GetExcelAlphaCoordinates(top, left) + ":" + GetExcelAlphaCoordinates(bottom, right);
	}

	internal static string GetExcelAlphaCoordinates(int row, int column)
	{
		if (row < 1)
		{
			row = 1;
		}
		if (row > 1048576)
		{
			row = 1048576;
		}
		if (column < 1)
		{
			column = 1;
		}
		if (column > 16384)
		{
			column = 16384;
		}
		return GetExcelAlphaColumn(column) + row.ToString(CultureInfo.InvariantCulture);
	}

	private static void CopyStream(Stream source, Stream target)
	{
		if (target.Length < source.Length)
		{
			target.SetLength(source.Length);
		}
		byte[] buffer = new byte[4096];
		int num = 0;
		while ((num = source.Read(buffer, 0, 4096)) > 0)
		{
			target.Write(buffer, 0, num);
		}
		if (target.Length > source.Length)
		{
			target.SetLength(source.Length);
		}
	}

	private static string EscapeSymbolText(string symbolText)
	{
		if (string.IsNullOrEmpty(symbolText))
		{
			return null;
		}
		string text = string.Empty;
		for (int i = 0; i < symbolText.Length; i++)
		{
			text += "\\";
			text += symbolText.Substring(i, 1);
		}
		return text;
	}

	private static byte[] ExportToExcel(PackageInstruction[] instructions, NameValueCollection hyperlinkInfo)
	{
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Expected O, but got Unknown
		XmlTempFilePackageInstruction xmlTempFilePackageInstruction = null;
		try
		{
			if (instructions == null)
			{
				return null;
			}
			byte[] array = null;
			using (new RevertToSelfHelper(revert: true))
			{
				string path = Guid.NewGuid().ToString("n") + ".xlsx";
				string text = Path.Combine(Path.GetTempPath(), path);
				Stream manifestResourceStream = typeof(NativeExport).Assembly.GetManifestResourceStream("Microsoft.PerformancePoint.Scorecards.ServerCommon.Resources.StandardTemplate.xlsx");
				int num = Convert.ToInt32(manifestResourceStream.Length);
				byte[] array2 = new byte[num];
				manifestResourceStream.Read(array2, 0, num);
				manifestResourceStream.Close();
				FileStream fileStream = new FileStream(text, FileMode.Create);
				fileStream.Write(array2, 0, array2.GetLength(0));
				fileStream.Flush();
				fileStream.Close();
				Uri uri = null;
				Uri uri2 = null;
				List<MediaPackageInstruction> list = new List<MediaPackageInstruction>();
				foreach (PackageInstruction packageInstruction in instructions)
				{
					if (packageInstruction == null || !(null != packageInstruction.TargetUri))
					{
						continue;
					}
					if (packageInstruction is XmlTempFilePackageInstruction && packageInstruction.TargetUri.ToString().EndsWith("sheet1.xml", StringComparison.OrdinalIgnoreCase))
					{
						xmlTempFilePackageInstruction = packageInstruction as XmlTempFilePackageInstruction;
					}
					if (packageInstruction is MediaPackageInstruction)
					{
						list.Add((MediaPackageInstruction)packageInstruction);
						continue;
					}
					try
					{
						if (packageInstruction.TargetUri.ToString().EndsWith("sheet1.xml", StringComparison.OrdinalIgnoreCase))
						{
							uri2 = packageInstruction.TargetUri;
						}
					}
					catch
					{
					}
					using Package package = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
					PackagePart packagePart = null;
					packagePart = ((!packageInstruction.CreateNew) ? package.GetPart(packageInstruction.TargetUri) : package.CreatePart(packageInstruction.TargetUri, packageInstruction.ContentType));
					if (packageInstruction.TargetUri.ToString().EndsWith("drawing1.xml", StringComparison.OrdinalIgnoreCase))
					{
						uri = packageInstruction.TargetUri;
					}
					packageInstruction.Save(packagePart.GetStream());
					package.Flush();
					package.Close();
				}
				if (null != uri2 && null != uri)
				{
					using Package package2 = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
					string uriString = uri.ToString().Replace("/xl/drawings/", "../drawings/");
					PackagePart part = package2.GetPart(uri2);
					part.CreateRelationship(new Uri(uriString, UriKind.Relative), TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing", "rId2");
					package2.Flush();
					package2.Close();
				}
				if (null != uri)
				{
					foreach (MediaPackageInstruction item in list)
					{
						using Package package3 = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
						PackagePart packagePart2 = package3.CreatePart(item.TargetUri, item.ContentType);
						item.Save(packagePart2.GetStream());
						package3.Flush();
						string uriString2 = item.TargetUri.ToString().Replace("/xl/media/", "../media/");
						PackagePart part2 = package3.GetPart(uri);
						Uri uri3 = item.TargetUri;
						if (!uri3.IsAbsoluteUri)
						{
							uri3 = new Uri(uriString2, UriKind.Relative);
						}
						part2.CreateRelationship(uri3, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", item.SharedImageId);
						package3.Flush();
						package3.Close();
					}
				}
				try
				{
					if (hyperlinkInfo != null && hyperlinkInfo.Count > 0)
					{
						using Package package4 = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
						PackagePart part3 = package4.GetPart(new Uri("/xl/worksheets/sheet1.xml", UriKind.Relative));
						Stream stream = part3.GetStream();
						StreamReader streamReader = new StreamReader(stream);
						string text2 = streamReader.ReadToEnd();
						streamReader.Close();
						stream.Close();
						string empty = string.Empty;
						int num2 = 3;
						empty += "<hyperlinks>";
						foreach (string key in hyperlinkInfo.Keys)
						{
							string uriString3 = hyperlinkInfo[key];
							string text4 = "rId" + num2.ToString(CultureInfo.InvariantCulture);
							num2++;
							part3.CreateRelationship(new Uri(uriString3, UriKind.Absolute), TargetMode.External, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", text4);
							string text5 = empty;
							empty = text5 + "<hyperlink ref=\"" + key + "\" r:id=\"" + text4 + "\" />";
						}
						empty += "</hyperlinks>";
						text2 = text2.Replace("<pageMargins", empty + "<pageMargins");
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlReader reader = XmlReader.Create(new StringReader(text2)))
						{
							xmlDocument.Load(reader);
						}
						MemoryStream memoryStream = new MemoryStream();
						xmlDocument.Save(memoryStream);
						memoryStream.Position = 0L;
						CopyStream(memoryStream, part3.GetStream());
						memoryStream.Close();
						package4.Flush();
						package4.Close();
					}
				}
				catch
				{
				}
				int num3 = Convert.ToInt32(new FileInfo(text).Length);
				array = new byte[num3];
				FileStream fileStream2 = new FileStream(text, FileMode.Open, FileAccess.Read);
				fileStream2.Read(array, 0, num3);
				fileStream2.Close();
				new FileInfo(text).Delete();
			}
			return array;
		}
		catch (ApplicationException ex)
		{
			if (xmlTempFilePackageInstruction != null && !string.IsNullOrEmpty(ex.Message) && (ex.Message.Contains("0x80070005") || ex.Message.Contains("E_ACCESSDENIED")))
			{
				Exception ex2 = ex;
				if (xmlTempFilePackageInstruction.TotalBytesRead > 0)
				{
					ex2 = (Exception)new BpmException(string.Format(CultureInfo.CurrentCulture, ServerCommonResources.GetString("ErrorStreamingToMetroAfterBytesWritten"), new object[1] { xmlTempFilePackageInstruction.TotalBytesRead }), (Exception)ex);
				}
				GridTooLargeForExportToExcelException ex3 = new GridTooLargeForExportToExcelException(ServerCommonResources.GetString("ErrorGridTooLargeForExportToExcel"), ex2);
				ex3.NumberOfBytesSuccessfullyAssembled = xmlTempFilePackageInstruction.TotalBytesRead;
				throw ex3;
			}
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
		catch (Exception ex4)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex4, (ErrorCode)20400);
			throw;
		}
	}

	private static byte[] ExportToPowerPoint(PackageInstruction[] instructions, NameValueCollection hyperlinkInfo, int firstHyperlinkRelationshipId)
	{
		try
		{
			if (instructions == null)
			{
				return null;
			}
			byte[] array = null;
			using (new RevertToSelfHelper(revert: true))
			{
				string path = Guid.NewGuid().ToString("n") + ".pptx";
				string text = Path.Combine(Path.GetTempPath(), path);
				Stream manifestResourceStream = typeof(NativeExport).Assembly.GetManifestResourceStream("Microsoft.PerformancePoint.Scorecards.ServerCommon.Resources.PresentationTemplate.pptx");
				int num = Convert.ToInt32(manifestResourceStream.Length);
				byte[] array2 = new byte[num];
				manifestResourceStream.Read(array2, 0, num);
				manifestResourceStream.Close();
				FileStream fileStream = new FileStream(text, FileMode.Create);
				fileStream.Write(array2, 0, array2.GetLength(0));
				fileStream.Flush();
				fileStream.Close();
				Uri uri = null;
				List<MediaPackageInstruction> list = new List<MediaPackageInstruction>();
				foreach (PackageInstruction packageInstruction in instructions)
				{
					if (packageInstruction == null || !(null != packageInstruction.TargetUri))
					{
						continue;
					}
					if (packageInstruction is MediaPackageInstruction)
					{
						list.Add((MediaPackageInstruction)packageInstruction);
						continue;
					}
					try
					{
						if (packageInstruction.TargetUri.ToString().EndsWith("slide1.xml", StringComparison.OrdinalIgnoreCase))
						{
							uri = packageInstruction.TargetUri;
						}
					}
					catch
					{
					}
					using Package package = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
					PackagePart packagePart = null;
					packagePart = ((!packageInstruction.CreateNew) ? package.GetPart(packageInstruction.TargetUri) : package.CreatePart(packageInstruction.TargetUri, packageInstruction.ContentType));
					packageInstruction.Save(packagePart.GetStream());
					package.Flush();
					package.Close();
				}
				if (null != uri)
				{
					foreach (MediaPackageInstruction item in list)
					{
						using Package package2 = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
						PackagePart packagePart2 = package2.CreatePart(item.TargetUri, item.ContentType);
						item.Save(packagePart2.GetStream());
						package2.Flush();
						string uriString = item.TargetUri.ToString().Replace("/ppt/media/", "../media/");
						PackagePart part = package2.GetPart(uri);
						Uri uri2 = item.TargetUri;
						if (!uri2.IsAbsoluteUri)
						{
							uri2 = new Uri(uriString, UriKind.Relative);
						}
						part.CreateRelationship(uri2, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", item.SharedImageId);
						package2.Flush();
						package2.Close();
					}
				}
				try
				{
					if (hyperlinkInfo != null && hyperlinkInfo.Count > 0)
					{
						using Package package3 = Package.Open(text, FileMode.Open, FileAccess.ReadWrite);
						PackagePart part2 = package3.GetPart(new Uri("/ppt/slides/slide1.xml", UriKind.Relative));
						int num2 = firstHyperlinkRelationshipId;
						foreach (string key in hyperlinkInfo.Keys)
						{
							string uriString2 = hyperlinkInfo[key];
							string id = "rId" + num2.ToString(CultureInfo.InvariantCulture);
							num2++;
							part2.CreateRelationship(new Uri(uriString2, UriKind.Absolute), TargetMode.External, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", id);
						}
						package3.Flush();
						package3.Close();
					}
				}
				catch
				{
				}
				int num3 = Convert.ToInt32(new FileInfo(text).Length);
				array = new byte[num3];
				FileStream fileStream2 = new FileStream(text, FileMode.Open, FileAccess.Read);
				fileStream2.Read(array, 0, num3);
				fileStream2.Close();
				new FileInfo(text).Delete();
			}
			return array;
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	private static void SafeCleanup(List<string> tempFilePaths)
	{
		if (tempFilePaths == null)
		{
			return;
		}
		using (new RevertToSelfHelper(revert: true))
		{
			foreach (string tempFilePath in tempFilePaths)
			{
				if (string.IsNullOrEmpty(tempFilePath))
				{
					continue;
				}
				try
				{
					FileInfo fileInfo = new FileInfo(tempFilePath);
					if (fileInfo.Exists)
					{
						fileInfo.Delete();
					}
				}
				catch
				{
				}
			}
		}
	}
}
