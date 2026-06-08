using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ExportExcel : IXMLGridRendering
{
	private const string DefaultFileName = "Book1";

	private const string DefaultSheetName = "Sheet{0}";

	protected XmlGrid _grid;

	protected XmlGridRowCollection _rows;

	private string _fileName;

	private string _sheetName;

	public virtual bool PreRenderGrid => false;

	protected virtual bool DisplayGroupColumns => true;

	public ExportExcel(string fileName)
	{
		_fileName = (string.IsNullOrWhiteSpace(fileName) ? "Book1" : fileName);
		_sheetName = (string.IsNullOrWhiteSpace(fileName) ? PJUtility.FormatString("Sheet{0}", 1) : fileName);
	}

	public virtual void BuildResponse(XmlGrid sender, XmlGridRowCollection rows)
	{
		_grid = sender;
		_rows = rows;
	}

	public virtual bool RenderCell(XmlGridRow row, XmlGridColumn col)
	{
		return true;
	}

	protected virtual void WriteExtraHeaders(Row headerRow)
	{
	}

	protected virtual void WriteExtraColumns(Row spreadsheetRow, XmlGridRow row)
	{
	}

	public virtual void OverrideCellProperties(XmlGridRow row, XmlGridColumn col, ref string cellstyle, ref string cellhref, ref string datatype, ref string data)
	{
	}

	public void RenderMultipleGrids(HttpResponse response, IEnumerable<KeyValuePair<string, XmlGrid>> grids)
	{
		uint num = 1u;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create((Stream)memoryStream, SpreadsheetDocumentType.Workbook))
			{
				WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
				workbookPart.Workbook = new Workbook();
				Sheets sheets = new Sheets();
				foreach (KeyValuePair<string, XmlGrid> grid in grids)
				{
					string text = (string.IsNullOrEmpty(grid.Key) ? PJUtility.FormatString("Sheet{0}", num) : grid.Key);
					SheetData sheetData = new SheetData();
					XmlGrid value = grid.Value;
					WriteWorksheet(sheetData, text, value, value.Rows);
					Worksheet worksheet = new Worksheet();
					worksheet.Append(sheetData);
					string text2 = string.Format(CultureInfo.InvariantCulture, "rId{0}", new object[1] { num });
					WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>(text2);
					worksheetPart.Worksheet = worksheet;
					Sheet sheet = new Sheet();
					sheet.Name = text;
					sheet.SheetId = num;
					sheet.Id = text2;
					Sheet sheet2 = sheet;
					sheets.Append(sheet2);
					num++;
				}
				workbookPart.Workbook.Append(sheets);
				workbookPart.Workbook.Save();
			}
			ResetResponseHeadersForExcel(response, _fileName);
			memoryStream.WriteTo(response.OutputStream);
		}
		response.End();
	}

	public void Render(HtmlTextWriter writer)
	{
		HttpResponse response = _grid.Page.Response;
		RenderMultipleGrids(response, new KeyValuePair<string, XmlGrid>[1]
		{
			new KeyValuePair<string, XmlGrid>(_sheetName, _grid)
		});
	}

	private static void ResetResponseHeadersForExcel(HttpResponse response, string fileName)
	{
		response.Clear();
		response.ClearHeaders();
		response.ContentType = "application/vnd.ms-excel";
		response.ContentEncoding = Encoding.Unicode;
		response.AddHeader("content-disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName + ".xlsx"));
		response.Expires = 0;
	}

	private void WriteWorksheet(OpenXmlCompositeElement parent, string sheetName, XmlGrid grid, XmlGridRowCollection rows)
	{
		Row row = new Row();
		parent.Append(row);
		if (DisplayGroupColumns && grid.GridStructure.GroupColumns.Count > 0)
		{
			foreach (XmlGridGroupColumn groupColumn in grid.GridStructure.GroupColumns)
			{
				_ = groupColumn;
				Cell cell = new Cell();
				cell.CellValue = new CellValue(PJUtility.GetLocalizedString("WEBPARTS_PWAPART_CM_GROUP_TEXT"));
				cell.DataType = new EnumValue<CellValues>(CellValues.String);
				row.Append(cell);
			}
		}
		for (int i = 0; i < grid.GridStructure.Columns.Count; i++)
		{
			XmlGridColumn xmlGridColumn = grid.GridStructure.Columns[i];
			if (RenderCell(null, xmlGridColumn))
			{
				if (xmlGridColumn is XmlGridImageColumn && (xmlGridColumn.HeaderText == null || xmlGridColumn.HeaderText.Length == 0))
				{
					Cell cell2 = new Cell();
					cell2.CellValue = new CellValue(PJUtility.GetLocalizedString("SHARED_STATUS_IMAGE_COLUMN_HEAD_TEXT"));
					cell2.DataType = new EnumValue<CellValues>(CellValues.String);
					row.Append(cell2);
				}
				else
				{
					Cell cell3 = new Cell();
					cell3.CellValue = new CellValue(xmlGridColumn.HeaderText);
					cell3.DataType = new EnumValue<CellValues>(CellValues.String);
					row.Append(cell3);
				}
			}
		}
		WriteExtraHeaders(row);
		if (grid.GridStructure.SortColumns.Count > 0 || grid.GridStructure.GroupColumns.Count > 0)
		{
			rows.Sort(grid.GridStructure.SortColumns.ToArray(), grid.GridStructure.GroupColumns.ToArray());
		}
		foreach (XmlGridRow row3 in rows)
		{
			if (row3.IsGroupHeader)
			{
				continue;
			}
			Row row2 = new Row();
			parent.Append(row2);
			if (DisplayGroupColumns)
			{
				foreach (XmlGridGroupColumn groupColumn2 in grid.GridStructure.GroupColumns)
				{
					Cell cell4 = new Cell();
					cell4.CellValue = new CellValue(row3[groupColumn2.datasrc].ToString());
					cell4.DataType = new EnumValue<CellValues>(CellValues.String);
					row2.Append(cell4);
				}
			}
			for (int j = 0; j < grid.GridStructure.Columns.Count; j++)
			{
				XmlGridColumn col = grid.GridStructure.Columns[j];
				if (RenderCell(row3, col))
				{
					InitCell(row3, col, out var cellstyle, out var cellhref, out var datatype, out var data);
					OverrideCellProperties(row3, col, ref cellstyle, ref cellhref, ref datatype, ref data);
					Cell cell5 = new Cell();
					cell5.CellValue = new CellValue(data);
					cell5.DataType = new EnumValue<CellValues>(CellValues.String);
					row2.Append(cell5);
				}
			}
			WriteExtraColumns(row2, row3);
		}
	}

	private static void InitCell(XmlGridRow row, XmlGridColumn col, out string cellstyle, out string cellhref, out string datatype, out string data)
	{
		if (col is XmlGridImageColumn && col.DataSrc == null)
		{
			datatype = "String";
			cellhref = null;
			cellstyle = null;
			if (col.Tooltip == null)
			{
				data = string.Empty;
			}
			else
			{
				data = col.Tooltip;
			}
			return;
		}
		object obj = row[col.DataSrc];
		if (obj == null || obj is DBNull)
		{
			datatype = "String";
			cellhref = null;
			cellstyle = null;
			data = string.Empty;
		}
		else if (col is XmlGridCheckboxColumn)
		{
			cellstyle = null;
			cellhref = null;
			datatype = "Boolean";
			if (obj is bool)
			{
				data = (((bool)obj) ? "1" : "0");
			}
			else
			{
				data = ((Convert.ToInt32(obj, CultureInfo.InvariantCulture) != 0) ? "1" : "0");
			}
		}
		else if (col is XmlGridDateColumn)
		{
			XmlGridDateColumn xmlGridDateColumn = (XmlGridDateColumn)col;
			cellstyle = "Date";
			cellhref = null;
			datatype = "DateTime";
			data = ((obj is DateTime) ? xmlGridDateColumn.TextConv.Date.ToString((DateTime)obj, DateFormatType.Sortable) : "");
		}
		else if (col is XmlGridLinkColumn)
		{
			cellstyle = "Hyperlink";
			cellhref = PJUtility.FormatString(((XmlGridLinkColumn)col).Url, row.GetColArray());
			datatype = "String";
			data = col.GetRawText(row);
		}
		else if (col is XmlGridNumericColumn)
		{
			cellhref = null;
			XmlGridNumericColumn xmlGridNumericColumn = (XmlGridNumericColumn)col;
			object obj2;
			switch (xmlGridNumericColumn.ConvType)
			{
			case ConversionType.Cost:
				datatype = "String";
				cellstyle = "Numeric";
				obj2 = xmlGridNumericColumn.TextConv.Cost.ToString(Convert.ToDouble(row[col.DataSrc], CultureInfo.InvariantCulture));
				break;
			case ConversionType.Percent:
			case ConversionType.PercentWithDecimals:
				datatype = "Number";
				cellstyle = "Percent";
				obj2 = Convert.ToDouble(row[col.DataSrc], CultureInfo.InvariantCulture) / 100.0;
				break;
			case ConversionType.Number:
				datatype = "Number";
				cellstyle = "Numeric";
				obj2 = Convert.ToDouble(row[col.DataSrc], CultureInfo.InvariantCulture);
				break;
			default:
				datatype = "String";
				cellstyle = "Numeric";
				obj2 = col.GetRawText(row);
				break;
			}
			data = Convert.ToString(obj2, CultureInfo.InvariantCulture);
		}
		else
		{
			cellstyle = null;
			cellhref = null;
			datatype = "String";
			data = col.GetRawText(row);
		}
	}
}
