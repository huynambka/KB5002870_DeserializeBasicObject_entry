using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E2B RID: 11819
	internal class ShortInlineVarInstruction : ILInstruction
	{
		// Token: 0x0601C949 RID: 117065 RVA: 0x009C1670 File Offset: 0x009BF870
		internal ShortInlineVarInstruction(int offset, OpCode opCode, byte index)
			: base(offset, opCode)
		{
			this.index = index;
		}

		// Token: 0x1700947A RID: 38010
		// (get) Token: 0x0601C94A RID: 117066 RVA: 0x009C1681 File Offset: 0x009BF881
		public byte Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x04017D0F RID: 97551
		private byte index;
	}
}
