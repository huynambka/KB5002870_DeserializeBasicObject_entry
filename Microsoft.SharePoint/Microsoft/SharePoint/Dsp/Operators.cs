using System;

namespace Microsoft.SharePoint.Dsp
{
	// Token: 0x02002DDE RID: 11742
	[Obsolete("Use the Lists web service instead.")]
	internal class Operators
	{
		// Token: 0x0601C79A RID: 116634 RVA: 0x009BACEC File Offset: 0x009B8EEC
		private Operators()
		{
		}

		// Token: 0x04017B62 RID: 97122
		internal const string IsNull = "IsNull";

		// Token: 0x04017B63 RID: 97123
		internal const string IsNotNull = "IsNotNull";

		// Token: 0x04017B64 RID: 97124
		internal const string Eq = "Eq";

		// Token: 0x04017B65 RID: 97125
		internal const string Neq = "Neq";

		// Token: 0x04017B66 RID: 97126
		internal const string Lt = "Lt";

		// Token: 0x04017B67 RID: 97127
		internal const string Gt = "Gt";

		// Token: 0x04017B68 RID: 97128
		internal const string Leq = "Leq";

		// Token: 0x04017B69 RID: 97129
		internal const string Geq = "Geq";

		// Token: 0x04017B6A RID: 97130
		internal const string Contains = "Contains";

		// Token: 0x04017B6B RID: 97131
		internal const string NotContains = "NotContains";

		// Token: 0x04017B6C RID: 97132
		internal const string BeginsWith = "BeginsWith";

		// Token: 0x04017B6D RID: 97133
		internal const string NotBeginsWith = "NotBeginsWith";

		// Token: 0x04017B6E RID: 97134
		internal const string Like = "Like";

		// Token: 0x04017B6F RID: 97135
		internal const string NotLike = "NotLike";
	}
}
