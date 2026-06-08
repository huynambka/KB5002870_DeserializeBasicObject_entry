namespace Cobalt;

public class FssHttpBinaryProtocolSignatureInfo : BinaryProtocolSignatureInfo
{
	public const ulong RoundtripInputSignature = 11170778902352744348uL;

	public const ulong RoundtripOutputSignature = 11170778902352744349uL;

	private const ushort _oldestVersionWeCanParse = 11;

	private const ushort _versionWeGenerate = 13;

	public static FssHttpBinaryProtocolSignatureInfo Singleton = new FssHttpBinaryProtocolSignatureInfo();

	public override ushort OldestVersionWeCanParse => 11;

	public override ushort VersionWeGenerate => 13;

	public override ulong GetSignature(ProtocolType protocolType)
	{
		return protocolType switch
		{
			ProtocolType.Input => 11170778902352744348uL, 
			ProtocolType.Output => 11170778902352744349uL, 
			_ => throw new MissingCodeException(), 
		};
	}

	private FssHttpBinaryProtocolSignatureInfo()
	{
	}
}
