using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineFieldInstruction : ILInstruction
{
	private int token;

	private ITokenResolver resolver;

	private FieldInfo field;

	public int Token => token;

	public FieldInfo Field
	{
		get
		{
			if (field == null)
			{
				field = resolver.ResolveField(token);
			}
			return field;
		}
	}

	internal InlineFieldInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
		: base(offset, opCode)
	{
		this.token = token;
		this.resolver = resolver;
	}
}
