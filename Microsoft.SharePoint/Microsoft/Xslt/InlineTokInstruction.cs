using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E25 RID: 11813
	internal class InlineTokInstruction : ILInstruction
	{
		// Token: 0x0601C93B RID: 117051 RVA: 0x009C1570 File Offset: 0x009BF770
		internal InlineTokInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
			: base(offset, opCode)
		{
			this.token = token;
			this.resolver = resolver;
		}

		// Token: 0x17009472 RID: 38002
		// (get) Token: 0x0601C93C RID: 117052 RVA: 0x009C1589 File Offset: 0x009BF789
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x17009473 RID: 38003
		// (get) Token: 0x0601C93D RID: 117053 RVA: 0x009C1591 File Offset: 0x009BF791
		public MemberInfo Member
		{
			get
			{
				if (this.member == null)
				{
					this.member = this.resolver.ResolveMember(this.token);
				}
				return this.member;
			}
		}

		// Token: 0x04017D05 RID: 97541
		private int token;

		// Token: 0x04017D06 RID: 97542
		private ITokenResolver resolver;

		// Token: 0x04017D07 RID: 97543
		private MemberInfo member;
	}
}
