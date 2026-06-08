using System;
using System.Reflection;

namespace Microsoft.Xslt
{
	// Token: 0x02002F5F RID: 12127
	internal interface ITokenResolver
	{
		// Token: 0x0601D67E RID: 120446
		FieldInfo ResolveField(int token);

		// Token: 0x0601D67F RID: 120447
		MethodBase ResolveMethod(int token);

		// Token: 0x0601D680 RID: 120448
		byte[] ResolveSignature(int token);

		// Token: 0x0601D681 RID: 120449
		string ResolveString(int token);

		// Token: 0x0601D682 RID: 120450
		MemberInfo ResolveMember(int token);

		// Token: 0x0601D683 RID: 120451
		Type ResolveType(int token);
	}
}
