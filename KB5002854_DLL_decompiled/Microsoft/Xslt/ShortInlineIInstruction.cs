using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class ShortInlineIInstruction : ILInstruction
{
	private sbyte operand;

	public sbyte Operand => operand;

	internal ShortInlineIInstruction(int offset, OpCode opCode, sbyte operand)
		: base(offset, opCode)
	{
		this.operand = operand;
	}
}
