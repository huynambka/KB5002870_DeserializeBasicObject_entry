using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class TableDefinition
{
	public const string CsdlAlias = "csdl";

	public const string AxlAlias = "axl";

	public const string SortValueDescending = "Descending";

	public const string SortValueAscending = "Ascending";

	public const string StoreGeneratedPatternIdentity = "Identity";

	public const string StoreGeneratedPatternComputed = "Computed";

	public const string AxlTextTypeSingle = "SingleLine";

	public const string AxlTextTypeMultiple = "MultipleLines";

	public const string AxlTextTypeSingleChoice = "SingleChoiceField";

	public const string AxlTextTypeMultiChoice = "MultiChoiceField";

	public const string AxlTextTypeRich = "RichText";

	public const string AxlTextTypeHyperlink = "Hyperlink";

	public const string AxlTextTypeEmail = "Email";

	public const string AxlTextTypePhone = "Phone";

	public const string AxlTextTypePeople = "Person";

	public const string LookupTypeTableOrQuery = "TableOrQuery";

	public const string LookupTypeValueList = "ValueList";

	public const int DefaultDisplayOrder = -1;

	public const int DecimalPlacesAuto = -1;

	public const int DecimalPlacesMin = 0;

	public const int DecimalPlacesMax = 15;

	public const string ColumnLengthMax = "Max";

	public static readonly XName AccessStorePrefix = "Access.Store";

	public static readonly XName AccessStorePrefixDot = "Access.Store.";

	public static readonly XName SchemaElement = Axl.CsdlNamespace + "Schema";

	public static readonly XName EntityContainerElement = Axl.CsdlNamespace + "EntityContainer";

	public static readonly XName EntitySetElement = Axl.CsdlNamespace + "EntitySet";

	public static readonly XName PropertyElement = Axl.CsdlNamespace + "Property";

	public static readonly XName KeyElement = Axl.CsdlNamespace + "Key";

	public static readonly XName PropertyRefElement = Axl.CsdlNamespace + "PropertyRef";

	public static readonly XName EntityTypeElement = Axl.CsdlNamespace + "EntityType";

	public static readonly XName AssociationSetElement = Axl.CsdlNamespace + "AssociationSet";

	public static readonly XName AssociationElement = Axl.CsdlNamespace + "Association";

	public static readonly XName ReferentialConstraintElement = Axl.CsdlNamespace + "ReferentialConstraint";

	public static readonly XName PrincipalElement = Axl.CsdlNamespace + "Principal";

	public static readonly XName DependentElement = Axl.CsdlNamespace + "Dependent";

	public static readonly XName EndElement = Axl.CsdlNamespace + "End";

	public static readonly XName OnDeleteElement = Axl.CsdlNamespace + "OnDelete";

	public static readonly XName IndexElement = Axl.AxlNamespace + "Index";

	public static readonly XName UniqueElement = Axl.AxlNamespace + "Unique";

	public static readonly XName CheckConstraintElement = Axl.AxlNamespace + "CheckConstraint";

	public static readonly XName DefaultConstraintElement = Axl.AxlNamespace + "DefaultConstraint";

	public static readonly XName AxlPropertyRefElement = Axl.AxlNamespace + "PropertyRef";

	public static readonly XName AxlEventDataMacroElement = Axl.AxlNamespace + "EventDataMacro";

	public static readonly XName AxlDataMacroElement = Axl.AxlNamespace + "DataMacro";

	public static readonly XName AxlExpressionElement = Axl.AxlNamespace + "Expression";

	public static readonly XName AxlExtendedAttributesElement = Axl.AxlNamespace + "ExtendedAttributes";

	public static readonly XName AxlExtendedAttributeElement = Axl.AxlNamespace + "ExtendedAttribute";

	public static readonly XName AxlColumnPropertiesElement = Axl.AxlNamespace + "ColumnProperties";

	public static readonly XName AxlObjectIdAttribute = Axl.AxlNamespace + "ObjectId";

	public static readonly XName AxlCurrencyLocaleAttribute = Axl.AxlNamespace + "CurrencyLocale";

	public static readonly XName AxlCurrencySymbolAttribute = Axl.AxlNamespace + "CurrencySymbol";

	public static readonly XName AxlTextTypeAttribute = Axl.AxlNamespace + "TextType";

	public static readonly XName AxlImageAttribute = Axl.AxlNamespace + "Image";

	public static readonly XName AxlDescriptionAttribute = Axl.AxlNamespace + "Description";

	public static readonly XName AxlUdtAttribute = Axl.AxlNamespace + "Udt";

	public static readonly XName AxlCaptionAttribute = Axl.AxlNamespace + "Caption";

	public static readonly XName AxlFormatAttribute = Axl.AxlNamespace + "Format";

	public static readonly XName AxlDecimalPlacesAttribute = Axl.AxlNamespace + "DecimalPlaces";

	public static readonly XName AxlDisplayOrderAttribute = Axl.AxlNamespace + "DisplayOrder";

	public static readonly XName AxlStoreGeneratedPatternAttribute = Axl.AxlNamespace + "StoreGeneratedPattern";

	public static readonly XName AxlUnderlyingTypeAttribute = Axl.AxlNamespace + "UnderlyingType";

	public static readonly XName AxlDirectionAttribute = Axl.AxlNamespace + "Direction";

	public static readonly XName AxlMessageAttribute = Axl.AxlNamespace + "Message";

	public static readonly XName AxlCheckDataAttribute = Axl.AxlNamespace + "CheckData";

	public static readonly XName AxlLookupTypeAttribute = Axl.AxlNamespace + "LookupType";

	public static readonly XName AxlValuesAttribute = Axl.AxlNamespace + "Values";

	public static readonly XName AxlBoundColumnAttribute = Axl.AxlNamespace + "BoundColumn";

	public static readonly XName AxlDisplayColumnAttribute = Axl.AxlNamespace + "DisplayColumn";

	public static readonly XName AxlReferencedTableAttribute = Axl.AxlNamespace + "ReferencedTable";

	public static readonly XName AxlSiteURLAttribute = Axl.AxlNamespace + "SiteURL";

	public static readonly XName AxlInternalNameAttribute = Axl.AxlNamespace + "InternalName";

	public static readonly XName AxlNameAttribute = Axl.AxlNamespace + "Name";

	public static readonly XName AxlDisplayNameAttribute = Axl.AxlNamespace + "DisplayName";

	public static readonly XName AlxAllowMultipleValues = Axl.AxlNamespace + "AllowMultipleValues";

	public static readonly XName EventDataMacroAxlVersionAttribute = "Version";

	public static readonly XName EventDataMacroAxlEventAttribute = "Event";

	public static readonly XName NameAttribute = "Name";

	public static readonly XName DirectionAttribute = "Direction";

	public static readonly XName ValueAttribute = "Value";

	public static readonly XName SchemaNamespaceAttribute = "Namespace";

	public static readonly XName EntitySetEntityTypeAttribute = "EntityType";

	public static readonly XName PropertyTypeAttribute = "Type";

	public static readonly XName PropertyNullableAttribute = "Nullable";

	public static readonly XName PropertyMaxLengthAttribute = "MaxLength";

	public static readonly XName PropertyPrecisionAttribute = "Precision";

	public static readonly XName PropertyScaleAttribute = "Scale";

	public static readonly XName PropertyUnicodeAttribute = "Unicode";

	public static readonly XName AssociationSetAssociationAttribute = "Association";

	public static readonly XName EndRoleAttribute = "Role";

	public static readonly XName EndEntitySetAttribute = "EntitySet";

	public static readonly XName EndTypeAttribute = "Type";

	public static readonly XName EndMultiplicityAttribute = "Multiplicity";

	public static readonly XName ReferentialRoleAttribute = "Role";

	public static readonly XName OnDeleteActionAttribute = "Action";
}
