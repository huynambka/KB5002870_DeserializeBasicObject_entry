using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E24 RID: 11812
	internal class InlineSwitchInstruction : ILInstruction
	{
		// Token: 0x0601C939 RID: 117049 RVA: 0x009C1552 File Offset: 0x009BF752
		internal InlineSwitchInstruction(int offset, OpCode opCode, int[] deltas)
			: base(offset, opCode)
		{
			this.deltas = deltas;
		}

		// Token: 0x17009471 RID: 38001
		// (get) Token: 0x0601C93A RID: 117050 RVA: 0x009C1563 File Offset: 0x009BF763
		public ICollection<int> Deltas
		{
			get
			{
				return Array.AsReadOnly<int>(this.deltas);
			}
		}

		// Token: 0x04017D04 RID: 97540
		private int[] deltas;
	}
}
