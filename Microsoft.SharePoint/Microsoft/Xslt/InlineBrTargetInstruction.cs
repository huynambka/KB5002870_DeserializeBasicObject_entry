using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E1B RID: 11803
	internal class InlineBrTargetInstruction : ILInstruction
	{
		// Token: 0x0601C924 RID: 117028 RVA: 0x009C13B8 File Offset: 0x009BF5B8
		internal InlineBrTargetInstruction(int offset, OpCode opCode, int delta)
			: base(offset, opCode)
		{
			this.delta = delta;
		}

		// Token: 0x17009465 RID: 37989
		// (get) Token: 0x0601C925 RID: 117029 RVA: 0x009C13C9 File Offset: 0x009BF5C9
		public int Delta
		{
			get
			{
				return this.delta;
			}
		}

		// Token: 0x04017CF4 RID: 97524
		private int delta;
	}
}
