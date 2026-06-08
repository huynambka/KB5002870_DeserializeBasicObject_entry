using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ExportGridExcelPage : PJWebPage
{
	[DataContract]
	protected class GridPaneData
	{
		[DataMember]
		public string[][] matrix { get; set; }

		[DataMember]
		public int height { get; set; }

		[DataMember]
		public int width { get; set; }
	}

	[DataContract]
	protected class GridData
	{
		[DataMember]
		public GridPaneData gridPaneData { get; set; }

		[DataMember]
		public string[] gridPaneColumns { get; set; }

		[DataMember]
		public StyleData gridPaneStyleData { get; set; }

		[DataMember]
		public GridPaneData pivotedGridPaneData { get; set; }

		[DataMember]
		public string[] pivotedGridPaneColumns { get; set; }

		[DataMember]
		public StyleData pivotedGridPaneStyleData { get; set; }

		[DataMember]
		public int pivotedGridPaneRowMultiple { get; set; }
	}

	[DataContract]
	protected class CellStyle
	{
		[DataMember]
		public int matrixRow { get; set; }

		[DataMember]
		public int matrixColumn { get; set; }

		[DataMember]
		public string styleText { get; set; }
	}

	[DataContract]
	protected class StyleData
	{
		[DataMember]
		public CellStyle[] cellStyleData { get; set; }
	}

	private Dictionary<int, Dictionary<int, string>> CellStyleLookup = new Dictionary<int, Dictionary<int, string>>();

	protected string GridDataJson { get; set; }

	protected string SheetName { get; set; }

	private void InitCellStyleLookup(StyleData styleData)
	{
		if (styleData == null)
		{
			return;
		}
		CellStyle[] cellStyleData = styleData.cellStyleData;
		foreach (CellStyle cellStyle in cellStyleData)
		{
			if (!CellStyleLookup.ContainsKey(cellStyle.matrixRow))
			{
				CellStyleLookup.Add(cellStyle.matrixRow, new Dictionary<int, string>());
			}
			CellStyleLookup[cellStyle.matrixRow].Add(cellStyle.matrixColumn, cellStyle.styleText);
		}
	}

	private static object DeserializeObjectFromJson(string s, Type type)
	{
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type);
		XmlDictionaryReaderQuotas xmlDictionaryReaderQuotas = new XmlDictionaryReaderQuotas();
		xmlDictionaryReaderQuotas.MaxStringContentLength = 65536;
		XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(unicodeEncoding.GetBytes(s), xmlDictionaryReaderQuotas);
		return dataContractJsonSerializer.ReadObject(reader, verifyObjectName: false);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		GridDataJson = ((System.Web.UI.Control)(object)this).Context.Request.Form["gridDataJson"];
		SheetName = ((System.Web.UI.Control)(object)this).Context.Request.Form["sheetName"];
		LogUserEngagement("ExportGridExcel");
		base.PJWebPage_OnLoad(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		HttpResponse response = ((System.Web.UI.Control)(object)this).Page.Response;
		if (string.IsNullOrEmpty(GridDataJson))
		{
			return;
		}
		if (string.IsNullOrEmpty(SheetName))
		{
			SheetName = "Grid";
		}
		GridData gridData = (GridData)DeserializeObjectFromJson(GridDataJson, typeof(GridData));
		InitCellStyleLookup(gridData.gridPaneStyleData);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using SpreadsheetDocument spreadsheetDocument = ElevateToReadPackageOnCreating(memoryStream, SpreadsheetDocumentType.Workbook);
			WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
			workbookPart.Workbook = new Workbook();
			WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
			worksheetPart.Worksheet = new Worksheet(new SheetData());
			Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
			Sheet sheet = new Sheet();
			sheet.Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart);
			sheet.SheetId = 1u;
			sheet.Name = SheetName;
			Sheet sheet2 = sheet;
			sheets.Append(sheet2);
			SheetData firstChild = worksheetPart.Worksheet.GetFirstChild<SheetData>();
			WriteTable(firstChild, gridData);
			workbookPart.Workbook.Save();
			spreadsheetDocument.Close();
			ResetResponseHeadersForExcel(response);
			memoryStream.WriteTo(response.OutputStream);
		}
		response.End();
	}

	private SpreadsheetDocument ElevateToReadPackageOnCreating(MemoryStream memoryStream, SpreadsheetDocumentType documentType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SpreadsheetDocument result = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			result = SpreadsheetDocument.Create((Stream)memoryStream, documentType);
		});
		return result;
	}

	private void ResetResponseHeadersForExcel(HttpResponse response)
	{
		response.Clear();
		response.ClearHeaders();
		response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		response.ContentEncoding = Encoding.Unicode;
		response.AddHeader("content-disposition", "attachment;filename=" + HttpUtility.UrlEncode(SheetName + ".xlsx"));
		response.Expires = 0;
	}

	private void WriteTable(OpenXmlCompositeElement parent, GridData gridData)
	{
		WriteTableHeader(parent, gridData);
		WriteTableContents(parent, gridData);
	}

	private void WriteTableHeader(OpenXmlCompositeElement parent, GridData gridData)
	{
		Row row = new Row();
		parent.Append(row);
		for (int i = 0; i < gridData.gridPaneColumns.Length; i++)
		{
			Cell cell = new Cell();
			cell.CellValue = new CellValue(gridData.gridPaneColumns[i]);
			cell.DataType = new EnumValue<CellValues>(CellValues.String);
			row.Append(cell);
		}
		if (gridData.pivotedGridPaneColumns != null)
		{
			for (int j = 0; j < gridData.pivotedGridPaneColumns.Length; j++)
			{
				Cell cell2 = new Cell();
				cell2.CellValue = new CellValue(gridData.pivotedGridPaneColumns[j]);
				cell2.DataType = new EnumValue<CellValues>(CellValues.String);
				row.Append(cell2);
			}
		}
	}

	private void WriteTableContents(OpenXmlCompositeElement parent, GridData gridData)
	{
		int num = ((gridData.pivotedGridPaneData == null) ? 1 : gridData.pivotedGridPaneRowMultiple);
		for (int i = 0; i < gridData.gridPaneData.height; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Row row = new Row();
				parent.Append(row);
				for (int k = 0; k < gridData.gridPaneColumns.Length; k++)
				{
					Cell cell = new Cell();
					if (j == 0)
					{
						cell.CellValue = new CellValue(gridData.gridPaneData.matrix[i][k]);
						cell.DataType = new EnumValue<CellValues>(CellValues.String);
					}
					row.Append(cell);
				}
				if (gridData.pivotedGridPaneData != null)
				{
					for (int l = 0; l < gridData.pivotedGridPaneColumns.Length; l++)
					{
						Cell cell2 = new Cell();
						cell2.CellValue = new CellValue(gridData.pivotedGridPaneData.matrix[i * num + j][l]);
						cell2.DataType = new EnumValue<CellValues>(CellValues.String);
						row.Append(cell2);
					}
				}
			}
		}
	}
}
