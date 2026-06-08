using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class FilterBinder
{
	private readonly MetadataBinder.QueryTokenVisitor bindMethod;

	private readonly BindingState state;

	internal FilterBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
	{
		this.bindMethod = bindMethod;
		this.state = state;
	}

	internal FilterClause BindFilter(QueryToken filter)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull(filter, "filter");
		QueryNode queryNode = bindMethod(filter);
		if (!(queryNode is SingleValueNode singleValueNode) || (singleValueNode.TypeReference != null && !singleValueNode.TypeReference.IsODataPrimitiveTypeKind()))
		{
			throw new ODataException(Strings.MetadataBinder_FilterExpressionNotSingleValue);
		}
		IEdmTypeReference typeReference = singleValueNode.TypeReference;
		if (typeReference != null)
		{
			IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
			if (val == null || (int)ExtensionMethods.PrimitiveKind(val) != 2)
			{
				throw new ODataException(Strings.MetadataBinder_FilterExpressionNotSingleValue);
			}
		}
		return new FilterClause(singleValueNode, state.ImplicitRangeVariable);
	}
}
