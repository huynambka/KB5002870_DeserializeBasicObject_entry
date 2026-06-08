namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public interface IAstNodeVisitor
{
	void Visit(AstAndNode node);

	void Visit(AstAndNotNode node);

	void Visit(AstAnyNode node);

	void Visit(AstArgumentsNode node);

	void Visit(AstCountNode node);

	void Visit(AstDateTimeNode node);

	void Visit(AstDecimalNode node);

	void Visit(AstEndsWithNode node);

	void Visit(AstEqualsNode node);

	void Visit(AstFilterNode node);

	void Visit(AstFloatNode node);

	void Visit(AstIntegerNode node);

	void Visit(AstNearNode node);

	void Visit(AstNotNode node);

	void Visit(AstOnearNode node);

	void Visit(AstOrNode node);

	void Visit(AstPhraseNode node);

	void Visit(AstRangeNode node);

	void Visit(AstRankNode node);

	void Visit(AstScopeNode node);

	void Visit(AstStartsWithNode node);

	void Visit(AstStringNode node);

	void Visit(AstWordsNode node);

	void Visit(AstXrankNode node);
}
