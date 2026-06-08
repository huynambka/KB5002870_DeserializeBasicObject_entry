using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class ResourcesHiredQueryInfo : PlannerNonViewQueryInfo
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

	public ResourcesHiredQueryInfo(DataSet dataSet, IPlatformContext context)
		: base(context)
	{
		this.dataSet = dataSet;
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		return new FieldDataElement[8]
		{
			new FieldDataElement(Name, Planner.RowKeyColumnName, sendLocalized: false, ConversionType.Guid),
			new FieldDataElement(Name, Planner.RoleNameColumnName, sendLocalized: true, ConversionType.String),
			new FieldDataElement(Name, "PROJ_NAME", sendLocalized: true, ConversionType.String),
			new FieldDataElement(Name, Planner.StartDateColumnName, sendLocalized: true, ConversionType.Date),
			new FieldDataElement(Name, Planner.EndDateColumnName, sendLocalized: true, ConversionType.Date),
			new FieldDataElement(Name, Planner.ResourceCostColumnName, sendLocalized: true, ConversionType.Cost),
			new FieldDataElement(Name, Planner.ResourceWorkColumnName, sendLocalized: true, ConversionType.Number),
			new FieldDataElement(Name, Planner.StandardRateColumnName, sendLocalized: true, ConversionType.CostRate)
		};
	}

	protected override IEnumerable<GridColumn> InitializeGridColumns()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		GridColumn[] array = (GridColumn[])(object)new GridColumn[7];
		GridColumn val = new GridColumn();
		val.FieldKey = Planner.RoleNameColumnName;
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("PLANNER_ROLE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 200;
		val.IsHidable = false;
		array[0] = val;
		GridColumn val2 = new GridColumn();
		val2.FieldKey = "PROJ_NAME";
		((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PROJ_NAME_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val2).Width = 100;
		val2.IsHidable = false;
		array[1] = val2;
		GridColumn val3 = new GridColumn();
		val3.FieldKey = Planner.StartDateColumnName;
		((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("PLANNER_START_DATE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val3).Width = 75;
		val3.IsHidable = false;
		array[2] = val3;
		GridColumn val4 = new GridColumn();
		val4.FieldKey = Planner.EndDateColumnName;
		((BaseGridColumn)val4).Name = PSResourceManager.PSI.GetString("PLANNER_END_DATE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val4).Width = 75;
		val4.IsHidable = false;
		array[3] = val4;
		GridColumn val5 = new GridColumn();
		val5.FieldKey = Planner.ResourceCostColumnName;
		((BaseGridColumn)val5).Name = PSResourceManager.PSI.GetString("PLANNER_RESOURCE_COST_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val5).Width = 75;
		val5.IsHidable = false;
		array[4] = val5;
		GridColumn val6 = new GridColumn();
		val6.FieldKey = Planner.ResourceWorkColumnName;
		((BaseGridColumn)val6).Name = PSResourceManager.PSI.GetString("PLANNER_RESOURCE_WORK_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val6).Width = 75;
		val6.IsHidable = false;
		array[5] = val6;
		GridColumn val7 = new GridColumn();
		val7.FieldKey = Planner.StandardRateColumnName;
		((BaseGridColumn)val7).Name = PSResourceManager.PSI.GetString("PLANNER_RESOURCE_RATE_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val7).Width = 75;
		val7.IsHidable = false;
		array[6] = val7;
		return array;
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewProperties);
		DataRow dataRow = dataSet.Tables[3].Rows[0];
		TimeScaleClass.TimeScale timeScale = (TimeScaleClass.TimeScale)(byte)dataRow["TIME_SCALE"];
		DateTime startDate = (DateTime)dataRow["HORIZON_START_DATE"];
		DateTime endDate = (DateTime)dataRow["HORIZON_END_DATE"];
		LookupTypeInfo val2 = Optimizer.BuildDateLookupType(startDate, endDate, timeScale, base.Context);
		val.RegisterPropLookupType(val2);
		val.GridFieldMap[Planner.StartDateColumnName].AssociateWithLookupTypeInfo(val2);
		val.GridFieldMap[Planner.EndDateColumnName].AssociateWithLookupTypeInfo(val2);
		return val;
	}

	public override DataSet Query()
	{
		return dataSet;
	}
}
