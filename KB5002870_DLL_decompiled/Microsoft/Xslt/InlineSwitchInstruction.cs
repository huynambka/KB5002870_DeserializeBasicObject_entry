using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineSwitchInstruction : ILInstruction
{
	private int[] deltas;

	public ICollection<int> Deltas => Array.AsReadOnly(deltas);

	internal InlineSwitchInstruction(int offset, OpCode opCode, int[] deltas)
		: base(offset, opCode)
	{
		this.deltas = deltas;
	}
}
