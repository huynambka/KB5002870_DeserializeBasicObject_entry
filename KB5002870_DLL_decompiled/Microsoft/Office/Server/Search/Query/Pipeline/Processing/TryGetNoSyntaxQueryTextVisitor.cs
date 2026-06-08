using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class TryGetNoSyntaxQueryTextVisitor : IAstNodeVisitor
{
	public bool HasSyntax { get; private set; }

	public void Visit(AstAllNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstAndNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstAnyNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstArgumentsNode node)
	{
	}

	public void Visit(AstImplicitNode node)
	{
		foreach (AstNode operand in node.Operands)
		{
			operand.Accept(this);
		}
	}

	public void Visit(AstNearNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstNoneNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstOnearNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstOrNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstNotNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstPropertyNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstStringNode node)
	{
		if ((node.Qualified != QualifiedMode.None && node.Qualified != QualifiedMode.Plus) || node.Quoted || node.Wildcard)
		{
			HasSyntax = true;
		}
	}

	public void Visit(AstWordsNode node)
	{
		HasSyntax = true;
	}

	public void Visit(AstXrankNode node)
	{
		HasSyntax = true;
	}
}
