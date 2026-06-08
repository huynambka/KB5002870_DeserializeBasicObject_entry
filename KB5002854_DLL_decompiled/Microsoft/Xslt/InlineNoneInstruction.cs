using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineNoneInstruction : ILInstruction
{
	internal InlineNoneInstruction(int offset, OpCode opCode)
		: base(offset, opCode)
	{
	}
}
