namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public interface IAstNodeVisitor
{
	void Visit(AstActorNode node);

	void Visit(AstAndNode node);

	void Visit(AstAndNotNode node);

	void Visit(AstArgumentsNode node);

	void Visit(AstDateTimeNode node);

	void Visit(AstDecimalNode node);

	void Visit(AstFloatNode node);

	void Visit(AstIntegerNode node);

	void Visit(AstNotNode node);

	void Visit(AstOrNode node);

	void Visit(AstRangeNode node);

	void Visit(AstScopeNode node);

	void Visit(AstStringNode node);

	void Visit(AstMeNode node);

	void Visit(AstGuidNode node);
}
