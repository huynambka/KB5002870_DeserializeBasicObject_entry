using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E1A RID: 11802
	internal abstract class ILInstruction
	{
		// Token: 0x0601C921 RID: 117025 RVA: 0x009C1392 File Offset: 0x009BF592
		internal ILInstruction(int offset, OpCode opCode)
		{
			this.offset = offset;
			this.opCode = opCode;
		}

		// Token: 0x17009463 RID: 37987
		// (get) Token: 0x0601C922 RID: 117026 RVA: 0x009C13A8 File Offset: 0x009BF5A8
		public int Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17009464 RID: 37988
		// (get) Token: 0x0601C923 RID: 117027 RVA: 0x009C13B0 File Offset: 0x009BF5B0
		public OpCode OpCode
		{
			get
			{
				return this.opCode;
			}
		}

		// Token: 0x04017CF2 RID: 97522
		protected int offset;

		// Token: 0x04017CF3 RID: 97523
		protected OpCode opCode;
	}
}
