namespace Cobalt;

public class FssHttpCBinaryProtocol : BinaryProtocolSignatureInfo
{
	public const ulong RoundtripInputSignature = 4400178uL;

	public const ulong RoundtripOutputSignature = 4395554uL;

	private const ushort _oldestVersionWeCanParse = 1;

	private const ushort _versionWeGenerate = 1;

	public static FssHttpCBinaryProtocol Singleton = new FssHttpCBinaryProtocol();

	public override ushort OldestVersionWeCanParse => 1;

	public override ushort VersionWeGenerate => 1;

	public override ulong GetSignature(ProtocolType protocolType)
	{
		return protocolType switch
		{
			ProtocolType.Input => 4400178uL, 
			ProtocolType.Output => 4395554uL, 
			_ => throw new MissingCodeException(), 
		};
	}

	private FssHttpCBinaryProtocol()
	{
	}
}
