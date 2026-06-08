using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal abstract class ILInstruction
{
	protected int offset;

	protected OpCode opCode;

	public int Offset => offset;

	public OpCode OpCode => opCode;

	internal ILInstruction(int offset, OpCode opCode)
	{
		this.offset = offset;
		this.opCode = opCode;
	}
}
