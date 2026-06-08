using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class DeficitSurplusQueryInfo : PlannerNonViewQueryInfo
{
	private static readonly IDictionary<ImportantColumn, string> importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.Key,
			Planner.RowKeyColumnName
		},
		{
			ImportantColumn.OutlineText,
			Planner.RoleNameColumnName
		}
	};

	private DataSet dataSet;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnMap;

	public override string Name => dataSet.Tables[0].TableName;

	public DeficitSurplusQueryInfo(DataSet dataSet, IPlatformContext context)
		: base(context)
	{
		this.dataSet = dataSet;
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		return from column in dataSet.Tables[Name].Columns.OfType<DataColumn>()
			where column.ColumnName != "LT_STRUCT_UID"
			select new FieldDataElement(Name, column.ColumnName)
			{
				ConversionType = ((column.ColumnName == Planner.RowKeyColumnName) ? ConversionType.Guid : ((column.ColumnName == Planner.RoleNameColumnName) ? ConversionType.String : ConversionType.Number)),
				SendLocalized = (column.ColumnName != Planner.RowKeyColumnName)
			};
	}

	protected override IEnumerable<GridColumn> InitializeGridColumns()
	{
		return (from column in dataSet.Tables[Name].Columns.OfType<DataColumn>()
			where column.ColumnName != Planner.RowKeyColumnName && column.ColumnName != "LT_STRUCT_UID"
			select column).Select(delegate(DataColumn column)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			GridColumn val = new GridColumn();
			val.FieldKey = column.ColumnName;
			((BaseGridColumn)val).Name = column.Caption;
			((BaseGridColumn)val).Width = ((column.ColumnName == Planner.RoleNameColumnName) ? 200 : 75);
			val.IsHidable = false;
			return val;
		});
	}

	public override DataSet Query()
	{
		return dataSet;
	}
}
