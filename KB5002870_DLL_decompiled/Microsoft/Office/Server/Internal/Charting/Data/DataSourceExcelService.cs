using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Xml.Serialization;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class DataSourceExcelService : DataSourceBase
{
	private string serviceUrl;

	private string workbookUrl;

	private string rangeName;

	private bool useFirstRowAsColumnNames = true;

	private bool useExcelFormatting;

	[XmlAttribute]
	public string ServiceUrl
	{
		get
		{
			return serviceUrl;
		}
		set
		{
			serviceUrl = value;
		}
	}

	[XmlAttribute]
	public string WorkbookUrl
	{
		get
		{
			return workbookUrl;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !value.StartsWith("http", StringComparison.CurrentCultureIgnoreCase))
			{
				SPSite site = SPContext.Current.Site;
				string text = site.MakeFullUrl(value);
				workbookUrl = text;
			}
			else
			{
				workbookUrl = value;
			}
		}
	}

	[XmlElement]
	public string RangeName
	{
		get
		{
			return rangeName;
		}
		set
		{
			rangeName = value;
		}
	}

	[XmlAttribute]
	public bool UseFirstRowAsColumnNames
	{
		get
		{
			return useFirstRowAsColumnNames;
		}
		set
		{
			useFirstRowAsColumnNames = value;
		}
	}

	[XmlAttribute]
	public bool UseExcelFormatting
	{
		get
		{
			return useExcelFormatting;
		}
		set
		{
			useExcelFormatting = value;
		}
	}

	[XmlIgnore]
	public override IEnumerable Data
	{
		get
		{
			ExcelWebService excelWebService = new ExcelWebService();
			string sessionId = excelWebService.OpenWorkbook(workbookUrl, Thread.CurrentThread.CurrentUICulture.Name, Thread.CurrentThread.CurrentUICulture.Name);
			checked
			{
				try
				{
					object[] rangeA = excelWebService.GetRangeA1(sessionId, string.Empty, rangeName, useExcelFormatting);
					List<List<object>> list = CleanEmptyRows(rangeA);
					DataTable dataTable = GetDataTable(list);
					for (int i = (useFirstRowAsColumnNames ? 1 : 0); i < list.Count; i++)
					{
						List<object> list2 = list[i];
						DataRow dataRow = dataTable.NewRow();
						for (int j = 0; j < list2.Count; j++)
						{
							if (list2[j] != null)
							{
								if (dataTable.Columns[j].DataType == typeof(string))
								{
									list2[j] = ChartDataBindingHelper.TruncateStringData(base.TruncateFields, dataTable.Columns[j].ColumnName, list2[j].ToString());
								}
								dataRow[j] = list2[j];
							}
							else
							{
								dataRow[j] = DBNull.Value;
							}
						}
						dataTable.Rows.Add(dataRow);
					}
					if (base.Parameters.Count > 0)
					{
						DataView dataView = new DataView(dataTable);
						dataView.RowFilter = base.Filter;
						return dataView;
					}
					return dataTable.DefaultView;
				}
				finally
				{
					excelWebService.CloseWorkbook(sessionId);
				}
			}
		}
	}

	[XmlIgnore]
	public override DataTable MetaData
	{
		get
		{
			ExcelWebService excelWebService = new ExcelWebService();
			string sessionId = excelWebService.OpenWorkbook(workbookUrl, Thread.CurrentThread.CurrentUICulture.Name, Thread.CurrentThread.CurrentUICulture.Name);
			try
			{
				object[] rangeA = excelWebService.GetRangeA1(sessionId, string.Empty, rangeName, useExcelFormatting);
				List<List<object>> rowList = CleanEmptyRows(rangeA);
				return GetDataTable(rowList);
			}
			finally
			{
				excelWebService.CloseWorkbook(sessionId);
			}
		}
	}

	private DataTable GetDataTable(List<List<object>> rowList)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = ChartDataBindingHelper.GetCultureInfo();
		if (rowList == null || rowList.Count == 0)
		{
			return dataTable;
		}
		int nonameColumnIndex = 1;
		checked
		{
			if (useFirstRowAsColumnNames)
			{
				List<object> list = rowList[0];
				List<object> list2 = ((rowList.Count > 1) ? rowList[1] : list);
				for (int i = 0; i < list.Count; i++)
				{
					string uniqueColumnName = GetUniqueColumnName(list[i].ToString(), dataTable.Columns, ref nonameColumnIndex);
					object obj = ((i < list2.Count && list2[i] != null) ? list2[i] : list[i]);
					Type type = ((obj != null) ? obj.GetType() : typeof(string));
					dataTable.Columns.Add(uniqueColumnName, type);
				}
			}
			else
			{
				List<object> list3 = rowList[0];
				for (int j = 0; j < list3.Count; j++)
				{
					string uniqueColumnName2 = GetUniqueColumnName("", dataTable.Columns, ref nonameColumnIndex);
					object obj2 = list3[j];
					Type type2 = ((obj2 != null) ? obj2.GetType() : typeof(string));
					dataTable.Columns.Add(uniqueColumnName2, type2);
				}
			}
			return dataTable;
		}
	}

	private static List<List<object>> CleanEmptyRows(object[] rowArray)
	{
		List<List<object>> list = new List<List<object>>();
		for (int i = 0; i < rowArray.Length; i++)
		{
			object[] array = (object[])rowArray[i];
			if (!RowIsEmpty(array))
			{
				List<object> list2 = new List<object>();
				object[] array2 = array;
				foreach (object item in array2)
				{
					list2.Add(item);
				}
				list.Add(list2);
			}
		}
		return list;
	}

	private static bool RowIsEmpty(object[] dataRow)
	{
		foreach (object obj in dataRow)
		{
			if (!CellIsEmpty(obj))
			{
				return false;
			}
		}
		return true;
	}

	private static bool CellIsEmpty(object obj)
	{
		if (!(obj is string text))
		{
			return obj == null;
		}
		return string.IsNullOrEmpty(text.Trim());
	}

	private static string GetUniqueColumnName(string columnName, DataColumnCollection columns, ref int nonameColumnIndex)
	{
		string text = columnName?.Replace(",", "_").Trim();
		if (string.IsNullOrEmpty(text) || columns.IndexOf(text) > -1)
		{
			text = string.Format(CultureInfo.InvariantCulture, "Column{0}", new object[1] { checked(nonameColumnIndex++) });
		}
		return text;
	}
}
