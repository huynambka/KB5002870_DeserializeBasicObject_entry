using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class InlineSigInstruction : ILInstruction
{
	private int token;

	private ITokenResolver resolver;

	private byte[] signature;

	public int Token => token;

	public byte[] Signature
	{
		get
		{
			if (signature == null)
			{
				signature = resolver.ResolveSignature(token);
			}
			return signature;
		}
	}

	internal InlineSigInstruction(int offset, OpCode opCode, int token, ITokenResolver resolver)
		: base(offset, opCode)
	{
		this.token = token;
		this.resolver = resolver;
	}
}
