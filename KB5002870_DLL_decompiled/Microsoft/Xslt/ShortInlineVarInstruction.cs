using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class ShortInlineVarInstruction : ILInstruction
{
	private byte index;

	public byte Index => index;

	internal ShortInlineVarInstruction(int offset, OpCode opCode, byte index)
		: base(offset, opCode)
	{
		this.index = index;
	}
}
