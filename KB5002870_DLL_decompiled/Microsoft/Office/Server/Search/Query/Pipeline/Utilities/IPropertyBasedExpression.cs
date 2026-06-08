namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal interface IPropertyBasedExpression<TResultType> : IExpression<TResultType>
{
	TResultType Execute(IReadOnlyPropertyCollection data);
}
