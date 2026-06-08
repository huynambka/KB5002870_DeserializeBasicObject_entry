using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class ShortInlineBrTargetInstruction : ILInstruction
{
	private sbyte delta;

	public sbyte Delta => delta;

	internal ShortInlineBrTargetInstruction(int offset, OpCode opCode, sbyte delta)
		: base(offset, opCode)
	{
		this.delta = delta;
	}
}
