using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineTypeInstruction : ILInstruction
{
	private int token;

	private ITokenResolver resolver;

	private Type type;

	public int Token => token;

	public Type Type
	{
		get
		{
			if (type == null)
			{
				type = resolver.ResolveType(token);
			}
			return type;
		}
	}

	internal InlineTypeInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
		: base(offset, opCode)
	{
		this.token = token;
		this.resolver = resolver;
	}
}
