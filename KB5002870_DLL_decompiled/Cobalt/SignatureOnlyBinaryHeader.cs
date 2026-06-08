using Cobalt.Base;

namespace Cobalt;

public class SignatureOnlyBinaryHeader : BinaryHeader
{
	private readonly byte[] _signature;

	public override byte[] Signature => _signature;

	public override bool HasVersionNumbers => false;

	public SignatureOnlyBinaryHeader(byte[] signature)
	{
		_signature = signature;
	}

	public SignatureOnlyBinaryHeader(ArrayGuid signature)
	{
		_signature = signature.ByteArray;
	}
}
