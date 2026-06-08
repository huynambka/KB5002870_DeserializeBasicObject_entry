using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E1E RID: 11806
	internal class InlineI8Instruction : ILInstruction
	{
		// Token: 0x0601C92B RID: 117035 RVA: 0x009C1438 File Offset: 0x009BF638
		internal InlineI8Instruction(int offset, OpCode opCode, long operand)
			: base(offset, opCode)
		{
			this.operand = operand;
		}

		// Token: 0x17009469 RID: 37993
		// (get) Token: 0x0601C92C RID: 117036 RVA: 0x009C1449 File Offset: 0x009BF649
		public long Operand
		{
			get
			{
				return this.operand;
			}
		}

		// Token: 0x04017CF9 RID: 97529
		private long operand;
	}
}
