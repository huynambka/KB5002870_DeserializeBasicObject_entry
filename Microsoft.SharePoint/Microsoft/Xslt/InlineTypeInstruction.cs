using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E26 RID: 11814
	internal class InlineTypeInstruction : ILInstruction
	{
		// Token: 0x0601C93E RID: 117054 RVA: 0x009C15BE File Offset: 0x009BF7BE
		internal InlineTypeInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
			: base(offset, opCode)
		{
			this.token = token;
			this.resolver = resolver;
		}

		// Token: 0x17009474 RID: 38004
		// (get) Token: 0x0601C93F RID: 117055 RVA: 0x009C15D7 File Offset: 0x009BF7D7
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x17009475 RID: 38005
		// (get) Token: 0x0601C940 RID: 117056 RVA: 0x009C15DF File Offset: 0x009BF7DF
		public Type Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = this.resolver.ResolveType(this.token);
				}
				return this.type;
			}
		}

		// Token: 0x04017D08 RID: 97544
		private int token;

		// Token: 0x04017D09 RID: 97545
		private ITokenResolver resolver;

		// Token: 0x04017D0A RID: 97546
		private Type type;
	}
}
