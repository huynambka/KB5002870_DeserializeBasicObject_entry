using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class NodeFactory
{
	internal static RangeVariable CreateImplicitRangeVariable(ODataPath path)
	{
		ExceptionUtils.CheckArgumentNotNull(path, "path");
		IEdmTypeReference val = path.EdmType();
		if (val == null)
		{
			return null;
		}
		if (EdmTypeSemantics.IsCollection(val))
		{
			val = ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(val));
		}
		if (EdmTypeSemantics.IsStructured(val))
		{
			IEdmStructuredTypeReference structuredType = EdmTypeSemantics.AsStructured(val);
			return new ResourceRangeVariable("$it", structuredType, path.NavigationSource());
		}
		return new NonResourceRangeVariable("$it", val, null);
	}

	internal static RangeVariable CreateImplicitRangeVariable(IEdmTypeReference elementType, IEdmNavigationSource navigationSource)
	{
		if (EdmTypeSemantics.IsStructured(elementType))
		{
			return new ResourceRangeVariable("$it", (IEdmStructuredTypeReference)(object)((elementType is IEdmStructuredTypeReference) ? elementType : null), navigationSource);
		}
		return new NonResourceRangeVariable("$it", elementType, null);
	}

	internal static SingleValueNode CreateRangeVariableReferenceNode(RangeVariable rangeVariable)
	{
		if (rangeVariable.Kind == 1)
		{
			return new NonResourceRangeVariableReferenceNode(rangeVariable.Name, (NonResourceRangeVariable)rangeVariable);
		}
		ResourceRangeVariable resourceRangeVariable = (ResourceRangeVariable)rangeVariable;
		return new ResourceRangeVariableReferenceNode(resourceRangeVariable.Name, resourceRangeVariable);
	}

	internal static RangeVariable CreateParameterNode(string parameter, CollectionNode nodeToIterateOver)
	{
		IEdmTypeReference itemType = nodeToIterateOver.ItemType;
		if (itemType != null && EdmTypeSemantics.IsStructured(itemType))
		{
			CollectionResourceNode collectionResourceNode = nodeToIterateOver as CollectionResourceNode;
			return new ResourceRangeVariable(parameter, (IEdmStructuredTypeReference)(object)((itemType is IEdmStructuredTypeReference) ? itemType : null), collectionResourceNode);
		}
		return new NonResourceRangeVariable(parameter, itemType, null);
	}

	internal static LambdaNode CreateLambdaNode(BindingState state, CollectionNode parent, SingleValueNode lambdaExpression, RangeVariable newRangeVariable, QueryTokenKind queryTokenKind)
	{
		if (queryTokenKind == QueryTokenKind.Any)
		{
			AnyNode anyNode = new AnyNode(new Collection<RangeVariable>(state.RangeVariables.ToList()), newRangeVariable);
			anyNode.Body = lambdaExpression;
			anyNode.Source = parent;
			return anyNode;
		}
		AllNode allNode = new AllNode(new Collection<RangeVariable>(state.RangeVariables.ToList()), newRangeVariable);
		allNode.Body = lambdaExpression;
		allNode.Source = parent;
		return allNode;
	}
}
