using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class ShortInlineRInstruction : ILInstruction
{
	private float operand;

	public float Operand => operand;

	internal ShortInlineRInstruction(int offset, OpCode opCode, float operand)
		: base(offset, opCode)
	{
		this.operand = operand;
	}
}
