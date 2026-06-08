using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

internal class HealthReportView
{
	private CultureInfo m_Locale;

	private string m_ReportName = string.Empty;

	private bool m_HasSetColumn;

	internal CultureInfo Locale
	{
		get
		{
			if (m_Locale != null)
			{
				return m_Locale;
			}
			return CultureInfo.CurrentCulture;
		}
		set
		{
			m_Locale = value;
		}
	}

	internal string DateTimeFormatString
	{
		get
		{
			DateTimeFormatInfo dateTimeFormat = Locale.DateTimeFormat;
			return dateTimeFormat.ShortDatePattern + " " + dateTimeFormat.LongTimePattern;
		}
	}

	public virtual string ReportName
	{
		get
		{
			return m_ReportName;
		}
		set
		{
			m_ReportName = value;
		}
	}

	public virtual void SetGridViewDisplayFields(GridView view)
	{
		view.DataBinding += view_DataBinding;
	}

	private void view_DataBinding(object sender, EventArgs e)
	{
		if (m_HasSetColumn)
		{
			return;
		}
		SPGridView val = (SPGridView)((sender is SPGridView) ? sender : null);
		if (val == null)
		{
			return;
		}
		if (val.DataSourceView is HealthDataSourceView { HealthReportDataTable: not null } healthDataSourceView)
		{
			SPHealthReportCreationData reportCreationData = SPHealthReportFactory.ReportCreationData.GetReportCreationData(((DataSourceView)(object)healthDataSourceView).Name);
			IList<string> columnNames = reportCreationData.ColumnNames;
			int num = 0;
			foreach (DataColumn column in healthDataSourceView.HealthReportDataTable.Columns)
			{
				BoundField boundField = new BoundField();
				boundField.DataField = column.ColumnName;
				boundField.SortExpression = column.ColumnName;
				if (columnNames != null && num < columnNames.Count)
				{
					boundField.HeaderText = columnNames[num++];
				}
				else
				{
					boundField.HeaderText = column.ColumnName;
				}
				if (column.DataType.Equals(typeof(string)))
				{
					boundField.HeaderStyle.CssClass = "ms-vh2-nofilter ms-vh2-gridview";
					boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
				}
				else
				{
					boundField.HeaderStyle.CssClass = "ms-vh2-nofilter-notextalign ms-vh2-gridview";
				}
				((GridView)(object)val).Columns.Add(boundField);
			}
		}
		m_HasSetColumn = true;
	}
}
