using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CustomFieldInfo
{
	public long PID { get; internal set; }

	public Guid Guid { get; internal set; }

	public string Name { get; internal set; }

	public string Description { get; internal set; }

	public bool IsMultiLineText { get; internal set; }

	public Guid EntityUID { get; internal set; }

	public CustomField.Type Type { get; internal set; }

	public int Attribute { get; internal set; }

	public Guid LookupTableGuid { get; internal set; }

	public bool IsMultiValue { get; internal set; }

	public bool IsLeafOnly { get; internal set; }

	public bool UseForMatching { get; internal set; }

	public Guid DefaultValue { get; internal set; }

	public string DefaultValueString { get; internal set; }

	public string DepartmentUid { get; internal set; }

	public string DepartmentName { get; internal set; }

	public string Formula { get; internal set; }

	public int SummaryCalc { get; internal set; }

	public int AssignmentCalc { get; internal set; }

	public int Rollup { get; internal set; }

	public bool IsGraphical { get; internal set; }

	public string GraphicalIndicator { get; internal set; }

	public string GraphicalIndicatorSummary { get; internal set; }

	public string GraphicalIndicatorProject { get; internal set; }

	public bool ShowTooltip { get; internal set; }

	public bool IsWorkflowControlled { get; internal set; }

	public bool IsEditableInVisibility { get; internal set; }

	public bool IsRequired { get; internal set; }

	public string CheckedOutDate { get; internal set; }

	public string CheckedOutBy { get; internal set; }

	public string UpdatedDate { get; internal set; }

	public bool UseDefaultValue { get; internal set; }

	public int DefaultAccess { get; internal set; }

	public int PSErrorCode { get; set; }

	public CustomFieldInfo(Guid guid)
	{
		LookupTableGuid = Guid.Empty;
		DefaultValue = Guid.Empty;
		DefaultValueString = string.Empty;
		CFHelpers instance = CFHelpers.GetInstance(PJContext.Current);
		PSErrorCode = 0;
		CustomFieldDataSet customFieldDataSet = null;
		if (!guid.Equals(Guid.Empty))
		{
			try
			{
				customFieldDataSet = instance.ReadCustomFieldsByMdPropUids2(new Guid[1] { guid });
			}
			catch (SoapException e)
			{
				bool flag = false;
				PSClientError pSClientError = new PSClientError(e);
				if (pSClientError.HasErrors)
				{
					PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
					for (int i = 0; i < allErrors.Length; i++)
					{
						if (allErrors[i].ErrId == PSErrorID.GeneralItemDoesNotExist)
						{
							flag = true;
							customFieldDataSet = null;
							break;
						}
					}
				}
				if (!flag)
				{
					throw;
				}
			}
		}
		else
		{
			customFieldDataSet = new CustomFieldDataSet();
		}
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
		if (customFieldDataSet != null)
		{
			customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(guid);
		}
		if (customFieldsRow != null)
		{
			TextConverter textConverter = new TextConverter(PJContext.Current);
			PID = customFieldsRow.MD_PROP_ID;
			Guid = customFieldsRow.MD_PROP_UID;
			Name = customFieldsRow.MD_PROP_NAME;
			Description = (customFieldsRow.IsMD_PROP_DESCRIPTIONNull() ? string.Empty : customFieldsRow.MD_PROP_DESCRIPTION);
			EntityUID = customFieldsRow.MD_ENT_TYPE_UID;
			Type = (CustomField.Type)customFieldsRow.MD_PROP_TYPE_ENUM;
			bool flag2 = CustomField.IsBuiltInCustomField(Guid);
			if (!customFieldsRow.IsMD_PROP_FORMULANull())
			{
				Attribute = 4;
			}
			else if (!customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull() || flag2)
			{
				Attribute = 3;
			}
			else if (customFieldsRow.MD_PROP_TYPE_ENUM == 21 && customFieldsRow.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
			{
				Attribute = ((!customFieldsRow.MD_PROP_IS_MULTILINE_TEXT) ? 1 : 2);
			}
			else
			{
				Attribute = 0;
			}
			IsMultiLineText = Attribute == 2;
			IsMultiValue = Attribute == 3 && customFieldsRow.MD_PROP_MAX_VALUES > 1;
			IsLeafOnly = Attribute == 3 && !customFieldsRow.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && customFieldsRow.MD_PROP_IS_LEAF_NODE_ONLY;
			if (customFieldsRow.IsMD_PROP_USE_FOR_MATCHINGNull())
			{
				UseForMatching = false;
			}
			else
			{
				UseForMatching = customFieldsRow.MD_PROP_USE_FOR_MATCHING;
			}
			if (Attribute == 3)
			{
				if (!customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
				{
					LookupTableGuid = customFieldsRow.MD_LOOKUP_TABLE_UID;
				}
			}
			else
			{
				LookupTableGuid = Guid.Empty;
			}
			UseDefaultValue = false;
			DefaultValue = Guid.Empty;
			DefaultValueString = string.Empty;
			if (!customFieldsRow.IsMD_PROP_DEFAULT_VALUENull() && Attribute == 3)
			{
				try
				{
					LookupTableDataSet lookupTableDataSet = instance.ReadLookupTablesByUids(new Guid[1] { LookupTableGuid }, PJContext.Current.PageLCID);
					LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(customFieldsRow.MD_PROP_DEFAULT_VALUE);
					if (lookupTableTreesRow != null)
					{
						UseDefaultValue = true;
						DefaultValue = customFieldsRow.MD_PROP_DEFAULT_VALUE;
						if (customFieldsRow.MD_PROP_TYPE_ENUM != 21)
						{
							DefaultValueString = CustomFieldUtility.GetLookupTableRowValue(lookupTableTreesRow, CustomFieldUtility.GetSequenceFromCFType((CustomField.Type)customFieldsRow.MD_PROP_TYPE_ENUM), PJContext.Current.ServerCurrency, DateFormatType.ShortDateTime, textConverter);
						}
						else
						{
							DefaultValueString = ((!lookupTableTreesRow.IsLT_VALUE_FULLNull()) ? lookupTableTreesRow.LT_VALUE_FULL : ((!lookupTableTreesRow.IsLT_VALUE_TEXTNull()) ? lookupTableTreesRow.LT_VALUE_TEXT : ""));
						}
					}
				}
				catch (SoapException)
				{
				}
			}
			Formula = ((Attribute == 4) ? customFieldsRow.MD_PROP_FORMULA : null);
			DepartmentUid = string.Empty;
			DepartmentName = string.Empty;
			if (!customFieldsRow.IsMD_PROP_DEPARTMENT_UIDNull())
			{
				DepartmentsDataSet departmentsDataSet = instance.ReadDepartments(PJContext.Current.PageLCID);
				DepartmentsDataSet.DepartmentsRow departmentsRow = departmentsDataSet.Departments.FindByDEPARTMENT_UID(customFieldsRow.MD_PROP_DEPARTMENT_UID);
				if (departmentsRow != null)
				{
					DepartmentUid = customFieldsRow.MD_PROP_DEPARTMENT_UID.ToString("D", CultureInfo.InvariantCulture);
					DepartmentName = departmentsRow.DEPARTMENT_FULLNAME;
				}
			}
			if (customFieldsRow.IsMD_AGGREGATION_TYPE_ENUMNull() || flag2 || customFieldsRow.MD_AGGREGATION_TYPE_ENUM == 10)
			{
				SummaryCalc = 0;
			}
			else
			{
				SummaryCalc = ((customFieldsRow.MD_AGGREGATION_TYPE_ENUM != 9) ? 1 : 2);
			}
			Rollup = ((SummaryCalc == 1) ? customFieldsRow.MD_AGGREGATION_TYPE_ENUM : 0);
			if (customFieldsRow.IsMD_PROP_ROLLDOWN_TO_ASSNNull())
			{
				AssignmentCalc = 0;
			}
			else
			{
				AssignmentCalc = (customFieldsRow.MD_PROP_ROLLDOWN_TO_ASSN ? 1 : 0);
			}
			IsGraphical = !customFieldsRow.IsMD_PROP_GRAPHICAL_INDICATORNull() || !customFieldsRow.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull() || !customFieldsRow.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull();
			GraphicalIndicator = null;
			GraphicalIndicatorSummary = null;
			GraphicalIndicatorProject = null;
			ShowTooltip = customFieldsRow.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP;
			if (!customFieldsRow.IsMD_PROP_GRAPHICAL_INDICATORNull())
			{
				GraphicalIndicator = customFieldsRow.MD_PROP_GRAPHICAL_INDICATOR;
			}
			if (!customFieldsRow.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
			{
				GraphicalIndicatorSummary = customFieldsRow.MD_PROP_SUMM_GRAPHICAL_INDICATOR;
			}
			if (!customFieldsRow.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
			{
				GraphicalIndicatorProject = customFieldsRow.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR;
			}
			IsWorkflowControlled = customFieldsRow.MD_PROP_IS_WORKFLOW_CONTROLLED;
			if (!customFieldsRow.IsMD_PROP_IS_EDITABLE_IN_VISIBILITYNull())
			{
				IsEditableInVisibility = customFieldsRow.MD_PROP_IS_EDITABLE_IN_VISIBILITY;
			}
			IsRequired = customFieldsRow.MD_PROP_IS_REQUIRED;
			if (!customFieldsRow.IsMD_PROP_CHECKOUTBYNull())
			{
				ResourceDataSet resourceDataSet = instance.ResourceUserGuidsToNames(new Guid[1] { customFieldsRow.MD_PROP_CHECKOUTBY });
				if (resourceDataSet.Resources.Rows.Count > 0)
				{
					CheckedOutBy = resourceDataSet.Resources[0].RES_NAME;
				}
				else
				{
					CheckedOutBy = string.Empty;
				}
				if (!customFieldsRow.IsMD_PROP_CHECKOUTDATENull())
				{
					CheckedOutDate = textConverter.Date.ToString(customFieldsRow.MD_PROP_CHECKOUTDATE, DateFormatType.ShortDate) + ' ' + textConverter.Date.ToString(customFieldsRow.MD_PROP_CHECKOUTDATE, DateFormatType.ShortDate);
				}
				else
				{
					CheckedOutDate = string.Empty;
				}
			}
			else
			{
				CheckedOutBy = PJContext.Current.UserName;
				CheckedOutDate = textConverter.Date.ToString(PJUtility.GetTodaysLocalDate(), DateFormatType.ShortDate);
			}
			if (!customFieldsRow.IsMOD_DATENull())
			{
				UpdatedDate = textConverter.Date.ToString(customFieldsRow.MOD_DATE, DateFormatType.ShortDate) + ' ' + textConverter.Date.ToString(customFieldsRow.MOD_DATE, DateFormatType.ShortTime);
			}
			else
			{
				UpdatedDate = string.Empty;
			}
		}
		else
		{
			PID = -1L;
			Name = null;
			Description = null;
			Guid = Guid.Empty;
			EntityUID = Guid.Empty;
			Type = CustomField.Type.TEXT;
			Attribute = 1;
			LookupTableGuid = Guid.Empty;
			Formula = null;
			DepartmentUid = string.Empty;
			DepartmentName = string.Empty;
			SummaryCalc = 0;
			AssignmentCalc = 0;
			Rollup = 0;
			GraphicalIndicator = null;
			GraphicalIndicatorSummary = null;
			GraphicalIndicatorProject = null;
			CheckedOutBy = string.Empty;
			CheckedOutDate = string.Empty;
			UpdatedDate = string.Empty;
			IsEditableInVisibility = false;
		}
		DefaultAccess = 0;
	}
}
