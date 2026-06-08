using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Schema;

[DataContract]
[XmlInclude(typeof(QueryColumn))]
public class Column
{
	internal const int FloatPrecisionDefault = 53;

	internal const int DateTime2SupportedScale = 3;

	internal const int TimeSupportedScale = 3;

	internal const int DecimalSupportedPrecision = 28;

	internal const int DecimalSupportedScale = 6;

	internal const int SingleLineTextLimit = 220;

	private const string NameColumn = "Name";

	private const string TypeColumn = "Type";

	private const string IsNullableColumn = "IsNullable";

	private const string MaxLengthColumn = "MaxLength";

	private const string IsIdentityColumn = "IsIdentity";

	private const string ComputedValueColumn = "ComputedValue";

	private const string DefaultValueColumn = "DefaultValue";

	private const string IsPrimaryKeyColumn = "IsPrimaryKey";

	private const string PrecisionColumn = "Precision";

	private const string ScaleColumn = "Scale";

	private const string ExtendedAttributesColumn = "ExtendedAttributes";

	private const string AccessPropertiesColumn = "AccessProperties";

	private AccessProperties m_properties = new AccessProperties();

	private ExtendedAttributes m_extendedAttributes = new ExtendedAttributes();

	private string m_csdlName;

	private string m_sqlUdt;

	[DataMember]
	public string ID { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Caption { get; set; }

	[DataMember]
	public bool IsUser { get; set; }

	[DataMember]
	public SqlDbType SqlType { get; set; }

	[DataMember]
	public string SqlUdt
	{
		get
		{
			return m_sqlUdt;
		}
		set
		{
			m_sqlUdt = value;
			if (DesignUtilities.ViewsShouldUseOdata && Properties != null)
			{
				Properties.Udt = value;
			}
		}
	}

	[DataMember]
	public bool IsNullable { get; set; }

	[DataMember]
	public int MaxLength { get; set; }

	public int Precision { get; set; }

	public int Scale { get; set; }

	[DataMember]
	public bool IsIdentity { get; set; }

	[DataMember]
	public bool IsPrimaryKey { get; set; }

	[DataMember]
	public ColumnValue DefaultValue { get; set; }

	[DataMember]
	public bool IsDependent { get; set; }

	public bool IsBaseTableReadOnly { get; set; }

	public ComputedColumnValue ComputedValue { get; set; }

	public string ColumnWidthString
	{
		get
		{
			if (!string.IsNullOrEmpty(ColumnWidthStringNoParentheses))
			{
				return "(" + ColumnWidthStringNoParentheses + ")";
			}
			return string.Empty;
		}
	}

	public string ColumnWidthStringNoParentheses
	{
		get
		{
			switch (SqlType)
			{
			case SqlDbType.NVarChar:
			case SqlDbType.VarBinary:
				if (MaxLength == -1)
				{
					return "Max";
				}
				return MaxLength.ToString(CultureInfo.InvariantCulture);
			case SqlDbType.Time:
			case SqlDbType.DateTime2:
				return Scale.ToString(CultureInfo.InvariantCulture);
			case SqlDbType.Decimal:
				return Precision.ToString(CultureInfo.InvariantCulture) + "," + Scale.ToString(CultureInfo.InvariantCulture);
			default:
				return string.Empty;
			}
		}
	}

	internal bool IsUpdatable
	{
		get
		{
			if (ComputedValue == null && !IsIdentity && !IsDependent)
			{
				return !IsBaseTableReadOnly;
			}
			return false;
		}
	}

	[DataMember]
	public AccessProperties Properties
	{
		get
		{
			return m_properties;
		}
		set
		{
			m_properties = value;
		}
	}

	[DataMember]
	public ExtendedAttributes ExtendedAttributes
	{
		get
		{
			return m_extendedAttributes;
		}
		set
		{
			m_extendedAttributes = value;
		}
	}

	internal string AccessTypeString => GetColumnAccessTypeString();

	[DataMember]
	public bool RequiredConstraintExist { get; set; }

	public Column()
		: this(null, SqlDbType.NVarChar)
	{
	}

	public Column(string name, SqlDbType type)
		: this(name, type, -1)
	{
	}

	public Column(string name, string caption, SqlDbType type)
		: this(name, caption, type, -1)
	{
	}

	public Column(string name, SqlDbType type, int maxLength)
		: this(name, null, type, maxLength)
	{
	}

	private Column(string name, string caption, SqlDbType type, int maxLength)
	{
		Name = name;
		Caption = caption;
		SqlType = type;
		MaxLength = maxLength;
		IsNullable = true;
		ID = name;
	}

	public Column(FieldSchema fieldSchema)
	{
		if (DesignUtilities.ViewsShouldUseOdata)
		{
			InitializeFromSchema2(fieldSchema);
		}
		else
		{
			InitializeFromSchema(fieldSchema);
		}
	}

	private void InitializeFromSchemaBase(FieldSchema fieldSchema, out string udt)
	{
		Name = fieldSchema.ColumnName;
		Caption = fieldSchema.ColumnName;
		SqlType = SqlUtil.GetSqlDbTypeFromString(SharedHelper.ToLower(fieldSchema.DataType), out udt);
		MaxLength = fieldSchema.MaxLength;
		IsNullable = !fieldSchema.ReadOnly && !fieldSchema.Required;
		IsPrimaryKey = fieldSchema.IsKey;
		Properties.AllowMultipleValues = fieldSchema.AllowMultipleValues;
		if (Name == "ID" && !IsPrimaryKey)
		{
			IsPrimaryKey = true;
		}
		if (SqlType == SqlDbType.Timestamp)
		{
			IsNullable = true;
		}
		ID = fieldSchema.ObjectId;
		PopulateColumnPropertiesBySQLType(fieldSchema);
		PopulateTableOrQueryLookupProperties(fieldSchema);
		if (IsPrimaryKey)
		{
			IsIdentity = true;
		}
		if (!string.IsNullOrEmpty(fieldSchema.Caption))
		{
			Properties.Caption = (string.IsNullOrEmpty(fieldSchema.Caption) ? fieldSchema.ColumnName : fieldSchema.Caption);
		}
		if (!string.IsNullOrEmpty(fieldSchema.FormatString))
		{
			Properties.Format = fieldSchema.FormatString;
		}
		if (fieldSchema.ExtendedAttributes == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> extendedAttribute in fieldSchema.ExtendedAttributes)
		{
			ExtendedAttributes.Add(extendedAttribute.Key, extendedAttribute.Value);
		}
	}

	private void InitializeFromSchema(FieldSchema fieldSchema)
	{
		InitializeFromSchemaBase(fieldSchema, out var _);
	}

	private void InitializeFromSchema2(FieldSchema fieldSchema)
	{
		InitializeFromSchemaBase(fieldSchema, out var udt);
		if (!string.IsNullOrWhiteSpace(udt) && SharedHelper.ToLower(fieldSchema.DataType) == SharedHelper.ToLower("User"))
		{
			SqlUdt = udt;
			IsUser = true;
		}
	}

	internal Column(DataRow row, SqlSourceType parentType, bool validateProperties, IValidateCsdl validateCsdl)
	{
		Name = row["Name"].ToString();
		SqlType = SqlUtil.GetSqlDbTypeFromString(row["Type"].ToString().Trim());
		IsNullable = Convert.ToBoolean(row["IsNullable"], CultureInfo.InvariantCulture);
		if (SqlType == SqlDbType.Timestamp)
		{
			IsNullable = true;
		}
		ID = Name;
		MaxLength = DesignUtilities.GetUnicodeMaxLength(SqlType, Convert.ToInt32(row["MaxLength"], CultureInfo.InvariantCulture));
		if (SqlType == SqlDbType.NVarChar)
		{
			Properties.TextType = ((MaxLength <= 220) ? "SingleLine" : "MultipleLines");
		}
		if (parentType == SqlSourceType.View || parentType == SqlSourceType.InlineTVF)
		{
			IsIdentity = false;
		}
		else
		{
			IsIdentity = Convert.ToBoolean(row["IsIdentity"], CultureInfo.InvariantCulture);
		}
		if (parentType == SqlSourceType.Table || parentType == SqlSourceType.View || parentType == SqlSourceType.InlineTVF)
		{
			if (!Convert.IsDBNull(row["ComputedValue"]))
			{
				ComputedValue = new ComputedColumnValue(XElement.Parse((string)row["ComputedValue"]));
			}
			if (!Convert.IsDBNull(row["DefaultValue"]))
			{
				DefaultValue = new ColumnValue(XElement.Parse((string)row["DefaultValue"]));
			}
			Precision = Convert.ToInt32(row["Precision"], CultureInfo.InvariantCulture);
			Scale = Convert.ToInt32(row["Scale"], CultureInfo.InvariantCulture);
		}
		switch (parentType)
		{
		case SqlSourceType.Table:
			if (!Convert.IsDBNull(row["IsPrimaryKey"]))
			{
				IsPrimaryKey = Convert.ToBoolean(row["IsPrimaryKey"], CultureInfo.InvariantCulture);
			}
			SetAndValidateAccessProperties(row, validateProperties, validateCsdl);
			break;
		case SqlSourceType.View:
		case SqlSourceType.InlineTVF:
			SetAndValidateAccessProperties(row, validate: false, validateCsdl);
			break;
		}
		if (parentType == SqlSourceType.LinkedTable)
		{
			IsBaseTableReadOnly = true;
		}
		if (IsIdentity && !IsPrimaryKey)
		{
			IsPrimaryKey = true;
		}
		LoadExtendedAttributes(row);
	}

	private void LoadExtendedAttributes(DataRow row)
	{
		string text = row["ExtendedAttributes"].ToString();
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				XElement extendedAttributesFromXml = XElement.Parse(text);
				ExtendedAttributes.SetExtendedAttributesFromXml(extendedAttributesFromXml);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

	public string GetCsdlName(Table table)
	{
		if (string.IsNullOrEmpty(m_csdlName) && table != null)
		{
			m_csdlName = table.GetCsdlColumnName(Name);
		}
		return m_csdlName;
	}

	public void SetCsdlName(string name)
	{
		m_csdlName = name;
	}

	public static string DefaultColumnWidth(SqlDbType type)
	{
		switch (type)
		{
		case SqlDbType.NVarChar:
		case SqlDbType.VarBinary:
			return "(" + 220.ToString(CultureInfo.InvariantCulture) + ")";
		case SqlDbType.Time:
			return "(" + 3.ToString(CultureInfo.InvariantCulture) + ")";
		case SqlDbType.DateTime2:
			return "(" + 3.ToString(CultureInfo.InvariantCulture) + ")";
		case SqlDbType.Decimal:
			return "(" + 28.ToString(CultureInfo.InvariantCulture) + "," + 6.ToString(CultureInfo.InvariantCulture) + ")";
		default:
			return string.Empty;
		}
	}

	internal static SqlDbType GetUnderlyingType(string typeString)
	{
		switch (typeString)
		{
		case "Date/Time":
			return SqlDbType.DateTime2;
		case "Date":
			return SqlDbType.Date;
		default:
			ULS.SendTraceTag(836688u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.GetUnderlyingType: Unsupported UnderlyingType attribute value '{0}'.", typeString);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
	}

	private string GetColumnAccessTypeString()
	{
		switch (SqlType)
		{
		case SqlDbType.BigInt:
		case SqlDbType.Int:
			return "Int32";
		case SqlDbType.Float:
			return "Double";
		case SqlDbType.Decimal:
			return "Decimal";
		case SqlDbType.NVarChar:
		case SqlDbType.VarChar:
			return "String";
		case SqlDbType.Time:
			return "Time";
		case SqlDbType.Date:
		case SqlDbType.DateTime2:
			return "DateTime";
		case SqlDbType.Bit:
			return "Boolean";
		case SqlDbType.Image:
		case SqlDbType.VarBinary:
			return "Binary";
		case SqlDbType.Timestamp:
			return "TimeStamp";
		default:
			ULS.SendTraceTag(836689u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.GetColumnAccessTypeString: Unsupported type '{0}' for column {1}.", SqlType.ToString(), Name);
			throw new TableException(AccessServerMessageId.TableException_InvalidColumn, Name);
		}
	}

	internal bool EqualsSqlDefintion(Column column)
	{
		if (ID == column.ID && SqlType == column.SqlType && IsNullable == column.IsNullable && ColumnValue.EqualsDefinition(ComputedValue, column.ComputedValue))
		{
			switch (column.SqlType)
			{
			case SqlDbType.Time:
			case SqlDbType.DateTime2:
				return Scale == column.Scale;
			case SqlDbType.NVarChar:
				return MaxLength == column.MaxLength;
			default:
				return true;
			}
		}
		return false;
	}

	internal bool EqualsCustomDefintion(Column column)
	{
		if (AccessProperties.EqualsDefinition(Properties, column.Properties))
		{
			return ExtendedAttributes.EqualsDefinition(ExtendedAttributes, column.ExtendedAttributes);
		}
		return false;
	}

	internal bool ValidateAccessProperties(SecureSqlCommand command, out TableException exception, bool validateUnenforcedLookups = true)
	{
		if (ComputedValue == null)
		{
			return ValidateNonComputedColumnAccessProperties(command, validateUnenforcedLookups, out exception);
		}
		return ValidateComputedColumnAccessProperties(out exception);
	}

	internal bool ValidateComputedColumnAccessProperties(out TableException exception)
	{
		exception = new TableException(AccessServerMessageId.TableException_InvalidColumn, Name);
		if (SqlType == SqlDbType.VarBinary)
		{
			ULS.SendTraceTag(1713482u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileComputedColumnExpression: Column {0} is of type {1}.", Name, SqlType);
			exception = new TableException(AccessServerMessageId.TableException_InvalidComputedColumnType, Name);
			return false;
		}
		exception = null;
		return true;
	}

	internal bool ValidateNonComputedColumnAccessProperties(SecureSqlCommand command, bool validateUnenforcedLookups, out TableException exception)
	{
		exception = new TableException(AccessServerMessageId.TableException_InvalidColumn, Name);
		if (SqlType == SqlDbType.VarBinary && !IsNullable)
		{
			ULS.SendTraceTag(2373846u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.ValidateNonComputedColumnAccessProperties: Column {0} is of type {1} and has IsNullable = {2}.", Name, SqlType, IsNullable);
			exception = new TableException(AccessServerMessageId.TableException_InvalidRequiredImageColumn, Name);
			return false;
		}
		if (!ValidateNonComputedColumnAccessPropertiesForNVarChar())
		{
			return false;
		}
		if (SqlType == SqlDbType.Bit && IsNullable)
		{
			ULS.SendTraceTag(836693u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: Bit column '{0}' must not be nullable.", Name);
			return false;
		}
		if (SqlType == SqlDbType.Time && Scale != 3)
		{
			ULS.SendTraceTag(836694u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: Time column '{0}' has an unsupported Scale of '{1}'.", Name, Scale);
			return false;
		}
		if (SqlType == SqlDbType.DateTime2 && Scale != 3)
		{
			ULS.SendTraceTag(836695u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: DateTime2 column '{0}' has an unsupported Scale of '{1}'.", Name, Scale);
			return false;
		}
		if (!Properties.ValidateAccessProperties(validateUnenforcedLookups, command))
		{
			ULS.SendTraceTag(2103010u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: Column's Access Properties are invalid.");
			return false;
		}
		exception = null;
		return true;
	}

	internal bool ValidateNonComputedColumnAccessPropertiesForNVarChar()
	{
		if (DesignUtilities.ViewsShouldUseOdata)
		{
			if (!string.IsNullOrWhiteSpace(SqlUdt) && (!Properties.IsPropertySet(AccessPropertiesEnum.Udt) || SqlType != SqlDbType.NVarChar))
			{
				ULS.SendTraceTag(836691u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: Column Type '{0}' does not match text type '{1}'.", SqlType, Properties.TextType);
				return false;
			}
			if ((string.IsNullOrWhiteSpace(SqlUdt) && SqlType == SqlDbType.NVarChar && !Properties.IsPropertySet(AccessPropertiesEnum.TextType)) || (SqlType != SqlDbType.NVarChar && Properties.IsPropertySet(AccessPropertiesEnum.TextType)))
			{
				ULS.SendTraceTag(5787927u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: Column Type '{0}' does not match text type '{1}'.", SqlType, Properties.TextType);
				return false;
			}
		}
		else
		{
			if (SqlType == SqlDbType.NVarChar && !string.IsNullOrWhiteSpace(SqlUdt))
			{
				return true;
			}
			if ((SqlType == SqlDbType.NVarChar && !Properties.IsPropertySet(AccessPropertiesEnum.TextType)) || (SqlType != SqlDbType.NVarChar && Properties.IsPropertySet(AccessPropertiesEnum.TextType)))
			{
				ULS.SendTraceTag(5787928u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ValidateAccessProperties: Column Type '{0}' does not match text type '{1}'.", SqlType, Properties.TextType);
				return false;
			}
		}
		return true;
	}

	internal void SetAndValidateAccessProperties(DataRow row, bool validate, IValidateCsdl validateCsdl)
	{
		if (!Convert.IsDBNull(row["AccessProperties"]))
		{
			Properties.SetAccessPropertiesFromXml((string)row["AccessProperties"]);
			if (validate && !validateCsdl.IsValidColumn(this, null, out var exception))
			{
				ULS.SendTraceTag(1898448u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.SetAndValidateAccessProperties: Column '{0}' has an unsupported Access property", Name);
				throw exception;
			}
		}
	}

	internal bool HasColumnProperties()
	{
		if (!Properties.HasProperties && !ExtendedAttributes.HasExtendedAttributes && DefaultValue == null)
		{
			return ComputedValue != null;
		}
		return true;
	}

	internal void PopulateTableOrQueryLookupProperties(FieldSchema fieldSchema)
	{
		if (fieldSchema.IsTableQueryLookup && fieldSchema.LookupValueList == null)
		{
			Properties.Lookup.LookupType = LookupType.TableOrQuery;
			Properties.Lookup.ReferencedTable = fieldSchema.LookupSource;
			Properties.Lookup.BoundColumn = fieldSchema.LookupBoundField;
			Properties.Lookup.DisplayColumn = ((fieldSchema.LookupDisplayField == null) ? fieldSchema.LookupBoundField : fieldSchema.LookupDisplayField);
		}
	}

	internal void PopulateColumnPropertiesBySQLType(FieldSchema fieldSchema)
	{
		switch (SqlType)
		{
		case SqlDbType.Image:
			Properties.Image = true;
			break;
		case SqlDbType.NVarChar:
			Properties.TextType = ((fieldSchema.TextType != null) ? fieldSchema.TextType : "SingleLine");
			if (fieldSchema.LookupValueList != null)
			{
				Properties.Lookup.LookupType = LookupType.ValueList;
				Properties.Lookup.Values = fieldSchema.LookupValueList;
			}
			break;
		case SqlDbType.Decimal:
			Precision = 28;
			Scale = 6;
			if (fieldSchema.CurrencySymbol != null)
			{
				Properties.CurrencySymbol = ((fieldSchema.CurrencySymbol.Trim().Length > 0) ? fieldSchema.CurrencySymbol : CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol);
				Properties.CurrencyLocale = fieldSchema.CurrencyLocal;
			}
			break;
		case SqlDbType.DateTime2:
			Scale = 3;
			break;
		case SqlDbType.Bit:
			if (string.IsNullOrEmpty(fieldSchema.DefaultValue))
			{
				fieldSchema.DefaultValue = "<axl:Expression xmlns:axl=\"http://schemas.microsoft.com/office/accessservices/2010/12/application\">  <axl:Original>No</axl:Original>  <axl:BitLiteral Value=\"0\" /></axl:Expression>";
			}
			DefaultValue = new ColumnValue(XElement.Parse(fieldSchema.DefaultValue));
			break;
		}
	}
}
