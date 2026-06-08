using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class OptimizerDashboardQueryInfo : AnalysisDashboardQueryInfo
{
	private OptimizerSolutionDataSet dsSolution;

	private Guid[] constraintCfUids;

	private bool refreshConstraints;

	private IDictionary<Guid, object[]> metricsConstraints;

	private HashSet<Guid> constraintsToRefresh;

	private IDictionary<Guid, int> compareToProjectStatuses;

	private CustomFieldDataSet.CustomFieldsDataTable dtCustomFields;

	protected override IEnumerable<Guid> DeletedProjectUids => from row in dsSolution.SolutionProjects.Rows.OfType<OptimizerSolutionDataSet.SolutionProjectsRow>()
		where row.IsPROJ_NAMENull()
		select row.PROJ_UID;

	public IDictionary<Guid, object[]> MetricsConstraints => metricsConstraints;

	public OptimizerDashboardQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, AnalysisDataSet analysisDataSet, OptimizerSolutionDataSet dsSolution, Guid[] constraintCfUids, bool refreshConstraints, IDictionary<Guid, int> compareToProjectStatuses, CustomFieldDataSet.CustomFieldsDataTable dtCustomFields, LookupTableMultiLangDataSet lookupTableDataSet, TimeSpan utcOffset)
		: base(context, projectUids, filter, lookupTableDataSet, analysisDataSet, utcOffset)
	{
		this.dsSolution = dsSolution;
		this.constraintCfUids = constraintCfUids;
		this.refreshConstraints = refreshConstraints;
		this.compareToProjectStatuses = compareToProjectStatuses;
		this.dtCustomFields = dtCustomFields;
		InitializeConstraints();
	}

	protected override void AddPortfolioColumnsToDataSet(DataSet dataSet)
	{
		DataTable dataTable = dataSet.Tables[Name];
		dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName, dsSolution.SolutionProjects.PRIORITYColumn.DataType));
		dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName, dsSolution.SolutionProjects.STATUSColumn.DataType));
		dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName, dsSolution.SolutionProjects.FORCE_ALIAS_LT_STRUCT_UIDColumn.DataType));
		Guid sOLUTION_UID = dsSolution.Solution[0].SOLUTION_UID;
		constraintsToRefresh = (refreshConstraints ? new HashSet<Guid>(constraintCfUids) : new HashSet<Guid>());
		if (constraintCfUids.Length == 0)
		{
			foreach (OptimizerSolutionDataSet.SolutionConstraintsRow row in dsSolution.SolutionConstraints.Rows)
			{
				DataColumn dataColumn = new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix + row.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture), dsSolution.SolutionConstraintValues.NUM_VALUEColumn.DataType);
				dataColumn.Caption = (row.IsMD_PROP_NAMENull() ? PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", base.Context.LanguageCulture) : row.MD_PROP_NAME);
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = dataTable.Columns[row.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture)];
				if (dataColumn2 != null)
				{
					dataTable.Columns.Remove(dataColumn2);
				}
			}
		}
		else
		{
			for (int i = 0; i < constraintCfUids.Length; i++)
			{
				OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow2 = dsSolution.SolutionConstraints.FindBySOLUTION_UIDMD_PROP_UID(sOLUTION_UID, constraintCfUids[i]);
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtCustomFields.FindByMD_PROP_UID(constraintCfUids[i]);
				if (customFieldsRow != null && customFieldsRow.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
				{
					DataColumn dataColumn3 = new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix + constraintCfUids[i].ToString(string.Empty, CultureInfo.InvariantCulture), typeof(decimal));
					dataColumn3.Caption = customFieldsRow.MD_PROP_NAME;
					dataTable.Columns.Add(dataColumn3);
					if (solutionConstraintsRow2 == null)
					{
						constraintsToRefresh.Add(constraintCfUids[i]);
					}
				}
				else if (customFieldsRow == null && solutionConstraintsRow2 != null)
				{
					DataColumn dataColumn4 = new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix + constraintCfUids[i].ToString(string.Empty, CultureInfo.InvariantCulture), typeof(decimal));
					dataColumn4.Caption = PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", base.Context.LanguageCulture);
					dataTable.Columns.Add(dataColumn4);
				}
				else
				{
					base.Context.Error.AddGeneralErrorTag(1681289058u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid, null);
				}
				DataColumn dataColumn5 = dataTable.Columns[constraintCfUids[i].ToString(string.Empty, CultureInfo.InvariantCulture)];
				if (dataColumn5 != null)
				{
					dataTable.Columns.Remove(dataColumn5);
				}
			}
		}
		if (compareToProjectStatuses != null)
		{
			dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName, typeof(sbyte)));
		}
	}

	protected override void AddPortfolioColumnValues(DataSet dataSet)
	{
		IDictionary<Guid, IDictionary<Guid, decimal>> dictionary = new Dictionary<Guid, IDictionary<Guid, decimal>>();
		if (constraintsToRefresh.Count > 0)
		{
			dictionary = Optimizer.GetCustomFieldValuesForAnalysisProjects(base.Context, dsSolution.Solution[0].ANALYSIS_UID, constraintsToRefresh.ToArray(), dtCustomFields);
		}
		Guid sOLUTION_UID = dsSolution.Solution[0].SOLUTION_UID;
		foreach (DataRow row in dataSet.Tables[Name].Rows)
		{
			Guid guid = (Guid)row["PROJ_UID"];
			OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow = dsSolution.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, guid);
			row[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] = solutionProjectsRow.PRIORITY * 100.0;
			row[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName] = solutionProjectsRow.STATUS;
			row[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName] = GetForcedLtStructUid(solutionProjectsRow);
			foreach (Guid key in metricsConstraints.Keys)
			{
				OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow = dsSolution.SolutionConstraints.FindBySOLUTION_UIDMD_PROP_UID(sOLUTION_UID, key);
				string columnName = Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix + key.ToString(string.Empty, CultureInfo.InvariantCulture);
				IDictionary<Guid, decimal> value;
				decimal value2;
				if (!constraintsToRefresh.Contains(key))
				{
					row[columnName] = dsSolution.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(sOLUTION_UID, key, guid)?.NUM_VALUE ?? 0m;
				}
				else if (dictionary.TryGetValue(guid, out value) && value.TryGetValue(key, out value2))
				{
					row[columnName] = value2;
					if (solutionConstraintsRow == null)
					{
						metricsConstraints[key][1] = System.Convert.ToDecimal(metricsConstraints[key][1], CultureInfo.InvariantCulture) + value2;
					}
				}
				else
				{
					row[columnName] = 0;
				}
			}
			if (compareToProjectStatuses != null)
			{
				row[Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName] = System.Convert.ToSByte(System.Convert.ToSByte(row[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName], CultureInfo.InvariantCulture) - compareToProjectStatuses[guid]);
			}
		}
		TextConverter textConvForProject = GetTextConvForProject(Guid.Empty);
		foreach (Guid key2 in metricsConstraints.Keys)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtCustomFields.FindByMD_PROP_UID(key2);
			if (customFieldsRow != null && customFieldsRow.MD_PROP_TYPE_ENUM == 9)
			{
				metricsConstraints[key2][1] = textConvForProject.Cost.ToString(metricsConstraints[key2][1]);
			}
			else
			{
				metricsConstraints[key2][1] = textConvForProject.Number.ToString(metricsConstraints[key2][1]);
			}
		}
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		Dictionary<string, FieldDataElement> dictionary = base.BuildFields().ToDictionary((FieldDataElement field) => field.FieldName);
		dictionary.Values.Apply(delegate(FieldDataElement field)
		{
			field.EditMode = (EditMode)0;
		});
		string name = Name;
		dictionary.Add(Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName, new FieldDataElement(name, Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName)
		{
			ConversionType = ConversionType.PercentWithDecimals,
			EditMode = (EditMode)0,
			SendLocalized = true,
			RollupType = RollupType.Sum
		});
		dictionary.Add(Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName, new FieldDataElement(name, Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName)
		{
			ConversionType = ConversionType.Number,
			EditMode = (EditMode)0
		});
		dictionary.Add(Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName, new FieldDataElement(name, Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName)
		{
			ConversionType = ConversionType.Guid,
			EditMode = (EditMode)1,
			SendLocalized = true
		});
		foreach (Guid key2 in metricsConstraints.Keys)
		{
			string text = Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix + key2.ToString(string.Empty, CultureInfo.InvariantCulture);
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtCustomFields.FindByMD_PROP_UID(key2);
			ConversionType value = ((customFieldsRow != null && customFieldsRow.MD_PROP_TYPE_ENUM == 9) ? ConversionType.Cost : ConversionType.Number);
			dictionary.Add(text, new FieldDataElement(name, text)
			{
				ConversionType = value,
				EditMode = (EditMode)3,
				SendLocalized = true,
				RollupType = RollupType.Sum
			});
			string key = key2.ToString(string.Empty, CultureInfo.InvariantCulture);
			if (dictionary.ContainsKey(key))
			{
				dictionary.Remove(key);
			}
		}
		if (compareToProjectStatuses != null)
		{
			dictionary.Add(Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName, new FieldDataElement(name, Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName)
			{
				ConversionType = ConversionType.Number,
				EditMode = (EditMode)0,
				SendLocalized = true
			});
		}
		return dictionary.Values;
	}

	private void InitializeConstraints()
	{
		metricsConstraints = new Dictionary<Guid, object[]>(constraintCfUids.Length);
		if (constraintCfUids.Length == 0)
		{
			foreach (OptimizerSolutionDataSet.SolutionConstraintsRow row in dsSolution.SolutionConstraints.Rows)
			{
				metricsConstraints.Add(row.MD_PROP_UID, new object[2]
				{
					row.IsMD_PROP_NAMENull() ? PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", base.Context.LanguageCulture) : row.MD_PROP_NAME,
					row.MAX_VALUE
				});
			}
			return;
		}
		Guid sOLUTION_UID = dsSolution.Solution[0].SOLUTION_UID;
		for (int i = 0; i < constraintCfUids.Length; i++)
		{
			OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow2 = dsSolution.SolutionConstraints.FindBySOLUTION_UIDMD_PROP_UID(sOLUTION_UID, constraintCfUids[i]);
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtCustomFields.FindByMD_PROP_UID(constraintCfUids[i]);
			if (customFieldsRow != null && customFieldsRow.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
			{
				if (solutionConstraintsRow2 != null)
				{
					metricsConstraints.Add(solutionConstraintsRow2.MD_PROP_UID, new object[2] { solutionConstraintsRow2.MD_PROP_NAME, solutionConstraintsRow2.MAX_VALUE });
				}
				else
				{
					metricsConstraints.Add(customFieldsRow.MD_PROP_UID, new object[2] { customFieldsRow.MD_PROP_NAME, 0 });
				}
			}
			else if (customFieldsRow == null && solutionConstraintsRow2 != null)
			{
				metricsConstraints.Add(solutionConstraintsRow2.MD_PROP_UID, new object[2]
				{
					PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", base.Context.LanguageCulture),
					solutionConstraintsRow2.MAX_VALUE
				});
			}
			else
			{
				base.Context.Error.AddGeneralErrorTag(1731226930u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid, null);
			}
		}
	}

	protected override IEnumerable<GridColumn> InitializeGridColumns(IEnumerable<PWAViewReportField> viewFields)
	{
		IEnumerable<PWAViewReportField> viewFields2 = viewFields.Where((PWAViewReportField field) => !metricsConstraints.ContainsKey(field.FieldUID));
		return base.InitializeGridColumns(viewFields2);
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewManager viewManager, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewManager, viewProperties);
		if (compareToProjectStatuses != null)
		{
			val.GridFieldMap[Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName].AssociateWithLookupTypeInfo(base.MovedStatusLookupTypeInfo);
		}
		val.GridFieldMap[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName].AssociateWithLookupTypeInfo(base.ForcedStatusLookupTypeInfo);
		val.GridFieldMap[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName].PropertyTypeId = ConversionType.String.ToString();
		return val;
	}

	protected override IList<GridColumn> InitializePortfolioGridColumns()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		GridColumn val = new GridColumn();
		val.FieldKey = Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName;
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("OPTIMIZER_PRIORITY_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 75;
		val.IsHidable = false;
		list.Add(val);
		GridColumn val2 = new GridColumn();
		val2.FieldKey = Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName;
		((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("OPTIMIZER_FORCE_STATUS_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val2).Width = 95;
		val2.IsHidable = false;
		list.Add(val2);
		List<GridColumn> list2 = list;
		foreach (DataColumn column in base.MainTable.Columns)
		{
			if (column.ColumnName.StartsWith(Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix, StringComparison.OrdinalIgnoreCase))
			{
				GridColumn val3 = new GridColumn();
				val3.FieldKey = column.ColumnName;
				((BaseGridColumn)val3).Name = column.Caption;
				((BaseGridColumn)val3).Width = 75;
				val3.IsHidable = false;
				list2.Add(val3);
			}
		}
		if (base.MainTable.Columns.Contains(Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName))
		{
			GridColumn val4 = new GridColumn();
			val4.FieldKey = Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName;
			((BaseGridColumn)val4).Name = PSResourceManager.PSI.GetString("OPTIMIZER_MOVED_STATUS_COLUMN_CAPTION", base.Context.LanguageCulture);
			((BaseGridColumn)val4).Width = 75;
			val4.IsHidable = false;
			list2.Add(val4);
		}
		return list2;
	}

	public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
	{
		base.PopulateGroupingRows(gs, nodes);
		foreach (GroupingNode node in nodes)
		{
			GroupBy val = node.Criteria[node.Criteria.Count - 1];
			int num = System.Convert.ToInt32(val.DataValue, CultureInfo.InvariantCulture);
			((HierarchyNode)node).Row[ImportantColumnNames[ImportantColumn.OutlineText]] = ((num == 1) ? PSResourceManager.PSI.GetString("OPTIMIZER_PROJECTS_IN_GROUP_CAPTION", base.Context.LanguageCulture) : PSResourceManager.PSI.GetString("OPTIMIZER_PROJECTS_OUT_GROUP_CAPTION", base.Context.LanguageCulture));
			((HierarchyNode)node).Row["_GRIDROWSTYLEID"] = ((num == 1) ? Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupSelected : Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupUnselected);
		}
	}
}
