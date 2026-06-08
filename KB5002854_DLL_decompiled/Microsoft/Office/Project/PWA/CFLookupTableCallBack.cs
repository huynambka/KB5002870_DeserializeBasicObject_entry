using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal class CFLookupTableCallBack : PJServerCallBack
{
	protected struct LTSvrForm
	{
		internal string Operation;

		internal Guid Guid;

		internal string Name;

		internal byte Type;

		internal int SortOrder;

		internal string MaskInfo;

		internal string LookupTableInfo;

		internal string DeletedLTRows;
	}

	protected struct CFSvrForm
	{
		internal string Operation;

		internal Guid Guid;

		internal string Name;

		internal string Description;

		internal bool MultiLineText;

		internal byte Type;

		internal Guid EntityUid;

		internal int CustomAttribute;

		internal Guid LookupTblUid;

		internal string Formula;

		internal bool UseDefault;

		internal Guid DefaultValueUid;

		internal bool LeafOnly;

		internal bool MultiVal;

		internal bool UseForMatching;

		internal int SummaryCalc;

		internal byte Rollup;

		internal int AssignmentCalc;

		internal bool InheritNonSummary;

		internal bool InheritSummary;

		internal string GraphicalIndicator;

		internal string GraphicalSummary;

		internal string GraphicalProject;

		internal bool ShowTooltip;

		internal bool IsWorkflowControlled;

		internal bool IsEditableInVisibility;

		internal bool Required;

		internal int Access;

		internal bool Federation;

		internal Guid DepartmentUid;
	}

	protected override void ProcessRequest()
	{
		string inputAsString = GetInputAsString("_idFormID");
		SetData("idFormID", inputAsString);
		switch (inputAsString)
		{
		case "EditCFForm":
		case "CFForm":
			if (GetInputAsString("_isLookupTable") == "1")
			{
				LookupTableEditCopyDelete();
			}
			else
			{
				CustomFieldEditCopyDelete();
			}
			break;
		case "LTForm":
			LookupTableEditCopyDelete();
			break;
		}
	}

	private void LookupTableEditCopyDelete()
	{
		SetData("isLookupTable", "1");
		if (!base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.Error = 20010;
			return;
		}
		try
		{
			switch (GetInputAsString("_operation", trim: true))
			{
			case "Edit":
				EditLookupTable();
				break;
			case "Delete":
				DeleteLookupTable();
				break;
			case "Copy":
				CopyLookupTable();
				break;
			}
		}
		catch (SoapException e)
		{
			PSClientError pSClientError = new PSClientError(e);
			base.Error = (int)pSClientError.GetAllErrors()[0].ErrId;
		}
		catch
		{
			base.Error = -1;
		}
	}

	private void CustomFieldEditCopyDelete()
	{
		SetData("isLookupTable", "0");
		if (!base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.Error = 20010;
			return;
		}
		try
		{
			base.PjContext.TryPSITag(1414286u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				switch (GetInputAsString("_operation", trim: true))
				{
				case "Edit":
				{
					CFSvrForm cFSvrForm = ExtractCustomFieldFormData();
					bool flag;
					CustomFieldDataSet customFieldDataSet2;
					CustomFieldDataSet.CustomFieldsRow customFieldsRow3;
					if (cFSvrForm.Guid.Equals(Guid.Empty))
					{
						flag = true;
						customFieldDataSet2 = new CustomFieldDataSet
						{
							Locale = CultureInfo.InvariantCulture
						};
						customFieldsRow3 = (CustomFieldDataSet.CustomFieldsRow)customFieldDataSet2.CustomFields.NewRow();
						customFieldsRow3.MD_PROP_UID = PSUtility.NewSequentialUid();
						customFieldsRow3.MD_ENT_TYPE_UID = cFSvrForm.EntityUid;
						customFieldsRow3.MD_PROP_TYPE_ENUM = cFSvrForm.Type;
					}
					else
					{
						flag = false;
						customFieldDataSet2 = psi.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(new Guid[1] { cFSvrForm.Guid }, autoCheckOut: false);
						customFieldDataSet2.Locale = CultureInfo.InvariantCulture;
						customFieldsRow3 = customFieldDataSet2.CustomFields.FindByMD_PROP_UID(cFSvrForm.Guid);
						if (customFieldsRow3 == null)
						{
							base.Error = 10000;
							return;
						}
						customFieldsRow3.MD_PROP_UID = cFSvrForm.Guid;
					}
					customFieldsRow3.MD_PROP_NAME = cFSvrForm.Name;
					customFieldsRow3.MD_PROP_DESCRIPTION = cFSvrForm.Description;
					customFieldsRow3.MD_PROP_IS_MULTILINE_TEXT = cFSvrForm.MultiLineText;
					bool flag2 = cFSvrForm.CustomAttribute == 3;
					if (cFSvrForm.CustomAttribute == 4)
					{
						customFieldsRow3.MD_PROP_FORMULA = cFSvrForm.Formula;
					}
					else
					{
						customFieldsRow3.SetMD_PROP_FORMULANull();
					}
					if (flag2 && cFSvrForm.LookupTblUid != Guid.Empty)
					{
						customFieldsRow3.MD_LOOKUP_TABLE_UID = cFSvrForm.LookupTblUid;
						if (cFSvrForm.UseDefault && cFSvrForm.DefaultValueUid != Guid.Empty)
						{
							customFieldsRow3.MD_PROP_DEFAULT_VALUE = cFSvrForm.DefaultValueUid;
						}
						else
						{
							customFieldsRow3.SetMD_PROP_DEFAULT_VALUENull();
						}
						customFieldsRow3.MD_PROP_IS_LEAF_NODE_ONLY = cFSvrForm.LeafOnly;
						customFieldsRow3.MD_PROP_MAX_VALUES = ((!cFSvrForm.MultiVal) ? 1 : 250);
						customFieldsRow3.MD_PROP_USE_FOR_MATCHING = cFSvrForm.UseForMatching;
					}
					else
					{
						customFieldsRow3.SetMD_LOOKUP_TABLE_UIDNull();
						customFieldsRow3.SetMD_PROP_DEFAULT_VALUENull();
						customFieldsRow3.SetMD_PROP_IS_LEAF_NODE_ONLYNull();
						customFieldsRow3.SetMD_PROP_USE_FOR_MATCHINGNull();
						customFieldsRow3.MD_PROP_MAX_VALUES = 1;
					}
					if (cFSvrForm.DepartmentUid != Guid.Empty)
					{
						customFieldsRow3.MD_PROP_DEPARTMENT_UID = cFSvrForm.DepartmentUid;
					}
					else
					{
						customFieldsRow3.SetMD_PROP_DEPARTMENT_UIDNull();
					}
					switch (cFSvrForm.SummaryCalc)
					{
					case 0:
						customFieldsRow3.SetMD_AGGREGATION_TYPE_ENUMNull();
						break;
					case 1:
						customFieldsRow3.MD_AGGREGATION_TYPE_ENUM = cFSvrForm.Rollup;
						break;
					case 2:
						customFieldsRow3.MD_AGGREGATION_TYPE_ENUM = 9;
						break;
					}
					if (customFieldsRow3.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
					{
						customFieldsRow3.MD_PROP_ROLLDOWN_TO_ASSN = false;
					}
					else
					{
						switch (cFSvrForm.AssignmentCalc)
						{
						case 0:
							customFieldsRow3.MD_PROP_ROLLDOWN_TO_ASSN = false;
							break;
						case 1:
							customFieldsRow3.MD_PROP_ROLLDOWN_TO_ASSN = true;
							break;
						}
					}
					if (!string.IsNullOrEmpty(cFSvrForm.GraphicalIndicator))
					{
						customFieldsRow3.MD_PROP_GRAPHICAL_INDICATOR = cFSvrForm.GraphicalIndicator;
					}
					else
					{
						customFieldsRow3.SetMD_PROP_GRAPHICAL_INDICATORNull();
					}
					if (cFSvrForm.InheritNonSummary && !customFieldsRow3.IsMD_PROP_GRAPHICAL_INDICATORNull())
					{
						customFieldsRow3.MD_PROP_SUMM_GRAPHICAL_INDICATOR = customFieldsRow3.MD_PROP_GRAPHICAL_INDICATOR;
					}
					else if (!string.IsNullOrEmpty(cFSvrForm.GraphicalSummary))
					{
						customFieldsRow3.MD_PROP_SUMM_GRAPHICAL_INDICATOR = cFSvrForm.GraphicalSummary;
					}
					else
					{
						customFieldsRow3.SetMD_PROP_SUMM_GRAPHICAL_INDICATORNull();
					}
					if (cFSvrForm.InheritSummary && !customFieldsRow3.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
					{
						customFieldsRow3.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = customFieldsRow3.MD_PROP_SUMM_GRAPHICAL_INDICATOR;
					}
					else if (!string.IsNullOrEmpty(cFSvrForm.GraphicalProject))
					{
						customFieldsRow3.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = cFSvrForm.GraphicalProject;
					}
					else
					{
						customFieldsRow3.SetMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull();
					}
					if (!customFieldsRow3.IsMD_PROP_GRAPHICAL_INDICATORNull() || !customFieldsRow3.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull() || !customFieldsRow3.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
					{
						customFieldsRow3.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP = cFSvrForm.ShowTooltip;
					}
					customFieldsRow3.MD_PROP_IS_WORKFLOW_CONTROLLED = cFSvrForm.IsWorkflowControlled;
					customFieldsRow3.MD_PROP_IS_EDITABLE_IN_VISIBILITY = cFSvrForm.IsEditableInVisibility;
					customFieldsRow3.MD_PROP_IS_REQUIRED = cFSvrForm.Required;
					if (flag)
					{
						customFieldDataSet2.CustomFields.Rows.Add(customFieldsRow3);
						psi.CustomFieldsWebService.CreateCustomFields2(customFieldDataSet2, validateOnly: false, autoCheckIn: true);
					}
					else
					{
						psi.CustomFieldsWebService.UpdateCustomFields2((CustomFieldDataSet)customFieldDataSet2.GetChanges(), validateOnly: false, autoCheckIn: true);
					}
					break;
				}
				case "Delete":
				{
					Guid inputAsGuid2 = GetInputAsGuid("_guid");
					psi.CustomFieldsWebService.CheckOutCustomFields(new Guid[1] { inputAsGuid2 });
					psi.CustomFieldsWebService.DeleteCustomFields(new Guid[1] { inputAsGuid2 });
					break;
				}
				case "Copy":
				{
					Guid inputAsGuid = GetInputAsGuid("_guid");
					CustomFieldDataSet customFieldDataSet = psi.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(new Guid[1] { inputAsGuid }, autoCheckOut: false);
					customFieldDataSet.Locale = CultureInfo.InvariantCulture;
					CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(inputAsGuid);
					if (customFieldsRow == null)
					{
						base.Error = 10000;
						return;
					}
					CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = customFieldDataSet.CustomFields.NewCustomFieldsRow();
					customFieldsRow2.ItemArray = customFieldsRow.ItemArray;
					customFieldsRow2.MD_PROP_UID = PSUtility.NewSequentialUid();
					customFieldsRow2.SetMD_PROP_IDNull();
					if (!customFieldsRow.IsMD_PROP_UID_SECONDARYNull())
					{
						customFieldsRow2.MD_PROP_UID_SECONDARY = PSUtility.NewSequentialUid();
					}
					else
					{
						customFieldsRow2.SetMD_PROP_UID_SECONDARYNull();
					}
					customFieldsRow2.SetMD_PROP_ID_SECONDARYNull();
					customFieldsRow2.MD_PROP_NAME = GetInputAsString("_copyName", trim: true);
					customFieldDataSet.CustomFields.Rows.Add(customFieldsRow2);
					psi.CustomFieldsWebService.CreateCustomFields2((CustomFieldDataSet)customFieldDataSet.GetChanges(), validateOnly: false, autoCheckIn: true);
					break;
				}
				}
				base.Error = 0;
			}, delegate(PSI psi, PSClientError myerr)
			{
				base.Error = (int)myerr.GetAllErrors()[0].ErrId;
			}, () => false);
		}
		catch (Exception)
		{
			base.Error = -1;
			base.Message = "Failed";
		}
	}

	protected CFSvrForm ExtractCustomFieldFormData()
	{
		CFSvrForm result = default(CFSvrForm);
		try
		{
			result.Operation = GetInputAsString("_operation", trim: true);
			result.Guid = GetInputAsGuid("_guid");
			result.Name = GetInputAsString("_txtName", trim: true);
			result.Description = GetInputAsString("_idDescriptionTextArea", trim: true);
			result.Type = GetInputAsByte("_dropType");
			if (result.Guid.Equals(Guid.Empty))
			{
				result.EntityUid = GetInputAsGuid("_dropEntity");
			}
			result.CustomAttribute = GetInputAsInt("_radioCustomAttributes");
			if (result.CustomAttribute == 3)
			{
				switch ((CustomField.Type)result.Type)
				{
				case CustomField.Type.COST:
					result.LookupTblUid = GetInputAsGuid("_costDropLookupTable");
					break;
				case CustomField.Type.DATE:
					result.LookupTblUid = GetInputAsGuid("_dateDropLookupTable");
					break;
				case CustomField.Type.DURATION:
					result.LookupTblUid = GetInputAsGuid("_durDropLookupTable");
					break;
				case CustomField.Type.NUMBER:
					result.LookupTblUid = GetInputAsGuid("_numDropLookupTable");
					break;
				case CustomField.Type.TEXT:
					result.LookupTblUid = GetInputAsGuid("_textDropLookupTable");
					break;
				}
				result.UseDefault = GetInputAsString("_chkUseDefault", trim: true) == "1";
				string inputAsString = GetInputAsString("_inDefaultValue", trim: true);
				if (!string.IsNullOrEmpty(inputAsString))
				{
					result.DefaultValueUid = new Guid(inputAsString);
				}
				result.LeafOnly = GetInputAsString("_chkLeafOnly", trim: true) == "1";
				result.MultiVal = GetInputAsString("_chkAllowMultiVal", trim: true) == "1";
				result.UseForMatching = GetInputAsString("_chkUseForMatching", trim: true) == "1";
			}
			else if (result.CustomAttribute == 4)
			{
				result.Formula = GetInputAsString("_txtFormula");
			}
			else
			{
				result.MultiLineText = result.CustomAttribute == 2;
			}
			string inputAsString2 = GetInputAsString("_inDepartmentValue", trim: true);
			if (!string.IsNullOrEmpty(inputAsString2))
			{
				result.DepartmentUid = new Guid(inputAsString2);
			}
			result.SummaryCalc = GetInputAsInt("_radioSummaryCalc");
			switch ((CustomField.Type)result.Type)
			{
			case CustomField.Type.COST:
				result.Rollup = GetInputAsByte("_costDropRollup");
				break;
			case CustomField.Type.DATE:
				result.Rollup = GetInputAsByte("_dateDropRollup");
				break;
			case CustomField.Type.DURATION:
				result.Rollup = GetInputAsByte("_durDropRollup");
				break;
			case CustomField.Type.FLAG:
				result.Rollup = GetInputAsByte("_flagDropRollup");
				break;
			case CustomField.Type.NUMBER:
				result.Rollup = GetInputAsByte("_numDropRollup");
				break;
			case CustomField.Type.TEXT:
				result.Rollup = GetInputAsByte("_textDropRollup");
				break;
			}
			result.AssignmentCalc = GetInputAsInt("_radioAssignmentCalc");
			result.GraphicalIndicator = GetInputAsString("_GraphicalIndicator", trim: true);
			result.InheritSummary = GetInputAsString("_chkInheritSummary", trim: true) == "1";
			result.InheritNonSummary = GetInputAsString("_chkInheritNonSummary", trim: true) == "1";
			if (!result.InheritNonSummary)
			{
				result.GraphicalSummary = GetInputAsString("_GraphicalSummary", trim: true);
			}
			if (!result.InheritSummary)
			{
				result.GraphicalProject = GetInputAsString("_GraphicalProject", trim: true);
			}
			result.ShowTooltip = GetInputAsString("_chkTooltips", trim: true) == "1";
			result.IsWorkflowControlled = GetInputAsString("_chkIsWorkflowControlled", trim: true) == "1";
			result.IsEditableInVisibility = GetInputAsString("_chkIsEditableInVisibility", trim: true) == "1";
			result.Required = GetInputAsString("_radioRequired", trim: true) == "1";
			result.Access = GetInputAsInt("_radioAccess");
			result.Federation = GetInputAsString("_radioFederation", trim: true) == "1";
			return result;
		}
		catch
		{
			throw new ArgumentException("Invalid Form input");
		}
	}

	private void EditLookupTable()
	{
		LTSvrForm lTSvrForm = ExtractLookupTableFormData();
		bool flag;
		LookupTableDataSet lookupTableDataSet;
		LookupTableDataSet.LookupTablesRow lookupTablesRow;
		if (lTSvrForm.Guid.Equals(Guid.Empty))
		{
			flag = true;
			lookupTableDataSet = new LookupTableDataSet();
			lookupTableDataSet.Locale = CultureInfo.InvariantCulture;
			lookupTablesRow = lookupTableDataSet.LookupTables.NewLookupTablesRow();
			lTSvrForm.Guid = PSUtility.NewSequentialUid();
			lookupTablesRow.LT_UID = lTSvrForm.Guid;
			lookupTablesRow.LT_FILL_ALL_LEVELS = false;
			lookupTablesRow.LT_PRIMARY_LCID = base.PjContext.PageLCID;
		}
		else
		{
			flag = false;
			lookupTableDataSet = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { lTSvrForm.Guid }, autoCheckOut: false, -1);
			lookupTableDataSet.Locale = CultureInfo.InvariantCulture;
			lookupTablesRow = lookupTableDataSet.LookupTables.FindByLT_UID(lTSvrForm.Guid);
			if (lookupTablesRow == null)
			{
				base.Error = 10000;
				return;
			}
		}
		lookupTablesRow.LT_NAME = lTSvrForm.Name;
		lookupTablesRow.LT_SORT_ORDER_ENUM = (byte)lTSvrForm.SortOrder;
		if (flag)
		{
			lookupTableDataSet.LookupTables.Rows.Add(lookupTablesRow);
		}
		if (lTSvrForm.MaskInfo != null)
		{
			string[] array = lTSvrForm.MaskInfo.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Trim().Length > 0)
				{
					string[] array2 = array[i].Split('\t');
					if (int.Parse(array2[0], CultureInfo.InvariantCulture) == -1)
					{
						LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = null;
						lookupTableDataSet.LookupTableMasks.FindByLT_UIDLT_MASK_STRUCT_LEVEL(lookupTablesRow.LT_UID, i + 1)?.Delete();
						break;
					}
					LookupTableDataSet.LookupTableMasksRow orCreateMaskRow = GetOrCreateMaskRow(lookupTableDataSet, lookupTablesRow.LT_UID, i + 1);
					orCreateMaskRow.LT_MASK_STRUCT_TYPE_ENUM = byte.Parse(array2[0], CultureInfo.InvariantCulture);
					orCreateMaskRow.LT_MASK_STRUCT_LENGTH = int.Parse(array2[1], CultureInfo.InvariantCulture);
					orCreateMaskRow.LT_MASK_VALUE_SEPARATOR = ((array2.Length > 2) ? array2[2] : "");
				}
			}
			for (int num = lookupTableDataSet.LookupTableMasks.Rows.Count - 1; num >= array.Length; num--)
			{
				LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow2 = lookupTableDataSet.LookupTableMasks[num];
				if (lookupTableMasksRow2.RowState == DataRowState.Unchanged)
				{
					lookupTableMasksRow2.Delete();
				}
			}
		}
		if (lookupTableDataSet.LookupTableMasks.Rows.Count == 0)
		{
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow3 = lookupTableDataSet.LookupTableMasks.NewLookupTableMasksRow();
			lookupTableMasksRow3.LT_UID = lookupTablesRow.LT_UID;
			lookupTableMasksRow3.LT_MASK_STRUCT_LENGTH = 0;
			lookupTableMasksRow3.LT_MASK_STRUCT_LEVEL = 1;
			lookupTableMasksRow3.LT_MASK_STRUCT_TYPE_ENUM = (byte)CustomFieldUtil.GetSequenceFromCFType((CustomField.Type)lTSvrForm.Type);
			lookupTableMasksRow3.LT_MASK_VALUE_SEPARATOR = ".";
			lookupTableDataSet.LookupTableMasks.Rows.Add(lookupTableMasksRow3);
		}
		CustomField.Type cFType = CustomFieldUtil.GetCFType(lookupTablesRow);
		LookupTableDataSet.LookupTableTreesRow[] array3 = new LookupTableDataSet.LookupTableTreesRow[256];
		if (lTSvrForm.DeletedLTRows != null)
		{
			string[] array4 = lTSvrForm.DeletedLTRows.Split('\n');
			for (int j = 0; j < array4.Length; j++)
			{
				if (array4[j].Trim().Length > 0)
				{
					try
					{
						lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(new Guid(array4[j].Trim()))?.Delete();
					}
					catch (FormatException)
					{
					}
				}
			}
		}
		TextConverter textConverter = new TextConverter(base.PjContext);
		bool flag2 = false;
		string[] array5 = lTSvrForm.LookupTableInfo.Split('\n');
		for (int k = 0; k < array5.Length; k++)
		{
			if (string.IsNullOrEmpty(array5[k]))
			{
				continue;
			}
			string[] array6 = array5[k].Split('\t');
			if (array6[0].Trim().Length <= 0)
			{
				continue;
			}
			LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow;
			if (!string.IsNullOrEmpty(array6[3]) && array6[3] != Guid.Empty.ToString() && array6[3] != "null")
			{
				LookupTableDataSet.LookupTableTreesRow[] array7 = (LookupTableDataSet.LookupTableTreesRow[])lookupTableDataSet.LookupTableTrees.Select("LT_STRUCT_UID = '" + array6[3] + "'", "", DataViewRowState.OriginalRows);
				lookupTableTreesRow = ((array7.Length <= 0) ? CreateNewLookupTableRow(lTSvrForm.Guid, new Guid(array6[3]), lookupTableDataSet) : array7[0]);
			}
			else
			{
				lookupTableTreesRow = CreateNewLookupTableRow(lTSvrForm.Guid, PSUtility.NewSequentialUid(), lookupTableDataSet);
			}
			if (lookupTableTreesRow == null)
			{
				continue;
			}
			if (lookupTableTreesRow.RowState == DataRowState.Deleted)
			{
				if (!flag2)
				{
					lookupTableDataSet.EnforceConstraints = false;
					flag2 = true;
				}
				lookupTableTreesRow.RejectChanges();
			}
			switch (cFType)
			{
			case CustomField.Type.TEXT:
				try
				{
					string text = textConverter.String.Parse(array6[0]);
					if (lookupTableTreesRow.IsLT_VALUE_TEXTNull() || lookupTableTreesRow.LT_VALUE_TEXT != text)
					{
						lookupTableTreesRow.LT_VALUE_TEXT = text;
					}
				}
				catch
				{
					base.Error = -1;
					return;
				}
				break;
			case CustomField.Type.NUMBER:
				try
				{
					decimal num4 = (decimal)textConverter.Number.Parse(array6[0]);
					if (lookupTableTreesRow.IsLT_VALUE_NUMNull() || lookupTableTreesRow.LT_VALUE_NUM != num4)
					{
						lookupTableTreesRow.LT_VALUE_NUM = num4;
					}
				}
				catch
				{
					base.Error = 79;
					return;
				}
				break;
			case CustomField.Type.COST:
				try
				{
					textConverter.SetCurrency(base.PjContext.ServerCurrency);
					decimal num3 = (decimal)textConverter.Cost.Parse(array6[0]);
					if (lookupTableTreesRow.IsLT_VALUE_NUMNull() || lookupTableTreesRow.LT_VALUE_NUM != num3)
					{
						lookupTableTreesRow.LT_VALUE_NUM = num3;
					}
				}
				catch
				{
					base.Error = 70;
					return;
				}
				break;
			case CustomField.Type.DURATION:
				try
				{
					double baseValue;
					DurationFormatType type;
					int num2 = textConverter.Duration.Parse(array6[0], out baseValue, out type);
					if (lookupTableTreesRow.IsLT_VALUE_DURNull() || lookupTableTreesRow.LT_VALUE_DUR != num2)
					{
						lookupTableTreesRow.LT_VALUE_DUR = num2;
					}
					if (lookupTableTreesRow.IsLT_VALUE_DUR_FMTNull() || lookupTableTreesRow.LT_VALUE_DUR_FMT != (byte)type)
					{
						lookupTableTreesRow.LT_VALUE_DUR_FMT = (byte)type;
					}
				}
				catch
				{
					base.Error = 72;
					return;
				}
				break;
			case CustomField.Type.DATE:
				try
				{
					DateTime dateTime = textConverter.Date.Parse(array6[0]);
					if (lookupTableTreesRow.IsLT_VALUE_DATENull() || lookupTableTreesRow.LT_VALUE_DATE != dateTime)
					{
						lookupTableTreesRow.LT_VALUE_DATE = dateTime;
					}
				}
				catch
				{
					base.Error = 69;
					return;
				}
				break;
			}
			if (array6[1].Trim().Length > 0)
			{
				if (lookupTableTreesRow.IsLT_VALUE_DESCNull() || lookupTableTreesRow.LT_VALUE_DESC != array6[1])
				{
					lookupTableTreesRow.LT_VALUE_DESC = array6[1];
				}
			}
			else if (lookupTableTreesRow.IsLT_VALUE_DESCNull() || lookupTableTreesRow.LT_VALUE_DESC.Length > 0)
			{
				lookupTableTreesRow.LT_VALUE_DESC = "";
			}
			if (array6[2].Trim().Length > 0)
			{
				if (lookupTableTreesRow.IsLT_VALUE_PHONETICNull() || lookupTableTreesRow.LT_VALUE_PHONETIC != array6[2])
				{
					lookupTableTreesRow.LT_VALUE_PHONETIC = array6[2];
				}
			}
			else if (!lookupTableTreesRow.IsLT_VALUE_PHONETICNull())
			{
				lookupTableTreesRow.SetLT_VALUE_PHONETICNull();
			}
			if (lookupTablesRow.LT_SORT_ORDER_ENUM == 0 && (lookupTableTreesRow.IsLT_VALUE_SORT_INDEXNull() || lookupTableTreesRow.LT_VALUE_SORT_INDEX != (decimal)(k + 1)))
			{
				lookupTableTreesRow.LT_VALUE_SORT_INDEX = k + 1;
			}
			int num5 = 0;
			if (array6[4].Trim().Length > 0)
			{
				num5 = int.Parse(array6[4], CultureInfo.InvariantCulture);
			}
			if (num5 < 0)
			{
				continue;
			}
			array3[num5] = lookupTableTreesRow;
			if (num5 >= 1)
			{
				LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow2 = null;
				while (num5 >= 1)
				{
					lookupTableTreesRow2 = array3[num5 - 1];
					if (lookupTableTreesRow2 != null)
					{
						break;
					}
					num5--;
				}
				if (lookupTableTreesRow2 != null)
				{
					if (lookupTableTreesRow.IsLT_PARENT_STRUCT_UIDNull() || lookupTableTreesRow.LT_PARENT_STRUCT_UID != lookupTableTreesRow2.LT_STRUCT_UID)
					{
						lookupTableTreesRow.LT_PARENT_STRUCT_UID = lookupTableTreesRow2.LT_STRUCT_UID;
					}
				}
				else if (!lookupTableTreesRow.IsLT_PARENT_STRUCT_UIDNull())
				{
					lookupTableTreesRow.SetLT_PARENT_STRUCT_UIDNull();
				}
			}
			else if (!lookupTableTreesRow.IsLT_PARENT_STRUCT_UIDNull())
			{
				lookupTableTreesRow.SetLT_PARENT_STRUCT_UIDNull();
			}
		}
		if (flag2)
		{
			lookupTableDataSet.EnforceConstraints = true;
		}
		if (flag)
		{
			base.PjContext.PSI.LookupTableWebService.CreateLookupTables(lookupTableDataSet, validateOnly: false, autoCheckIn: true);
		}
		else
		{
			base.PjContext.PSI.LookupTableWebService.UpdateLookupTables((LookupTableDataSet)lookupTableDataSet.GetChanges(), validateOnly: false, autoCheckIn: true, -1);
		}
	}

	private static LookupTableDataSet.LookupTableTreesRow CreateNewLookupTableRow(Guid ltUid, Guid ltStructUid, LookupTableDataSet ltds)
	{
		LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = ltds.LookupTableTrees.NewLookupTableTreesRow();
		lookupTableTreesRow.LT_UID = ltUid;
		lookupTableTreesRow.LT_STRUCT_UID = ltStructUid;
		ltds.LookupTableTrees.AddLookupTableTreesRow(lookupTableTreesRow);
		return lookupTableTreesRow;
	}

	private void DeleteLookupTable()
	{
		Guid inputAsGuid = GetInputAsGuid("_guid");
		Guid[] array = new Guid[1] { inputAsGuid };
		base.PjContext.PSI.LookupTableWebService.CheckOutLookupTables(array);
		base.PjContext.PSI.LookupTableWebService.DeleteLookupTables(array);
	}

	private void CopyLookupTable()
	{
		Guid lT_UID = PSUtility.NewSequentialUid();
		Guid inputAsGuid = GetInputAsGuid("_guid");
		LookupTableDataSet lookupTableDataSet = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { inputAsGuid }, autoCheckOut: false, -1);
		lookupTableDataSet.Locale = CultureInfo.InvariantCulture;
		LookupTableDataSet.LookupTablesRow lookupTablesRow = lookupTableDataSet.LookupTables.FindByLT_UID(inputAsGuid);
		if (lookupTablesRow == null)
		{
			base.Error = 10000;
			return;
		}
		LookupTableDataSet.LookupTablesRow lookupTablesRow2 = lookupTableDataSet.LookupTables.NewLookupTablesRow();
		lookupTablesRow2.ItemArray = lookupTablesRow.ItemArray;
		lookupTablesRow2.LT_UID = lT_UID;
		lookupTablesRow2.LT_NAME = GetInputAsString("_copyName", trim: true);
		lookupTableDataSet.LookupTables.Rows.Add(lookupTablesRow2);
		int count = lookupTableDataSet.LookupTableMasks.Rows.Count;
		for (int i = 0; i < count; i++)
		{
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = lookupTableDataSet.LookupTableMasks[i];
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow2 = lookupTableDataSet.LookupTableMasks.NewLookupTableMasksRow();
			lookupTableMasksRow2.ItemArray = lookupTableMasksRow.ItemArray;
			lookupTableMasksRow2.LT_UID = lT_UID;
			lookupTableDataSet.LookupTableMasks.Rows.Add(lookupTableMasksRow2);
		}
		Hashtable hashtable = new Hashtable();
		count = lookupTableDataSet.LookupTableTrees.Rows.Count;
		for (int j = 0; j < count; j++)
		{
			LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = lookupTableDataSet.LookupTableTrees[j];
			LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow2 = lookupTableDataSet.LookupTableTrees.NewLookupTableTreesRow();
			lookupTableTreesRow2.ItemArray = lookupTableTreesRow.ItemArray;
			lookupTableTreesRow2.LT_UID = lT_UID;
			Guid guid = (lookupTableTreesRow2.LT_STRUCT_UID = PSUtility.NewSequentialUid());
			lookupTableDataSet.LookupTableTrees.Rows.Add(lookupTableTreesRow2);
			hashtable.Add(lookupTableTreesRow.LT_STRUCT_UID, guid);
		}
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree in lookupTableDataSet.LookupTableTrees)
		{
			if (lookupTableTree.RowState == DataRowState.Added && !lookupTableTree.IsLT_PARENT_STRUCT_UIDNull())
			{
				lookupTableTree.LT_PARENT_STRUCT_UID = (Guid)hashtable[lookupTableTree.LT_PARENT_STRUCT_UID];
			}
		}
		base.PjContext.PSI.LookupTableWebService.CreateLookupTables((LookupTableDataSet)lookupTableDataSet.GetChanges(), validateOnly: false, autoCheckIn: true);
	}

	private LTSvrForm ExtractLookupTableFormData()
	{
		LTSvrForm result = default(LTSvrForm);
		try
		{
			result.Operation = GetInputAsString("_operation", trim: true);
			result.Guid = GetInputAsGuid("_guid");
			result.Name = GetInputAsString("_txtName", trim: true);
			result.Type = GetInputAsByte("_dropType");
			result.MaskInfo = GetInputAsString("_CodeMask", trim: true);
			result.LookupTableInfo = GetInputAsString("_LookupTable", trim: false);
			result.DeletedLTRows = GetInputAsString("_DeletedLTRows", trim: false);
			result.SortOrder = GetInputAsInt("_radioSort");
			return result;
		}
		catch
		{
			throw new ArgumentException(PJUtility.GetLocalizedString("CUSTFLD_ERROR_FORMINPUT"));
		}
	}

	private LookupTableDataSet.LookupTableMasksRow GetOrCreateMaskRow(LookupTableDataSet ltds, Guid ltuid, int level)
	{
		LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = ltds.LookupTableMasks.FindByLT_UIDLT_MASK_STRUCT_LEVEL(ltuid, level);
		if (lookupTableMasksRow == null)
		{
			lookupTableMasksRow = ltds.LookupTableMasks.NewLookupTableMasksRow();
			lookupTableMasksRow.LT_UID = ltuid;
			lookupTableMasksRow.LT_MASK_STRUCT_LEVEL = level;
			ltds.LookupTableMasks.AddLookupTableMasksRow(lookupTableMasksRow);
		}
		return lookupTableMasksRow;
	}
}
