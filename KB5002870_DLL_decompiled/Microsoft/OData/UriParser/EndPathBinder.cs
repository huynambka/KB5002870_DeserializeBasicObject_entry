using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class EndPathBinder : BinderBase
{
	private readonly FunctionCallBinder functionCallBinder;

	internal EndPathBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
		: base(bindMethod, state)
	{
		functionCallBinder = new FunctionCallBinder(bindMethod, state);
	}

	internal static QueryNode GeneratePropertyAccessQueryNode(SingleResourceNode parentNode, IEdmProperty property, BindingState state)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull(parentNode, "parentNode");
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		if (property.Type.IsNonEntityCollectionType())
		{
			if (property.Type.IsStructuredCollectionType())
			{
				return new CollectionComplexNode(parentNode, property);
			}
			return new CollectionPropertyAccessNode(parentNode, property);
		}
		if ((int)property.PropertyKind == 2)
		{
			IEdmNavigationProperty val = (IEdmNavigationProperty)property;
			if ((int)ExtensionMethods.TargetMultiplicity(val) == 3)
			{
				return new CollectionNavigationNode(parentNode, val, state.ParsedSegments);
			}
			return new SingleNavigationNode(parentNode, val, state.ParsedSegments);
		}
		if (EdmTypeSemantics.IsComplex(property.Type))
		{
			return new SingleComplexNode(parentNode, property);
		}
		return new SingleValuePropertyAccessNode(parentNode, property);
	}

	internal static SingleValueNode CreateParentFromImplicitRangeVariable(BindingState state)
	{
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		if (state.ImplicitRangeVariable == null)
		{
			throw new ODataException(Strings.MetadataBinder_PropertyAccessWithoutParentParameter);
		}
		return NodeFactory.CreateRangeVariableReferenceNode(state.ImplicitRangeVariable);
	}

	internal SingleValueOpenPropertyAccessNode GeneratePropertyAccessQueryForOpenType(EndPathToken endPathToken, SingleValueNode parentNode)
	{
		if (parentNode.TypeReference == null || parentNode.TypeReference.Definition.IsOpenType() || IsAggregatedProperty(endPathToken.Identifier))
		{
			return new SingleValueOpenPropertyAccessNode(parentNode, endPathToken.Identifier);
		}
		throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(ExtensionMethods.FullName(parentNode.TypeReference), endPathToken.Identifier));
	}

	internal QueryNode BindEndPath(EndPathToken endPathToken)
	{
		ExceptionUtils.CheckArgumentNotNull(endPathToken, "EndPathToken");
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(endPathToken.Identifier, "EndPathToken.Identifier");
		QueryNode queryNode = DetermineParentNode(endPathToken);
		QueryNode boundFunction;
		if (!(queryNode is SingleValueNode singleValueNode))
		{
			if (functionCallBinder.TryBindEndPathAsFunctionCall(endPathToken, queryNode, state, out boundFunction))
			{
				return boundFunction;
			}
			if (queryNode is CollectionNode source && endPathToken.Identifier.Equals("$count"))
			{
				return new CountNode(source);
			}
			throw new ODataException(Strings.MetadataBinder_PropertyAccessSourceNotSingleValue(endPathToken.Identifier));
		}
		IEdmStructuredTypeReference val = ((singleValueNode.TypeReference == null) ? null : singleValueNode.TypeReference.AsStructuredOrNull());
		IEdmProperty val2 = ((val == null) ? null : base.Resolver.ResolveProperty(ExtensionMethods.StructuredDefinition(val), endPathToken.Identifier));
		if (val2 != null)
		{
			return GeneratePropertyAccessQueryNode(singleValueNode as SingleResourceNode, val2, state);
		}
		if (functionCallBinder.TryBindEndPathAsFunctionCall(endPathToken, singleValueNode, state, out boundFunction))
		{
			return boundFunction;
		}
		return GeneratePropertyAccessQueryForOpenType(endPathToken, singleValueNode);
	}

	private QueryNode DetermineParentNode(EndPathToken segmentToken)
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

	private bool IsAggregatedProperty(string identifier)
	{
		if (state.AggregatedPropertyNames != null)
		{
			return state.AggregatedPropertyNames.Contains(identifier);
		}
		return false;
	}
}
