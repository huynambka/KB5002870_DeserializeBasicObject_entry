using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E21 RID: 11809
	internal class InlineRInstruction : ILInstruction
	{
		// Token: 0x0601C931 RID: 117041 RVA: 0x009C14A9 File Offset: 0x009BF6A9
		internal InlineRInstruction(int offset, OpCode opCode, double operand)
			: base(offset, opCode)
		{
			this.operand = operand;
		}

		// Token: 0x1700946C RID: 37996
		// (get) Token: 0x0601C932 RID: 117042 RVA: 0x009C14BA File Offset: 0x009BF6BA
		public double Operand
		{
			get
			{
				return this.operand;
			}
		}

		// Token: 0x04017CFD RID: 97533
		private double operand;
	}
}
