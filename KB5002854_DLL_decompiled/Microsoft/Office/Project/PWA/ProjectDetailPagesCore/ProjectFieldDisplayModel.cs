using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ProjectFieldDisplayModel
{
	protected class LocalizedStrings
	{
		public virtual string GetLocalizedString(string resourceId, params object[] arguments)
		{
			string text = PJUtility.GetLocalizedString(resourceId);
			if (arguments.Length > 0)
			{
				text = PJUtility.FormatString(text, arguments);
			}
			return text;
		}
	}

	protected interface IProjectFieldInformation
	{
		bool IsReadOnlyField { get; }

		bool IsRequiredField { get; }

		bool IsFormulaField { get; }

		bool IsRichText { get; }

		string DisplayName { get; }

		string Description { get; }

		string DisplayValue { get; }
	}

	protected enum ProjectFieldType
	{
		Unknown,
		WorkflowStageNameIntrinsicField,
		WorkflowPhaseNameIntrinsicField,
		WorkflowStageInfoIntrinsicField,
		WorkflowStateIntrinsicField,
		WorkflowStatelIntrinsicField,
		ProjectNameIntrinsicField,
		ProjectIdentifierIntrinsicField,
		ProjectStartIntrinsicField,
		ProjectOwnerField,
		ProjectFinishDateField,
		ProjectSummaryField,
		EnterpriseProjectTypeField,
		CustomField
	}

	protected abstract class GenericProjectField : IProjectFieldInformation
	{
		public bool IsReadOnlyField { get; protected set; }

		public bool IsRequiredField { get; protected set; }

		public bool IsFormulaField { get; protected set; }

		public bool IsRichText { get; protected set; }

		public string DisplayName { get; protected set; }

		public string Description { get; protected set; }

		public string DisplayValue { get; protected set; }
	}

	protected class ViewProjectCustomField : GenericProjectField
	{
		internal ViewProjectCustomField(ViewField viewFieldDataRow)
		{
			base.DisplayName = viewFieldDataRow.ConvString;
		}
	}

	protected class ProjectWorkflowStageField : ViewProjectCustomField
	{
		internal ProjectWorkflowStageField(ProjectFieldType classification, WorkflowStageSummaryData stageData, ViewField viewFieldDataRow)
			: base(viewFieldDataRow)
		{
			base.IsReadOnlyField = true;
			switch (classification)
			{
			case ProjectFieldType.WorkflowStageNameIntrinsicField:
				base.DisplayValue = stageData.StageName;
				break;
			case ProjectFieldType.WorkflowPhaseNameIntrinsicField:
				base.DisplayValue = stageData.PhaseName;
				break;
			case ProjectFieldType.WorkflowStageInfoIntrinsicField:
				base.DisplayValue = stageData.StageInfo;
				break;
			case ProjectFieldType.WorkflowStateIntrinsicField:
			case ProjectFieldType.WorkflowStatelIntrinsicField:
				base.DisplayValue = stageData.StageState;
				break;
			default:
				base.DisplayValue = string.Empty;
				break;
			}
		}
	}

	protected class ProjectFieldForSummaryData : ViewProjectCustomField
	{
		internal ProjectFieldForSummaryData(ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv)
			: base(viewFieldDataRow)
		{
			CommonConstructor(viewFieldDataRow, projectSummaryRow, textConv, useDateOnly: false);
		}

		internal ProjectFieldForSummaryData(ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv, bool useDateOnly)
			: base(viewFieldDataRow)
		{
			CommonConstructor(viewFieldDataRow, projectSummaryRow, textConv, useDateOnly);
		}

		private void CommonConstructor(ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv, bool useDateOnly)
		{
			string sQLName = viewFieldDataRow.SQLName;
			ConversionType value = viewFieldDataRow.ConvType.Value;
			if (projectSummaryRow == null || !projectSummaryRow.Table.Columns.Contains(sQLName) || projectSummaryRow.IsNull(sQLName))
			{
				return;
			}
			switch (value)
			{
			case ConversionType.String:
			case ConversionType.HyperlinkFriendlyName:
				base.DisplayValue = textConv.String.ToString(projectSummaryRow[sQLName]);
				break;
			case ConversionType.FinishDate:
				base.DisplayValue = textConv.Date.ToString(projectSummaryRow[sQLName], DateFormatType.ShortDate);
				break;
			case ConversionType.Date:
				if (useDateOnly)
				{
					DateTime date = PSDataTable.GetColumnAsDateTime(projectSummaryRow, sQLName).Date;
					base.DisplayValue = textConv.Date.ToString(date, DateFormatType.SmartShortDateTime);
				}
				else
				{
					base.DisplayValue = textConv.Date.ToString(projectSummaryRow[sQLName]);
				}
				break;
			case ConversionType.Duration:
				base.DisplayValue = textConv.Duration.ToString(projectSummaryRow[sQLName]);
				break;
			case ConversionType.Cost:
				base.DisplayValue = textConv.Cost.ToString(projectSummaryRow[sQLName]);
				break;
			case ConversionType.Number:
				base.DisplayValue = textConv.Number.ToString(projectSummaryRow[sQLName]);
				break;
			case ConversionType.Percent:
			case ConversionType.PercentWithDecimals:
				base.DisplayValue = textConv.Percent.ToString(projectSummaryRow[sQLName]);
				break;
			default:
				base.DisplayValue = textConv.ToString(value, projectSummaryRow[sQLName]);
				break;
			}
		}
	}

	protected class ProjectNameField : ProjectFieldForSummaryData
	{
		internal ProjectNameField(string eptName, LocalizedStrings localizer, ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv)
			: base(viewFieldDataRow, projectSummaryRow, textConv)
		{
			base.IsRequiredField = true;
			base.DisplayName = localizer.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FIELD_NAME_LABEL");
			if (!string.IsNullOrEmpty(eptName))
			{
				base.Description = localizer.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FIELD_DISPLAY_NAME_HINT", eptName);
			}
		}
	}

	protected class ProjectIdentifierField : ProjectFieldForSummaryData
	{
		internal ProjectIdentifierField(LocalizedStrings localizer, ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv)
			: base(viewFieldDataRow, projectSummaryRow, textConv)
		{
			base.IsRequiredField = false;
			base.DisplayName = localizer.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FIELD_IDENTIFIER_LABEL");
		}
	}

	protected class ProjectStartDateField : ProjectFieldForSummaryData
	{
		internal ProjectStartDateField(ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv)
			: base(viewFieldDataRow, projectSummaryRow, textConv, useDateOnly: true)
		{
			base.IsRequiredField = true;
		}
	}

	protected class ProjectOwnerField : ProjectFieldForSummaryData
	{
		internal ProjectOwnerField(string projectOwner, ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv)
			: base(viewFieldDataRow, projectSummaryRow, textConv)
		{
			base.DisplayValue = projectOwner;
		}
	}

	protected class EnterpriseProjectTypeField : ProjectFieldForSummaryData
	{
		internal EnterpriseProjectTypeField(ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv, string eptName)
			: base(viewFieldDataRow, projectSummaryRow, textConv)
		{
			base.IsReadOnlyField = true;
			base.DisplayValue = eptName;
		}
	}

	protected class ProjectFinishDateField : ProjectFieldForSummaryData
	{
		internal ProjectFinishDateField(LocalizedStrings localizer, ViewField viewFieldDataRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow, TextConverter textConv)
			: base(viewFieldDataRow, projectSummaryRow, textConv, useDateOnly: true)
		{
			base.DisplayName = localizer.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FINISH_FIELD_LABEL");
		}
	}

	protected class GenericCustomField : GenericProjectField
	{
		internal GenericCustomField(ViewField viewFieldDataRow, CustomFieldDataSet.CustomFieldsRow customFieldDefinition, WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow, bool isVisibilityMode)
		{
			base.IsReadOnlyField = IsFormulaCustomField(customFieldDefinition) || IsWorkflowReadOnlyCustomField(workflowCustomFieldRow) || IsReadOnlyVisibilityField(isVisibilityMode, customFieldDefinition);
			base.IsRequiredField = IsRequiredCustomField(customFieldDefinition) || IsWorkflowRequiredCustomField(workflowCustomFieldRow);
			base.IsFormulaField = IsFormulaCustomField(customFieldDefinition);
			base.DisplayName = viewFieldDataRow.ConvString;
			if (!customFieldDefinition.IsMD_PROP_DESCRIPTIONNull())
			{
				base.Description = customFieldDefinition.MD_PROP_DESCRIPTION;
			}
		}

		protected static bool IsFormulaCustomField(CustomFieldDataSet.CustomFieldsRow customFieldDefinition)
		{
			if (customFieldDefinition != null)
			{
				return !customFieldDefinition.IsMD_PROP_FORMULANull();
			}
			return false;
		}

		protected static bool IsRequiredCustomField(CustomFieldDataSet.CustomFieldsRow customFieldDefinition)
		{
			return customFieldDefinition?.MD_PROP_IS_REQUIRED ?? false;
		}

		protected static bool IsReadOnlyVisibilityField(bool isVisibilityMode, CustomFieldDataSet.CustomFieldsRow customFieldDefinition)
		{
			if (customFieldDefinition != null && isVisibilityMode)
			{
				return !customFieldDefinition.MD_PROP_IS_EDITABLE_IN_VISIBILITY;
			}
			return false;
		}

		protected static bool IsWorkflowReadOnlyCustomField(WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow)
		{
			return workflowCustomFieldRow?.READ_ONLY ?? false;
		}

		protected static bool IsWorkflowRequiredCustomField(WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow)
		{
			return workflowCustomFieldRow?.REQUIRED ?? false;
		}

		protected static ProjectCenterDataSet.ProjectSummaryCustomFieldsRow LookupFirstProjectSummaryRowForField(Guid customFieldUid, ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectCustomFields)
		{
			DataRowView[] array = projectCustomFields.DefaultView.FindRows(customFieldUid);
			if (array.Length > 0)
			{
				return array[0].Row as ProjectCenterDataSet.ProjectSummaryCustomFieldsRow;
			}
			return null;
		}
	}

	protected class ProjectCustomField : GenericCustomField
	{
		internal ProjectCustomField(Guid customFieldUid, TextConverter textConv, ViewField viewFieldDataRow, CustomFieldDataSet.CustomFieldsRow customFieldDefinition, ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectCustomFields, WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow, bool isVisibilityMode)
			: base(viewFieldDataRow, customFieldDefinition, workflowCustomFieldRow, isVisibilityMode)
		{
			ConversionType value = viewFieldDataRow.ConvType.Value;
			CustomFieldData.GetCustomFieldData(customFieldUid, textConv, value, projectCustomFields, out var _, out var _, out var originalDataValue);
			base.IsRichText = customFieldDefinition.MD_PROP_IS_MULTILINE_TEXT;
			if (!string.IsNullOrEmpty(originalDataValue))
			{
				base.DisplayValue = originalDataValue;
			}
		}
	}

	protected class ProjectLookupTableCustomField : GenericCustomField
	{
		internal ProjectLookupTableCustomField(Guid customFieldUid, TextConverter textConv, ViewField viewFieldDataRow, CustomFieldDataSet.CustomFieldsRow customFieldDefinition, ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectCustomFields, WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow, LookupTableDataSet lookupTableDataSet, string listSeperator, string currency, bool isVisibilityMode, PJContext pjContext, bool isCreateMode)
			: base(viewFieldDataRow, customFieldDefinition, workflowCustomFieldRow, isVisibilityMode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataRowView[] array = projectCustomFields.DefaultView.FindRows(customFieldUid);
			foreach (DataRowView dataRowView in array)
			{
				if (!(dataRowView.Row is ProjectCenterDataSet.ProjectSummaryCustomFieldsRow projectSummaryCustomFieldsRow) || projectSummaryCustomFieldsRow.IsCODE_VALUENull())
				{
					continue;
				}
				string text = Convert.ToString(projectSummaryCustomFieldsRow.CODE_VALUE);
				if (!string.IsNullOrEmpty(text))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(listSeperator);
					}
					string value = LookupItemString(lookupTableDataSet, new Guid(text), (CustomField.Type)customFieldDefinition.MD_PROP_TYPE_ENUM, currency, pjContext);
					if (!string.IsNullOrEmpty(value))
					{
						stringBuilder.Append(value);
					}
				}
			}
			if (isCreateMode && !customFieldDefinition.IsMD_PROP_DEFAULT_VALUENull())
			{
				string value2 = LookupItemString(lookupTableDataSet, customFieldDefinition.MD_PROP_DEFAULT_VALUE, (CustomField.Type)customFieldDefinition.MD_PROP_TYPE_ENUM, currency, pjContext);
				if (!string.IsNullOrEmpty(value2))
				{
					stringBuilder.Append(value2);
				}
			}
			base.DisplayValue = stringBuilder.ToString();
		}
	}

	protected class ProjectCostCustomField : GenericCustomField
	{
		internal ProjectCostCustomField(Guid customFieldUid, TextConverter textConv, ViewField viewFieldDataRow, CustomFieldDataSet.CustomFieldsRow customFieldDefinition, ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectCustomFields, WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow, bool isVisibilityMode)
			: base(viewFieldDataRow, customFieldDefinition, workflowCustomFieldRow, isVisibilityMode)
		{
			ProjectCenterDataSet.ProjectSummaryCustomFieldsRow projectSummaryCustomFieldsRow = GenericCustomField.LookupFirstProjectSummaryRowForField(customFieldUid, projectCustomFields);
			if (projectSummaryCustomFieldsRow != null && !projectSummaryCustomFieldsRow.IsNUM_VALUENull())
			{
				base.DisplayValue = textConv.Cost.ToString(projectSummaryCustomFieldsRow.NUM_VALUE);
			}
		}
	}

	protected class ProjectYesNoCustomField : GenericCustomField
	{
		internal ProjectYesNoCustomField(Guid customFieldUid, TextConverter textConv, ViewField viewFieldDataRow, CustomFieldDataSet.CustomFieldsRow customFieldDefinition, ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectCustomFields, WorkflowDataSet.WorkflowStageCustomFieldsRow workflowCustomFieldRow, bool isVisibilityMode)
			: base(viewFieldDataRow, customFieldDefinition, workflowCustomFieldRow, isVisibilityMode)
		{
			ProjectCenterDataSet.ProjectSummaryCustomFieldsRow projectSummaryCustomFieldsRow = GenericCustomField.LookupFirstProjectSummaryRowForField(customFieldUid, projectCustomFields);
			if (projectSummaryCustomFieldsRow != null && !projectSummaryCustomFieldsRow.IsFLAG_VALUENull())
			{
				base.DisplayValue = textConv.YesNo.ToString(projectSummaryCustomFieldsRow.FLAG_VALUE);
			}
		}
	}

	private const string ViewProjectDescription = "837AAFA9-FA1A-49C0-8A08-6B007865991B";

	private const string EnterpriseProjectTypeUid = "0000bfd3-64ea-43cc-aa00-e1289615a7a1";

	private static LocalizedStrings theLocalizerInstance = new LocalizedStrings();

	private static Dictionary<Guid, ProjectFieldType> wellKnownIntrinsicFields = new Dictionary<Guid, ProjectFieldType>
	{
		{
			Workflow.CustomFields.WorkflowStageNameUid,
			ProjectFieldType.WorkflowStageNameIntrinsicField
		},
		{
			Workflow.CustomFields.WorkflowPhaseNameUid,
			ProjectFieldType.WorkflowPhaseNameIntrinsicField
		},
		{
			Workflow.CustomFields.WorkflowStageInfoUid,
			ProjectFieldType.WorkflowStageInfoIntrinsicField
		},
		{
			Workflow.CustomFields.WorkflowStateUid,
			ProjectFieldType.WorkflowStateIntrinsicField
		},
		{
			Workflow.CustomFields.WorkflowStateNameUid,
			ProjectFieldType.WorkflowStatelIntrinsicField
		},
		{
			new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"),
			ProjectFieldType.ProjectNameIntrinsicField
		},
		{
			new Guid("{2D2EDD11-A80A-45E1-ACA3-31EA22728EDA}"),
			ProjectFieldType.ProjectIdentifierIntrinsicField
		},
		{
			new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}"),
			ProjectFieldType.ProjectStartIntrinsicField
		},
		{
			new Guid("837AAFA9-FA1A-49C0-8A08-6B007865991B"),
			ProjectFieldType.ProjectSummaryField
		},
		{
			new Guid("0000bfd3-64ea-43cc-aa00-e1289615a7a1"),
			ProjectFieldType.EnterpriseProjectTypeField
		},
		{
			new Guid("{759C6AD4-AAA3-4B50-9522-548229854CD8}"),
			ProjectFieldType.ProjectOwnerField
		},
		{
			new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}"),
			ProjectFieldType.ProjectFinishDateField
		}
	};

	private Guid customFieldUid;

	private IProjectFieldInformation projectField;

	private IProjectFieldProvider provider;

	protected IProjectFieldInformation ProjectField => projectField;

	protected bool Editable => provider.IsEditable;

	protected Security.FieldAccessID Permissions => provider.FieldPermissions(customFieldUid);

	public Guid CustomFieldUid => customFieldUid;

	public bool IsRequired => ProjectField.IsRequiredField;

	public bool IsFormula => ProjectField.IsFormulaField;

	public bool IsReadOnly
	{
		get
		{
			if (!ProjectField.IsReadOnlyField && Editable)
			{
				return Security.FieldAccessID.ReadWriteAccess != Permissions;
			}
			return true;
		}
	}

	public bool IsRichText => ProjectField.IsRichText;

	public string Name => ProjectField.DisplayName;

	public string Description => ProjectField.Description;

	public string DisplayValue => ProjectField.DisplayValue;

	protected static ProjectFieldDisplayModel GetInstance(Guid customFieldUid, IProjectFieldProvider projFieldProvider, LocalizedStrings localizer)
	{
		return GetInstance(customFieldUid, projFieldProvider, localizer, null, isCreateMode: false);
	}

	public static ProjectFieldDisplayModel GetInstance(Guid customFieldUid, IProjectFieldProvider projFieldProvider, PJContext pjContext)
	{
		return GetInstance(customFieldUid, projFieldProvider, theLocalizerInstance, pjContext, isCreateMode: false);
	}

	public static ProjectFieldDisplayModel GetInstance(Guid customFieldUid, IProjectFieldProvider projFieldProvider, PJContext pjContext, bool isCreateMode)
	{
		return GetInstance(customFieldUid, projFieldProvider, theLocalizerInstance, pjContext, isCreateMode);
	}

	protected static ProjectFieldDisplayModel GetInstance(Guid customFieldUid, IProjectFieldProvider projFieldProvider, LocalizedStrings localizer, PJContext pjContext, bool isCreateMode)
	{
		if (!CanProjectFieldBeDisplayed(customFieldUid, projFieldProvider, out var customFieldRow, out var _))
		{
			return null;
		}
		IProjectFieldInformation projectFieldInformation = null;
		ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow = projFieldProvider.ProjectSummaryRow;
		ProjectFieldType projectFieldType = ClassifyCustomField(customFieldUid, customFieldRow, projectSummaryRow);
		switch (projectFieldType)
		{
		case ProjectFieldType.WorkflowStageNameIntrinsicField:
		case ProjectFieldType.WorkflowPhaseNameIntrinsicField:
		case ProjectFieldType.WorkflowStageInfoIntrinsicField:
		case ProjectFieldType.WorkflowStateIntrinsicField:
		case ProjectFieldType.WorkflowStatelIntrinsicField:
			projectFieldInformation = new ProjectWorkflowStageField(projectFieldType, projFieldProvider.CurrentStageData, customFieldRow);
			break;
		case ProjectFieldType.ProjectNameIntrinsicField:
			projectFieldInformation = new ProjectNameField(projFieldProvider.EptName, localizer, customFieldRow, projectSummaryRow, projFieldProvider.Converter);
			break;
		case ProjectFieldType.ProjectIdentifierIntrinsicField:
			projectFieldInformation = new ProjectIdentifierField(localizer, customFieldRow, projectSummaryRow, projFieldProvider.Converter);
			break;
		case ProjectFieldType.ProjectStartIntrinsicField:
			projectFieldInformation = new ProjectStartDateField(customFieldRow, projectSummaryRow, projFieldProvider.Converter);
			break;
		case ProjectFieldType.ProjectOwnerField:
			projectFieldInformation = new ProjectOwnerField(projFieldProvider.LookupProjectOwnerName(), customFieldRow, projectSummaryRow, projFieldProvider.Converter);
			break;
		case ProjectFieldType.ProjectFinishDateField:
			projectFieldInformation = new ProjectFinishDateField(localizer, customFieldRow, projectSummaryRow, projFieldProvider.Converter);
			break;
		case ProjectFieldType.EnterpriseProjectTypeField:
			projectFieldInformation = new EnterpriseProjectTypeField(customFieldRow, projectSummaryRow, projFieldProvider.Converter, projFieldProvider.EptName);
			break;
		case ProjectFieldType.ProjectSummaryField:
			projectFieldInformation = new ProjectFieldForSummaryData(customFieldRow, projectSummaryRow, projFieldProvider.Converter);
			break;
		case ProjectFieldType.CustomField:
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = projFieldProvider.DefinitionRowForCustomField(customFieldUid);
			if (customFieldsRow == null)
			{
				return null;
			}
			CustomField.Type mD_PROP_TYPE_ENUM = (CustomField.Type)customFieldsRow.MD_PROP_TYPE_ENUM;
			projectFieldInformation = (customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull() ? (mD_PROP_TYPE_ENUM switch
			{
				CustomField.Type.COST => new ProjectCostCustomField(customFieldUid, projFieldProvider.Converter, customFieldRow, customFieldsRow, projFieldProvider.ProjectCustomFields, projFieldProvider.WorkflowRowForCustomField(customFieldUid), projFieldProvider.IsVisibilityMode), 
				CustomField.Type.FLAG => new ProjectYesNoCustomField(customFieldUid, projFieldProvider.Converter, customFieldRow, customFieldsRow, projFieldProvider.ProjectCustomFields, projFieldProvider.WorkflowRowForCustomField(customFieldUid), projFieldProvider.IsVisibilityMode), 
				_ => new ProjectCustomField(customFieldUid, projFieldProvider.Converter, customFieldRow, customFieldsRow, projFieldProvider.ProjectCustomFields, projFieldProvider.WorkflowRowForCustomField(customFieldUid), projFieldProvider.IsVisibilityMode), 
			}) : new ProjectLookupTableCustomField(customFieldUid, projFieldProvider.Converter, customFieldRow, customFieldsRow, projFieldProvider.ProjectCustomFields, projFieldProvider.WorkflowRowForCustomField(customFieldUid), projFieldProvider.DataSetForLookupTable(customFieldsRow.MD_LOOKUP_TABLE_UID), projFieldProvider.LookupDisplayListSeparator(), projFieldProvider.Currency, projFieldProvider.IsVisibilityMode, pjContext, isCreateMode));
			break;
		}
		default:
			return null;
		}
		return new ProjectFieldDisplayModel(customFieldUid, projFieldProvider, projectFieldInformation);
	}

	private static bool CanProjectFieldBeDisplayed(Guid customFieldUid, IProjectFieldProvider projFieldProvider, out ViewField customFieldRow, out Security.FieldAccessID permissions)
	{
		customFieldRow = null;
		permissions = Security.FieldAccessID.DenyAccess;
		if (Guid.Empty == customFieldUid || projFieldProvider == null)
		{
			return false;
		}
		customFieldRow = projFieldProvider.ViewRowForCustomField(customFieldUid);
		if (customFieldRow == null)
		{
			return false;
		}
		permissions = projFieldProvider.FieldPermissions(customFieldUid);
		return permissions != Security.FieldAccessID.DenyAccess;
	}

	protected static ProjectFieldType ClassifyCustomField(Guid customFieldUid, ViewField customFieldRow, ProjectCenterDataSet.ProjectSummariesRow projectSummaryRow)
	{
		switch (customFieldRow.FieldType)
		{
		case ViewConstants.FieldType.IntrinsicField:
		{
			if (wellKnownIntrinsicFields.TryGetValue(customFieldUid, out var value))
			{
				return value;
			}
			return ProjectFieldType.ProjectSummaryField;
		}
		case ViewConstants.FieldType.EnterpriseCustomField:
			return ProjectFieldType.CustomField;
		default:
			return ProjectFieldType.Unknown;
		}
	}

	protected ProjectFieldDisplayModel(Guid customFieldUid, IProjectFieldProvider projFieldProvider, IProjectFieldInformation field)
	{
		provider = projFieldProvider;
		this.customFieldUid = customFieldUid;
		projectField = field;
	}

	private static string LookupItemString(LookupTableDataSet lookupTableDataSet, Guid codeValueUid, CustomField.Type fieldType, string currency, PJContext pjContext)
	{
		if (lookupTableDataSet == null)
		{
			return string.Empty;
		}
		LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(codeValueUid);
		if (lookupTableTreesRow == null)
		{
			return string.Empty;
		}
		if (fieldType != CustomField.Type.TEXT)
		{
			return CustomFieldUtil.GetLookupTableRowValue(lookupTableTreesRow, CustomFieldUtil.GetSequenceFromCFType(fieldType), currency, pjContext);
		}
		if (!lookupTableTreesRow.IsLT_VALUE_FULLNull())
		{
			return lookupTableTreesRow.LT_VALUE_FULL;
		}
		if (!lookupTableTreesRow.IsLT_VALUE_TEXTNull())
		{
			return lookupTableTreesRow.LT_VALUE_TEXT;
		}
		return string.Empty;
	}
}
