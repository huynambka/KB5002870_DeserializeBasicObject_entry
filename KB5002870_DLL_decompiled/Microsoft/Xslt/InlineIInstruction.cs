using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineIInstruction : ILInstruction
{
	private int operand;

	public int Operand => operand;

	internal InlineIInstruction(int offset, OpCode opCode, int operand)
		: base(offset, opCode)
	{
		this.operand = operand;
	}
}
