using System;
using System.Reflection;

namespace Microsoft.Xslt;

internal interface ITokenResolver
{
	FieldInfo ResolveField(int token);

	MethodBase ResolveMethod(int token);

	byte[] ResolveSignature(int token);

	string ResolveString(int token);

	MemberInfo ResolveMember(int token);

	Type ResolveType(int token);
}
