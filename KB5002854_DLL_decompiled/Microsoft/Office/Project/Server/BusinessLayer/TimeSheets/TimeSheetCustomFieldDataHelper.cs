using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal static class TimeSheetCustomFieldDataHelper
{
	public static bool UpdateCustomFieldData(TimesheetLine timesheetLine, TextConverter tc, PropUpdate propUpdate, string dataValue)
	{
		try
		{
			Guid mdPropUid = default(Guid);
			ref Guid reference = ref mdPropUid;
			reference = new Guid(propUpdate.FieldKey);
			DataRow customFieldDefinition = timesheetLine.ParentTimesheet.GetCustomFieldDefinition(mdPropUid);
			if (customFieldDefinition != null)
			{
				mdPropUid = customFieldDefinition.Field<Guid>("MD_PROP_UID_SECONDARY");
				TimesheetCustomField timesheetCustomField = timesheetLine.CustomFields.FirstOrDefault((TimesheetCustomField cf) => cf.MdPropUid == mdPropUid);
				if (timesheetCustomField == null)
				{
					timesheetCustomField = timesheetLine.ParentTimesheet.CreateCustomField(mdPropUid);
					timesheetLine.AddCustomField(timesheetCustomField);
				}
				timesheetCustomField.UpdatedByUser = true;
				if (!customFieldDefinition.Field<Guid?>("MD_LOOKUP_TABLE_UID").HasValue)
				{
					SetCustomFieldValue(timesheetCustomField, tc, dataValue);
				}
				else
				{
					string codeValue = ((propUpdate.NewProp.DataValue != null) ? propUpdate.NewProp.DataValue.ToString() : string.Empty);
					SetCustomFieldLookupValue(timesheetCustomField, tc, dataValue, codeValue);
				}
				return true;
			}
		}
		catch (FormatException)
		{
		}
		return false;
	}

	private static void SetCustomFieldValue(TimesheetCustomField customField, TextConverter tc, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			ClearCustomFieldValue(customField);
			return;
		}
		switch ((CustomField.Type)customField.Field<byte>("FIELD_TYPE_ENUM"))
		{
		case CustomField.Type.TEXT:
			customField.SetField("TEXT_VALUE", (object)value);
			break;
		case CustomField.Type.NUMBER:
			customField.SetField("NUM_VALUE", (object)(decimal)tc.Number.Parse(value));
			break;
		case CustomField.Type.COST:
			customField.SetField("NUM_VALUE", (object)(decimal)tc.Cost.Parse(value));
			break;
		case CustomField.Type.DURATION:
			customField.SetField("DUR_VALUE", (object)tc.Duration.Parse(value));
			break;
		case CustomField.Type.DATE:
		case CustomField.Type.FINISHDATE:
			customField.SetField("DATE_VALUE", (object)tc.Date.Parse(value));
			break;
		case CustomField.Type.FLAG:
			customField.SetField("FLAG_VALUE", (object)tc.YesNo.Parse(value));
			break;
		}
	}

	private static void ClearCustomFieldValue(TimesheetCustomField customField)
	{
		customField.SetField("TEXT_VALUE", (object)DBNull.Value);
		customField.SetField("NUM_VALUE", (object)DBNull.Value);
		customField.SetField("DUR_VALUE", (object)DBNull.Value);
		customField.SetField("DATE_VALUE", (object)DBNull.Value);
		customField.SetField("FLAG_VALUE", (object)DBNull.Value);
		customField.SetField("CODE_VALUE", (object)DBNull.Value);
	}

	private static void SetCustomFieldLookupValue(TimesheetCustomField customField, TextConverter tc, string value, string codeValue)
	{
		if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(codeValue))
		{
			ClearCustomFieldValue(customField);
			return;
		}
		customField.SetField("CODE_VALUE", new Guid(codeValue));
		SetCustomFieldValue(customField, tc, value);
	}
}
