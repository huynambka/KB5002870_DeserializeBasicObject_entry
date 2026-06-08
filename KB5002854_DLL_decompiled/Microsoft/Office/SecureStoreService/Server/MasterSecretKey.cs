namespace Microsoft.Office.SecureStoreService.Server;

internal sealed class MasterSecretKey
{
	private byte[] secureKey;

	private byte[] checksum;

	private byte[] iv;

	private int version;

	public object syncRoot = new object();

	public byte[] SecureKey => secureKey;

	public byte[] Checksum => checksum;

	public byte[] IV => iv;

	public int Version => version;

	internal MasterSecretKey(byte[] pSecureKey, byte[] pChecksum, byte[] pIV, int pVersion)
	{
		secureKey = pSecureKey;
		checksum = pChecksum;
		iv = pIV;
		version = pVersion;
	}

	internal void Update(byte[] pSecureKey, byte[] pChecksum, byte[] pIV, int pVersion)
	{
		lock (syncRoot)
		{
			secureKey = pSecureKey;
			checksum = pChecksum;
			iv = pIV;
			version = pVersion;
		}
	}
}
