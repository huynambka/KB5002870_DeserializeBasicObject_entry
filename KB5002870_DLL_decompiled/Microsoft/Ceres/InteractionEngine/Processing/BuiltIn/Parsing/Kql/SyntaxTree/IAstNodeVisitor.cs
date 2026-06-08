namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public interface IAstNodeVisitor
{
	void Visit(AstAllNode node);

	void Visit(AstAndNode node);

	void Visit(AstAnyNode node);

	void Visit(AstArgumentsNode node);

	void Visit(AstImplicitNode node);

	void Visit(AstNearNode node);

	void Visit(AstNoneNode node);

	void Visit(AstOnearNode node);

	void Visit(AstOrNode node);

	void Visit(AstNotNode node);

	void Visit(AstPropertyNode node);

	void Visit(AstStringNode node);

	void Visit(AstWordsNode node);

	void Visit(AstXrankNode node);
}
