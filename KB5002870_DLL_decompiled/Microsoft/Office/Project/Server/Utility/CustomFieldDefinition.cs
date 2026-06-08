using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

internal class CustomFieldDefinition : ICustomFieldDefinitionDataProvider
{
	private ICustomFieldDefinitionDataProvider _data;

	private CustomFieldLookupTable _lookupTable;

	public CustomFieldLookupTable LookupTable => _lookupTable;

	public CustomFieldPivotInfo PivotInfo
	{
		get
		{
			if (!ConvType.HasValue)
			{
				return null;
			}
			return CustomFieldUtility.CustomFieldPivotMap[ConvType.Value];
		}
	}

	public bool IsMultiValue => _data.IsMultiValue;

	public bool IsGraphicalIndicator => _data.IsGraphicalIndicator;

	public bool ShowGraphicalIndicatorToolTip => _data.ShowGraphicalIndicatorToolTip;

	public ConversionType? ConvType => _data.ConvType;

	public Guid Uid => _data.Uid;

	public Guid? LookupTableUid => _data.LookupTableUid;

	public bool IsLeafOnly => _data.IsLeafOnly;

	public bool IsRequired => _data.IsRequired;

	public string Formula => _data.Formula;

	public CustomField.SummaryRollup SummaryRollup => _data.SummaryRollup;

	public Guid? SecondaryUid => _data.SecondaryUid;

	public bool IsEnterprise => _data.IsEnterprise;

	public bool IsAggregate => _data.IsAggregate;

	public string Name => _data.Name;

	public object DefaultValue => _data.DefaultValue;

	public bool HasDefaultValue => _data.HasDefaultValue;

	public CustomFieldEntityType EntityType => _data.EntityType;

	public int PropId => _data.PropId;

	public int? SecondaryPropId => _data.SecondaryPropId;

	public CustomFieldDefinition(ICustomFieldDefinitionDataProvider data, CustomFieldLookupTable lookupTable)
	{
		_data = data;
		_lookupTable = lookupTable;
	}

	public object GetDataValue(DataRow cfVal)
	{
		if (LookupTable != null)
		{
			return cfVal.Field<object>("CODE_VALUE");
		}
		return cfVal.Field<object>(PivotInfo.ValueColName);
	}

	public object GetDataValueWithLookup(DataRow cfVal)
	{
		object dataValue = GetDataValue(cfVal);
		if (LookupTable != null)
		{
			return GetDataValueFromLookupTable(dataValue);
		}
		return dataValue;
	}

	public string GetLocalizedValue(DataRow cfVal, TextConverter conv)
	{
		object dataValue = GetDataValue(cfVal);
		if (dataValue == null)
		{
			return string.Empty;
		}
		DataRow dataRow = ((LookupTable == null) ? cfVal : (cfVal.IsNull("CODE_VALUE") ? null : LookupTable.Values[cfVal.Field<Guid>("CODE_VALUE")]));
		string text = ((LookupTable == null) ? PivotInfo.FormatColName : PivotInfo.LookupTableFormatColName);
		int formatType = ((string.IsNullOrEmpty(text) || dataRow == null || dataRow.IsNull(text)) ? (-1) : ((int)dataRow[text]));
		return GetLocalizedValue(dataValue, formatType, conv);
	}

	public string GetLocalizedValue(object dataValue, int formatType, TextConverter conv)
	{
		if (dataValue is DBNull || !ConvType.HasValue || dataValue == null)
		{
			return string.Empty;
		}
		if (LookupTable != null)
		{
			dataValue = GetDataValueFromLookupTable(dataValue);
		}
		if (dataValue != null)
		{
			return conv.ToString(ConvType.Value, formatType, dataValue);
		}
		return string.Empty;
	}

	public object GetDataValueFromLookupTable(object dataValue)
	{
		Guid? guid = dataValue as Guid?;
		if (guid.HasValue && LookupTable.Values.TryGetValue(guid.Value, out var value))
		{
			dataValue = value?.Field<object>(PivotInfo.LookupTableValue1ColName);
			dataValue = ((dataValue == null && !string.IsNullOrEmpty(PivotInfo.LookupTableValue2ColName)) ? value.Field<object>(PivotInfo.LookupTableValue2ColName) : dataValue);
			dataValue = NormalizeValue(dataValue);
		}
		else
		{
			dataValue = null;
		}
		return dataValue;
	}

	private object NormalizeValue(object dataValue)
	{
		if (dataValue != null && (ConvType == ConversionType.Cost || ConvType == ConversionType.CostRate))
		{
			return System.Convert.ToDouble(dataValue, CultureInfo.InvariantCulture) / 100.0;
		}
		return dataValue;
	}
}
