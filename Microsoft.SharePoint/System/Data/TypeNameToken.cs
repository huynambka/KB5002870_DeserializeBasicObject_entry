using System;

namespace System.Data
{
	// Token: 0x0200001C RID: 28
	public struct TypeNameToken
	{
		// Token: 0x06000061 RID: 97 RVA: 0x0000372D File Offset: 0x0000192D
		public string Read(string input)
		{
			return input.Substring(this.Start, this.Length);
		}

		// Token: 0x04000030 RID: 48
		public int Start;

		// Token: 0x04000031 RID: 49
		public int Length;

		// Token: 0x04000032 RID: 50
		public TypeNameTokenKind Kind;
	}
}
