using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class DottedIdentifierBinder : BinderBase
{
	internal DottedIdentifierBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
		: base(bindMethod, state)
	{
	}

	internal QueryNode BindDottedIdentifier(DottedIdentifierToken dottedIdentifierToken)
	{
		ExceptionUtils.CheckArgumentNotNull(dottedIdentifierToken, "castToken");
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		QueryNode queryNode = null;
		IEdmType val = null;
		if (state.ImplicitRangeVariable != null)
		{
			if (dottedIdentifierToken.NextToken == null)
			{
				queryNode = NodeFactory.CreateRangeVariableReferenceNode(state.ImplicitRangeVariable);
				val = state.ImplicitRangeVariable.TypeReference.Definition;
			}
			else
			{
				queryNode = bindMethod(dottedIdentifierToken.NextToken);
				val = queryNode.GetEdmType();
			}
		}
		SingleResourceNode singleResourceNode = queryNode as SingleResourceNode;
		IEdmSchemaType val2 = UriEdmHelpers.FindTypeFromModel(state.Model, dottedIdentifierToken.Identifier, base.Resolver);
		IEdmStructuredType val3 = (IEdmStructuredType)(object)((val2 is IEdmStructuredType) ? val2 : null);
		if (val3 == null)
		{
			FunctionCallBinder functionCallBinder = new FunctionCallBinder(bindMethod, state);
			if (functionCallBinder.TryBindDottedIdentifierAsFunctionCall(dottedIdentifierToken, queryNode as SingleValueNode, out var boundFunction))
			{
				return boundFunction;
			}
			if (!string.IsNullOrEmpty(dottedIdentifierToken.Identifier) && dottedIdentifierToken.Identifier[dottedIdentifierToken.Identifier.Length - 1] == '\'')
			{
				if (EnumBinder.TryBindDottedIdentifierAsEnum(dottedIdentifierToken, singleResourceNode, state, out var boundEnum))
				{
					return boundEnum;
				}
				throw new ODataException(Strings.Binder_IsNotValidEnumConstant(dottedIdentifierToken.Identifier));
			}
			IEdmTypeReference val4 = ((IEdmType)(object)UriEdmHelpers.FindTypeFromModel(state.Model, dottedIdentifierToken.Identifier, base.Resolver)).ToTypeReference();
			if (val4 is IEdmPrimitiveTypeReference || val4 is IEdmEnumTypeReference)
			{
				return new ConstantNode(dottedIdentifierToken.Identifier, dottedIdentifierToken.Identifier);
			}
			throw new ODataException(Strings.CastBinder_ChildTypeIsNotEntity(dottedIdentifierToken.Identifier));
		}
		UriEdmHelpers.CheckRelatedTo(val, (IEdmType)(object)val2);
		state.ParsedSegments.Add(new TypeSegment((IEdmType)(object)val2, val, null));
		if (queryNode is CollectionResourceNode source)
		{
			return new CollectionResourceCastNode(source, val3);
		}
		return new SingleResourceCastNode(singleResourceNode, val3);
	}
}
