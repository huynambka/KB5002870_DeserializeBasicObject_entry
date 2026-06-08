using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class PrioritiesUsingCustomFieldsQueryInfo : TableQueryInfo
{
	private const string TableName = "AnalysisPriorityData";

	private static readonly IDictionary<ImportantColumn, string> importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.Key,
			"MD_PROP_UID"
		},
		{
			ImportantColumn.OutlineText,
			"MD_PROP_NAME"
		}
	};

	private static readonly FieldDataElement[] fixedFields = new FieldDataElement[5]
	{
		new FieldDataElement("AnalysisPriorityData", "MD_PROP_UID")
		{
			ConversionType = ConversionType.Guid
		},
		new FieldDataElement("AnalysisPriorityData", "MD_PROP_NAME")
		{
			ConversionType = ConversionType.String,
			EditMode = (EditMode)0,
			SendData = false,
			SendLocalized = true
		},
		new FieldDataElement("AnalysisPriorityData", "WEIGHT")
		{
			ConversionType = ConversionType.PercentWithDecimals,
			EditMode = (EditMode)1,
			SendLocalized = true
		},
		new FieldDataElement("AnalysisPriorityData", "MIN_VALUE")
		{
			ConversionType = ConversionType.Number,
			EditMode = (EditMode)1,
			SendLocalized = true
		},
		new FieldDataElement("AnalysisPriorityData", "MAX_VALUE")
		{
			ConversionType = ConversionType.Number,
			EditMode = (EditMode)1,
			SendLocalized = true
		}
	};

	private Guid analysisUid;

	private IEnumerable<Guid> addedCustomFieldUids;

	private HashSet<Guid> removedCustomFieldUids;

	private TextConverter textConverter;

	public override string CostCustomFieldCurrency => new Admin(base.Context).GetServerCurrency();

	public override string CustomFieldTableName => Name;

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "MD_PROP_NAME" });

	public override bool EditingEnabled => true;

	protected override IEnumerable<Entity> Entities => new Entity[0];

	public sealed override IEnumerable<FieldDataElement> Fields => fixedFields;

	public override bool GanttEnabled => false;

	public override bool HierarchyEnabled => false;

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnMap;

	public override bool LinksEnabled => false;

	public override string Name => "AnalysisPriorityData";

	protected override IEnumerable<string> TableNames => new string[0];

	public PrioritiesUsingCustomFieldsQueryInfo(IPlatformContext context, Guid analysisUid, IEnumerable<Guid> addedCustomFieldUids, IEnumerable<Guid> removedCustomFieldUids)
		: base(context, DataStoreEnum.PublishedStore)
	{
		this.analysisUid = analysisUid;
		this.addedCustomFieldUids = addedCustomFieldUids;
		this.removedCustomFieldUids = removedCustomFieldUids.ToSet();
		textConverter = new TextConverter(context);
	}

	public override TextConverter GetTextConvForRecord(DataRow row)
	{
		return textConverter;
	}

	public virtual GridSerializer InitializeGridSerializer(JsGridSerializerArguments gridSerializerArgs, string changesJson)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		TextConverter textConverter = new TextConverter(base.Context);
		textConverter.Configuration.CurrencyCode = CostCustomFieldCurrency;
		gridSerializerArgs.ShowTimeWithDates = false;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(this, null, gridSerializerArgs);
		projectGridSerializerPopulator.EnableChanges(base.Context, ViewConstants.ViewType.NONE, textConverter, changesJson, null);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		GridColumn[] array = (GridColumn[])(object)new GridColumn[4];
		GridColumn val = new GridColumn();
		val.FieldKey = "MD_PROP_NAME";
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("OPTIMIZER_CUSTOM_FIELD_NAME_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 300;
		val.IsHidable = false;
		array[0] = val;
		GridColumn val2 = new GridColumn();
		val2.FieldKey = "WEIGHT";
		((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("OPTIMIZER_CUSTOM_FIELD_WEIGHT_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val2).Width = 100;
		val2.IsHidable = false;
		array[1] = val2;
		GridColumn val3 = new GridColumn();
		val3.FieldKey = "MIN_VALUE";
		((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("OPTIMIZER_CUSTOM_FIELD_MIN_VALUE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val3).Width = 100;
		val3.IsHidable = false;
		array[2] = val3;
		GridColumn val4 = new GridColumn();
		val4.FieldKey = "MAX_VALUE";
		((BaseGridColumn)val4).Name = PSResourceManager.PSI.GetString("OPTIMIZER_CUSTOM_FIELD_MAX_VALUE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val4).Width = 100;
		val4.IsHidable = false;
		array[3] = val4;
		serializer.GridColumns = array;
		return serializer;
	}

	public override DataSet Query()
	{
		AnalysisDataSet analysisDataSet = new Optimizer(base.Context).ReadAnalysis(analysisUid);
		if (removedCustomFieldUids != null && removedCustomFieldUids.Any())
		{
			AnalysisDataSet.AnalysisPriorityDataRow[] enumerable = (from row in analysisDataSet.AnalysisPriorityData.Rows.OfType<AnalysisDataSet.AnalysisPriorityDataRow>()
				where removedCustomFieldUids.Contains(row.MD_PROP_UID)
				select row).ToArray();
			enumerable.Apply(delegate(AnalysisDataSet.AnalysisPriorityDataRow row)
			{
				analysisDataSet.AnalysisPriorityData.RemoveAnalysisPriorityDataRow(row);
			});
		}
		if (addedCustomFieldUids != null && addedCustomFieldUids.Any())
		{
			Guid[] source = (from row in analysisDataSet.AnalysisProjects.Rows.OfType<AnalysisDataSet.AnalysisProjectsRow>()
				select row.PROJ_UID).ToArray();
			Guid[] array = addedCustomFieldUids.ToArray();
			CustomFieldDataSet customFieldDataSet = base.Context.Dal.Operational.CustomField.ReadCustomFields(array);
			ProjectDataSet projectDataSet = base.Context.Dal.Operational.Optimizer.ReadProjects(PSDBUtility.GuidArrayToCommaDelimitedString(source.ToArray()), PSDBUtility.GuidArrayToCommaDelimitedString(array), base.Context.LCID);
			foreach (Guid customFieldUid in addedCustomFieldUids)
			{
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(customFieldUid);
				IEnumerable<ProjectDataSet.ProjectCustomFieldsRow> source2 = projectDataSet.ProjectCustomFields.Rows.OfType<ProjectDataSet.ProjectCustomFieldsRow>();
				Func<ProjectDataSet.ProjectCustomFieldsRow, bool> predicate = (ProjectDataSet.ProjectCustomFieldsRow row) => row.MD_PROP_UID == customFieldUid && !row.IsNUM_VALUENull();
				ProjectDataSet.ProjectCustomFieldsRow[] source3 = source2.Where(predicate).ToArray();
				decimal num = ((customFieldsRow == null || customFieldsRow.MD_PROP_TYPE_ENUM != 9) ? 1 : 100);
				decimal val = (source3.Any() ? (source3.Min((ProjectDataSet.ProjectCustomFieldsRow row) => row.NUM_VALUE) / num) : 0m);
				decimal mAX_VALUE = (source3.Any() ? (source3.Max((ProjectDataSet.ProjectCustomFieldsRow row) => row.NUM_VALUE) / num) : 1m);
				val = Math.Min(val, 0.0m);
				AnalysisDataSet.AnalysisPriorityDataRow analysisPriorityDataRow = analysisDataSet.AnalysisPriorityData.FindByANALYSIS_UIDMD_PROP_UID(analysisUid, customFieldUid);
				if (analysisPriorityDataRow == null)
				{
					analysisPriorityDataRow = analysisDataSet.AnalysisPriorityData.NewAnalysisPriorityDataRow();
					analysisPriorityDataRow.ANALYSIS_UID = analysisUid;
					analysisPriorityDataRow.MD_PROP_NAME = ((customFieldsRow != null) ? customFieldsRow.MD_PROP_NAME : PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", base.Context.LanguageCulture));
					analysisPriorityDataRow.MD_PROP_UID = customFieldUid;
					analysisPriorityDataRow.MIN_VALUE = val;
					analysisPriorityDataRow.MAX_VALUE = mAX_VALUE;
					analysisPriorityDataRow.WEIGHT = 100.0;
					analysisDataSet.AnalysisPriorityData.AddAnalysisPriorityDataRow(analysisPriorityDataRow);
				}
				else
				{
					analysisPriorityDataRow.MIN_VALUE = val;
					analysisPriorityDataRow.MAX_VALUE = mAX_VALUE;
					analysisPriorityDataRow.WEIGHT = 100.0;
				}
			}
			(from row in analysisDataSet.AnalysisPriorityData.Rows.OfType<AnalysisDataSet.AnalysisPriorityDataRow>()
				where row.IsMD_PROP_NAMENull()
				select row).Apply(delegate(AnalysisDataSet.AnalysisPriorityDataRow row)
			{
				row.MD_PROP_NAME = PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", base.Context.LanguageCulture);
			});
		}
		return analysisDataSet;
	}
}
