using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;
using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData;

internal sealed class ODataContextUrlInfo
{
	internal ODataDeltaKind DeltaKind { get; private set; }

	internal bool IsUnknownEntitySet { get; private set; }

	internal bool HasNavigationSourceInfo { get; private set; }

	internal string NavigationPath { get; private set; }

	internal string NavigationSource { get; private set; }

	internal string ResourcePath { get; private set; }

	internal bool? IsUndeclared { get; private set; }

	internal string QueryClause { get; private set; }

	internal string TypeName { get; private set; }

	internal string TypeCast { get; private set; }

	internal bool IncludeFragmentItemSelector { get; private set; }

	private ODataContextUrlInfo()
	{
		DeltaKind = ODataDeltaKind.None;
	}

	internal static ODataContextUrlInfo Create(ODataValue value, ODataUri odataUri = null, IEdmModel model = null)
	{
		ODataContextUrlInfo oDataContextUrlInfo = new ODataContextUrlInfo();
		oDataContextUrlInfo.TypeName = GetTypeNameForValue(value, model);
		oDataContextUrlInfo.ResourcePath = ComputeResourcePath(odataUri);
		oDataContextUrlInfo.QueryClause = ComputeQueryClause(odataUri);
		oDataContextUrlInfo.IsUndeclared = ComputeIfIsUndeclared(odataUri);
		return oDataContextUrlInfo;
	}

	internal static ODataContextUrlInfo Create(ODataCollectionStartSerializationInfo info, IEdmTypeReference itemTypeReference)
	{
		string typeName = null;
		if (info != null)
		{
			typeName = info.CollectionTypeName;
		}
		else if (itemTypeReference != null)
		{
			typeName = EdmLibraryExtensions.GetCollectionTypeName(ExtensionMethods.FullName(itemTypeReference));
		}
		ODataContextUrlInfo oDataContextUrlInfo = new ODataContextUrlInfo();
		oDataContextUrlInfo.TypeName = typeName;
		return oDataContextUrlInfo;
	}

	internal static ODataContextUrlInfo Create(IEdmNavigationSource navigationSource, string expectedEntityTypeName, bool isSingle, ODataUri odataUri)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		EdmNavigationSourceKind val = ExtensionMethods.NavigationSourceKind(navigationSource);
		string text = ExtensionMethods.FullName((IEdmSchemaElement)(object)ExtensionMethods.EntityType(navigationSource));
		ODataContextUrlInfo oDataContextUrlInfo = new ODataContextUrlInfo();
		oDataContextUrlInfo.IsUnknownEntitySet = (int)val == 4;
		oDataContextUrlInfo.NavigationSource = ((IEdmNamedElement)navigationSource).Name;
		oDataContextUrlInfo.TypeCast = ((text == expectedEntityTypeName) ? null : expectedEntityTypeName);
		oDataContextUrlInfo.TypeName = text;
		oDataContextUrlInfo.IncludeFragmentItemSelector = isSingle && (int)val != 2;
		oDataContextUrlInfo.NavigationPath = ComputeNavigationPath(val, odataUri, ((IEdmNamedElement)navigationSource).Name);
		oDataContextUrlInfo.ResourcePath = ComputeResourcePath(odataUri);
		oDataContextUrlInfo.QueryClause = ComputeQueryClause(odataUri);
		oDataContextUrlInfo.IsUndeclared = ComputeIfIsUndeclared(odataUri);
		return oDataContextUrlInfo;
	}

	internal static ODataContextUrlInfo Create(ODataResourceTypeContext typeContext, bool isSingle, ODataUri odataUri = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)typeContext.NavigationSourceKind != 0 || !string.IsNullOrEmpty(typeContext.NavigationSourceName);
		string typeName = (flag ? typeContext.NavigationSourceFullTypeName : ((typeContext.ExpectedResourceTypeName == null) ? null : (isSingle ? typeContext.ExpectedResourceTypeName : EdmLibraryExtensions.GetCollectionTypeName(typeContext.ExpectedResourceTypeName))));
		ODataContextUrlInfo oDataContextUrlInfo = new ODataContextUrlInfo();
		oDataContextUrlInfo.HasNavigationSourceInfo = flag;
		oDataContextUrlInfo.IsUnknownEntitySet = (int)typeContext.NavigationSourceKind == 4;
		oDataContextUrlInfo.NavigationSource = typeContext.NavigationSourceName;
		oDataContextUrlInfo.TypeCast = ((typeContext.NavigationSourceEntityTypeName == null || typeContext.ExpectedResourceTypeName == null || typeContext.ExpectedResourceType is IEdmComplexType || typeContext.NavigationSourceEntityTypeName == typeContext.ExpectedResourceTypeName) ? null : typeContext.ExpectedResourceTypeName);
		oDataContextUrlInfo.TypeName = typeName;
		oDataContextUrlInfo.IncludeFragmentItemSelector = isSingle && (int)typeContext.NavigationSourceKind != 2;
		oDataContextUrlInfo.NavigationPath = ComputeNavigationPath(typeContext.NavigationSourceKind, odataUri, typeContext.NavigationSourceName);
		oDataContextUrlInfo.ResourcePath = ComputeResourcePath(odataUri);
		oDataContextUrlInfo.QueryClause = ComputeQueryClause(odataUri);
		oDataContextUrlInfo.IsUndeclared = ComputeIfIsUndeclared(odataUri);
		return oDataContextUrlInfo;
	}

	internal static ODataContextUrlInfo Create(ODataResourceTypeContext typeContext, ODataDeltaKind kind, ODataUri odataUri = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		ODataContextUrlInfo oDataContextUrlInfo = new ODataContextUrlInfo();
		oDataContextUrlInfo.IsUnknownEntitySet = (int)typeContext.NavigationSourceKind == 4;
		oDataContextUrlInfo.NavigationSource = typeContext.NavigationSourceName;
		oDataContextUrlInfo.TypeCast = ((typeContext.NavigationSourceEntityTypeName == typeContext.ExpectedResourceTypeName) ? null : typeContext.ExpectedResourceTypeName);
		oDataContextUrlInfo.TypeName = typeContext.NavigationSourceEntityTypeName;
		oDataContextUrlInfo.IncludeFragmentItemSelector = kind == ODataDeltaKind.Resource && (int)typeContext.NavigationSourceKind != 2;
		oDataContextUrlInfo.DeltaKind = kind;
		oDataContextUrlInfo.NavigationPath = ComputeNavigationPath(typeContext.NavigationSourceKind, null, typeContext.NavigationSourceName);
		ODataContextUrlInfo oDataContextUrlInfo2 = oDataContextUrlInfo;
		if (typeContext is ODataResourceTypeContext.ODataResourceTypeContextWithModel)
		{
			oDataContextUrlInfo2.NavigationPath = ComputeNavigationPath(typeContext.NavigationSourceKind, odataUri, typeContext.NavigationSourceName);
			oDataContextUrlInfo2.ResourcePath = ComputeResourcePath(odataUri);
			oDataContextUrlInfo2.QueryClause = ComputeQueryClause(odataUri);
			oDataContextUrlInfo2.IsUndeclared = ComputeIfIsUndeclared(odataUri);
		}
		return oDataContextUrlInfo2;
	}

	internal bool IsHiddenBy(ODataContextUrlInfo parentContextUrlInfo)
	{
		if (parentContextUrlInfo == null)
		{
			return false;
		}
		if (parentContextUrlInfo.NavigationPath == NavigationPath && parentContextUrlInfo.DeltaKind == ODataDeltaKind.ResourceSet && DeltaKind == ODataDeltaKind.Resource)
		{
			return true;
		}
		return false;
	}

	private static string ComputeNavigationPath(EdmNavigationSourceKind kind, ODataUri odataUri, string navigationSource)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		bool flag = (int)kind == 3;
		if ((int)kind == 4)
		{
			return null;
		}
		string text = null;
		if (flag && odataUri != null && odataUri.Path != null)
		{
			ODataPath oDataPath = odataUri.Path.TrimEndingTypeSegment().TrimEndingKeySegment();
			if (!(oDataPath.LastSegment is NavigationPropertySegment))
			{
				throw new ODataException(Strings.ODataContextUriBuilder_ODataPathInvalidForContainedElement(oDataPath.ToContextUrlPathString()));
			}
			text = oDataPath.ToContextUrlPathString();
		}
		return text ?? navigationSource;
	}

	private static string ComputeResourcePath(ODataUri odataUri)
	{
		if (odataUri != null && odataUri.Path != null && odataUri.Path.IsIndividualProperty())
		{
			return odataUri.Path.ToContextUrlPathString();
		}
		return string.Empty;
	}

	private static string ComputeQueryClause(ODataUri odataUri)
	{
		if (odataUri != null)
		{
			if (odataUri.Apply != null)
			{
				return CreateApplyUriSegment(odataUri.Apply);
			}
			return CreateSelectExpandContextUriSegment(odataUri.SelectAndExpand);
		}
		return null;
	}

	private static bool? ComputeIfIsUndeclared(ODataUri odataUri)
	{
		if (odataUri != null && odataUri.Path != null)
		{
			return odataUri.Path.IsUndeclared();
		}
		return null;
	}

	private static string GetTypeNameForValue(ODataValue value, IEdmModel model)
	{
		if (value == null)
		{
			return null;
		}
		if (value.TypeAnnotation != null && !string.IsNullOrEmpty(value.TypeAnnotation.TypeName))
		{
			return value.TypeAnnotation.TypeName;
		}
		if (value is ODataCollectionValue oDataCollectionValue)
		{
			return EdmLibraryExtensions.GetCollectionTypeFullName(oDataCollectionValue.TypeName);
		}
		if (value is ODataEnumValue oDataEnumValue)
		{
			return oDataEnumValue.TypeName;
		}
		if (value is ODataUntypedValue)
		{
			return "Edm.Untyped";
		}
		if (!(value is ODataPrimitiveValue oDataPrimitiveValue))
		{
			throw new ODataException(Strings.ODataContextUriBuilder_StreamValueMustBePropertiesOfODataResource);
		}
		IEdmTypeDefinitionReference val = model.ResolveUIntTypeDefinition(oDataPrimitiveValue.Value);
		if (val != null)
		{
			return ExtensionMethods.FullName((IEdmTypeReference)(object)val);
		}
		IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(oDataPrimitiveValue.Value.GetType());
		if (primitiveTypeReference != null)
		{
			return ExtensionMethods.FullName((IEdmTypeReference)(object)primitiveTypeReference);
		}
		return null;
	}

	private static string CreateApplyUriSegment(ApplyClause applyClause)
	{
		if (applyClause != null)
		{
			return applyClause.GetContextUri();
		}
		return string.Empty;
	}

	private static string CreateSelectExpandContextUriSegment(SelectExpandClause selectExpandClause)
	{
		if (selectExpandClause != null)
		{
			selectExpandClause.Traverse((Func<string, string, string>)ProcessSubExpand, (Func<IList<string>, IList<string>, string>)CombineSelectAndExpandResult, out string result);
			if (!string.IsNullOrEmpty(result))
			{
				return '(' + result + ')';
			}
		}
		return string.Empty;
	}

	private static string ProcessSubExpand(string expandNode, string subExpand)
	{
		if (!string.IsNullOrEmpty(subExpand))
		{
			return expandNode + '(' + subExpand + ')';
		}
		return null;
	}

	private static string CombineSelectAndExpandResult(IList<string> selectList, IList<string> expandList)
	{
		string text = string.Empty;
		if (selectList.Any())
		{
			foreach (string expand in expandList)
			{
				string item = expand.Substring(0, expand.IndexOf('('));
				selectList.Remove(item);
			}
			text += string.Join(",", selectList.ToArray());
		}
		if (expandList.Any())
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ",";
			}
			text += string.Join(",", expandList.ToArray());
		}
		return text;
	}
}
