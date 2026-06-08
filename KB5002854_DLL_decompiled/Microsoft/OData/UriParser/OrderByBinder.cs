using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class OrderByBinder
{
	private readonly MetadataBinder.QueryTokenVisitor bindMethod;

	internal OrderByBinder(MetadataBinder.QueryTokenVisitor bindMethod)
	{
		ExceptionUtils.CheckArgumentNotNull(bindMethod, "bindMethod");
		this.bindMethod = bindMethod;
	}

	internal OrderByClause BindOrderBy(BindingState state, IEnumerable<OrderByToken> orderByTokens)
	{
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		ExceptionUtils.CheckArgumentNotNull(orderByTokens, "orderByTokens");
		OrderByClause orderByClause = null;
		foreach (OrderByToken item in orderByTokens.Reverse())
		{
			orderByClause = ProcessSingleOrderBy(state, orderByClause, item);
		}
		return orderByClause;
	}

	private OrderByClause ProcessSingleOrderBy(BindingState state, OrderByClause thenBy, OrderByToken orderByToken)
	{
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		ExceptionUtils.CheckArgumentNotNull(orderByToken, "orderByToken");
		QueryNode queryNode = bindMethod(orderByToken.Expression);
		if (!(queryNode is SingleValueNode singleValueNode) || (singleValueNode.TypeReference != null && !singleValueNode.TypeReference.IsODataPrimitiveTypeKind() && !singleValueNode.TypeReference.IsODataEnumTypeKind() && !singleValueNode.TypeReference.IsODataTypeDefinitionTypeKind()))
		{
			throw new ODataException(Strings.MetadataBinder_OrderByExpressionNotSingleValue);
		}
		return new OrderByClause(thenBy, singleValueNode, orderByToken.Direction, state.ImplicitRangeVariable);
	}
}
