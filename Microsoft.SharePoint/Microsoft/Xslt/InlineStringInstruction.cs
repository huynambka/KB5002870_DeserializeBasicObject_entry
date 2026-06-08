using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E23 RID: 11811
	internal class InlineStringInstruction : ILInstruction
	{
		// Token: 0x0601C936 RID: 117046 RVA: 0x009C150A File Offset: 0x009BF70A
		internal InlineStringInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
			: base(offset, opCode)
		{
			this.token = token;
			this.resolver = resolver;
		}

		// Token: 0x1700946F RID: 37999
		// (get) Token: 0x0601C937 RID: 117047 RVA: 0x009C1523 File Offset: 0x009BF723
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x17009470 RID: 38000
		// (get) Token: 0x0601C938 RID: 117048 RVA: 0x009C152B File Offset: 0x009BF72B
		public string StringLiteral
		{
			get
			{
				if (this.stringLiteral == null)
				{
					this.stringLiteral = this.resolver.ResolveString(this.token);
				}
				return this.stringLiteral;
			}
		}

		// Token: 0x04017D01 RID: 97537
		private int token;

		// Token: 0x04017D02 RID: 97538
		private ITokenResolver resolver;

		// Token: 0x04017D03 RID: 97539
		private string stringLiteral;
	}
}
