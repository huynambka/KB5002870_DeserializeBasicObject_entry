using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Schema;

[DataContract]
public class AccessProperties
{
	private AccessPropertiesFlag m_accessPropertiesFlag;

	private AccessProperty<string> m_caption;

	private AccessProperty<string> m_currencyLocale;

	private AccessProperty<string> m_currencySymbol;

	private AccessProperty<int> m_decimalPlaces;

	private AccessProperty<string> m_description;

	private AccessProperty<string> m_userDefinedType;

	private AccessProperty<int> m_displayOrder;

	private AccessProperty<string> m_format;

	private AccessProperty<ColumnLookup> m_lookup;

	private AccessProperty<string> m_textType;

	private AccessProperty<bool> m_unicode;

	private AccessProperty<bool> m_imageField;

	private AccessProperty<bool> m_allowMultipleValues;

	internal static Func<bool, bool, bool> BoolComparer = (bool a, bool b) => a == b;

	internal static Func<int, int, bool> IntComparer = (int a, int b) => a == b;

	internal static Func<LookupType, LookupType, bool> LookupTypeComparer = (LookupType a, LookupType b) => a == b;

	internal static Func<SortType, SortType, bool> SortTypeComparer = (SortType a, SortType b) => a == b;

	internal static Func<string, string, bool> StringComparer = (string a, string b) => string.IsNullOrEmpty(a) ? string.IsNullOrEmpty(b) : string.Equals(a, b, StringComparison.Ordinal);

	[DataMember]
	public string Caption
	{
		get
		{
			return m_caption.Value;
		}
		set
		{
			m_caption.Value = value;
		}
	}

	[DataMember]
	public string CurrencyLocale
	{
		get
		{
			return m_currencyLocale.Value;
		}
		set
		{
			m_currencyLocale.Value = value;
		}
	}

	[DataMember]
	public string CurrencySymbol
	{
		get
		{
			return m_currencySymbol.Value;
		}
		set
		{
			m_currencySymbol.Value = value;
		}
	}

	public int DecimalPlacesToShow
	{
		get
		{
			return m_decimalPlaces.Value;
		}
		set
		{
			m_decimalPlaces.Value = value;
		}
	}

	public string Description
	{
		get
		{
			return m_description.Value;
		}
		set
		{
			m_description.Value = value;
		}
	}

	public string Udt
	{
		get
		{
			return m_userDefinedType.Value;
		}
		set
		{
			m_userDefinedType.Value = value;
		}
	}

	public int DisplayOrder
	{
		get
		{
			return m_displayOrder.Value;
		}
		set
		{
			m_displayOrder.Value = value;
		}
	}

	[DataMember]
	public string Format
	{
		get
		{
			return m_format.Value;
		}
		set
		{
			m_format.Value = value;
		}
	}

	[DataMember]
	public ColumnLookup Lookup
	{
		get
		{
			return m_lookup.Value;
		}
		set
		{
			m_lookup.Value = value;
		}
	}

	[DataMember]
	public string TextType
	{
		get
		{
			return m_textType.Value;
		}
		set
		{
			m_textType.Value = value;
		}
	}

	public bool Unicode
	{
		get
		{
			return m_unicode.Value;
		}
		set
		{
			m_unicode.Value = value;
		}
	}

	public bool Image
	{
		get
		{
			return m_imageField.Value;
		}
		set
		{
			m_imageField.Value = value;
		}
	}

	[DataMember]
	public bool AllowMultipleValues
	{
		get
		{
			return m_allowMultipleValues.Value;
		}
		set
		{
			m_allowMultipleValues.Value = value;
		}
	}

	public bool IsCurrency => m_accessPropertiesFlag.IsPropertySet(AccessPropertiesEnum.CurrencyLocale | AccessPropertiesEnum.CurrencySymbol);

	internal bool HasProperties => m_accessPropertiesFlag.HasProperties;

	public AccessProperties()
	{
		InitializeProperties();
	}

	internal void InitializeProperties()
	{
		m_accessPropertiesFlag = new AccessPropertiesFlag();
		m_caption = new AccessProperty<string>(AccessPropertiesEnum.Caption, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_currencyLocale = new AccessProperty<string>(AccessPropertiesEnum.CurrencyLocale, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_currencySymbol = new AccessProperty<string>(AccessPropertiesEnum.CurrencySymbol, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_decimalPlaces = new AccessProperty<int>(AccessPropertiesEnum.DecimalPlacesToShow, -1, -1, IntComparer, ref m_accessPropertiesFlag);
		m_description = new AccessProperty<string>(AccessPropertiesEnum.Description, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_userDefinedType = new AccessProperty<string>(AccessPropertiesEnum.Udt, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_displayOrder = new AccessProperty<int>(AccessPropertiesEnum.DisplayOrder, -1, -1, IntComparer, ref m_accessPropertiesFlag);
		m_format = new AccessProperty<string>(AccessPropertiesEnum.Format, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_lookup = new AccessProperty<ColumnLookup>(AccessPropertiesEnum.Lookup, new ColumnLookup(), new ColumnLookup(m_accessPropertiesFlag), ColumnLookup.EqualsDefinition, ref m_accessPropertiesFlag);
		m_textType = new AccessProperty<string>(AccessPropertiesEnum.TextType, null, null, StringComparer, ref m_accessPropertiesFlag);
		m_unicode = new AccessProperty<bool>(AccessPropertiesEnum.Unicode, defaultValue: true, value: true, BoolComparer, ref m_accessPropertiesFlag);
		m_imageField = new AccessProperty<bool>(AccessPropertiesEnum.Image, defaultValue: false, value: false, BoolComparer, ref m_accessPropertiesFlag);
		m_allowMultipleValues = new AccessProperty<bool>(AccessPropertiesEnum.AllowMultipleValue, defaultValue: false, value: false, BoolComparer, ref m_accessPropertiesFlag);
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext c)
	{
		InitializeProperties();
	}

	internal bool ValidateAccessProperties(bool validateUnenforcedLookups = true, SecureSqlCommand command = null)
	{
		if (!IsCurrency && (IsPropertySet(AccessPropertiesEnum.CurrencyLocale) || IsPropertySet(AccessPropertiesEnum.CurrencySymbol)))
		{
			ULS.SendTraceTag(2103005u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateAccessProperties: Invalid Currency property value : Locale = '{0}', Symbol = '{1}'", CurrencyLocale, CurrencySymbol);
			return false;
		}
		if (IsPropertySet(AccessPropertiesEnum.DecimalPlacesToShow) && (DecimalPlacesToShow < 0 || DecimalPlacesToShow > 15))
		{
			ULS.SendTraceTag(2103006u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateAccessProperties: Invalid DecimalPlacesToShow property value : '{0}'", DecimalPlacesToShow);
			return false;
		}
		if (!Unicode)
		{
			ULS.SendTraceTag(2103007u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.ValidateAccessProperties: Invalid Unicode property value : '{0}'", Unicode);
			return false;
		}
		return Lookup.ValidateLookupProperties(validateUnenforcedLookups, command);
	}

	internal static bool EqualsDefinition(AccessProperties accessPropertiesLhs, AccessProperties accessPropertiesRhs)
	{
		if (accessPropertiesLhs == null || accessPropertiesRhs == null)
		{
			if (accessPropertiesLhs == null)
			{
				return accessPropertiesRhs == null;
			}
			return false;
		}
		if (AccessPropertiesFlag.EqualsDefinition(accessPropertiesLhs.m_accessPropertiesFlag, accessPropertiesRhs.m_accessPropertiesFlag) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_caption, accessPropertiesRhs.m_caption) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_currencyLocale, accessPropertiesRhs.m_currencyLocale) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_currencySymbol, accessPropertiesRhs.m_currencySymbol) && AccessProperty<int>.EqualsDefinition(accessPropertiesLhs.m_decimalPlaces, accessPropertiesRhs.m_decimalPlaces) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_description, accessPropertiesRhs.m_description) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_userDefinedType, accessPropertiesRhs.m_userDefinedType) && AccessProperty<int>.EqualsDefinition(accessPropertiesLhs.m_displayOrder, accessPropertiesRhs.m_displayOrder) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_format, accessPropertiesRhs.m_format) && AccessProperty<ColumnLookup>.EqualsDefinition(accessPropertiesLhs.m_lookup, accessPropertiesRhs.m_lookup) && AccessProperty<string>.EqualsDefinition(accessPropertiesLhs.m_textType, accessPropertiesRhs.m_textType) && AccessProperty<bool>.EqualsDefinition(accessPropertiesLhs.m_unicode, accessPropertiesRhs.m_unicode) && AccessProperty<bool>.EqualsDefinition(accessPropertiesLhs.m_imageField, accessPropertiesRhs.m_imageField))
		{
			return AccessProperty<bool>.EqualsDefinition(accessPropertiesLhs.m_allowMultipleValues, accessPropertiesRhs.m_allowMultipleValues);
		}
		return false;
	}

	internal bool IsPropertySet(AccessPropertiesEnum property)
	{
		return m_accessPropertiesFlag.IsPropertySet(property);
	}

	internal string GetAccessPropertiesInXml()
	{
		return GetAccessPropertiesElement()?.ToString(SaveOptions.OmitDuplicateNamespaces);
	}

	internal XElement GetAccessPropertiesElement()
	{
		if (HasProperties)
		{
			return new XElement(TableDefinition.AxlColumnPropertiesElement, GetPropertiesAsXAttributes(), new XAttribute(XNamespace.Xmlns + "axl", "http://schemas.microsoft.com/office/accessservices/2010/12/application"));
		}
		return null;
	}

	internal void SetAccessPropertiesFromXml(string markup)
	{
		XElement xElement = XmlUtilities.ParseWithoutValidation(markup);
		if (!xElement.Name.Equals(TableDefinition.AxlColumnPropertiesElement))
		{
			ULS.SendTraceTag(2103008u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessProperties.SetAccessPropertiesFromXml: Properties from definition '{0}' are not in a supported format. Root name = '{1}'", markup, xElement.Name);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		IEnumerable<XAttribute> enumerable = xElement.Attributes();
		foreach (XAttribute item in enumerable)
		{
			if (item.Name.Namespace == Axl.AxlNamespace)
			{
				ProcessAxlColumnAccessPropertyAttribute(item);
			}
			else
			{
				ProcessNonAxlColumnAccessPropertyAttribute(item);
			}
		}
	}

	internal bool ProcessAxlColumnAccessPropertyAttribute(XAttribute attribute)
	{
		if (attribute == null)
		{
			return false;
		}
		if (attribute.Name == TableDefinition.AxlCaptionAttribute)
		{
			Caption = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlCurrencyLocaleAttribute)
		{
			CurrencyLocale = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlCurrencySymbolAttribute)
		{
			CurrencySymbol = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlDecimalPlacesAttribute)
		{
			DecimalPlacesToShow = (int)attribute;
		}
		else if (attribute.Name == TableDefinition.AxlDescriptionAttribute)
		{
			Description = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlUdtAttribute)
		{
			Udt = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlDisplayOrderAttribute)
		{
			DisplayOrder = (int)attribute;
		}
		else if (attribute.Name == TableDefinition.AxlFormatAttribute)
		{
			Format = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlTextTypeAttribute)
		{
			TextType = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlImageAttribute)
		{
			Image = (bool)attribute;
		}
		else if (attribute.Name == TableDefinition.AlxAllowMultipleValues)
		{
			AllowMultipleValues = (bool)attribute;
		}
		else if (!Lookup.ProcessAxlColumnLookupAttribute(attribute))
		{
			return false;
		}
		return true;
	}

	internal bool ProcessNonAxlColumnAccessPropertyAttribute(XAttribute attribute)
	{
		if (attribute == null)
		{
			return false;
		}
		if (attribute.Name == TableDefinition.PropertyUnicodeAttribute)
		{
			Unicode = (bool)attribute;
			return true;
		}
		return false;
	}

	internal IEnumerable<XAttribute> GetPropertiesAsXAttributes()
	{
		if (HasProperties)
		{
			List<XAttribute> list = new List<XAttribute>();
			if (IsPropertySet(AccessPropertiesEnum.Caption))
			{
				list.Add(new XAttribute(TableDefinition.AxlCaptionAttribute, Caption));
			}
			if (IsPropertySet(AccessPropertiesEnum.CurrencyLocale))
			{
				list.Add(new XAttribute(TableDefinition.AxlCurrencyLocaleAttribute, CurrencyLocale));
			}
			if (IsPropertySet(AccessPropertiesEnum.CurrencySymbol))
			{
				list.Add(new XAttribute(TableDefinition.AxlCurrencySymbolAttribute, CurrencySymbol));
			}
			if (IsPropertySet(AccessPropertiesEnum.DecimalPlacesToShow))
			{
				list.Add(new XAttribute(TableDefinition.AxlDecimalPlacesAttribute, DecimalPlacesToShow));
			}
			if (IsPropertySet(AccessPropertiesEnum.Description))
			{
				list.Add(new XAttribute(TableDefinition.AxlDescriptionAttribute, Description));
			}
			if (IsPropertySet(AccessPropertiesEnum.Udt))
			{
				list.Add(new XAttribute(TableDefinition.AxlUdtAttribute, Udt));
			}
			if (IsPropertySet(AccessPropertiesEnum.DisplayOrder))
			{
				list.Add(new XAttribute(TableDefinition.AxlDisplayOrderAttribute, DisplayOrder));
			}
			if (IsPropertySet(AccessPropertiesEnum.Format))
			{
				list.Add(new XAttribute(TableDefinition.AxlFormatAttribute, Format));
			}
			if (IsPropertySet(AccessPropertiesEnum.Lookup))
			{
				IEnumerable<XAttribute> lookupAsXAttributes = Lookup.GetLookupAsXAttributes();
				if (lookupAsXAttributes != null)
				{
					list.AddRange(lookupAsXAttributes);
				}
			}
			if (IsPropertySet(AccessPropertiesEnum.TextType))
			{
				list.Add(new XAttribute(TableDefinition.AxlTextTypeAttribute, TextType));
			}
			if (IsPropertySet(AccessPropertiesEnum.Unicode))
			{
				list.Add(new XAttribute(TableDefinition.PropertyUnicodeAttribute, Unicode));
			}
			if (IsPropertySet(AccessPropertiesEnum.Image))
			{
				list.Add(new XAttribute(TableDefinition.AxlImageAttribute, Image));
			}
			if (IsPropertySet(AccessPropertiesEnum.AllowMultipleValue))
			{
				list.Add(new XAttribute(TableDefinition.AlxAllowMultipleValues, AllowMultipleValues));
			}
			return list;
		}
		return null;
	}

	internal void SetDefaultFormatFromSqlType(SqlDbType type)
	{
		switch (type)
		{
		case SqlDbType.BigInt:
		case SqlDbType.Decimal:
		case SqlDbType.Float:
		case SqlDbType.Int:
			Format = "General Number";
			break;
		case SqlDbType.Time:
			Format = "Short Time";
			break;
		case SqlDbType.Date:
			Format = "Short Date";
			break;
		case SqlDbType.DateTime2:
			Format = "General Date";
			break;
		case SqlDbType.Timestamp:
			Format = "SQL TimeStamp";
			break;
		default:
			Format = "";
			break;
		}
	}
}
