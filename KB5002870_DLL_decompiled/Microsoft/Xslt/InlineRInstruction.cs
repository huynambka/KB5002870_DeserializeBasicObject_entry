using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineRInstruction : ILInstruction
{
	private double operand;

	public double Operand => operand;

	internal InlineRInstruction(int offset, OpCode opCode, double operand)
		: base(offset, opCode)
	{
		this.operand = operand;
	}
}
