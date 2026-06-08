using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E29 RID: 11817
	internal class ShortInlineIInstruction : ILInstruction
	{
		// Token: 0x0601C945 RID: 117061 RVA: 0x009C163E File Offset: 0x009BF83E
		internal ShortInlineIInstruction(int offset, OpCode opCode, sbyte operand)
			: base(offset, opCode)
		{
			this.operand = operand;
		}

		// Token: 0x17009478 RID: 38008
		// (get) Token: 0x0601C946 RID: 117062 RVA: 0x009C164F File Offset: 0x009BF84F
		public sbyte Operand
		{
			get
			{
				return this.operand;
			}
		}

		// Token: 0x04017D0D RID: 97549
		private sbyte operand;
	}
}
