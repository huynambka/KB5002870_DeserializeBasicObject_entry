using System;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstStringNode : AstNode
{
	public bool Quoted { get; set; }

	public bool Wildcard { get; set; }

	public QualifiedMode Qualified { get; set; }

	public StringOperatorMode StringMode { get; set; }

	public AstStringNode(int pos, string text)
		: this(pos, text, quoted: false, QualifiedMode.None)
	{
	}

	public AstStringNode(int pos, string text, bool quoted)
		: this(pos, text, quoted, QualifiedMode.None)
	{
	}

	public AstStringNode(int pos, string text, bool quoted, QualifiedMode mode)
		: base(pos, text)
	{
		Quoted = quoted;
		Qualified = mode;
		StringMode = (StringOperatorMode)0;
		Wildcard = !quoted && text.EndsWith("*", StringComparison.OrdinalIgnoreCase);
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}
