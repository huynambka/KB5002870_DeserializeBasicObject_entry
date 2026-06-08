using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Threading;
using System.Xml;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Data;

[Serializable]
internal class SchemaField : ICustomSerializable
{
	private const string FormulaXmlElement = "Formula";

	private string m_displayName;

	private string m_internalName;

	private string m_source;

	private SPFieldType m_type;

	private SPFieldType m_calculatedOutputType;

	private string m_calculatedFormula;

	private bool m_isKey;

	private string m_defaultValue;

	private string m_defaultExpr;

	private bool m_hidden;

	private List<string> m_choices;

	private bool m_updatable;

	private bool m_required;

	private string m_validationEcmaScript;

	private string m_validationMessage;

	private int m_maxLength;

	private bool m_richText;

	private bool m_multi;

	private string m_idColumn;

	private string m_format;

	private string m_currencySymbol;

	private int m_decimalPlaces;

	private bool m_hasBeenAliased;

	internal string DisplayName
	{
		get
		{
			return m_displayName;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_displayName = value;
				return;
			}
			throw new ArgumentNullException("value");
		}
	}

	internal string SPInternalName
	{
		get
		{
			return m_internalName;
		}
		set
		{
			m_internalName = value;
		}
	}

	internal string ListName
	{
		get
		{
			return m_source;
		}
		set
		{
			m_source = value;
		}
	}

	internal SPFieldType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_type;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_type = value;
		}
	}

	internal SPFieldType CalculatedOutputType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_calculatedOutputType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_calculatedOutputType = value;
		}
	}

	internal string CalculatedFormula
	{
		get
		{
			return m_calculatedFormula;
		}
		set
		{
			m_calculatedFormula = value;
		}
	}

	internal bool IsKey
	{
		get
		{
			return m_isKey;
		}
		set
		{
			m_isKey = value;
		}
	}

	internal string DefaultValue
	{
		get
		{
			return m_defaultValue;
		}
		set
		{
			m_defaultValue = value;
		}
	}

	internal string DefaultExpression
	{
		get
		{
			return m_defaultExpr;
		}
		set
		{
			m_defaultExpr = value;
		}
	}

	internal bool Hidden
	{
		get
		{
			return m_hidden;
		}
		set
		{
			m_hidden = value;
		}
	}

	internal List<string> Choices
	{
		get
		{
			return m_choices;
		}
		set
		{
			m_choices = value;
		}
	}

	internal bool Updatable
	{
		get
		{
			return m_updatable;
		}
		set
		{
			m_updatable = value;
		}
	}

	internal bool Required
	{
		get
		{
			return m_required;
		}
		set
		{
			m_required = value;
		}
	}

	internal string ValidationEcmaScript
	{
		get
		{
			return m_validationEcmaScript;
		}
		set
		{
			m_validationEcmaScript = value;
		}
	}

	internal string ValidationMessage
	{
		get
		{
			return m_validationMessage;
		}
		set
		{
			m_validationMessage = value;
		}
	}

	internal int MaxLength
	{
		get
		{
			return m_maxLength;
		}
		set
		{
			m_maxLength = value;
		}
	}

	internal bool RichText
	{
		get
		{
			return m_richText;
		}
		set
		{
			m_richText = value;
		}
	}

	internal bool AllowMultipleValues
	{
		get
		{
			return m_multi;
		}
		set
		{
			m_multi = value;
		}
	}

	internal string IdColumn
	{
		get
		{
			return m_idColumn;
		}
		set
		{
			m_idColumn = value;
		}
	}

	internal string FormatString
	{
		get
		{
			return m_format;
		}
		set
		{
			m_format = value;
		}
	}

	internal string CurrencySymbol
	{
		get
		{
			return m_currencySymbol;
		}
		set
		{
			m_currencySymbol = value;
		}
	}

	internal int DecimalPlaces
	{
		get
		{
			return m_decimalPlaces;
		}
		set
		{
			m_decimalPlaces = value;
		}
	}

	internal bool HasBeenAliased
	{
		get
		{
			return m_hasBeenAliased;
		}
		set
		{
			m_hasBeenAliased = value;
		}
	}

	internal SchemaField(SPField field)
	{
		MaxLength = -1;
		DecimalPlaces = -1;
		InitFromSPField(field);
	}

	internal SchemaField(string fieldName, SPFieldType fieldType, string defaultValue, bool isKey, bool required, int maxLength, bool updatable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SPInternalName = fieldName;
		DisplayName = fieldName;
		Type = fieldType;
		DefaultValue = defaultValue;
		IsKey = isKey;
		Required = required;
		MaxLength = maxLength;
		Updatable = updatable;
		DecimalPlaces = -1;
	}

	public void Serialize(CustomBinaryWriter writer)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		writer.Write(m_displayName);
		writer.Write(m_internalName);
		writer.Write(m_source);
		writer.Write((int)m_type);
		writer.Write((int)m_calculatedOutputType);
		writer.Write(m_calculatedFormula);
		writer.Write(m_isKey);
		writer.Write(m_defaultValue);
		writer.Write(m_defaultExpr);
		writer.Write(m_hidden);
		writer.WriteObject(m_choices);
		writer.Write(m_updatable);
		writer.Write(m_required);
		writer.Write(m_validationEcmaScript);
		writer.Write(m_validationMessage);
		writer.Write(m_maxLength);
		writer.Write(m_richText);
		writer.Write(m_multi);
		writer.Write(m_idColumn);
		writer.Write(m_format);
		writer.Write(m_currencySymbol);
		writer.Write(m_decimalPlaces);
		writer.Write(m_hasBeenAliased);
	}

	public void Deserialize(CustomBinaryReader reader)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		m_displayName = reader.ReadString();
		m_internalName = reader.ReadString();
		m_source = reader.ReadString();
		m_type = (SPFieldType)reader.ReadInt32();
		m_calculatedOutputType = (SPFieldType)reader.ReadInt32();
		m_calculatedFormula = reader.ReadString();
		m_isKey = reader.ReadBoolean();
		m_defaultValue = reader.ReadString();
		m_defaultExpr = reader.ReadString();
		m_hidden = reader.ReadBoolean();
		m_choices = (List<string>)reader.ReadObject();
		m_updatable = reader.ReadBoolean();
		m_required = reader.ReadBoolean();
		m_validationEcmaScript = reader.ReadString();
		m_validationMessage = reader.ReadString();
		m_maxLength = reader.ReadInt32();
		m_richText = reader.ReadBoolean();
		m_multi = reader.ReadBoolean();
		m_idColumn = reader.ReadString();
		m_format = reader.ReadString();
		m_currencySymbol = reader.ReadString();
		m_decimalPlaces = reader.ReadInt32();
		m_hasBeenAliased = reader.ReadBoolean();
	}

	internal SchemaField Copy()
	{
		SchemaField schemaField = (SchemaField)MemberwiseClone();
		if (m_choices != null)
		{
			schemaField.m_choices = new List<string>(m_choices);
		}
		return schemaField;
	}

	private static List<string> MakeStringListFromStringCollection(StringCollection stringCollection)
	{
		List<string> list = new List<string>(stringCollection.Count);
		StringEnumerator enumerator = stringCollection.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				list.Add(current);
			}
			return list;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static string GetInternalCalculatedFormula(SPFieldCalculated calculatedField)
	{
		string result = null;
		string schemaXmlWithResourceTokens = ((SPField)calculatedField).SchemaXmlWithResourceTokens;
		using (XmlReader xmlReader = XmlUtilities.CreateXmlReader(schemaXmlWithResourceTokens, null, validate: false))
		{
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement("Formula"))
				{
					result = xmlReader.ReadElementContentAsString();
					break;
				}
			}
		}
		return result;
	}

	private void InitFromSPField(SPField field)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Invalid comparison between I4 and Unknown
		ListName = field.ParentList.Title;
		SPInternalName = field.InternalName;
		DisplayName = field.Title;
		Type = field.Type;
		DefaultValue = field.DefaultValue;
		DefaultExpression = field.DefaultFormula;
		Updatable = !field.ReadOnlyField;
		Required = field.Required;
		ValidationMessage = field.ValidationMessage;
		ValidationEcmaScript = field.ValidationEcmaScript;
		SPFieldMultiChoice val = (SPFieldMultiChoice)(object)((field is SPFieldMultiChoice) ? field : null);
		if (val != null)
		{
			m_choices = MakeStringListFromStringCollection(val.Choices);
		}
		SPFieldText val2 = (SPFieldText)(object)((field is SPFieldText) ? field : null);
		if (val2 != null)
		{
			MaxLength = val2.MaxLength;
		}
		SPFieldMultiLineText val3 = (SPFieldMultiLineText)(object)((field is SPFieldMultiLineText) ? field : null);
		if (val3 != null)
		{
			RichText = val3.RichText;
		}
		else
		{
			RichText = false;
		}
		SPFieldCalculated val4 = (SPFieldCalculated)(object)((field is SPFieldCalculated) ? field : null);
		if (val4 != null)
		{
			CalculatedOutputType = val4.OutputType;
			CalculatedFormula = GetInternalCalculatedFormula(val4);
		}
		SPFieldLookup val5 = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val5 != null)
		{
			AllowMultipleValues = val5.AllowMultipleValues;
		}
		if (5 == (int)field.Type && "ID" == field.InternalName)
		{
			IsKey = true;
		}
		DetermineFormatInfo(field);
	}

	private void DetermineFormatInfo(SPField field)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected I4, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		int num = 0;
		if ((int)field.Type == 17)
		{
			SetGeneralFormatFromType(CalculatedOutputType);
			SPFieldCalculated val = (SPFieldCalculated)(object)((field is SPFieldCalculated) ? field : null);
			if ((int)CalculatedOutputType == 4 && (int)val.DateFormat == 0)
			{
				FormatString = "SHORT DATE";
			}
			if ((int)CalculatedOutputType == 10)
			{
				num = val.CurrencyLocaleId;
			}
			if ((int)CalculatedOutputType == 10 || (int)CalculatedOutputType == 1 || (int)CalculatedOutputType == 5 || (int)CalculatedOutputType == 9)
			{
				DecimalPlaces = (int)val.DisplayFormat;
			}
			if ((int)CalculatedOutputType == 9 && val.ShowAsPercentage)
			{
				FormatString = "PERCENT";
			}
		}
		else
		{
			SetGeneralFormatFromType(field.Type);
			SPFieldDateTime val2 = (SPFieldDateTime)(object)((field is SPFieldDateTime) ? field : null);
			if (val2 != null && (int)val2.DisplayFormat == 0)
			{
				FormatString = "SHORT DATE";
			}
			SPFieldNumber val3 = (SPFieldNumber)(object)((field is SPFieldNumber) ? field : null);
			if (val3 != null)
			{
				DecimalPlaces = (int)val3.DisplayFormat;
				if (val3.ShowAsPercentage)
				{
					FormatString = "PERCENT";
				}
				SPFieldCurrency val4 = (SPFieldCurrency)(object)((field is SPFieldCurrency) ? field : null);
				if (val4 != null)
				{
					num = val4.CurrencyLocaleId;
				}
			}
		}
		switch (num)
		{
		case -2:
		case -1:
			CurrencySymbol = "€";
			return;
		case 0:
			return;
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		if (currentCulture.LCID == num)
		{
			CurrencySymbol = currentCulture.NumberFormat.CurrencySymbol;
			return;
		}
		if (num == -1055)
		{
			num = 1055;
		}
		CultureInfo cultureInfo = new CultureInfo(num);
		CurrencySymbol = cultureInfo.NumberFormat.CurrencySymbol;
	}

	private void SetGeneralFormatFromType(SPFieldType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		switch (type - 1)
		{
		case 3:
			FormatString = "GENERAL DATE";
			break;
		case 9:
			FormatString = "CURRENCY";
			break;
		case 0:
		case 4:
		case 6:
		case 8:
			FormatString = "GENERAL NUMBER";
			break;
		case 1:
		case 2:
		case 5:
		case 7:
			break;
		}
	}
}
