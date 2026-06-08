namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public abstract class AstOperatorNode : AstNode
{
	public string OperatorName { get; protected set; }

	public AstArgumentsNode Operands { get; protected set; }

	protected AstOperatorNode(int pos, string name, params AstNode[] operands)
		: base(pos, name)
	{
		OperatorName = name;
		Operands = new AstArgumentsNode(pos, operands);
	}

	protected AstOperatorNode(int pos, string name, AstArgumentsNode operands)
		: base(pos, name)
	{
		OperatorName = name;
		Operands = operands;
	}

	public void AddOperand(AstNode operand)
	{
		Operands.Add(operand);
	}

	public void AddOperands(AstArgumentsNode operands)
	{
		foreach (AstNode operand in operands)
		{
			Operands.Add(operand);
		}
	}

	public void InsertOperand(int index, AstNode operand)
	{
		Operands.Insert(index, operand);
	}
}
