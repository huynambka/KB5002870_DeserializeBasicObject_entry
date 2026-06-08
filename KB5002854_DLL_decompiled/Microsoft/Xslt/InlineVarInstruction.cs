using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineVarInstruction : ILInstruction
{
	private ushort index;

	public ushort Index => index;

	internal InlineVarInstruction(int offset, OpCode opCode, ushort index)
		: base(offset, opCode)
	{
		this.index = index;
	}
}
