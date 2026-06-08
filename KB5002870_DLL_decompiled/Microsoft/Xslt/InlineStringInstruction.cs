using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineStringInstruction : ILInstruction
{
	private int token;

	private ITokenResolver resolver;

	private string stringLiteral;

	public int Token => token;

	public string StringLiteral
	{
		get
		{
			if (stringLiteral == null)
			{
				stringLiteral = resolver.ResolveString(token);
			}
			return stringLiteral;
		}
	}

	internal InlineStringInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
		: base(offset, opCode)
	{
		this.token = token;
		this.resolver = resolver;
	}
}
