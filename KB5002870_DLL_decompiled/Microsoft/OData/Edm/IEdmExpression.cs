namespace Microsoft.OData.Edm;

public interface IEdmExpression : IEdmElement
{
	EdmExpressionKind ExpressionKind { get; }
}
