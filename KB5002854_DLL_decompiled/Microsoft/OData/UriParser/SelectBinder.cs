using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class SelectBinder
{
	private readonly SelectPropertyVisitor visitor;

	public SelectBinder(IEdmModel model, IEdmStructuredType edmType, int maxDepth, SelectExpandClause expandClauseToDecorate, ODataUriResolver resolver)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "tokenIn");
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredType>(edmType, "entityType");
		ExceptionUtils.CheckArgumentNotNull(resolver, "resolver");
		visitor = new SelectPropertyVisitor(model, edmType, maxDepth, expandClauseToDecorate, resolver);
	}

	public SelectExpandClause Bind(SelectToken tokenIn)
	{
		if (tokenIn == null || !tokenIn.Properties.Any())
		{
			visitor.DecoratedExpandClause.SetAllSelected(newValue: true);
		}
		else
		{
			visitor.DecoratedExpandClause.SetAllSelected(newValue: false);
			foreach (PathSegmentToken property in tokenIn.Properties)
			{
				property.Accept(visitor);
			}
		}
		return visitor.DecoratedExpandClause;
	}
}
