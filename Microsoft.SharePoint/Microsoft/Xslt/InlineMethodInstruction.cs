using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E1F RID: 11807
	internal class InlineMethodInstruction : ILInstruction
	{
		// Token: 0x0601C92D RID: 117037 RVA: 0x009C1451 File Offset: 0x009BF651
		internal InlineMethodInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
			: base(offset, opCode)
		{
			this.token = token;
			this.resolver = resolver;
		}

		// Token: 0x1700946A RID: 37994
		// (get) Token: 0x0601C92E RID: 117038 RVA: 0x009C146A File Offset: 0x009BF66A
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x1700946B RID: 37995
		// (get) Token: 0x0601C92F RID: 117039 RVA: 0x009C1472 File Offset: 0x009BF672
		public MethodBase Method
		{
			get
			{
				if (this.method == null)
				{
					this.method = this.resolver.ResolveMethod(this.token);
				}
				return this.method;
			}
		}

		// Token: 0x04017CFA RID: 97530
		private int token;

		// Token: 0x04017CFB RID: 97531
		private ITokenResolver resolver;

		// Token: 0x04017CFC RID: 97532
		private MethodBase method;
	}
}
