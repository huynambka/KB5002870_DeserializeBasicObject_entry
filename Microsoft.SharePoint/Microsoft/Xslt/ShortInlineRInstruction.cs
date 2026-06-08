using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E2A RID: 11818
	internal class ShortInlineRInstruction : ILInstruction
	{
		// Token: 0x0601C947 RID: 117063 RVA: 0x009C1657 File Offset: 0x009BF857
		internal ShortInlineRInstruction(int offset, OpCode opCode, float operand)
			: base(offset, opCode)
		{
			this.operand = operand;
		}

		// Token: 0x17009479 RID: 38009
		// (get) Token: 0x0601C948 RID: 117064 RVA: 0x009C1668 File Offset: 0x009BF868
		public float Operand
		{
			get
			{
				return this.operand;
			}
		}

		// Token: 0x04017D0E RID: 97550
		private float operand;
	}
}
