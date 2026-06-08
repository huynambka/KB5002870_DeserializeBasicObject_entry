using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.Spatial;

namespace Microsoft.OData.Metadata;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "The class coupling is due to mapping primitive types, lot of different types there.")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Edm", Justification = "Following EdmLib standards.")]
internal static class EdmLibraryExtensions
{
	private sealed class EdmTypeEqualityComparer : IEqualityComparer<IEdmType>
	{
		public bool Equals(IEdmType x, IEdmType y)
		{
			return EdmElementComparer.IsEquivalentTo(x, y);
		}

		public int GetHashCode(IEdmType obj)
		{
			return ((object)obj).GetHashCode();
		}
	}

	private const string CollectionTypeQualifier = "Collection";

	private const string CollectionTypeFormat = "Collection({0})";

	private static readonly Dictionary<Type, IEdmPrimitiveTypeReference> PrimitiveTypeReferenceMap;

	private static readonly EdmPrimitiveTypeReference BooleanTypeReference;

	private static readonly EdmPrimitiveTypeReference ByteTypeReference;

	private static readonly EdmPrimitiveTypeReference DecimalTypeReference;

	private static readonly EdmPrimitiveTypeReference DoubleTypeReference;

	private static readonly EdmPrimitiveTypeReference Int16TypeReference;

	private static readonly EdmPrimitiveTypeReference Int32TypeReference;

	private static readonly EdmPrimitiveTypeReference Int64TypeReference;

	private static readonly EdmPrimitiveTypeReference SByteTypeReference;

	private static readonly EdmPrimitiveTypeReference StringTypeReference;

	private static readonly EdmPrimitiveTypeReference SingleTypeReference;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "Need to use the static constructor for the phone platform.")]
	static EdmLibraryExtensions()
	{
		PrimitiveTypeReferenceMap = new Dictionary<Type, IEdmPrimitiveTypeReference>(EqualityComparer<Type>.Default);
		BooleanTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)2), nullable: false);
		ByteTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)3), nullable: false);
		DecimalTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)5), nullable: false);
		DoubleTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)6), nullable: false);
		Int16TypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)8), nullable: false);
		Int32TypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)9), nullable: false);
		Int64TypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)10), nullable: false);
		SByteTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)11), nullable: false);
		StringTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)13), nullable: true);
		SingleTypeReference = ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)12), nullable: false);
		PrimitiveTypeReferenceMap.Add(typeof(bool), (IEdmPrimitiveTypeReference)(object)BooleanTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(byte), (IEdmPrimitiveTypeReference)(object)ByteTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(decimal), (IEdmPrimitiveTypeReference)(object)DecimalTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(double), (IEdmPrimitiveTypeReference)(object)DoubleTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(short), (IEdmPrimitiveTypeReference)(object)Int16TypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(int), (IEdmPrimitiveTypeReference)(object)Int32TypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(long), (IEdmPrimitiveTypeReference)(object)Int64TypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(sbyte), (IEdmPrimitiveTypeReference)(object)SByteTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(string), (IEdmPrimitiveTypeReference)(object)StringTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(float), (IEdmPrimitiveTypeReference)(object)SingleTypeReference);
		PrimitiveTypeReferenceMap.Add(typeof(DateTimeOffset), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)4), nullable: false));
		PrimitiveTypeReferenceMap.Add(typeof(Guid), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)7), nullable: false));
		PrimitiveTypeReferenceMap.Add(typeof(TimeSpan), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)15), nullable: false));
		PrimitiveTypeReferenceMap.Add(typeof(byte[]), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)1), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(Stream), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)14), nullable: false));
		PrimitiveTypeReferenceMap.Add(typeof(bool?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)2), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(byte?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)3), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(DateTimeOffset?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)4), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(decimal?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)5), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(double?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)6), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(short?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)8), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(int?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)9), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(long?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)10), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(sbyte?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)11), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(float?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)12), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(Guid?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)7), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(TimeSpan?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)15), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(Date), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)32), nullable: false));
		PrimitiveTypeReferenceMap.Add(typeof(Date?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)32), nullable: true));
		PrimitiveTypeReferenceMap.Add(typeof(TimeOfDay), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)33), nullable: false));
		PrimitiveTypeReferenceMap.Add(typeof(TimeOfDay?), (IEdmPrimitiveTypeReference)(object)ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)33), nullable: true));
	}

	internal static string FullNavigationSourceName(this IEdmNavigationSource navigationSource)
	{
		return string.Join(".", navigationSource.Path.PathSegments.ToArray());
	}

	internal static IEnumerable<IEdmFunctionImport> FilterFunctionsByParameterNames(this IEnumerable<IEdmFunctionImport> functionImports, IEnumerable<string> parameterNames, bool caseInsensitive)
	{
		IList<string> parameterNameList = parameterNames.ToList();
		foreach (IEdmFunctionImport functionImport in functionImports)
		{
			IEnumerable<IEdmOperationParameter> parametersToMatch = ((IEdmOperationImport)functionImport).Operation.Parameters;
			if (((IEdmOperation)functionImport.Function).IsBound)
			{
				parametersToMatch = parametersToMatch.Skip(1);
			}
			List<IEdmOperationParameter> operationImportParameters = parametersToMatch.ToList();
			if (operationImportParameters.Count == parameterNameList.Count && !operationImportParameters.Any((IEdmOperationParameter p) => parameterNameList.All((string k) => !string.Equals(k, ((IEdmNamedElement)p).Name, caseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))))
			{
				yield return functionImport;
			}
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Parameter type is needed to get binding type.")]
	internal static IEnumerable<IEdmOperation> FilterBoundOperationsWithSameTypeHierarchyToTypeClosestToBindingType(this IEnumerable<IEdmOperation> operations, IEdmType bindingType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		IEdmStructuredType val = (IEdmStructuredType)(object)((bindingType is IEdmStructuredType) ? bindingType : null);
		if ((int)bindingType.TypeKind == 4)
		{
			IEdmType definition = ((IEdmCollectionType)bindingType).ElementType.Definition;
			val = (IEdmStructuredType)(object)((definition is IEdmStructuredType) ? definition : null);
		}
		if (val == null)
		{
			return operations;
		}
		Dictionary<IEdmType, List<IEdmOperation>> dictionary = new Dictionary<IEdmType, List<IEdmOperation>>(new EdmTypeEqualityComparer());
		IEdmType val2 = null;
		int num = int.MaxValue;
		foreach (IEdmOperation operation in operations)
		{
			if (!operation.IsBound || !operation.Parameters.Any())
			{
				continue;
			}
			IEdmType definition2 = operation.Parameters.First().Type.Definition;
			IEdmStructuredType val3 = (IEdmStructuredType)(object)((definition2 is IEdmStructuredType) ? definition2 : null);
			if ((int)definition2.TypeKind == 4)
			{
				IEdmCollectionType val4 = (IEdmCollectionType)(object)((definition2 is IEdmCollectionType) ? definition2 : null);
				IEdmType definition3 = val4.ElementType.Definition;
				val3 = (IEdmStructuredType)(object)((definition3 is IEdmStructuredType) ? definition3 : null);
			}
			if (val3 != null && EdmTypeSemantics.IsOrInheritsFrom((IEdmType)(object)val, (IEdmType)(object)val3))
			{
				int num2 = val.InheritanceLevelFromSpecifiedInheritedType(val3);
				if (num > num2)
				{
					num = num2;
					val2 = definition2;
				}
				if (!dictionary.ContainsKey(definition2))
				{
					dictionary[definition2] = new List<IEdmOperation>();
				}
				dictionary[definition2].Add(operation);
			}
		}
		if (val2 != null)
		{
			return dictionary[val2];
		}
		return Enumerable.Empty<IEdmOperation>();
	}

	internal static IEnumerable<IEdmFunction> FilterFunctionsByParameterNames(this IEnumerable<IEdmFunction> functions, IEnumerable<string> parameters, bool caseInsensitive = false)
	{
		return functions.Cast<IEdmOperation>().FilterOperationsByParameterNames(parameters, caseInsensitive).Cast<IEdmFunction>();
	}

	internal static IEnumerable<IEdmOperation> FilterOperationsByParameterNames(this IEnumerable<IEdmOperation> operations, IEnumerable<string> parameters, bool caseInsensitive)
	{
		IList<string> parametersList = parameters.ToList();
		foreach (IEdmOperation operation in operations)
		{
			IEnumerable<IEdmOperationParameter> parametersToMatch = operation.Parameters;
			if (operation.IsBound)
			{
				parametersToMatch = parametersToMatch.Skip(1);
			}
			List<IEdmOperationParameter> functionImportParameters = parametersToMatch.ToList();
			if (functionImportParameters.Count == parametersList.Count && !functionImportParameters.Any((IEdmOperationParameter p) => parametersList.All((string k) => !string.Equals(k, ((IEdmNamedElement)p).Name, caseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))))
			{
				yield return operation;
			}
		}
	}

	internal static IEnumerable<IEdmOperation> EnsureOperationsBoundWithBindingParameter(this IEnumerable<IEdmOperation> operations)
	{
		foreach (IEdmOperation operation in operations)
		{
			if (!operation.IsBound)
			{
				throw new ODataException(Strings.EdmLibraryExtensions_UnBoundOperationsFoundFromIEdmModelFindMethodIsInvalid(((IEdmNamedElement)operation).Name));
			}
			if (!operation.Parameters.Any())
			{
				throw new ODataException(Strings.EdmLibraryExtensions_NoParameterBoundOperationsFoundFromIEdmModelFindMethodIsInvalid(((IEdmNamedElement)operation).Name));
			}
			yield return operation;
		}
	}

	internal static IEnumerable<IEdmOperation> ResolveOperations(this IEdmModel model, string namespaceQualifiedOperationName)
	{
		return model.ResolveOperations(namespaceQualifiedOperationName, allowParameterTypeNames: true);
	}

	internal static IEnumerable<IEdmOperation> ResolveOperations(this IEdmModel model, string operationName, bool allowParameterTypeNames)
	{
		if (string.IsNullOrEmpty(operationName))
		{
			return Enumerable.Empty<IEdmOperation>();
		}
		int num = operationName.IndexOf('(');
		string text;
		if (num > 0)
		{
			if (!allowParameterTypeNames)
			{
				return Enumerable.Empty<IEdmOperation>();
			}
			text = operationName.Substring(0, num);
		}
		else
		{
			text = operationName;
		}
		IEnumerable<IEdmOperation> enumerable = model.FindDeclaredOperations(text);
		if (enumerable == null)
		{
			return Enumerable.Empty<IEdmOperation>();
		}
		if (num > 0)
		{
			return enumerable.Where((IEdmOperation f) => (ExtensionMethods.IsFunction(f) && f.FullNameWithNonBindingParameters().Equals(operationName, StringComparison.Ordinal)) || ExtensionMethods.IsAction(f));
		}
		return ValidateOperationGroupReturnsOnlyOnKind(enumerable, text);
	}

	internal static bool AllHaveEqualReturnTypeAndAttributes(this IList<IEdmOperationImport> operationImports)
	{
		if (!operationImports.Any())
		{
			return true;
		}
		IEdmType val = ((operationImports[0].Operation.ReturnType == null) ? null : operationImports[0].Operation.ReturnType.Definition);
		bool flag = ExtensionMethods.IsFunctionImport(operationImports[0]);
		bool flag2 = ExtensionMethods.IsActionImport(operationImports[0]);
		foreach (IEdmOperationImport operationImport in operationImports)
		{
			if (ExtensionMethods.IsFunctionImport(operationImport) != flag)
			{
				return false;
			}
			if (ExtensionMethods.IsActionImport(operationImport) != flag2)
			{
				return false;
			}
			if (val != null)
			{
				if (ExtensionMethods.FullTypeName(operationImport.Operation.ReturnType.Definition) != ExtensionMethods.FullTypeName(val))
				{
					return false;
				}
			}
			else if (operationImport.Operation.ReturnType != null)
			{
				return false;
			}
		}
		return true;
	}

	internal static bool AllHaveEqualReturnTypeAndAttributes(this IList<IEdmOperation> operations)
	{
		if (!operations.Any())
		{
			return true;
		}
		IEdmType val = ((operations[0].ReturnType == null) ? null : operations[0].ReturnType.Definition);
		bool flag = ExtensionMethods.IsFunction(operations[0]);
		bool flag2 = ExtensionMethods.IsAction(operations[0]);
		foreach (IEdmOperation operation in operations)
		{
			if (ExtensionMethods.IsFunction(operation) != flag)
			{
				return false;
			}
			if (ExtensionMethods.IsAction(operation) != flag2)
			{
				return false;
			}
			if (val != null)
			{
				if (ExtensionMethods.FullTypeName(operation.ReturnType.Definition) != ExtensionMethods.FullTypeName(val))
				{
					return false;
				}
			}
			else if (operation.ReturnType != null)
			{
				return false;
			}
		}
		return true;
	}

	internal static string NameWithParameters(this IEdmOperation operation)
	{
		return ((IEdmNamedElement)operation).Name + operation.ParameterTypesToString();
	}

	internal static string FullNameWithParameters(this IEdmOperation operation)
	{
		return ExtensionMethods.FullName((IEdmSchemaElement)(object)operation) + operation.ParameterTypesToString();
	}

	internal static string FullNameWithNonBindingParameters(this IEdmOperation operation)
	{
		return ExtensionMethods.FullName((IEdmSchemaElement)(object)operation) + operation.NonBindingParameterNamesToString();
	}

	internal static string NameWithParameters(this IEdmOperationImport operationImport)
	{
		return ((IEdmNamedElement)operationImport).Name + operationImport.ParameterTypesToString();
	}

	internal static string FullNameWithParameters(this IEdmOperationImport operationImport)
	{
		return ((IEdmEntityContainerElement)(object)operationImport).FullName() + operationImport.ParameterTypesToString();
	}

	internal static IEnumerable<IEdmFunction> RemoveActions(this IEnumerable<IEdmOperation> source, out IList<IEdmAction> actionItems)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		List<IEdmFunction> list = new List<IEdmFunction>();
		actionItems = new List<IEdmAction>();
		foreach (IEdmOperation item in source)
		{
			if (ExtensionMethods.IsAction(item))
			{
				actionItems.Add((IEdmAction)item);
			}
			else
			{
				list.Add((IEdmFunction)item);
			}
		}
		return list;
	}

	internal static IEnumerable<IEdmFunctionImport> RemoveActionImports(this IEnumerable<IEdmOperationImport> source, out IList<IEdmActionImport> actionImportItems)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		List<IEdmFunctionImport> list = new List<IEdmFunctionImport>();
		actionImportItems = new List<IEdmActionImport>();
		foreach (IEdmOperationImport item in source)
		{
			if (ExtensionMethods.IsActionImport(item))
			{
				actionImportItems.Add((IEdmActionImport)item);
			}
			else
			{
				list.Add((IEdmFunctionImport)item);
			}
		}
		return list;
	}

	internal static bool IsUserModel(this IEdmModel model)
	{
		return !(model is EdmCoreModel);
	}

	internal static bool IsPrimitiveType(Type clrType)
	{
		if ((object)clrType == typeof(ushort) || (object)clrType == typeof(uint) || (object)clrType == typeof(ulong))
		{
			return true;
		}
		if (!PrimitiveTypeReferenceMap.ContainsKey(clrType))
		{
			return PlatformHelper.IsAssignableFrom(typeof(ISpatial), clrType);
		}
		return true;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Extension method for primitive type references only.")]
	internal static IEdmCollectionTypeReference ToCollectionTypeReference(this IEdmPrimitiveTypeReference itemTypeReference)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEdmCollectionType type = (IEdmCollectionType)new EdmCollectionType((IEdmTypeReference)(object)itemTypeReference);
		return (IEdmCollectionTypeReference)((IEdmType)(object)type).ToTypeReference();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Extension method for complex type references only.")]
	internal static IEdmCollectionTypeReference ToCollectionTypeReference(this IEdmComplexTypeReference itemTypeReference)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEdmCollectionType type = (IEdmCollectionType)new EdmCollectionType((IEdmTypeReference)(object)itemTypeReference);
		return (IEdmCollectionTypeReference)((IEdmType)(object)type).ToTypeReference();
	}

	internal static bool IsAssignableFrom(this IEdmTypeReference baseType, IEdmTypeReference subtype)
	{
		return baseType.Definition.IsAssignableFrom(subtype.Definition);
	}

	internal static bool IsAssignableFrom(this IEdmType baseType, IEdmType subtype)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected I4, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0059: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		baseType = EdmTypeSemantics.AsActualType(baseType);
		subtype = EdmTypeSemantics.AsActualType(subtype);
		EdmTypeKind typeKind = baseType.TypeKind;
		EdmTypeKind typeKind2 = subtype.TypeKind;
		if (typeKind != typeKind2)
		{
			return false;
		}
		EdmTypeKind val = typeKind;
		switch (val - 1)
		{
		case 0:
			return EdmLibraryExtensions.IsAssignableFrom((IEdmPrimitiveType)baseType, (IEdmPrimitiveType)subtype);
		case 1:
		case 2:
			return EdmLibraryExtensions.IsAssignableFrom((IEdmStructuredType)baseType, (IEdmStructuredType)subtype);
		case 3:
			return ((IEdmCollectionType)baseType).ElementType.Definition.IsAssignableFrom(((IEdmCollectionType)subtype).ElementType.Definition);
		case 5:
			return EdmElementComparer.IsEquivalentTo(baseType, subtype);
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_IsAssignableFrom_Type));
		}
	}

	internal static IEdmStructuredType GetCommonBaseType(this IEdmStructuredType firstType, IEdmStructuredType secondType)
	{
		if (EdmElementComparer.IsEquivalentTo((IEdmType)(object)firstType, (IEdmType)(object)secondType))
		{
			return firstType;
		}
		for (IEdmStructuredType val = firstType; val != null; val = val.BaseType)
		{
			if (val.IsAssignableFrom(secondType))
			{
				return val;
			}
		}
		for (IEdmStructuredType val = secondType; val != null; val = val.BaseType)
		{
			if (val.IsAssignableFrom(firstType))
			{
				return val;
			}
		}
		return null;
	}

	internal static IEdmPrimitiveType GetCommonBaseType(this IEdmPrimitiveType firstType, IEdmPrimitiveType secondType)
	{
		if (EdmElementComparer.IsEquivalentTo((IEdmType)(object)firstType, (IEdmType)(object)secondType))
		{
			return firstType;
		}
		for (IEdmPrimitiveType val = firstType; val != null; val = val.BaseType())
		{
			if (val.IsAssignableFrom(secondType))
			{
				return val;
			}
		}
		for (IEdmPrimitiveType val = secondType; val != null; val = val.BaseType())
		{
			if (val.IsAssignableFrom(firstType))
			{
				return val;
			}
		}
		return null;
	}

	internal static IEdmPrimitiveType BaseType(this IEdmPrimitiveType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		EdmPrimitiveTypeKind primitiveKind = type.PrimitiveKind;
		switch ((int)primitiveKind)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 24:
		case 32:
		case 33:
			return null;
		case 17:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)16);
		case 18:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)16);
		case 19:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)16);
		case 20:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)16);
		case 21:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)20);
		case 22:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)20);
		case 23:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)20);
		case 25:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)24);
		case 26:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)24);
		case 27:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)24);
		case 28:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)24);
		case 29:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)28);
		case 30:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)28);
		case 31:
			return EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)28);
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_BaseType));
		}
	}

	internal static IEdmComplexTypeReference AsComplexOrNull(this IEdmTypeReference typeReference)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (typeReference == null)
		{
			return null;
		}
		if ((int)ExtensionMethods.TypeKind(typeReference) != 3)
		{
			return null;
		}
		return EdmTypeSemantics.AsComplex(typeReference);
	}

	internal static IEdmCollectionTypeReference AsCollectionOrNull(this IEdmTypeReference typeReference)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (typeReference == null)
		{
			return null;
		}
		if ((int)ExtensionMethods.TypeKind(typeReference) != 4)
		{
			return null;
		}
		IEdmCollectionTypeReference val = EdmTypeSemantics.AsCollection(typeReference);
		if (!((IEdmTypeReference)(object)val).IsNonEntityCollectionType())
		{
			return null;
		}
		return val;
	}

	internal static bool IsElementTypeEquivalentTo(this IEdmType type, IEdmType other)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type.TypeKind != 4 || (int)other.TypeKind != 4)
		{
			return false;
		}
		return EdmElementComparer.IsEquivalentTo(((IEdmCollectionType)type).ElementType.Definition, ((IEdmCollectionType)other).ElementType.Definition);
	}

	internal static object ConvertToUnderlyingTypeIfUIntValue(this IEdmModel model, object value, IEdmTypeReference expectedTypeReference = null)
	{
		if (model == null)
		{
			return value;
		}
		try
		{
			if (expectedTypeReference == null)
			{
				expectedTypeReference = (IEdmTypeReference)(object)model.ResolveUIntTypeDefinition(value);
			}
			if (expectedTypeReference != null)
			{
				return ExtensionMethods.GetPrimitiveValueConverter(model, expectedTypeReference).ConvertToUnderlyingType(value);
			}
			return value;
		}
		catch (OverflowException)
		{
			throw new ODataException(Strings.EdmLibraryExtensions_ValueOverflowForUnderlyingType(value, ExtensionMethods.FullName(expectedTypeReference)));
		}
	}

	internal static ODataPrimitiveValue ConvertToUnderlyingTypeIfUIntValue(this IEdmModel model, ODataPrimitiveValue value, IEdmTypeReference expectedTypeReference = null)
	{
		object obj = model.ConvertToUnderlyingTypeIfUIntValue(value.Value, expectedTypeReference);
		if (obj == value.Value)
		{
			return value;
		}
		return new ODataPrimitiveValue(obj);
	}

	internal static IEdmTypeDefinitionReference ResolveUIntTypeDefinition(this IEdmModel model, object value)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		if (model == null)
		{
			return null;
		}
		if (value == null)
		{
			return null;
		}
		if (!(value is ushort) && !(value is uint) && !(value is ulong))
		{
			return null;
		}
		IEdmSchemaElement obj = model.SchemaElements.SingleOrDefault((IEdmSchemaElement e) => string.CompareOrdinal(((IEdmNamedElement)e).Name, value.GetType().Name) == 0);
		IEdmTypeDefinition val = (IEdmTypeDefinition)(object)((obj is IEdmTypeDefinition) ? obj : null);
		if (val != null)
		{
			return (IEdmTypeDefinitionReference)new EdmTypeDefinitionReference(val, true);
		}
		return null;
	}

	internal static IEdmSchemaType ResolvePrimitiveTypeName(string typeName)
	{
		return EdmCoreModel.Instance.FindDeclaredType(typeName);
	}

	internal static IEdmTypeReference GetCollectionItemType(this IEdmTypeReference typeReference)
	{
		IEdmCollectionTypeReference val = typeReference.AsCollectionOrNull();
		if (val != null)
		{
			return ExtensionMethods.ElementType(val);
		}
		return null;
	}

	internal static IEdmCollectionType GetCollectionType(IEdmType itemType)
	{
		IEdmTypeReference itemTypeReference = itemType.ToTypeReference(nullable: true);
		return GetCollectionType(itemTypeReference);
	}

	internal static IEdmCollectionType GetCollectionType(IEdmTypeReference itemTypeReference)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return (IEdmCollectionType)new EdmCollectionType(itemTypeReference);
	}

	internal static bool IsGeographyType(this IEdmTypeReference typeReference)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val == null)
		{
			return false;
		}
		EdmPrimitiveTypeKind val2 = ExtensionMethods.PrimitiveKind(val);
		switch (val2 - 16)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsGeometryType(this IEdmTypeReference typeReference)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val == null)
		{
			return false;
		}
		EdmPrimitiveTypeKind val2 = ExtensionMethods.PrimitiveKind(val);
		switch (val2 - 24)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
			return true;
		default:
			return false;
		}
	}

	internal static string GetCollectionItemTypeName(string typeName)
	{
		return GetCollectionItemTypeName(typeName, isNested: false);
	}

	internal static string GetCollectionTypeFullName(string typeName)
	{
		if (typeName != null)
		{
			string collectionItemTypeName = GetCollectionItemTypeName(typeName);
			if (collectionItemTypeName != null)
			{
				IEdmSchemaType val = EdmCoreModel.Instance.FindDeclaredType(collectionItemTypeName);
				if (val != null)
				{
					return GetCollectionTypeName(ExtensionMethods.FullName((IEdmSchemaElement)(object)val));
				}
			}
		}
		return typeName;
	}

	internal static bool OperationsBoundToStructuredTypeMustBeContainerQualified(this IEdmStructuredType structuredType)
	{
		return structuredType.IsOpen;
	}

	internal static string ODataShortQualifiedName(this IEdmTypeReference typeReference)
	{
		return typeReference.Definition.ODataShortQualifiedName();
	}

	internal static string ODataShortQualifiedName(this IEdmType type)
	{
		IEdmCollectionType val = (IEdmCollectionType)(object)((type is IEdmCollectionType) ? type : null);
		if (val != null)
		{
			string text = val.ElementType.ODataShortQualifiedName();
			if (text == null)
			{
				return null;
			}
			return GetCollectionTypeName(text);
		}
		IEdmSchemaElement val2 = (IEdmSchemaElement)(object)((type is IEdmSchemaElement) ? type : null);
		if (val2 == null)
		{
			return null;
		}
		return ExtensionMethods.ShortQualifiedName(val2);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "The clone logic should stay in one place.")]
	internal static IEdmTypeReference Clone(this IEdmTypeReference typeReference, bool nullable)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected I4, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		if (typeReference == null)
		{
			return null;
		}
		EdmTypeKind val = ExtensionMethods.TypeKind(typeReference);
		EdmTypeKind val2 = val;
		switch ((int)val2)
		{
		case 1:
		{
			EdmPrimitiveTypeKind val3 = EdmTypeSemantics.PrimitiveKind(typeReference);
			IEdmPrimitiveType val4 = (IEdmPrimitiveType)typeReference.Definition;
			EdmPrimitiveTypeKind val5 = val3;
			switch (val5 - 1)
			{
			case 1:
			case 2:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 13:
			case 31:
				return (IEdmTypeReference)new EdmPrimitiveTypeReference(val4, nullable);
			case 0:
			{
				IEdmBinaryTypeReference val10 = (IEdmBinaryTypeReference)typeReference;
				return (IEdmTypeReference)new EdmBinaryTypeReference(val4, nullable, val10.IsUnbounded, val10.MaxLength);
			}
			case 12:
			{
				IEdmStringTypeReference val9 = (IEdmStringTypeReference)typeReference;
				return (IEdmTypeReference)new EdmStringTypeReference(val4, nullable, val9.IsUnbounded, val9.MaxLength, val9.IsUnicode);
			}
			case 4:
			{
				IEdmDecimalTypeReference val8 = (IEdmDecimalTypeReference)typeReference;
				return (IEdmTypeReference)new EdmDecimalTypeReference(val4, nullable, val8.Precision, val8.Scale);
			}
			case 3:
			case 14:
			case 32:
			{
				IEdmTemporalTypeReference val7 = (IEdmTemporalTypeReference)typeReference;
				return (IEdmTypeReference)new EdmTemporalTypeReference(val4, nullable, val7.Precision);
			}
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			{
				IEdmSpatialTypeReference val6 = (IEdmSpatialTypeReference)typeReference;
				return (IEdmTypeReference)new EdmSpatialTypeReference(val4, nullable, val6.SpatialReferenceIdentifier);
			}
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_Clone_PrimitiveTypeKind));
			}
		}
		case 2:
			return (IEdmTypeReference)new EdmEntityTypeReference((IEdmEntityType)typeReference.Definition, nullable);
		case 3:
			return (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)typeReference.Definition, nullable);
		case 4:
			return (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)typeReference.Definition);
		case 5:
			return (IEdmTypeReference)new EdmEntityReferenceTypeReference((IEdmEntityReferenceType)typeReference.Definition, nullable);
		case 6:
			return (IEdmTypeReference)new EdmEnumTypeReference((IEdmEnumType)typeReference.Definition, nullable);
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_Clone_TypeKind));
		}
	}

	internal static string FunctionImportGroupName(this IEnumerable<IEdmOperationImport> functionImportGroup)
	{
		return ((IEdmNamedElement)functionImportGroup.First()).Name;
	}

	internal static string OperationGroupFullName(this IEnumerable<IEdmOperation> operationGroup)
	{
		return ExtensionMethods.FullName((IEdmSchemaElement)(object)operationGroup.First());
	}

	internal static string OperationImportGroupFullName(this IEnumerable<IEdmOperationImport> operationImportGroup)
	{
		return ((IEdmEntityContainerElement)(object)operationImportGroup.First()).FullName();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Extension method for structured types only.")]
	internal static bool IsAssignableFrom(this IEdmStructuredType baseType, IEdmStructuredType subtype)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (((IEdmType)baseType).TypeKind != ((IEdmType)subtype).TypeKind)
		{
			return false;
		}
		if (!((IEdmType)(object)baseType).IsODataEntityTypeKind() && !((IEdmType)(object)baseType).IsODataComplexTypeKind())
		{
			return false;
		}
		for (IEdmStructuredType val = subtype; val != null; val = val.BaseType)
		{
			if (EdmElementComparer.IsEquivalentTo((IEdmType)(object)val, (IEdmType)(object)baseType))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsSpatialType(this IEdmPrimitiveType primitiveType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		EdmPrimitiveTypeKind primitiveKind = primitiveType.PrimitiveKind;
		switch ((int)primitiveKind)
		{
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
			return true;
		default:
			return false;
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Need to keep code together.")]
	internal static bool IsAssignableFrom(this IEdmPrimitiveType baseType, IEdmPrimitiveType subtype)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected I4, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I4
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Invalid comparison between Unknown and I4
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Invalid comparison between Unknown and I4
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Invalid comparison between Unknown and I4
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Invalid comparison between Unknown and I4
		if (EdmElementComparer.IsEquivalentTo((IEdmType)(object)baseType, (IEdmType)(object)subtype))
		{
			return true;
		}
		if (!baseType.IsSpatialType() || !subtype.IsSpatialType())
		{
			return false;
		}
		EdmPrimitiveTypeKind primitiveKind = baseType.PrimitiveKind;
		EdmPrimitiveTypeKind primitiveKind2 = subtype.PrimitiveKind;
		EdmPrimitiveTypeKind val = primitiveKind;
		switch (val - 16)
		{
		case 0:
			if ((int)primitiveKind2 != 16 && (int)primitiveKind2 != 20 && (int)primitiveKind2 != 18 && (int)primitiveKind2 != 22 && (int)primitiveKind2 != 23 && (int)primitiveKind2 != 21 && (int)primitiveKind2 != 17)
			{
				return (int)primitiveKind2 == 19;
			}
			return true;
		case 1:
			return (int)primitiveKind2 == 17;
		case 2:
			return (int)primitiveKind2 == 18;
		case 3:
			return (int)primitiveKind2 == 19;
		case 4:
			if ((int)primitiveKind2 != 20 && (int)primitiveKind2 != 22 && (int)primitiveKind2 != 23)
			{
				return (int)primitiveKind2 == 21;
			}
			return true;
		case 5:
			return (int)primitiveKind2 == 21;
		case 6:
			return (int)primitiveKind2 == 22;
		case 7:
			return (int)primitiveKind2 == 23;
		case 8:
			if ((int)primitiveKind2 != 24 && (int)primitiveKind2 != 28 && (int)primitiveKind2 != 26 && (int)primitiveKind2 != 30 && (int)primitiveKind2 != 31 && (int)primitiveKind2 != 29 && (int)primitiveKind2 != 25)
			{
				return (int)primitiveKind2 == 27;
			}
			return true;
		case 9:
			return (int)primitiveKind2 == 25;
		case 10:
			return (int)primitiveKind2 == 26;
		case 11:
			return (int)primitiveKind2 == 27;
		case 12:
			if ((int)primitiveKind2 != 28 && (int)primitiveKind2 != 30 && (int)primitiveKind2 != 31)
			{
				return (int)primitiveKind2 == 29;
			}
			return true;
		case 13:
			return (int)primitiveKind2 == 29;
		case 14:
			return (int)primitiveKind2 == 30;
		case 15:
			return (int)primitiveKind2 == 31;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_IsAssignableFrom_Primitive));
		}
	}

	internal static Type GetPrimitiveClrType(IEdmPrimitiveTypeReference primitiveTypeReference)
	{
		return GetPrimitiveClrType(ExtensionMethods.PrimitiveDefinition(primitiveTypeReference), ((IEdmTypeReference)primitiveTypeReference).IsNullable);
	}

	internal static IEdmTypeReference ToTypeReference(this IEdmType type)
	{
		return type.ToTypeReference(nullable: false);
	}

	internal static bool IsOpenType(this IEdmType type)
	{
		IEdmStructuredType val = (IEdmStructuredType)(object)((type is IEdmStructuredType) ? type : null);
		if (val != null)
		{
			return val.IsOpen;
		}
		IEdmCollectionType val2 = (IEdmCollectionType)(object)((type is IEdmCollectionType) ? type : null);
		if (val2 == null)
		{
			return false;
		}
		return val2.ElementType.Definition.IsOpenType();
	}

	internal static bool IsStream(this IEdmType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		IEdmPrimitiveType val = (IEdmPrimitiveType)(object)((type is IEdmPrimitiveType) ? type : null);
		if (val == null)
		{
			return false;
		}
		return (int)val.PrimitiveKind == 14;
	}

	internal static string FullName(this IEdmEntityContainerElement containerElement)
	{
		return ((IEdmNamedElement)containerElement.Container).Name + "." + ((IEdmNamedElement)containerElement).Name;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502", Justification = "cyclomatic complexity")]
	internal static IEdmPrimitiveTypeReference GetPrimitiveTypeReference(Type clrType)
	{
		if (PrimitiveTypeReferenceMap.TryGetValue(clrType, out var value))
		{
			return value;
		}
		IEdmPrimitiveType val = null;
		if (PlatformHelper.IsAssignableFrom(typeof(GeographyPoint), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)17);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeographyLineString), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)18);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeographyPolygon), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)19);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeographyMultiPoint), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)23);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeographyMultiLineString), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)22);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeographyMultiPolygon), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)21);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeographyCollection), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)20);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(Geography), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)16);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryPoint), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)25);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryLineString), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)26);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryPolygon), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)27);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryMultiPoint), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)31);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryMultiLineString), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)30);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryMultiPolygon), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)29);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(GeometryCollection), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)28);
		}
		else if (PlatformHelper.IsAssignableFrom(typeof(Geometry), clrType))
		{
			val = EdmCoreModel.Instance.GetPrimitiveType((EdmPrimitiveTypeKind)24);
		}
		if (val == null)
		{
			return null;
		}
		return (IEdmPrimitiveTypeReference)(object)ToTypeReference(val, nullable: true);
	}

	internal static IEdmTypeReference ToTypeReference(this IEdmType type, bool nullable)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		if (type == null)
		{
			return null;
		}
		EdmTypeKind typeKind = type.TypeKind;
		return (IEdmTypeReference)((int)typeKind switch
		{
			1 => ToTypeReference((IEdmPrimitiveType)type, nullable), 
			6 => (object)new EdmEnumTypeReference((IEdmEnumType)type, nullable), 
			8 => (object)new EdmUntypedTypeReference((IEdmUntypedType)type), 
			3 => (object)new EdmComplexTypeReference((IEdmComplexType)type, nullable), 
			2 => (object)new EdmEntityTypeReference((IEdmEntityType)type, nullable), 
			4 => (object)new EdmCollectionTypeReference((IEdmCollectionType)type), 
			5 => (object)new EdmEntityReferenceTypeReference((IEdmEntityReferenceType)type, nullable), 
			7 => (object)new EdmTypeDefinitionReference((IEdmTypeDefinition)type, nullable), 
			_ => throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_ToTypeReference)), 
		});
	}

	internal static string GetCollectionTypeName(string itemTypeName)
	{
		return string.Format(CultureInfo.InvariantCulture, "Collection({0})", new object[1] { itemTypeName });
	}

	internal static IEnumerable<IEdmOperationImport> ResolveOperationImports(this IEdmEntityContainer container, string operationImportName)
	{
		return container.ResolveOperationImports(operationImportName, allowParameterTypeNames: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "allowParameterTypeNames", Justification = "Used in the ODL version of the method.")]
	internal static IEnumerable<IEdmOperationImport> ResolveOperationImports(this IEdmEntityContainer container, string operationImportName, bool allowParameterTypeNames)
	{
		if (string.IsNullOrEmpty(operationImportName))
		{
			return Enumerable.Empty<IEdmOperationImport>();
		}
		int num = operationImportName.IndexOf('(');
		string text = operationImportName;
		if (num > 0)
		{
			if (!allowParameterTypeNames)
			{
				return Enumerable.Empty<IEdmOperationImport>();
			}
			text = operationImportName.Substring(0, num);
		}
		string text2 = null;
		string text3 = text;
		int num2 = text.LastIndexOf('.');
		if (num2 > -1)
		{
			text3 = text.Substring(num2, text.Length - num2).TrimStart('.');
			text2 = text.Substring(0, num2);
		}
		if (text2 != null && !((IEdmNamedElement)container).Name.Equals(text2) && !ExtensionMethods.FullName((IEdmSchemaElement)(object)container).Equals(text2))
		{
			return Enumerable.Empty<IEdmOperationImport>();
		}
		IEnumerable<IEdmOperationImport> enumerable = container.FindOperationImports(text3);
		if (num > 0)
		{
			return enumerable.FilterByOperationParameterTypes(text, operationImportName);
		}
		return enumerable;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Not too complex for what this method does.")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Class coupling is with all the primitive Clr types only.")]
	internal static Type GetPrimitiveClrType(IEdmPrimitiveType primitiveType, bool isNullable)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected I4, but got Unknown
		EdmPrimitiveTypeKind primitiveKind = primitiveType.PrimitiveKind;
		switch (primitiveKind - 1)
		{
		case 0:
			return typeof(byte[]);
		case 1:
			if (!isNullable)
			{
				return typeof(bool);
			}
			return typeof(bool?);
		case 2:
			if (!isNullable)
			{
				return typeof(byte);
			}
			return typeof(byte?);
		case 31:
			if (!isNullable)
			{
				return typeof(Date);
			}
			return typeof(Date?);
		case 3:
			if (!isNullable)
			{
				return typeof(DateTimeOffset);
			}
			return typeof(DateTimeOffset?);
		case 4:
			if (!isNullable)
			{
				return typeof(decimal);
			}
			return typeof(decimal?);
		case 5:
			if (!isNullable)
			{
				return typeof(double);
			}
			return typeof(double?);
		case 15:
			return typeof(Geography);
		case 19:
			return typeof(GeographyCollection);
		case 17:
			return typeof(GeographyLineString);
		case 21:
			return typeof(GeographyMultiLineString);
		case 22:
			return typeof(GeographyMultiPoint);
		case 20:
			return typeof(GeographyMultiPolygon);
		case 16:
			return typeof(GeographyPoint);
		case 18:
			return typeof(GeographyPolygon);
		case 23:
			return typeof(Geometry);
		case 27:
			return typeof(GeometryCollection);
		case 25:
			return typeof(GeometryLineString);
		case 29:
			return typeof(GeometryMultiLineString);
		case 30:
			return typeof(GeometryMultiPoint);
		case 28:
			return typeof(GeometryMultiPolygon);
		case 24:
			return typeof(GeometryPoint);
		case 26:
			return typeof(GeometryPolygon);
		case 6:
			if (!isNullable)
			{
				return typeof(Guid);
			}
			return typeof(Guid?);
		case 7:
			if (!isNullable)
			{
				return typeof(short);
			}
			return typeof(short?);
		case 8:
			if (!isNullable)
			{
				return typeof(int);
			}
			return typeof(int?);
		case 9:
			if (!isNullable)
			{
				return typeof(long);
			}
			return typeof(long?);
		case 10:
			if (!isNullable)
			{
				return typeof(sbyte);
			}
			return typeof(sbyte?);
		case 11:
			if (!isNullable)
			{
				return typeof(float);
			}
			return typeof(float?);
		case 13:
			return typeof(Stream);
		case 12:
			return typeof(string);
		case 14:
			if (!isNullable)
			{
				return typeof(TimeSpan);
			}
			return typeof(TimeSpan?);
		case 32:
			if (!isNullable)
			{
				return typeof(TimeOfDay);
			}
			return typeof(TimeOfDay?);
		default:
			return null;
		}
	}

	private static IEnumerable<IEdmOperation> ValidateOperationGroupReturnsOnlyOnKind(IEnumerable<IEdmOperation> operations, string operationNameWithoutParameterTypes)
	{
		EdmSchemaElementKind? operationKind = null;
		foreach (IEdmOperation operation in operations)
		{
			if (!operationKind.HasValue)
			{
				operationKind = ((IEdmSchemaElement)operation).SchemaElementKind;
			}
			else if ((EdmSchemaElementKind?)((IEdmSchemaElement)operation).SchemaElementKind != operationKind)
			{
				throw new ODataException(Strings.EdmLibraryExtensions_OperationGroupReturningActionsAndFunctionsModelInvalid(operationNameWithoutParameterTypes));
			}
			yield return operation;
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "This method is used for matching the name of the operation to something written by the server. So using the name is safe without resolving the type from the client.")]
	private static string ParameterTypesToString(this IEdmOperation operation)
	{
		return '(' + string.Join(",", operation.Parameters.Select((IEdmOperationParameter p) => ExtensionMethods.FullName(p.Type)).ToArray()) + ')';
	}

	private static string NonBindingParameterNamesToString(this IEdmOperation operation)
	{
		IEnumerable<IEdmOperationParameter> source = (operation.IsBound ? operation.Parameters.Skip(1) : operation.Parameters);
		return '(' + string.Join(",", source.Select((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name).ToArray()) + ')';
	}

	private static string GetCollectionItemTypeName(string typeName, bool isNested)
	{
		int length = "Collection".Length;
		if (typeName != null && typeName.StartsWith("Collection(", StringComparison.Ordinal) && typeName[typeName.Length - 1] == ')' && typeName.Length != length + 2)
		{
			if (isNested)
			{
				throw new ODataException(Strings.ValidationUtils_NestedCollectionsAreNotSupported);
			}
			string text = typeName.Substring(length + 1, typeName.Length - (length + 2));
			GetCollectionItemTypeName(text, isNested: true);
			return text;
		}
		return null;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "This method is used for matching the name of the operation import to something written by the server. So using the name is safe without resolving the type from the client.")]
	private static string ParameterTypesToString(this IEdmOperationImport operationImport)
	{
		return '(' + string.Join(",", operationImport.Operation.Parameters.Select((IEdmOperationParameter p) => ExtensionMethods.FullName(p.Type)).ToArray()) + ')';
	}

	private static IEnumerable<IEdmOperationImport> FilterByOperationParameterTypes(this IEnumerable<IEdmOperationImport> operationImports, string operationNameWithoutParameterTypes, string originalFullOperationImportName)
	{
		foreach (IEdmOperationImport operationImport in operationImports)
		{
			if (operationNameWithoutParameterTypes.IndexOf(".", StringComparison.Ordinal) > -1)
			{
				if (operationImport.FullNameWithParameters().Equals(originalFullOperationImportName, StringComparison.Ordinal) || (((IEdmNamedElement)((IEdmEntityContainerElement)operationImport).Container).Name + "." + operationImport.NameWithParameters()).Equals(originalFullOperationImportName, StringComparison.Ordinal))
				{
					yield return operationImport;
				}
			}
			else if (operationImport.NameWithParameters().Equals(originalFullOperationImportName, StringComparison.Ordinal))
			{
				yield return operationImport;
			}
		}
	}

	private static int InheritanceLevelFromSpecifiedInheritedType(this IEdmStructuredType structuredType, IEdmStructuredType rootType)
	{
		IEdmStructuredType val = structuredType;
		int num = 0;
		while (EdmTypeSemantics.InheritsFrom(val, rootType))
		{
			val = val.BaseType;
			num++;
		}
		return num;
	}

	private static EdmPrimitiveTypeReference ToTypeReference(IEdmPrimitiveType primitiveType, bool nullable)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		EdmPrimitiveTypeKind primitiveKind = primitiveType.PrimitiveKind;
		EdmPrimitiveTypeKind val = primitiveKind;
		switch (val - 1)
		{
		case 1:
		case 2:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 13:
		case 31:
			return new EdmPrimitiveTypeReference(primitiveType, nullable);
		case 0:
			return (EdmPrimitiveTypeReference)new EdmBinaryTypeReference(primitiveType, nullable);
		case 12:
			return (EdmPrimitiveTypeReference)new EdmStringTypeReference(primitiveType, nullable);
		case 4:
			return (EdmPrimitiveTypeReference)new EdmDecimalTypeReference(primitiveType, nullable);
		case 3:
		case 14:
		case 32:
			return (EdmPrimitiveTypeReference)new EdmTemporalTypeReference(primitiveType, nullable);
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
			return (EdmPrimitiveTypeReference)new EdmSpatialTypeReference(primitiveType, nullable);
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_PrimitiveTypeReference));
		}
	}
}
