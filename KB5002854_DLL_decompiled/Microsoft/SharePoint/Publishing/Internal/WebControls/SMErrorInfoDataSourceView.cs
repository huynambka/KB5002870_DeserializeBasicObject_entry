using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SMErrorInfoDataSourceView : SMDataSourceView
{
	public override bool CanPage => false;

	public override bool CanSort => false;

	public override bool CanRetrieveTotalRowCount => true;

	internal SMErrorInfoDataSourceView(SMDataSource owner, string name, HttpContext context)
		: base(owner, name, context)
	{
	}

	public override IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		if (!base.OwnerDataSource.IsConfigured)
		{
			return null;
		}
		base.OwnerDataSource.SortExpression = string.Empty;
		base.OwnerDataSource.FilterExpression = string.Empty;
		arguments.AddSupportedCapabilities(DataSourceCapabilities.Sort);
		arguments.AddSupportedCapabilities(DataSourceCapabilities.Page);
		arguments.AddSupportedCapabilities(DataSourceCapabilities.RetrieveTotalRowCount);
		arguments.RaiseUnsupportedCapabilitiesError(this);
		if (arguments.RetrieveTotalRowCount)
		{
			arguments.TotalRowCount = 1;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		foreach (string columnName in base.OwnerDataSource.ColumnDefinitions.ColumnNames)
		{
			string internalName = base.OwnerDataSource.ColumnDefinitions.GetInternalName(columnName);
			Type type = Type.GetType("System.String");
			DataColumn column = new DataColumn(internalName, type);
			dataTable.Columns.Add(column);
		}
		foreach (string columnName2 in base.OwnerDataSource.ColumnDefinitions.ColumnNames)
		{
			DataRow dataRow = dataTable.NewRow();
			string internalName2 = base.OwnerDataSource.ColumnDefinitions.GetInternalName(columnName2);
			dataRow[internalName2] = base.OwnerDataSource.ErrorInfoMessage;
			dataTable.Rows.Add(dataRow);
		}
		return new DataView(dataTable);
	}
}
