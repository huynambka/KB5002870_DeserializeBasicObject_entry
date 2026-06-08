using System;
using System.Data;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class ViewField : IViewField
{
	public string SQLName { get; set; }

	public ConversionType? ConvType { get; set; }

	public Guid Uid { get; set; }

	public Guid? TableUid { get; set; }

	public ViewConstants.FieldType FieldType { get; set; }

	public string ConvString { get; set; }

	public bool IsMultiValue { get; set; }

	public bool IsMultilineText { get; set; }

	public Guid? LookupTableUid { get; set; }

	public ViewField()
	{
	}

	protected ViewField(StaticViewFieldsData.StaticViewFieldData field)
	{
		SQLName = field.SQLName;
		TableUid = field.WtableUid;
		Uid = field.Uid;
		FieldType = (ViewConstants.FieldType)field.IsCustomField;
		try
		{
			ConvType = (ConversionType)Enum.ToObject(typeof(ConversionType), field.TextConvType);
		}
		catch (ArgumentException)
		{
		}
	}

	public override int GetHashCode()
	{
		return Uid.GetHashCode();
	}

	protected static void TryAssignValue(DataRow dr, string fieldKey, object toAssign)
	{
		if (toAssign != null && dr.Table.Columns.Contains(fieldKey))
		{
			Type dataType = dr.Table.Columns[fieldKey].DataType;
			try
			{
				dr[fieldKey] = Convert.ChangeType(toAssign, dataType);
			}
			catch (InvalidCastException)
			{
			}
		}
	}

	protected static void TryAssignValue<T>(DataRow dr, string fieldKey, T? toAssign) where T : struct
	{
		if (toAssign.HasValue)
		{
			TryAssignValue(dr, fieldKey, toAssign.Value);
		}
	}

	public virtual void PopulateDataRow(DataRow dr)
	{
		dr["WFIELD_UID"] = Uid;
		TryAssignValue(dr, "WTABLE_UID", TableUid);
		TryAssignValue(dr, "WFIELD_NAME_SQL", SQLName);
		TryAssignValue(dr, "CONV_STRING", ConvString);
		TryAssignValue(dr, "WFIELD_TEXTCONV_TYPE", ConvType);
		TryAssignValue(dr, "WFIELD_IS_CUSTOM_FIELD", FieldType);
	}
}
