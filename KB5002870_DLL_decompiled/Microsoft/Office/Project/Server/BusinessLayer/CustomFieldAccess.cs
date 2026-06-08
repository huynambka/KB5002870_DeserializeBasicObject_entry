using System;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CustomFieldAccess : IFieldAccess
{
	private IPlatformContext _context;

	private Guid _mdPropUid;

	public CustomFieldAccess(IPlatformContext context, Guid mdPropUid)
	{
		_context = context;
		_mdPropUid = mdPropUid;
	}

	public int CompareProperty(ProjectDataSet ds, object propertyValue)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldRow = GetCustomFieldRow();
		if (customFieldRow.IsMD_LOOKUP_TABLE_UIDNull())
		{
			object obj = ReadProperty(ds);
			switch ((CustomField.Type)customFieldRow.MD_PROP_TYPE_ENUM)
			{
			case CustomField.Type.TEXT:
				return ProjectPropertyComparator.Compare((string)obj, ProjectPropertyValues.ToText(propertyValue));
			case CustomField.Type.COST:
			case CustomField.Type.NUMBER:
				return ProjectPropertyComparator.Compare((decimal)obj, ProjectPropertyValues.ToNumeric(propertyValue));
			case CustomField.Type.FLAG:
				return ProjectPropertyComparator.Compare((bool)obj, ProjectPropertyValues.ToFlag(propertyValue));
			case CustomField.Type.DATE:
				return ProjectPropertyComparator.Compare((DateTime)obj, ProjectPropertyValues.ToDateTime(propertyValue));
			case CustomField.Type.DURATION:
				return ProjectPropertyComparator.Compare((int)obj, ProjectPropertyValues.ToDuration(propertyValue));
			default:
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown custom field type: mdPropUid = {0}, MD_PROP_TYPE_ENUM = {1}", new object[2] { _mdPropUid, customFieldRow.MD_PROP_TYPE_ENUM }), "ds");
			}
		}
		Guid lookupTableCode = GetLookupTableCode(GetLookupTableDS(customFieldRow), customFieldRow, propertyValue);
		DataRowView[] customFieldData = GetCustomFieldData(ds);
		if (customFieldData.Select((DataRowView row) => ((ProjectDataSet.ProjectCustomFieldsRow)row.Row).CODE_VALUE).Contains(lookupTableCode))
		{
			if (customFieldData.Length == 1)
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public bool PropertyContains(ProjectDataSet ds, object propertyValue)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldRow = GetCustomFieldRow();
		if (customFieldRow.IsMD_LOOKUP_TABLE_UIDNull())
		{
			if (customFieldRow.MD_PROP_TYPE_ENUM != 21)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown custom field type: mdPropUid = {0}, MD_PROP_TYPE_ENUM = {1}", new object[2] { _mdPropUid, customFieldRow.MD_PROP_TYPE_ENUM }), "ds");
			}
			string prop = ProjectPropertyValues.ToText(propertyValue);
			return ProjectPropertyComparator.Contains((string)ReadProperty(ds), prop);
		}
		Guid lookupTableCode = GetLookupTableCode(GetLookupTableDS(customFieldRow), customFieldRow, propertyValue);
		DataRowView[] customFieldData = GetCustomFieldData(ds);
		return customFieldData.Select((DataRowView row) => ((ProjectDataSet.ProjectCustomFieldsRow)row.Row).CODE_VALUE).Contains(lookupTableCode);
	}

	public object ReadProperty(ProjectDataSet ds)
	{
		DataRowView[] customFieldData = GetCustomFieldData(ds);
		if (customFieldData.Length == 0)
		{
			return null;
		}
		CustomFieldDataSet.CustomFieldsRow customFieldRow = GetCustomFieldRow();
		if (customFieldRow.IsMD_LOOKUP_TABLE_UIDNull())
		{
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = customFieldData[0].Row as ProjectDataSet.ProjectCustomFieldsRow;
			return (CustomField.Type)customFieldRow.MD_PROP_TYPE_ENUM switch
			{
				CustomField.Type.TEXT => projectCustomFieldsRow.TEXT_VALUE, 
				CustomField.Type.NUMBER => projectCustomFieldsRow.NUM_VALUE, 
				CustomField.Type.FLAG => projectCustomFieldsRow.FLAG_VALUE, 
				CustomField.Type.DATE => projectCustomFieldsRow.DATE_VALUE, 
				CustomField.Type.COST => projectCustomFieldsRow.NUM_VALUE / (decimal)CostConverter.CostMultiplier, 
				CustomField.Type.DURATION => projectCustomFieldsRow.DUR_VALUE, 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown custom field type: mdPropUid = {0}, MD_PROP_TYPE_ENUM = {1}", new object[2] { _mdPropUid, customFieldRow.MD_PROP_TYPE_ENUM }), "ds"), 
			};
		}
		Lazy<LookupTableDataSet> lookupTableDS = GetLookupTableDS(customFieldRow);
		if (customFieldData.Length > 1)
		{
			object[] array = new object[customFieldData.Length];
			for (int i = 0; i < customFieldData.Length; i++)
			{
				array[i] = GetLookupTableValue(lookupTableDS, customFieldRow, ((ProjectDataSet.ProjectCustomFieldsRow)customFieldData[i].Row).CODE_VALUE);
			}
			return array;
		}
		return GetLookupTableValue(lookupTableDS, customFieldRow, ((ProjectDataSet.ProjectCustomFieldsRow)customFieldData[0].Row).CODE_VALUE);
	}

	public void UpdateProperty(ProjectDataSet ds, object propertyValue)
	{
		DataRowView[] customFieldData = GetCustomFieldData(ds);
		if (propertyValue == null)
		{
			DataRowView[] array = customFieldData;
			foreach (DataRowView dataRowView in array)
			{
				dataRowView.Row.Delete();
			}
			return;
		}
		ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = null;
		CustomFieldDataSet.CustomFieldsRow customFieldRow = GetCustomFieldRow();
		if (customFieldRow.IsMD_LOOKUP_TABLE_UIDNull())
		{
			if (customFieldData.Length == 1)
			{
				projectCustomFieldsRow = customFieldData[0].Row as ProjectDataSet.ProjectCustomFieldsRow;
			}
			if (projectCustomFieldsRow == null)
			{
				projectCustomFieldsRow = ds.ProjectCustomFields.NewProjectCustomFieldsRow();
			}
			switch ((CustomField.Type)customFieldRow.MD_PROP_TYPE_ENUM)
			{
			case CustomField.Type.TEXT:
				projectCustomFieldsRow.TEXT_VALUE = ProjectPropertyValues.ToText(propertyValue);
				break;
			case CustomField.Type.NUMBER:
				projectCustomFieldsRow.NUM_VALUE = ProjectPropertyValues.ToNumeric(propertyValue);
				break;
			case CustomField.Type.FLAG:
				projectCustomFieldsRow.FLAG_VALUE = ProjectPropertyValues.ToFlag(propertyValue);
				break;
			case CustomField.Type.DATE:
				projectCustomFieldsRow.DATE_VALUE = ProjectPropertyValues.ToDateTime(propertyValue);
				break;
			case CustomField.Type.COST:
				projectCustomFieldsRow.NUM_VALUE = ProjectPropertyValues.ToNumeric(propertyValue) * (decimal)CostConverter.CostMultiplier;
				break;
			case CustomField.Type.DURATION:
				projectCustomFieldsRow.DUR_VALUE = ProjectPropertyValues.ToDuration(propertyValue);
				break;
			default:
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown custom field type: mdPropUid = {0}, MD_PROP_TYPE_ENUM = {1}", new object[2] { _mdPropUid, customFieldRow.MD_PROP_TYPE_ENUM }), "ds");
			}
		}
		else
		{
			if (customFieldData.Length != 0)
			{
				if (customFieldRow.MD_PROP_MAX_VALUES == 1)
				{
					projectCustomFieldsRow = customFieldData[0].Row as ProjectDataSet.ProjectCustomFieldsRow;
				}
				else if (customFieldData.Select((DataRowView row) => ((ProjectDataSet.ProjectCustomFieldsRow)row.Row).CODE_VALUE).Contains(ProjectPropertyValues.ToCode(propertyValue)))
				{
					return;
				}
			}
			if (projectCustomFieldsRow == null)
			{
				projectCustomFieldsRow = ds.ProjectCustomFields.NewProjectCustomFieldsRow();
			}
			projectCustomFieldsRow.CODE_VALUE = GetLookupTableCode(GetLookupTableDS(customFieldRow), customFieldRow, propertyValue);
		}
		if (projectCustomFieldsRow.RowState == DataRowState.Detached)
		{
			projectCustomFieldsRow.PROJ_UID = ds.Project[0].PROJ_UID;
			projectCustomFieldsRow.MD_PROP_UID = customFieldRow.MD_PROP_UID;
			projectCustomFieldsRow.FIELD_TYPE_ENUM = customFieldRow.MD_PROP_TYPE_ENUM;
			projectCustomFieldsRow.MD_PROP_ID = customFieldRow.MD_PROP_ID;
			projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			ds.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow);
		}
	}

	private CustomFieldDataSet.CustomFieldsRow GetCustomFieldRow()
	{
		CustomFields customFields = new CustomFields(_context);
		CustomFieldDataSet customFieldDataSet = customFields.ReadCustomFieldsByMdPropUids(new Guid[1] { _mdPropUid }, autoCheckOut: false);
		return customFieldDataSet.CustomFields[0];
	}

	private DataRowView[] GetCustomFieldData(ProjectDataSet ds)
	{
		DataView defaultView = ds.ProjectCustomFields.DefaultView;
		defaultView.Sort = "MD_PROP_UID";
		return defaultView.FindRows(_mdPropUid);
	}

	private Lazy<LookupTableDataSet> GetLookupTableDS(CustomFieldDataSet.CustomFieldsRow cfRow)
	{
		return new Lazy<LookupTableDataSet>(delegate
		{
			LookupTable lookupTable = new LookupTable(_context);
			return lookupTable.ReadLookupTablesByUids(new Guid[1] { cfRow.MD_LOOKUP_TABLE_UID }, autoCheckOut: false, _context.LanguageCulture.LCID);
		});
	}

	private Guid GetLookupTableCode(Lazy<LookupTableDataSet> ltDs, CustomFieldDataSet.CustomFieldsRow cfRow, object value)
	{
		try
		{
			return ProjectPropertyValues.ToCode(value);
		}
		catch (ArgumentException ex)
		{
			_context.Error.SendEventWithExceptionTag(83203u, ULSCat.msoulscat_PS_PWAWorkflow, PSUlsEventID.WorkflowActivityCustomFieldReverseLookup, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "GetLookupTableCode attempting a reverse lookup: mdPropUid = {0}, MD_PROP_TYPE_ENUM = {1}", new object[2] { _mdPropUid, cfRow.MD_PROP_TYPE_ENUM }), ex);
		}
		LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = (from ltRow in ltDs.Value.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>()
			where (CustomField.Type)cfRow.MD_PROP_TYPE_ENUM switch
			{
				CustomField.Type.TEXT => ltRow.LT_VALUE_TEXT == ProjectPropertyValues.ToText(value), 
				CustomField.Type.COST => ltRow.LT_VALUE_NUM == ProjectPropertyValues.ToNumeric(value) * (decimal)CostConverter.CostMultiplier, 
				CustomField.Type.NUMBER => ltRow.LT_VALUE_NUM == ProjectPropertyValues.ToNumeric(value), 
				CustomField.Type.DATE => ltRow.LT_VALUE_DATE == ProjectPropertyValues.ToDateTime(value), 
				CustomField.Type.DURATION => ltRow.LT_VALUE_DUR == ProjectPropertyValues.ToDuration(value), 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown custom field type: mdPropUid = {0}, type = {1}, MD_PROP_TYPE_ENUM = {2}", new object[3]
				{
					_mdPropUid,
					value.GetType(),
					cfRow.MD_PROP_TYPE_ENUM
				})), 
			}
			select ltRow).FirstOrDefault();
		if (lookupTableTreesRow == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown lookup table value: mdPropUid = {0}, type = {1}, MD_PROP_TYPE_ENUM = {2}", new object[3]
			{
				_mdPropUid,
				value.GetType(),
				cfRow.MD_PROP_TYPE_ENUM
			}));
		}
		return lookupTableTreesRow.LT_STRUCT_UID;
	}

	private object GetLookupTableValue(Lazy<LookupTableDataSet> ltDs, CustomFieldDataSet.CustomFieldsRow cfRow, Guid codeValue)
	{
		LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = ltDs.Value.LookupTableTrees.FindByLT_STRUCT_UID(codeValue);
		if (lookupTableTreesRow == null)
		{
			return null;
		}
		return (CustomField.Type)cfRow.MD_PROP_TYPE_ENUM switch
		{
			CustomField.Type.TEXT => lookupTableTreesRow.LT_VALUE_TEXT, 
			CustomField.Type.COST => lookupTableTreesRow.LT_VALUE_NUM / (decimal)CostConverter.CostMultiplier, 
			CustomField.Type.NUMBER => lookupTableTreesRow.LT_VALUE_NUM, 
			CustomField.Type.DATE => lookupTableTreesRow.LT_VALUE_DATE, 
			CustomField.Type.DURATION => lookupTableTreesRow.LT_VALUE_DUR, 
			_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown custom field type: mdPropUid = {0}, LT_STRUCT_UID = {1}, MD_PROP_TYPE_ENUM = {2}", new object[3] { _mdPropUid, codeValue, cfRow.MD_PROP_TYPE_ENUM }), "cfRow"), 
		};
	}
}
