using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E22 RID: 11810
	internal class InlineSigInstruction : ILInstruction
	{
		// Token: 0x0601C933 RID: 117043 RVA: 0x009C14C2 File Offset: 0x009BF6C2
		internal InlineSigInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
			: base(offset, opCode)
		{
			this.token = token;
			this.resolver = resolver;
		}

		// Token: 0x1700946D RID: 37997
		// (get) Token: 0x0601C934 RID: 117044 RVA: 0x009C14DB File Offset: 0x009BF6DB
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x1700946E RID: 37998
		// (get) Token: 0x0601C935 RID: 117045 RVA: 0x009C14E3 File Offset: 0x009BF6E3
		public byte[] Signature
		{
			get
			{
				if (this.signature == null)
				{
					this.signature = this.resolver.ResolveSignature(this.token);
				}
				return this.signature;
			}
		}

		// Token: 0x04017CFE RID: 97534
		private int token;

		// Token: 0x04017CFF RID: 97535
		private ITokenResolver resolver;

		// Token: 0x04017D00 RID: 97536
		private byte[] signature;
	}
}
