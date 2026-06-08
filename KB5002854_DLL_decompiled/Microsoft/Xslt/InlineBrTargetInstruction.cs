using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineBrTargetInstruction : ILInstruction
{
	private int delta;

	public int Delta => delta;

	internal InlineBrTargetInstruction(int offset, OpCode opCode, int delta)
		: base(offset, opCode)
	{
		this.delta = delta;
	}
}
