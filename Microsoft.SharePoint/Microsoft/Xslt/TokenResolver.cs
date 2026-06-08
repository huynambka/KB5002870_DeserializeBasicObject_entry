using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002F60 RID: 12128
	internal class TokenResolver : ITokenResolver
	{
		// Token: 0x0601D684 RID: 120452 RVA: 0x00A1D5BC File Offset: 0x00A1B7BC
		public TokenResolver(MethodBase method)
		{
			if (method is DynamicMethod)
			{
				throw new NotSupportedException();
			}
			this.module = method.Module;
			this.genericTypeArgs = ((method.DeclaringType == null) ? null : method.DeclaringType.GetGenericArguments());
			this.genericMethodArgs = ((method is ConstructorInfo) ? null : method.GetGenericArguments());
		}

		// Token: 0x0601D685 RID: 120453 RVA: 0x00A1D622 File Offset: 0x00A1B822
		public FieldInfo ResolveField(int token)
		{
			return this.module.ResolveField(token, this.genericTypeArgs, this.genericMethodArgs);
		}

		// Token: 0x0601D686 RID: 120454 RVA: 0x00A1D63C File Offset: 0x00A1B83C
		public MethodBase ResolveMethod(int token)
		{
			return this.module.ResolveMethod(token, this.genericTypeArgs, this.genericMethodArgs);
		}

		// Token: 0x0601D687 RID: 120455 RVA: 0x00A1D656 File Offset: 0x00A1B856
		public byte[] ResolveSignature(int token)
		{
			return this.module.ResolveSignature(token);
		}

		// Token: 0x0601D688 RID: 120456 RVA: 0x00A1D664 File Offset: 0x00A1B864
		public string ResolveString(int token)
		{
			return this.module.ResolveString(token);
		}

		// Token: 0x0601D689 RID: 120457 RVA: 0x00A1D672 File Offset: 0x00A1B872
		public MemberInfo ResolveMember(int token)
		{
			return this.module.ResolveMember(token, this.genericTypeArgs, this.genericMethodArgs);
		}

		// Token: 0x0601D68A RID: 120458 RVA: 0x00A1D68C File Offset: 0x00A1B88C
		public Type ResolveType(int token)
		{
			return this.module.ResolveType(token, this.genericTypeArgs, this.genericMethodArgs);
		}

		// Token: 0x04018A41 RID: 100929
		private Module module;

		// Token: 0x04018A42 RID: 100930
		private Type[] genericTypeArgs;

		// Token: 0x04018A43 RID: 100931
		private Type[] genericMethodArgs;
	}
}
