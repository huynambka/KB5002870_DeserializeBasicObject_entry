using System.Collections.ObjectModel;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class AnyNode : LambdaNode
{
	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true);

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.Any;

	public AnyNode(Collection<RangeVariable> parameters)
		: this(parameters, null)
	{
	}

	public AnyNode(Collection<RangeVariable> parameters, RangeVariable currentRangeVariable)
		: base(parameters, currentRangeVariable)
	{
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
