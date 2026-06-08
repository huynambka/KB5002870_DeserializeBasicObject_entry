using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmCoreModel : EdmElement, IEdmModel, IEdmElement, IEdmValidCoreModelElement
{
	internal sealed class EdmValidCoreModelUntypedType : EdmType, IEdmUntypedType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement, IEdmValidCoreModelElement
	{
		public override EdmTypeKind TypeKind => EdmTypeKind.Untyped;

		public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

		public string Name => "Untyped";

		public string Namespace => "Edm";
	}

	internal sealed class EdmValidCoreModelPrimitiveType : EdmType, IEdmPrimitiveType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement, IEdmValidCoreModelElement
	{
		private readonly string namespaceName;

		private readonly string name;

		private readonly EdmPrimitiveTypeKind primitiveKind;

		private readonly string fullName;

		public string Name => name;

		public string Namespace => namespaceName;

		public override EdmTypeKind TypeKind => EdmTypeKind.Primitive;

		public EdmPrimitiveTypeKind PrimitiveKind => primitiveKind;

		public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

		public string FullName => fullName;

		public EdmValidCoreModelPrimitiveType(string namespaceName, string name, EdmPrimitiveTypeKind primitiveKind)
		{
			this.namespaceName = namespaceName ?? string.Empty;
			this.name = name ?? string.Empty;
			this.primitiveKind = primitiveKind;
			fullName = this.namespaceName + "." + this.name;
		}
	}

	private const string EdmNamespace = "Edm";

	public static readonly EdmCoreModel Instance = new EdmCoreModel();

	private readonly EdmValidCoreModelPrimitiveType[] primitiveTypes;

	private readonly Dictionary<string, EdmPrimitiveTypeKind> primitiveTypeKinds = new Dictionary<string, EdmPrimitiveTypeKind>();

	private readonly Dictionary<EdmPrimitiveTypeKind, EdmValidCoreModelPrimitiveType> primitiveTypesByKind = new Dictionary<EdmPrimitiveTypeKind, EdmValidCoreModelPrimitiveType>();

	private readonly Dictionary<string, EdmValidCoreModelPrimitiveType> primitiveTypeByName = new Dictionary<string, EdmValidCoreModelPrimitiveType>();

	private readonly EdmValidCoreModelUntypedType untypedType = new EdmValidCoreModelUntypedType();

	private readonly IEdmDirectValueAnnotationsManager annotationsManager = new EdmDirectValueAnnotationsManager();

	public static string Namespace => "Edm";

	public IEnumerable<IEdmSchemaElement> SchemaElements => primitiveTypes;

	public IEnumerable<string> DeclaredNamespaces => Enumerable.Empty<string>();

	public IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations => Enumerable.Empty<IEdmVocabularyAnnotation>();

	public IEnumerable<IEdmModel> ReferencedModels => Enumerable.Empty<IEdmModel>();

	public IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager => annotationsManager;

	public IEdmEntityContainer EntityContainer => null;

	private EdmCoreModel()
	{
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType = new EdmValidCoreModelPrimitiveType("Edm", "Double", EdmPrimitiveTypeKind.Double);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType2 = new EdmValidCoreModelPrimitiveType("Edm", "Single", EdmPrimitiveTypeKind.Single);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType3 = new EdmValidCoreModelPrimitiveType("Edm", "Int64", EdmPrimitiveTypeKind.Int64);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType4 = new EdmValidCoreModelPrimitiveType("Edm", "Int32", EdmPrimitiveTypeKind.Int32);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType5 = new EdmValidCoreModelPrimitiveType("Edm", "Int16", EdmPrimitiveTypeKind.Int16);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType6 = new EdmValidCoreModelPrimitiveType("Edm", "SByte", EdmPrimitiveTypeKind.SByte);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType7 = new EdmValidCoreModelPrimitiveType("Edm", "Byte", EdmPrimitiveTypeKind.Byte);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType8 = new EdmValidCoreModelPrimitiveType("Edm", "Boolean", EdmPrimitiveTypeKind.Boolean);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType9 = new EdmValidCoreModelPrimitiveType("Edm", "Guid", EdmPrimitiveTypeKind.Guid);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType10 = new EdmValidCoreModelPrimitiveType("Edm", "Duration", EdmPrimitiveTypeKind.Duration);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType11 = new EdmValidCoreModelPrimitiveType("Edm", "TimeOfDay", EdmPrimitiveTypeKind.TimeOfDay);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType12 = new EdmValidCoreModelPrimitiveType("Edm", "DateTimeOffset", EdmPrimitiveTypeKind.DateTimeOffset);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType13 = new EdmValidCoreModelPrimitiveType("Edm", "Date", EdmPrimitiveTypeKind.Date);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType14 = new EdmValidCoreModelPrimitiveType("Edm", "Decimal", EdmPrimitiveTypeKind.Decimal);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType15 = new EdmValidCoreModelPrimitiveType("Edm", "Binary", EdmPrimitiveTypeKind.Binary);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType16 = new EdmValidCoreModelPrimitiveType("Edm", "String", EdmPrimitiveTypeKind.String);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType17 = new EdmValidCoreModelPrimitiveType("Edm", "Stream", EdmPrimitiveTypeKind.Stream);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType18 = new EdmValidCoreModelPrimitiveType("Edm", "Geography", EdmPrimitiveTypeKind.Geography);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType19 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyPoint", EdmPrimitiveTypeKind.GeographyPoint);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType20 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyLineString", EdmPrimitiveTypeKind.GeographyLineString);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType21 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyPolygon", EdmPrimitiveTypeKind.GeographyPolygon);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType22 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyCollection", EdmPrimitiveTypeKind.GeographyCollection);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType23 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyMultiPolygon", EdmPrimitiveTypeKind.GeographyMultiPolygon);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType24 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyMultiLineString", EdmPrimitiveTypeKind.GeographyMultiLineString);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType25 = new EdmValidCoreModelPrimitiveType("Edm", "GeographyMultiPoint", EdmPrimitiveTypeKind.GeographyMultiPoint);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType26 = new EdmValidCoreModelPrimitiveType("Edm", "Geometry", EdmPrimitiveTypeKind.Geometry);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType27 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryPoint", EdmPrimitiveTypeKind.GeometryPoint);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType28 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryLineString", EdmPrimitiveTypeKind.GeometryLineString);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType29 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryPolygon", EdmPrimitiveTypeKind.GeometryPolygon);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType30 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryCollection", EdmPrimitiveTypeKind.GeometryCollection);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType31 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryMultiPolygon", EdmPrimitiveTypeKind.GeometryMultiPolygon);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType32 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryMultiLineString", EdmPrimitiveTypeKind.GeometryMultiLineString);
		EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType33 = new EdmValidCoreModelPrimitiveType("Edm", "GeometryMultiPoint", EdmPrimitiveTypeKind.GeometryMultiPoint);
		primitiveTypes = new EdmValidCoreModelPrimitiveType[33]
		{
			edmValidCoreModelPrimitiveType15, edmValidCoreModelPrimitiveType8, edmValidCoreModelPrimitiveType7, edmValidCoreModelPrimitiveType13, edmValidCoreModelPrimitiveType12, edmValidCoreModelPrimitiveType14, edmValidCoreModelPrimitiveType, edmValidCoreModelPrimitiveType9, edmValidCoreModelPrimitiveType5, edmValidCoreModelPrimitiveType4,
			edmValidCoreModelPrimitiveType3, edmValidCoreModelPrimitiveType6, edmValidCoreModelPrimitiveType2, edmValidCoreModelPrimitiveType17, edmValidCoreModelPrimitiveType16, edmValidCoreModelPrimitiveType10, edmValidCoreModelPrimitiveType11, edmValidCoreModelPrimitiveType18, edmValidCoreModelPrimitiveType19, edmValidCoreModelPrimitiveType20,
			edmValidCoreModelPrimitiveType21, edmValidCoreModelPrimitiveType22, edmValidCoreModelPrimitiveType23, edmValidCoreModelPrimitiveType24, edmValidCoreModelPrimitiveType25, edmValidCoreModelPrimitiveType26, edmValidCoreModelPrimitiveType27, edmValidCoreModelPrimitiveType28, edmValidCoreModelPrimitiveType29, edmValidCoreModelPrimitiveType30,
			edmValidCoreModelPrimitiveType31, edmValidCoreModelPrimitiveType32, edmValidCoreModelPrimitiveType33
		};
		EdmValidCoreModelPrimitiveType[] array = primitiveTypes;
		foreach (EdmValidCoreModelPrimitiveType edmValidCoreModelPrimitiveType34 in array)
		{
			primitiveTypeKinds[edmValidCoreModelPrimitiveType34.Name] = edmValidCoreModelPrimitiveType34.PrimitiveKind;
			primitiveTypeKinds[edmValidCoreModelPrimitiveType34.Namespace + '.' + edmValidCoreModelPrimitiveType34.Name] = edmValidCoreModelPrimitiveType34.PrimitiveKind;
			primitiveTypesByKind[edmValidCoreModelPrimitiveType34.PrimitiveKind] = edmValidCoreModelPrimitiveType34;
			primitiveTypeByName[edmValidCoreModelPrimitiveType34.Namespace + '.' + edmValidCoreModelPrimitiveType34.Name] = edmValidCoreModelPrimitiveType34;
			primitiveTypeByName[edmValidCoreModelPrimitiveType34.Name] = edmValidCoreModelPrimitiveType34;
		}
	}

	public static IEdmCollectionTypeReference GetCollection(IEdmTypeReference elementType)
	{
		return new EdmCollectionTypeReference(new EdmCollectionType(elementType));
	}

	public IEdmSchemaType FindDeclaredType(string qualifiedName)
	{
		if (primitiveTypeByName.TryGetValue(qualifiedName, out var value))
		{
			return value;
		}
		if (string.Equals(qualifiedName, "Edm.Untyped", StringComparison.Ordinal))
		{
			return untypedType;
		}
		return null;
	}

	public IEnumerable<IEdmOperation> FindDeclaredBoundOperations(IEdmType bindingType)
	{
		return Enumerable.Empty<IEdmOperation>();
	}

	public IEnumerable<IEdmOperation> FindDeclaredBoundOperations(string qualifiedName, IEdmType bindingType)
	{
		return Enumerable.Empty<IEdmOperation>();
	}

	public IEdmTerm FindDeclaredTerm(string qualifiedName)
	{
		return null;
	}

	public IEnumerable<IEdmOperation> FindDeclaredOperations(string qualifiedName)
	{
		return Enumerable.Empty<IEdmOperation>();
	}

	public IEnumerable<IEdmOperationImport> FindOperationImportsByNameNonBindingParameterType(string operationImportName, IEnumerable<string> parameterNames)
	{
		return Enumerable.Empty<IEdmOperationImport>();
	}

	public IEdmPrimitiveType GetPrimitiveType(EdmPrimitiveTypeKind kind)
	{
		return GetCoreModelPrimitiveType(kind);
	}

	public IEdmUntypedType GetUntypedType()
	{
		return untypedType;
	}

	public EdmPrimitiveTypeKind GetPrimitiveTypeKind(string typeName)
	{
		if (!primitiveTypeKinds.TryGetValue(typeName, out var value))
		{
			return EdmPrimitiveTypeKind.None;
		}
		return value;
	}

	public IEdmPrimitiveTypeReference GetPrimitive(EdmPrimitiveTypeKind kind, bool isNullable)
	{
		IEdmPrimitiveType coreModelPrimitiveType = GetCoreModelPrimitiveType(kind);
		if (coreModelPrimitiveType != null)
		{
			return coreModelPrimitiveType.GetPrimitiveTypeReference(isNullable);
		}
		throw new InvalidOperationException(Strings.EdmPrimitive_UnexpectedKind);
	}

	public IEdmPrimitiveTypeReference GetInt16(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Int16), isNullable);
	}

	public IEdmPrimitiveTypeReference GetInt32(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Int32), isNullable);
	}

	public IEdmPrimitiveTypeReference GetInt64(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Int64), isNullable);
	}

	public IEdmPrimitiveTypeReference GetBoolean(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Boolean), isNullable);
	}

	public IEdmPrimitiveTypeReference GetByte(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Byte), isNullable);
	}

	public IEdmPrimitiveTypeReference GetSByte(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.SByte), isNullable);
	}

	public IEdmPrimitiveTypeReference GetGuid(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Guid), isNullable);
	}

	public IEdmPrimitiveTypeReference GetDate(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Date), isNullable);
	}

	public IEdmTemporalTypeReference GetDateTimeOffset(bool isNullable)
	{
		return new EdmTemporalTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.DateTimeOffset), isNullable);
	}

	public IEdmTemporalTypeReference GetDuration(bool isNullable)
	{
		return new EdmTemporalTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Duration), isNullable);
	}

	public IEdmTemporalTypeReference GetTimeOfDay(bool isNullable)
	{
		return new EdmTemporalTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.TimeOfDay), isNullable);
	}

	public IEdmDecimalTypeReference GetDecimal(int? precision, int? scale, bool isNullable)
	{
		if (precision.HasValue || scale.HasValue)
		{
			return new EdmDecimalTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Decimal), isNullable, precision, scale);
		}
		return new EdmDecimalTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Decimal), isNullable);
	}

	public IEdmDecimalTypeReference GetDecimal(bool isNullable)
	{
		return new EdmDecimalTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Decimal), isNullable);
	}

	public IEdmPrimitiveTypeReference GetSingle(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Single), isNullable);
	}

	public IEdmPrimitiveTypeReference GetDouble(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Double), isNullable);
	}

	public IEdmPrimitiveTypeReference GetStream(bool isNullable)
	{
		return new EdmPrimitiveTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Stream), isNullable);
	}

	public IEdmTemporalTypeReference GetTemporal(EdmPrimitiveTypeKind kind, int? precision, bool isNullable)
	{
		if (kind == EdmPrimitiveTypeKind.DateTimeOffset || kind == EdmPrimitiveTypeKind.Duration || kind == EdmPrimitiveTypeKind.TimeOfDay)
		{
			return new EdmTemporalTypeReference(GetCoreModelPrimitiveType(kind), isNullable, precision);
		}
		throw new InvalidOperationException(Strings.EdmPrimitive_UnexpectedKind);
	}

	public IEdmTemporalTypeReference GetTemporal(EdmPrimitiveTypeKind kind, bool isNullable)
	{
		if (kind == EdmPrimitiveTypeKind.DateTimeOffset || kind == EdmPrimitiveTypeKind.Duration || kind == EdmPrimitiveTypeKind.TimeOfDay)
		{
			return new EdmTemporalTypeReference(GetCoreModelPrimitiveType(kind), isNullable);
		}
		throw new InvalidOperationException(Strings.EdmPrimitive_UnexpectedKind);
	}

	public IEdmBinaryTypeReference GetBinary(bool isUnbounded, int? maxLength, bool isNullable)
	{
		return new EdmBinaryTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Binary), isNullable, isUnbounded, maxLength);
	}

	public IEdmBinaryTypeReference GetBinary(bool isNullable)
	{
		return new EdmBinaryTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.Binary), isNullable);
	}

	public IEdmSpatialTypeReference GetSpatial(EdmPrimitiveTypeKind kind, int? spatialReferenceIdentifier, bool isNullable)
	{
		switch (kind)
		{
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			return new EdmSpatialTypeReference(GetCoreModelPrimitiveType(kind), isNullable, spatialReferenceIdentifier);
		default:
			throw new InvalidOperationException(Strings.EdmPrimitive_UnexpectedKind);
		}
	}

	public IEdmSpatialTypeReference GetSpatial(EdmPrimitiveTypeKind kind, bool isNullable)
	{
		switch (kind)
		{
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			return new EdmSpatialTypeReference(GetCoreModelPrimitiveType(kind), isNullable);
		default:
			throw new InvalidOperationException(Strings.EdmPrimitive_UnexpectedKind);
		}
	}

	public IEdmStringTypeReference GetString(bool isUnbounded, int? maxLength, bool? isUnicode, bool isNullable)
	{
		return new EdmStringTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.String), isNullable, isUnbounded, maxLength, isUnicode);
	}

	public IEdmStringTypeReference GetString(bool isNullable)
	{
		return new EdmStringTypeReference(GetCoreModelPrimitiveType(EdmPrimitiveTypeKind.String), isNullable);
	}

	public IEdmUntypedTypeReference GetUntyped()
	{
		return new EdmUntypedTypeReference(GetUntypedType());
	}

	public IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
	{
		return Enumerable.Empty<IEdmVocabularyAnnotation>();
	}

	public IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType)
	{
		return Enumerable.Empty<IEdmStructuredType>();
	}

	private EdmValidCoreModelPrimitiveType GetCoreModelPrimitiveType(EdmPrimitiveTypeKind kind)
	{
		if (!primitiveTypesByKind.TryGetValue(kind, out var value))
		{
			return null;
		}
		return value;
	}
}
