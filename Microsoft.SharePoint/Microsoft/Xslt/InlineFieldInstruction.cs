using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E1C RID: 11804
	internal class InlineFieldInstruction : ILInstruction
	{
		// Token: 0x0601C926 RID: 117030 RVA: 0x009C13D1 File Offset: 0x009BF5D1
		internal InlineFieldInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
			: base(offset, opCode)
		{
			this.token = token;
			this.resolver = resolver;
		}

		// Token: 0x17009466 RID: 37990
		// (get) Token: 0x0601C927 RID: 117031 RVA: 0x009C13EA File Offset: 0x009BF5EA
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x17009467 RID: 37991
		// (get) Token: 0x0601C928 RID: 117032 RVA: 0x009C13F2 File Offset: 0x009BF5F2
		public FieldInfo Field
		{
			get
			{
				if (this.field == null)
				{
					this.field = this.resolver.ResolveField(this.token);
				}
				return this.field;
			}
		}

		// Token: 0x04017CF5 RID: 97525
		private int token;

		// Token: 0x04017CF6 RID: 97526
		private ITokenResolver resolver;

		// Token: 0x04017CF7 RID: 97527
		private FieldInfo field;
	}
}
