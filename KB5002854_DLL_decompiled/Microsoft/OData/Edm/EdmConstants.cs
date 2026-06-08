using System;

namespace Microsoft.OData.Edm;

public static class EdmConstants
{
	internal const string EdmNamespace = "Edm";

	internal const string TransientNamespace = "Transient";

	internal const string XmlPrefix = "xml";

	internal const string XmlNamespacePrefix = "xmlns";

	internal const string DocumentationUri = "http://schemas.microsoft.com/ado/2011/04/edm/documentation";

	internal const string DocumentationAnnotation = "Documentation";

	internal const string InternalUri = "http://schemas.microsoft.com/ado/2011/04/edm/internal";

	internal const string EdmVersionAnnotation = "EdmVersion";

	internal const string FacetName_Nullable = "Nullable";

	internal const string FacetName_Precision = "Precision";

	internal const string FacetName_Scale = "Scale";

	internal const string FacetName_MaxLength = "MaxLength";

	internal const string FacetName_Unicode = "Unicode";

	internal const string FacetName_Collation = "Collation";

	internal const string FacetName_Srid = "SRID";

	internal const string Value_UnknownType = "UnknownType";

	internal const string Value_UnnamedType = "UnnamedType";

	internal const string Value_Max = "max";

	internal const string Value_SridVariable = "Variable";

	internal const string Value_ScaleVariable = "Variable";

	internal const string Type_Collection = "Collection";

	internal const string Type_Complex = "Complex";

	internal const string Type_Entity = "Entity";

	internal const string Type_EntityReference = "EntityReference";

	internal const string Type_Enum = "Enum";

	internal const string Type_TypeDefinition = "TypeDefinition";

	internal const string Type_Primitive = "Primitive";

	internal const string Type_Binary = "Binary";

	internal const string Type_Decimal = "Decimal";

	internal const string Type_String = "String";

	internal const string Type_Stream = "Stream";

	internal const string Type_Spatial = "Spatial";

	internal const string Type_Temporal = "Temporal";

	internal const string Type_Structured = "Structured";

	internal const int Max_Precision = int.MaxValue;

	internal const int Min_Precision = 0;

	internal const string MimeTypeAttributeName = "MimeType";

	public static readonly Version EdmVersion4 = new Version(4, 0);

	public static readonly Version EdmVersionLatest = EdmVersion4;
}
