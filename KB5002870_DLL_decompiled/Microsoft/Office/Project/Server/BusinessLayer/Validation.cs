using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Validation
{
	private const int _missingColumn = -1;

	private TableInfo _tableInfo;

	private DataTable _tableToValidate;

	private IPlatformContext _context;

	private List<BitArray> _validated;

	private DataColumn[] _columns;

	private int[] _columnOrdinalMapping;

	private ValidationBase _validate;

	private DataRow _row;

	public Validation(IPlatformContext context, TableInfo tableInfo, DataTable tableToValidate)
	{
		_tableInfo = tableInfo;
		_tableToValidate = tableToValidate;
		_context = context;
		_validated = new List<BitArray>(_tableToValidate.Rows.Count);
		for (int i = 0; i < _tableToValidate.Rows.Count; i++)
		{
			_validated.Add(new BitArray(tableInfo.ColumnNames.Count, defaultValue: false));
		}
	}

	public void ValidateChanges()
	{
		ValidateChanges(null, null, null);
	}

	public void ValidateChanges(Guid[] insertPermissions, Guid[] updatePermissions, Guid[] deletePermissions)
	{
		if (_context.Error.HasErrors)
		{
			return;
		}
		_columns = new DataColumn[_tableInfo.ColumnNames.Count];
		_columnOrdinalMapping = new int[_tableToValidate.Columns.Count];
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		if (insertPermissions == null)
		{
			if (_tableInfo.InsertPermission != Guid.Empty)
			{
				flag = _context.Security.AccessCheckGlobal(_tableInfo.InsertPermission);
			}
		}
		else
		{
			flag = _context.Security.AccessCheckGlobalAnyOf(insertPermissions);
		}
		if (updatePermissions == null)
		{
			if (_tableInfo.UpdatePermission != Guid.Empty)
			{
				flag2 = _context.Security.AccessCheckGlobal(_tableInfo.UpdatePermission);
			}
		}
		else
		{
			flag2 = _context.Security.AccessCheckGlobalAnyOf(updatePermissions);
		}
		if (deletePermissions == null)
		{
			if (_tableInfo.DeletePermission != Guid.Empty)
			{
				flag3 = _context.Security.AccessCheckGlobal(_tableInfo.DeletePermission);
			}
		}
		else
		{
			flag3 = _context.Security.AccessCheckGlobalAnyOf(deletePermissions);
		}
		for (int i = 0; i < _tableToValidate.Columns.Count; i++)
		{
			_columnOrdinalMapping[i] = -1;
		}
		for (int i = 0; i < _tableInfo.ColumnNames.Count; i++)
		{
			string name = _tableInfo.ColumnNames[i];
			_columns[i] = _tableToValidate.Columns[name];
			if (_columns[i] != null)
			{
				_columnOrdinalMapping[_columns[i].Ordinal] = i;
			}
		}
		_validate = new ValidationBase(_context);
		for (int i = 0; i < _tableToValidate.Rows.Count; i++)
		{
			switch (_tableToValidate.Rows[i].RowState)
			{
			case DataRowState.Detached:
				_context.Error.AddRowErrorTag(880374642u, ULSCat.msoulscat_PS_ProjectServerGeneral, _tableToValidate.Rows[i], PSErrorID.GeneralInvalidDataRowState);
				break;
			case DataRowState.Added:
			{
				if (flag)
				{
					ValidateRow(i);
					break;
				}
				for (int l = 0; l < _tableInfo.ColumnNames.Count; l++)
				{
				}
				_context.Error.AddRowErrorTag(880374643u, ULSCat.msoulscat_PS_ProjectServerGeneral, _tableToValidate.Rows[i], PSErrorID.GeneralSecurityAccessDenied);
				break;
			}
			case DataRowState.Modified:
			{
				if (flag2)
				{
					ValidateRow(i);
					break;
				}
				for (int k = 0; k < _tableInfo.ColumnNames.Count; k++)
				{
				}
				_context.Error.AddRowErrorTag(880374644u, ULSCat.msoulscat_PS_ProjectServerGeneral, _tableToValidate.Rows[i], PSErrorID.GeneralSecurityAccessDenied);
				break;
			}
			case DataRowState.Deleted:
				if (!flag3)
				{
					for (int j = 0; j < _tableInfo.ColumnNames.Count; j++)
					{
					}
					_context.Error.AddRowErrorTag(880374645u, ULSCat.msoulscat_PS_ProjectServerGeneral, _tableToValidate.Rows[i], PSErrorID.GeneralSecurityAccessDenied);
				}
				break;
			}
		}
	}

	private void ValidateRow(int rowNum)
	{
		_row = _tableToValidate.Rows[rowNum];
		_validate.Init(_row);
		for (int i = 0; i < _tableInfo.ColumnNames.Count; i++)
		{
			ValidationType validationType = _tableInfo.ColumnValidationTypes[i];
			if (_columns[i] == null)
			{
				continue;
			}
			DataRow row = _row;
			DataColumn dataColumn = _columns[i];
			if (dataColumn.AllowDBNull && (row.IsNull(dataColumn) || !PSUtility.IsColumnChanged(row, dataColumn)))
			{
				continue;
			}
			if (validationType <= ValidationType.SkipValidationTypeStart || validationType >= ValidationType.SkipValidationTypeEnd)
			{
				if (validationType > ValidationType.GeneralValidationTypeStart && validationType < ValidationType.GeneralValidationTypeEnd)
				{
					GeneralColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.AdminValidationTypeStart && validationType < ValidationType.AdminValidationTypeEnd)
				{
					AdminColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.ProjectValidationTypeStart && validationType < ValidationType.ProjectValidationTypeEnd)
				{
					ProjectColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.TaskValidationTypeStart && validationType < ValidationType.TaskValidationTypeEnd)
				{
					TaskColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.AssignmentValidationTypeStart && validationType < ValidationType.AssignmentValidationTypeEnd)
				{
					AssignmentColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.ResourceValidationTypeStart && validationType < ValidationType.ResourceValidationTypeEnd)
				{
					ResourceColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.DependencyValidationTypeStart && validationType < ValidationType.DependencyValidationTypeEnd)
				{
					DependencyColumnValidate(validationType, _columns[i].Ordinal);
				}
				else if (validationType > ValidationType.TimesheetValidationTypeStart && validationType < ValidationType.TimesheetValidationTypeEnd)
				{
					TimesheetColumnValidate(validationType, rowNum, _columns[i].Ordinal);
				}
				else
				{
					if (validationType <= ValidationType.RulesValidationTypeStart || validationType >= ValidationType.RulesValidationTypeEnd)
					{
						throw new Exception("Invalid validation type.");
					}
					RulesColumnValidate(validationType, _columns[i].Ordinal);
				}
			}
			_ = 7;
		}
	}

	[Conditional("DEBUG")]
	public void ConfirmFieldValidated(int rowNum, int columnNum)
	{
		if (_columnOrdinalMapping[columnNum] != -1)
		{
			_validated[rowNum][_columnOrdinalMapping[columnNum]] = true;
		}
	}

	[Conditional("DEBUG")]
	private void ConfirmFieldValidatedByTableInfoOrdinal(int rowNum, int columnNum)
	{
		_validated[rowNum][columnNum] = true;
	}

	[Conditional("DEBUG")]
	public void EndValidation()
	{
		for (int i = 0; i < _tableToValidate.Rows.Count; i++)
		{
			if (_tableToValidate.Rows[i].RowState != DataRowState.Unchanged && _tableToValidate.Rows[i].RowState != DataRowState.Detached)
			{
				for (int j = 0; j < _validated[i].Count; j++)
				{
				}
			}
		}
	}

	private void GeneralColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.GeneralNameValid:
				_validate.CheckNameLengthOrd(colNum, PSErrorID.GeneralNameTooLong, _tableToValidate.Columns[colNum].ColumnName);
				break;
			case ValidationType.GeneralDateValid:
				_validate.CheckValidDateTimeOrd(colNum, _tableToValidate.Columns[colNum].ColumnName);
				break;
			case ValidationType.GeneralCostValid:
				_validate.CheckCostOrd(colNum, _tableToValidate.Columns[colNum].ColumnName);
				break;
			case ValidationType.GeneralWorkValid:
				_validate.CheckWorkOrd(colNum, _tableToValidate.Columns[colNum].ColumnName);
				break;
			case ValidationType.GeneralDurationValid:
				_validate.CheckDurationOrd(colNum, _tableToValidate.Columns[colNum].ColumnName);
				break;
			case ValidationType.GeneralUnitsValid:
				_validate.CheckUnitsOrd(colNum, _tableToValidate.Columns[colNum].ColumnName);
				break;
			case ValidationType.GeneralBoolValid:
				_validate.CheckBool(colNum);
				break;
			case ValidationType.GeneralIgnoreColumn:
			case ValidationType.GeneralSimpleNameValid:
			case ValidationType.GeneralRateFormatValid:
			case ValidationType.GeneralRateValid:
			case ValidationType.GeneralWindowsUserValid:
			case ValidationType.GeneralEmailValid:
			case ValidationType.GeneralLanguageValid:
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374646u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	private void AdminColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.AdminVersionNameValid:
				_validate.CheckStringMinLengthOrd(colNum, 1, PSErrorID.GeneralNameCannotBeBlank);
				_validate.CheckNameLengthOrd(colNum, 50, PSErrorID.GeneralNameTooLong);
				_validate.CheckNameValidCharsOrd(colNum, Microsoft.Office.Project.Server.Library.Admin.InvalidVersionNameCharacters(), checkForListSeparator: false, PSErrorID.GeneralInvalidCharacters);
				if ((Guid)_row["VERS_UID"] == Microsoft.Office.Project.Server.Library.Admin.PublishedVersionGuid)
				{
					_validate.CheckValueUnchanged(colNum, "Published", PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
				}
				else if ((Guid)_row["VERS_UID"] == Microsoft.Office.Project.Server.Library.Admin.WorkingVersionGuid)
				{
					_validate.CheckValueUnchanged(colNum, "Working", PSErrorID.GeneralInvalidOperationOnReadOnlyValue);
				}
				break;
			case ValidationType.AdminGanttBarValueRangeValid:
				_validate.CheckRangeOrd(colNum, 0, 5, PSErrorID.GeneralInvalidColumnValue);
				break;
			case ValidationType.AdminSecurityNameValid:
				_validate.CheckStringMinLengthOrd(colNum, 1, PSErrorID.GeneralNameCannotBeBlank);
				_validate.CheckNameLengthOrd(colNum, PSErrorID.GeneralNameTooLong);
				_validate.CheckNameValidCharsOrd(colNum, Microsoft.Office.Project.Server.Library.Admin.InvalidSecurityNameCharacters(), checkForListSeparator: false, PSErrorID.GeneralInvalidCharacters);
				break;
			case ValidationType.AdminFieldAccessValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Security.FieldAccessID), PSErrorID.SecurityFieldAccessIDInvalid);
				break;
			case ValidationType.AdminIsDefaultValid:
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374647u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	private void ProjectColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.ProjectNameValid:
				_validate.CheckNameLengthOrd(colNum, Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN, PSErrorID.ProjectNameTooLong);
				_validate.CheckNameValidCharsOrd(colNum, Microsoft.Office.Project.Server.Library.Project.InvalidCharacters(), checkForListSeparator: false, PSErrorID.ProjectNameInvalid);
				break;
			case ValidationType.ProjectManagerValid:
				_validate.CheckNameLengthOrd(colNum, PSErrorID.ProjectManagerNameTooLong);
				break;
			case ValidationType.ProjectCurrencyDigitsValid:
				_validate.CheckRangeOrd(colNum, Microsoft.Office.Project.Server.Library.Project.MIN_CURRENCY_DIGITS, Microsoft.Office.Project.Server.Library.Project.MAX_CURRENCY_DIGITS, PSErrorID.ProjectOptCurrencyDigitsInvalid);
				break;
			case ValidationType.ProjectCurrencyPositionValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Project.CurrencySymbolPosition), PSErrorID.ProjectOptCurrencyPositionInvalid);
				break;
			case ValidationType.ProjectCurrencySymbolValid:
				_validate.CheckNameLengthOrd(colNum, Microsoft.Office.Project.Server.Library.Project.MAX_CURRENCY_SYMBOL_LENGTH, PSErrorID.ProjectOptCurrencySymbolTooLong);
				_validate.CheckCurrencySymbolOrd(colNum);
				break;
			case ValidationType.ProjectCurrencyCodeValid:
				_validate.CheckNameLengthOrd(colNum, Microsoft.Office.Project.Server.Library.Project.CurrencyCodeLength, PSErrorID.ProjectOptCurrencyCodeNot3Chars);
				_validate.CheckStringMinLengthOrd(colNum, Microsoft.Office.Project.Server.Library.Project.CurrencyCodeLength, PSErrorID.ProjectOptCurrencyCodeNot3Chars);
				_validate.CheckNameForOnlyLetters((string)row[colNum], PSErrorID.ProjectOptCurrencyCodeInvalid);
				_validate.CheckCurrencyCodeOrd(colNum);
				break;
			case ValidationType.ProjectFixedCostAccrualValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Task.FixedCostAccrual), PSErrorID.TaskFixedCostAccrualInvalid);
				break;
			case ValidationType.ProjectTaskTypeValid:
				_validate.CheckEnumOrd(colNum, typeof(TaskType), PSErrorID.TaskTypeInvalid);
				break;
			case ValidationType.ProjectTrackingModeValid:
				_validate.CheckEnumOrd(colNum, typeof(DocConst.TrackingMode), PSErrorID.AssignmentWrongTrackingMethod);
				break;
			case ValidationType.ProjectDurationEntryFormatValid:
				switch ((int)row[colNum])
				{
				default:
					_validate.AddRowErrorTag(880374649u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralDurationOrWorkFormatInvalid);
					break;
				case 3:
				case 5:
				case 7:
				case 9:
				case 11:
					break;
				}
				break;
			case ValidationType.ProjectWorkEntryFormatValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Project.WorkFormat), PSErrorID.GeneralDurationOrWorkFormatInvalid);
				break;
			case ValidationType.ProjectTypeValid:
				if ((int)row[colNum] != 0 && (int)row[colNum] != 1)
				{
					_validate.AddRowErrorTag(880374650u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.ProjectTypeInvalidForCreate);
				}
				break;
			case ValidationType.ProjectCriticalSlackLimit:
				_validate.CheckRangeOrd(colNum, Microsoft.Office.Project.Server.Library.Project.MIN_CRITICAL_SLACK_LIMIT, Microsoft.Office.Project.Server.Library.Project.MAX_CRITICAL_SLACK_LIMIT, PSErrorID.ProjectOptCriticalSlackLimitInvalid);
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddRowErrorTag(880374832u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum], ex);
		}
	}

	private void TaskColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.TaskNameValid:
				_validate.CheckNameLengthOrd(colNum, PSErrorID.TaskNameTooLong);
				break;
			case ValidationType.TaskTypeValid:
				_validate.CheckEnumOrd(colNum, typeof(TaskType), PSErrorID.TaskTypeInvalid);
				break;
			case ValidationType.TaskPriorityValid:
				_validate.CheckRangeOrd(colNum, Microsoft.Office.Project.Server.Library.Task.MIN_TASK_PRIORITY, Microsoft.Office.Project.Server.Library.Task.MAX_TASK_PRIORITY, PSErrorID.TaskPriorityInvalid);
				break;
			case ValidationType.TaskConstraintTypeValid:
				_validate.CheckEnumValue((short)row[colNum], typeof(Microsoft.Office.Project.Server.Library.Task.ConstraintType), PSErrorID.TaskConstraintTypeInvalid);
				break;
			case ValidationType.TaskFixedCostAccrualValid:
				_validate.CheckEnumValue((short)row[colNum], typeof(Microsoft.Office.Project.Server.Library.Task.FixedCostAccrual), PSErrorID.TaskFixedCostAccrualInvalid);
				break;
			case ValidationType.TaskPercentCompleteValid:
				_validate.CheckRangeOrd(colNum, Microsoft.Office.Project.Server.Library.Task.MIN_PERCENT, Microsoft.Office.Project.Server.Library.Task.MAX_PERCENT, PSErrorID.TaskPercentCompleteInvalid);
				break;
			case ValidationType.TaskPercentWorkCompleteValid:
				_validate.CheckRangeOrd(colNum, Microsoft.Office.Project.Server.Library.Task.MIN_PERCENT, Microsoft.Office.Project.Server.Library.Task.MAX_PERCENT, PSErrorID.TaskWorkPercentCompleteInvalid);
				break;
			case ValidationType.TaskPhysicalPercentCompleteValid:
				_validate.CheckRangeOrd(colNum, Microsoft.Office.Project.Server.Library.Task.MIN_PERCENT, Microsoft.Office.Project.Server.Library.Task.MAX_PERCENT, PSErrorID.TaskPhysicalPercentCompleteInvalid);
				break;
			case ValidationType.TaskOutlineLevelValid:
				if ((int)row[colNum] < 1)
				{
					_validate.AddRowErrorTag(880374833u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.TaskOutlineLevelInvalid);
				}
				break;
			case ValidationType.TaskEarnedValueMethodValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Task.EarnedValueMethod), PSErrorID.TaskEarnedValueMethodInvalid);
				break;
			case ValidationType.TaskDurationFormatValid:
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374834u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	private void AssignmentColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.AssignmentCostRateTableValid:
				_validate.CheckRangeOrd(colNum, Assignment.MIN_COST_RATETABLE, Assignment.MAX_COST_RATETABLE, PSErrorID.AssignmentRateTableInvalid);
				break;
			case ValidationType.AssignmentTrackingModeValid:
				_validate.CheckEnumOrd(colNum, typeof(AssnConst.TrackingMode), PSErrorID.AssignmentWrongTrackingMethod);
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374835u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	private void DependencyColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.DependencyLinkTypeValid:
				_validate.CheckEnumOrd(colNum, typeof(DependencyType), PSErrorID.TaskLinkTypeInvalid);
				break;
			case ValidationType.DependencyLinkLagValid:
				_validate.CheckLinkLagOrd(colNum);
				break;
			case ValidationType.DependencyLinkLagFormatValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Task.DurationFormat), PSErrorID.TaskLinkLagInvalid);
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374836u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	private void ResourceColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.UserTypeValid:
				switch ((int)row[colNum])
				{
				default:
					_validate.AddRowErrorTag(880374837u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.ResourceTypeInvalid);
					break;
				case 1:
				case 2:
				case 20:
				case 101:
				case 102:
				case 120:
					break;
				}
				break;
			case ValidationType.ResourceTypeValid:
				switch ((Microsoft.Office.Project.Server.Library.Resource.Type)row[colNum])
				{
				default:
					_validate.AddRowErrorTag(880374838u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.ResourceTypeInvalid);
					break;
				case Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
				case Microsoft.Office.Project.Server.Library.Resource.Type.MaterialResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.CostResources:
				case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
				case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
				case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
				case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
					break;
				}
				break;
			case ValidationType.ResourceIntialsValid:
				_validate.CheckNameLengthOrd(colNum, PSErrorID.ResourceInitialsTooLong);
				break;
			case ValidationType.ResourceNameValid:
				_validate.CheckNameLengthOrd(colNum, PSErrorID.ResourceNameTooLong);
				_validate.CheckNameValidCharsOrd(colNum, Microsoft.Office.Project.Server.Library.Resource.InvalidCharacters(), checkForListSeparator: true, PSErrorID.ResourceNameInvalid);
				break;
			case ValidationType.ResourceBookingTypeValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Resource.BookingType), PSErrorID.ResourceBookingTypeInvalid);
				break;
			case ValidationType.ResourceAccrueRateValid:
				_validate.CheckEnumValue((short)row[colNum], typeof(Microsoft.Office.Project.Server.Library.Resource.AccrueAt), PSErrorID.ResourceAccrueAtInvalid);
				break;
			case ValidationType.ResourceRateFormatValid:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Resource.StandardRateFormat), PSErrorID.GeneralRateFormatInvalid);
				break;
			case ValidationType.ResourceEmailValid:
				if (!Validate.CheckName((string)row[colNum]))
				{
					_context.Error.AddRowErrorTag(880374840u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, "WRES_EMAIL");
				}
				break;
			case ValidationType.ResourceWorkGroupMessagingValid:
			case ValidationType.ResourceDateValid:
			case ValidationType.ResourceRateValid:
			case ValidationType.ResourceMaxUnitsValid:
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374841u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	private void TimesheetColumnValidate(ValidationType validationType, int rowNum, int colNum)
	{
	}

	private void RulesColumnValidate(ValidationType validationType, int colNum)
	{
		DataRow row = _row;
		try
		{
			switch (validationType)
			{
			case ValidationType.RulesValidateName:
				_validate.CheckStringMinLengthOrd(colNum, 1, PSErrorID.GeneralNameCannotBeBlank);
				_validate.CheckNameLengthOrd(colNum, 200, PSErrorID.RulesNameTooLong);
				_validate.CheckNameValidCharsOrd(colNum, Microsoft.Office.Project.Server.Library.Rules.InvalidCharacters(), checkForListSeparator: false, PSErrorID.RulesNameInvalidCharacters);
				break;
			case ValidationType.RulesValidateDescription:
				_validate.CheckNameLengthOrd(colNum, 2000, PSErrorID.RulesDescriptionTooLong);
				_validate.CheckValidCharsOrd(colNum, Microsoft.Office.Project.Server.Library.Rules.InvalidCharacters(), checkForListSeparator: false, PSErrorID.RulesDescriptionInvalidCharacters);
				break;
			case ValidationType.RulesValidateType:
				_validate.CheckRangeOrd(colNum, 0, 15, PSErrorID.RulesInvalidRuleType);
				break;
			case ValidationType.RulesValidateConditionType:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Rules.ConditionType), PSErrorID.RulesInvalidConditionType);
				break;
			case ValidationType.RulesValidateOperator:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Rules.OperatorType), PSErrorID.RulesInvalidOperatorType);
				break;
			case ValidationType.RulesValidateValType:
				_validate.CheckEnumOrd(colNum, typeof(PSDataType), PSErrorID.RulesInvalidValueType);
				break;
			case ValidationType.RulesValidateBool:
				_validate.CheckBool(colNum);
				break;
			case ValidationType.RulesListValidateItemType:
				_validate.CheckEnumOrd(colNum, typeof(Microsoft.Office.Project.Server.Library.Rules.RuleListItemType), PSErrorID.RulesInvalidListItemType);
				break;
			}
		}
		catch (Exception)
		{
			_context.Error.AddRowErrorTag(880374881u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidColumnValue, row.Table.Columns[colNum]);
		}
	}

	public static void CheckDataRowStatesForCreate(DataSet ds, IPlatformContext context)
	{
		foreach (DataTable table in ds.Tables)
		{
			foreach (DataRow row in table.Rows)
			{
				switch (row.RowState)
				{
				default:
					_ = 16;
					break;
				case DataRowState.Detached:
				case DataRowState.Detached | DataRowState.Unchanged:
				case DataRowState.Deleted:
					break;
				case DataRowState.Unchanged:
				case DataRowState.Added:
					continue;
				}
				context.Error.AddRowErrorTag(880374882u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralInvalidDataRowState);
			}
		}
	}

	public static void EnsureDataRowsMatchKeys(DataTable table, DataColumn column, Dictionary<Guid, object> keys, DataRowState[] dataRowStates, IPlatformContext context, PSErrorID throwError)
	{
		if (table == null)
		{
			return;
		}
		foreach (DataRow row in table.Rows)
		{
			if (dataRowStates != null)
			{
				bool flag = true;
				foreach (DataRowState dataRowState in dataRowStates)
				{
					if (row.RowState == dataRowState)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
			}
			DataRowVersion version = ((row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default);
			object obj = row[column, version];
			if (!(obj is Guid))
			{
				context.Error.AddRowErrorTag(909469541u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, throwError);
			}
			Guid key = (Guid)obj;
			if (!keys.ContainsKey(key))
			{
				context.Error.AddRowErrorTag(1920492912u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, throwError);
			}
		}
	}

	public static void EnsureDataRowsNotInState(DataTable table, DataRowState[] dataRowStates, IPlatformContext context, PSErrorID throwError)
	{
		if (table == null || table.Rows == null || table.Columns == null || dataRowStates == null || dataRowStates.Length < 1 || context == null)
		{
			return;
		}
		foreach (DataRow row in table.Rows)
		{
			foreach (DataRowState dataRowState in dataRowStates)
			{
				if (row.RowState == dataRowState)
				{
					context.Error.AddRowErrorTag(1920492914u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, throwError);
					break;
				}
			}
		}
	}

	public static void EnsureDataFieldsNotNull(DataTable table, string[] columnNames, PSErrorID[] throwErrors, IPlatformContext context)
	{
		if (table == null || table.Rows == null || table.Columns == null || columnNames == null || columnNames.Length < 1 || throwErrors == null || throwErrors.Length < 1 || context == null)
		{
			return;
		}
		DataColumn[] array = new DataColumn[columnNames.Length];
		for (int i = 0; i < columnNames.Length; i++)
		{
			DataColumn dataColumn = table.Columns[columnNames[i]];
			if (dataColumn == null)
			{
				throw new ArgumentException("Invalid column name.", "columnNames");
			}
			array[i] = dataColumn;
		}
		foreach (DataRow row in table.Rows)
		{
			DataRowVersion version = DataRowVersion.Default;
			if (row.RowState == DataRowState.Deleted)
			{
				version = DataRowVersion.Original;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (row.IsNull(array[j], version))
				{
					context.Error.AddRowErrorTag(909469542u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, throwErrors[j]);
				}
			}
		}
	}

	public static void LogErrorInformation(DataRow dr, IPlatformContext context, ProjectErrorInformation projectErrorInformation, params object[] attributeValues)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		if (projectErrorInformation == null)
		{
			return;
		}
		for (int i = 0; i < projectErrorInformation.Count; i++)
		{
			ProjectError val = projectErrorInformation[i];
			object[] array = attributeValues;
			if (array.Length == 0)
			{
				array = val.AdditionalInformation;
			}
			else if (val.AdditionalInformation.Length > 0)
			{
				array = new object[attributeValues.Length + val.AdditionalInformation.Length];
				Array.Copy(attributeValues, array, attributeValues.Length);
				Array.Copy(val.AdditionalInformation, 0, array, attributeValues.Length, val.AdditionalInformation.Length);
			}
			context.Error.AddRowErrorTag(880374884u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, (PSErrorID)val.Id, array);
		}
	}
}
