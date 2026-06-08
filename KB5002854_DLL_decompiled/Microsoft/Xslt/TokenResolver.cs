using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class TokenResolver : ITokenResolver
{
	private Module module;

	private Type[] genericTypeArgs;

	private Type[] genericMethodArgs;

	public TokenResolver(MethodBase method)
	{
		if (method is DynamicMethod)
		{
			throw new NotSupportedException();
		}
		module = method.Module;
		genericTypeArgs = ((method.DeclaringType == null) ? null : method.DeclaringType.GetGenericArguments());
		genericMethodArgs = ((method is ConstructorInfo) ? null : method.GetGenericArguments());
	}

	public FieldInfo ResolveField(int token)
	{
		return module.ResolveField(token, genericTypeArgs, genericMethodArgs);
	}

	public MethodBase ResolveMethod(int token)
	{
		return module.ResolveMethod(token, genericTypeArgs, genericMethodArgs);
	}

	public byte[] ResolveSignature(int token)
	{
		return module.ResolveSignature(token);
	}

	public string ResolveString(int token)
	{
		return module.ResolveString(token);
	}

	public MemberInfo ResolveMember(int token)
	{
		return module.ResolveMember(token, genericTypeArgs, genericMethodArgs);
	}

	public Type ResolveType(int token)
	{
		return module.ResolveType(token, genericTypeArgs, genericMethodArgs);
	}
}
