using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineMethodInstruction : ILInstruction
{
	private int token;

	private ITokenResolver resolver;

	private MethodBase method;

	public int Token => token;

	public MethodBase Method
	{
		get
		{
			if (method == null)
			{
				method = resolver.ResolveMethod(token);
			}
			return method;
		}
	}

	internal InlineMethodInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
		: base(offset, opCode)
	{
		this.token = token;
		this.resolver = resolver;
	}
}
