using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class SelectPathSegmentTokenBinder
{
	public static ODataPathSegment ConvertNonTypeTokenToSegment(PathSegmentToken tokenIn, IEdmModel model, IEdmStructuredType edmType, ODataUriResolver resolver)
	{
		ExceptionUtils.CheckArgumentNotNull(resolver, "resolver");
		if (TryBindAsDeclaredProperty(tokenIn, edmType, resolver, out var segment))
		{
			return segment;
		}
		if (tokenIn.IsNamespaceOrContainerQualified())
		{
			if (TryBindAsOperation(tokenIn, model, edmType, out segment))
			{
				return segment;
			}
			if (!edmType.IsOpen)
			{
				return null;
			}
		}
		if (edmType.IsOpen)
		{
			return new DynamicPathSegment(tokenIn.Identifier);
		}
		throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(ExtensionMethods.FullTypeName((IEdmType)(object)edmType), tokenIn.Identifier));
	}

	public static bool TryBindAsWildcard(PathSegmentToken tokenIn, IEdmModel model, out SelectItem item)
	{
		bool flag = tokenIn.IsNamespaceOrContainerQualified();
		bool flag2 = tokenIn.Identifier.EndsWith("*", StringComparison.Ordinal);
		if (flag && flag2)
		{
			string namespaceName = tokenIn.Identifier.Substring(0, tokenIn.Identifier.Length - 2);
			if (model.DeclaredNamespaces.Any((string declaredNamespace) => declaredNamespace.Equals(namespaceName, StringComparison.Ordinal)))
			{
				item = new NamespaceQualifiedWildcardSelectItem(namespaceName);
				return true;
			}
		}
		if (tokenIn.Identifier == "*")
		{
			item = new WildcardSelectItem();
			return true;
		}
		item = null;
		return false;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "ExceptionUtils.IsCatchableExceptionType is being used correctly")]
	internal static bool TryBindAsOperation(PathSegmentToken pathToken, IEdmModel model, IEdmStructuredType entityType, out ODataPathSegment segment)
	{
		List<IEdmOperation> operations = new List<IEdmOperation>();
		try
		{
			int num = pathToken.Identifier.IndexOf("*", StringComparison.Ordinal);
			if (num > -1)
			{
				string namespaceName = pathToken.Identifier.Substring(0, num - 1);
				operations = (from o in ExtensionMethods.FindBoundOperations(model, (IEdmType)(object)entityType)
					where ((IEdmSchemaElement)o).Namespace == namespaceName
					select o).ToList();
			}
			else
			{
				NonSystemToken nonSystemToken = pathToken as NonSystemToken;
				IList<string> list = new List<string>();
				if (nonSystemToken != null && nonSystemToken.NamedValues != null)
				{
					list = nonSystemToken.NamedValues.Select((NamedValue s) => s.Name).ToList();
				}
				operations = ((list.Count <= 0) ? ExtensionMethods.FilterByName(ExtensionMethods.FindBoundOperations(model, (IEdmType)(object)entityType), true, pathToken.Identifier).ToList() : ExtensionMethods.FilterByName(ExtensionMethods.FindBoundOperations(model, (IEdmType)(object)entityType), true, pathToken.Identifier).FilterOperationsByParameterNames(list, caseInsensitive: false).ToList());
			}
		}
		catch (Exception e)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(e))
			{
				throw;
			}
		}
		operations = operations.EnsureOperationsBoundWithBindingParameter().ToList();
		if (operations.Count > 1)
		{
			operations = operations.FilterBoundOperationsWithSameTypeHierarchyToTypeClosestToBindingType((IEdmType)(object)entityType).ToList();
		}
		if (operations.Count <= 0)
		{
			segment = null;
			return false;
		}
		segment = new OperationSegment((IEnumerable<IEdmOperation>)operations, (IEdmEntitySetBase)null);
		return true;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	private static bool TryBindAsDeclaredProperty(PathSegmentToken tokenIn, IEdmStructuredType edmType, ODataUriResolver resolver, out ODataPathSegment segment)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		IEdmProperty val = resolver.ResolveProperty(edmType, tokenIn.Identifier);
		if (val == null)
		{
			segment = null;
			return false;
		}
		if ((int)val.PropertyKind == 1)
		{
			segment = new PropertySegment((IEdmStructuralProperty)val);
			return true;
		}
		if ((int)val.PropertyKind == 2)
		{
			segment = new NavigationPropertySegment((IEdmNavigationProperty)val, null);
			return true;
		}
		throw new ODataException(Strings.SelectExpandBinder_UnknownPropertyType(((IEdmNamedElement)val).Name));
	}
}
