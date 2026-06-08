using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineI8Instruction : ILInstruction
{
	private long operand;

	public long Operand => operand;

	internal InlineI8Instruction(int offset, OpCode opCode, long operand)
		: base(offset, opCode)
	{
		this.operand = operand;
	}
}
