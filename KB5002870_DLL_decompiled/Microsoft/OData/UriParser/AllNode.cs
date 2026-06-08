using System.Collections.ObjectModel;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class AllNode : LambdaNode
{
	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true);

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.All;

	public AllNode(Collection<RangeVariable> rangeVariables)
		: this(rangeVariables, null)
	{
	}

	public AllNode(Collection<RangeVariable> rangeVariables, RangeVariable currentRangeVariable)
		: base(rangeVariables, currentRangeVariable)
	{
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
