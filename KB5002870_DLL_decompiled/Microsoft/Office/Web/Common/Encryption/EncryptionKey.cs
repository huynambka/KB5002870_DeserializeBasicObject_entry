namespace Microsoft.Office.Web.Common.Encryption;

public class EncryptionKey
{
	private readonly byte[] _key;

	public long TimeStampTick { get; private set; }

	public long KeyVersion { get; private set; }

	public EncryptionKey(byte[] key, long timeStampTick, long keyVersion)
	{
		_key = key;
		TimeStampTick = timeStampTick;
		KeyVersion = keyVersion;
	}

	public byte[] GetKey()
	{
		return _key;
	}
}
