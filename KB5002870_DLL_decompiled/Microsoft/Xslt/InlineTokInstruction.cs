using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineTokInstruction : ILInstruction
{
	private int token;

	private ITokenResolver resolver;

	private MemberInfo member;

	public int Token => token;

	public MemberInfo Member
	{
		get
		{
			if (member == null)
			{
				member = resolver.ResolveMember(token);
			}
			return member;
		}
	}

	internal InlineTokInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
		: base(offset, opCode)
	{
		this.token = token;
		this.resolver = resolver;
	}
}
