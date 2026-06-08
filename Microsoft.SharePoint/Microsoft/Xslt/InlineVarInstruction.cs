using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E27 RID: 11815
	internal class InlineVarInstruction : ILInstruction
	{
		// Token: 0x0601C941 RID: 117057 RVA: 0x009C160C File Offset: 0x009BF80C
		internal InlineVarInstruction(int offset, OpCode opCode, ushort index)
			: base(offset, opCode)
		{
			this.index = index;
		}

		// Token: 0x17009476 RID: 38006
		// (get) Token: 0x0601C942 RID: 117058 RVA: 0x009C161D File Offset: 0x009BF81D
		public ushort Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x04017D0B RID: 97547
		private ushort index;
	}
}
