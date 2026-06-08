using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class InnerPathTokenBinder : BinderBase
{
	internal InnerPathTokenBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
		: base(bindMethod, state)
	{
	}

	internal static SingleResourceNode EnsureParentIsResourceForNavProp(SingleValueNode parent)
	{
		ExceptionUtils.CheckArgumentNotNull(parent, "parent");
		if (!(parent is SingleResourceNode result))
		{
			throw new ODataException(Strings.MetadataBinder_NavigationPropertyNotFollowingSingleEntityType);
		}
		return result;
	}

	internal static IEdmProperty BindProperty(IEdmTypeReference parentReference, string propertyName, ODataUriResolver resolver)
	{
		ExceptionUtils.CheckArgumentNotNull(resolver, "resolver");
		IEdmStructuredTypeReference val = parentReference?.AsStructuredOrNull();
		if (val != null)
		{
			return resolver.ResolveProperty(ExtensionMethods.StructuredDefinition(val), propertyName);
		}
		return null;
	}

	internal static QueryNode GetNavigationNode(IEdmNavigationProperty property, SingleResourceNode parent, IEnumerable<NamedValue> namedValues, BindingState state, KeyBinder keyBinder, out IEdmNavigationSource navigationSource)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(property, "property");
		ExceptionUtils.CheckArgumentNotNull(parent, "parent");
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		ExceptionUtils.CheckArgumentNotNull(keyBinder, "keyBinder");
		if ((int)ExtensionMethods.TargetMultiplicity(property) == 3)
		{
			CollectionNavigationNode collectionNavigationNode = new CollectionNavigationNode(parent, property, state.ParsedSegments);
			navigationSource = collectionNavigationNode.NavigationSource;
			if (namedValues != null)
			{
				return keyBinder.BindKeyValues(collectionNavigationNode, namedValues, state.Model);
			}
			return collectionNavigationNode;
		}
		SingleNavigationNode singleNavigationNode = new SingleNavigationNode(parent, property, state.ParsedSegments);
		navigationSource = singleNavigationNode.NavigationSource;
		return singleNavigationNode;
	}

	internal QueryNode BindInnerPathSegment(InnerPathToken segmentToken)
	{
		FunctionCallBinder functionCallBinder = new FunctionCallBinder(bindMethod, state);
		QueryNode queryNode = DetermineParentNode(segmentToken, state);
		if (!(queryNode is SingleValueNode singleValueNode))
		{
			if (functionCallBinder.TryBindInnerPathAsFunctionCall(segmentToken, queryNode, out var boundFunction))
			{
				return boundFunction;
			}
			throw new ODataException(Strings.MetadataBinder_PropertyAccessSourceNotSingleValue(segmentToken.Identifier));
		}
		IEdmProperty val = BindProperty(singleValueNode.TypeReference, segmentToken.Identifier, base.Resolver);
		if (val == null)
		{
			if (functionCallBinder.TryBindInnerPathAsFunctionCall(segmentToken, queryNode, out var boundFunction2))
			{
				return boundFunction2;
			}
			if (singleValueNode.TypeReference != null && !singleValueNode.TypeReference.Definition.IsOpenType())
			{
				throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(ExtensionMethods.FullName(queryNode.GetEdmTypeReference()), segmentToken.Identifier));
			}
			return new SingleValueOpenPropertyAccessNode(singleValueNode, segmentToken.Identifier);
		}
		IEdmStructuralProperty property = (IEdmStructuralProperty)(object)((val is IEdmStructuralProperty) ? val : null);
		if (EdmTypeSemantics.IsComplex(val.Type))
		{
			state.ParsedSegments.Add(new PropertySegment(property));
			return new SingleComplexNode(singleValueNode as SingleResourceNode, val);
		}
		if (val.Type.IsNonEntityCollectionType())
		{
			if (val.Type.IsStructuredCollectionType())
			{
				state.ParsedSegments.Add(new PropertySegment(property));
				return new CollectionComplexNode(singleValueNode as SingleResourceNode, val);
			}
			return new CollectionPropertyAccessNode(singleValueNode, val);
		}
		IEdmNavigationProperty val2 = (IEdmNavigationProperty)(object)((val is IEdmNavigationProperty) ? val : null);
		if (val2 == null)
		{
			throw new ODataException(Strings.MetadataBinder_IllegalSegmentType(((IEdmNamedElement)val).Name));
		}
		SingleResourceNode parent = EnsureParentIsResourceForNavProp(singleValueNode);
		IEdmNavigationSource navigationSource;
		QueryNode navigationNode = GetNavigationNode(val2, parent, segmentToken.NamedValues, state, new KeyBinder(bindMethod), out navigationSource);
		state.ParsedSegments.Add(new NavigationPropertySegment(val2, navigationSource));
		return navigationNode;
	}

	private QueryNode DetermineParentNode(InnerPathToken segmentToken, BindingState state)
	{
		ExceptionUtils.CheckArgumentNotNull(segmentToken, "segmentToken");
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		if (segmentToken.NextToken != null)
		{
			return bindMethod(segmentToken.NextToken);
		}
		RangeVariable implicitRangeVariable = state.ImplicitRangeVariable;
		return NodeFactory.CreateRangeVariableReferenceNode(implicitRangeVariable);
	}
}
