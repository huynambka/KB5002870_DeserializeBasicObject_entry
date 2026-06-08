using System;
using System.Data;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetCustomField
{
	private bool updatedByUser;

	protected TimesheetDataSet.CustomFieldsRow FieldRow { get; private set; }

	internal DataRowState State => FieldRow.RowState;

	internal Guid TimesheetUid => FieldRow.TS_UID;

	internal Guid TimesheetLineUid
	{
		get
		{
			return FieldRow.TS_LINE_UID;
		}
		set
		{
			FieldRow.TS_LINE_UID = value;
		}
	}

	internal Guid MdPropUid => FieldRow.MD_PROP_UID;

	internal Guid CustomFieldUid => FieldRow.CUSTOM_FIELD_UID;

	internal bool UpdatedByUser
	{
		get
		{
			return updatedByUser;
		}
		set
		{
			updatedByUser = value;
		}
	}

	internal TimesheetCustomField(TimesheetDataSet.CustomFieldsRow fieldRow)
	{
		if (fieldRow == null)
		{
			throw new ArgumentNullException("fieldRow");
		}
		FieldRow = fieldRow;
	}

	internal void Delete()
	{
		FieldRow.Delete();
	}

	internal void RevertUnchangedData()
	{
		if (State == DataRowState.Modified && FieldRow["MD_PROP_ID"].Equals(FieldRow["MD_PROP_ID", DataRowVersion.Original]) && FieldRow["FIELD_TYPE_ENUM"].Equals(FieldRow["FIELD_TYPE_ENUM", DataRowVersion.Original]) && FieldRow["FLAG_VALUE"].Equals(FieldRow["FLAG_VALUE", DataRowVersion.Original]) && FieldRow["DUR_VALUE"].Equals(FieldRow["DUR_VALUE", DataRowVersion.Original]) && FieldRow["NUM_VALUE"].Equals(FieldRow["NUM_VALUE", DataRowVersion.Original]) && FieldRow["DUR_FMT"].Equals(FieldRow["DUR_FMT", DataRowVersion.Original]) && FieldRow["DATE_VALUE"].Equals(FieldRow["DATE_VALUE", DataRowVersion.Original]) && FieldRow["CODE_VALUE"].Equals(FieldRow["CODE_VALUE", DataRowVersion.Original]) && FieldRow["TEXT_VALUE"].Equals(FieldRow["TEXT_VALUE", DataRowVersion.Original]) && FieldRow["INDICATOR_VALUE"].Equals(FieldRow["INDICATOR_VALUE", DataRowVersion.Original]))
		{
			FieldRow.AcceptChanges();
		}
	}

	internal T Field<T>(string fieldName)
	{
		return FieldRow.Field<T>(fieldName);
	}

	internal void SetField<T>(string fieldName, T value)
	{
		FieldRow.SetField(fieldName, value);
	}

	internal void ImportValues(DataRow importRow)
	{
		FieldRow["MD_PROP_ID"] = importRow["MD_PROP_ID"];
		FieldRow["FIELD_TYPE_ENUM"] = importRow["FIELD_TYPE_ENUM"];
		FieldRow["FLAG_VALUE"] = importRow["FLAG_VALUE"];
		FieldRow["DUR_VALUE"] = importRow["DUR_VALUE"];
		FieldRow["NUM_VALUE"] = importRow["NUM_VALUE"];
		FieldRow["DUR_FMT"] = importRow["DUR_FMT"];
		FieldRow["DATE_VALUE"] = importRow["DATE_VALUE"];
		FieldRow["CODE_VALUE"] = importRow["CODE_VALUE"];
		FieldRow["TEXT_VALUE"] = importRow["TEXT_VALUE"];
		FieldRow["INDICATOR_VALUE"] = importRow["INDICATOR_VALUE"];
	}

	internal void ImportValues(TimesheetCustomField customField)
	{
		ImportValues(customField.FieldRow);
	}
}
