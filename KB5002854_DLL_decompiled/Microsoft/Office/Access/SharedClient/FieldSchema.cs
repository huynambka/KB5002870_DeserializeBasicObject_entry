using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Services;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class FieldSchema
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string ObjectId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string ColumnName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Caption { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string DataType { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public string DefaultValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool IsKey { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool Required { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool ReadOnly { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public int MaxLength { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public Expression DefaultExpression { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string ValidationScript { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public ClientMessage ValidationMessage { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public int KeyIndex { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string SourceObject { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public int[] DependentFields { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool AllowMultipleValues { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string FormatString { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string CurrencySymbol { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string CurrencyLocal { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public int DecimalPlaces { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string TextType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool IsTableQueryLookup { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupSource { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupBoundField { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupDisplayField { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupFormatString { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupCurrencySymbol { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public int LookupDecimalPlaces { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupSortType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string LookupValueList { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string DataSource { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public Dictionary<string, string> ExtendedAttributes { get; set; }

	public FieldSchema()
	{
	}

	public FieldSchema(Column column)
	{
		Init(column);
	}

	internal void Init(Column column)
	{
		ColumnName = column.Name;
		ObjectId = column.ID;
		DataType = column.SqlType.ToString();
		DefaultValue = GlobalizationUtilities.GetColumnDefaultValue(column);
		IsKey = column.IsPrimaryKey;
		ReadOnly = !column.IsUpdatable;
		Required = (!column.IsNullable && !ReadOnly) || column.RequiredConstraintExist;
		MaxLength = column.MaxLength;
		KeyIndex = -1;
		if (column.Properties != null)
		{
			InitUsingColumnProperties(column);
		}
		if (column.ExtendedAttributes != null)
		{
			InitUsingColumnExtendedProperties(column);
		}
	}

	private void InitUsingColumnProperties(Column column)
	{
		FormatString = ((column.Properties.Format != null) ? column.Properties.Format.ToLower(CultureInfo.InvariantCulture) : null);
		CurrencySymbol = column.Properties.CurrencySymbol;
		CurrencyLocal = column.Properties.CurrencyLocale;
		DecimalPlaces = column.Properties.DecimalPlacesToShow;
		TextType = column.Properties.TextType;
		Caption = column.Properties.Caption;
		AllowMultipleValues = column.Properties.AllowMultipleValues;
		if (column.Properties.Image)
		{
			DataType = SqlDbType.Image.ToString();
		}
		if (column.IsUser || column.SqlUdt == "[AccessExternal].[User]")
		{
			DataType = "User";
		}
		if (column.Properties.Lookup.LookupType == LookupType.TableOrQuery)
		{
			IsTableQueryLookup = true;
			LookupSource = column.Properties.Lookup.ReferencedTable;
			LookupBoundField = column.Properties.Lookup.BoundColumn;
			LookupDisplayField = column.Properties.Lookup.DisplayColumn ?? column.Properties.Lookup.BoundColumn;
			switch (column.Properties.Lookup.SortType)
			{
			case SortType.SortAscending:
				LookupSortType = "ascending";
				break;
			case SortType.SortDescending:
				LookupSortType = "descending";
				break;
			}
		}
		else if (column.Properties.Lookup.LookupType == LookupType.ValueList)
		{
			LookupValueList = column.Properties.Lookup.Values;
		}
		if (column.Properties.IsCurrency)
		{
			FormatString = "currency";
			try
			{
				CultureInfo cultureInfo = new CultureInfo(column.Properties.CurrencyLocale);
				DecimalPlaces = cultureInfo.NumberFormat.CurrencyDecimalDigits;
			}
			catch (CultureNotFoundException)
			{
				DecimalPlaces = 2;
			}
		}
	}

	private void InitUsingColumnExtendedProperties(Column column)
	{
		if (column.ExtendedAttributes.Attributes.Count <= 0)
		{
			return;
		}
		if (ExtendedAttributes == null)
		{
			ExtendedAttributes = new Dictionary<string, string>();
		}
		foreach (KeyValuePair<string, string> attribute in column.ExtendedAttributes.Attributes)
		{
			ExtendedAttributes.Add(attribute.Key, attribute.Value);
		}
	}
}
