using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E28 RID: 11816
	internal class ShortInlineBrTargetInstruction : ILInstruction
	{
		// Token: 0x0601C943 RID: 117059 RVA: 0x009C1625 File Offset: 0x009BF825
		internal ShortInlineBrTargetInstruction(int offset, OpCode opCode, sbyte delta)
			: base(offset, opCode)
		{
			this.delta = delta;
		}

		// Token: 0x17009477 RID: 38007
		// (get) Token: 0x0601C944 RID: 117060 RVA: 0x009C1636 File Offset: 0x009BF836
		public sbyte Delta
		{
			get
			{
				return this.delta;
			}
		}

		// Token: 0x04017D0C RID: 97548
		private sbyte delta;
	}
}
