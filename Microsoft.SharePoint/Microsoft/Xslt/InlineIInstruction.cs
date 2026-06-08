using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E1D RID: 11805
	internal class InlineIInstruction : ILInstruction
	{
		// Token: 0x0601C929 RID: 117033 RVA: 0x009C141F File Offset: 0x009BF61F
		internal InlineIInstruction(int offset, OpCode opCode, int operand)
			: base(offset, opCode)
		{
			this.operand = operand;
		}

		// Token: 0x17009468 RID: 37992
		// (get) Token: 0x0601C92A RID: 117034 RVA: 0x009C1430 File Offset: 0x009BF630
		public int Operand
		{
			get
			{
				return this.operand;
			}
		}

		// Token: 0x04017CF8 RID: 97528
		private int operand;
	}
}
