namespace Microsoft.Office.Web.Common.Encryption;

public class PrivateKey
{
	public const int SHA256HashByteLength = 32;

	public const int GuidByteLength = 16;

	public const int KeyBytesLength = 48;

	public byte[] KeyBytes { get; private set; }

	public long? EncryptionKeyTimeStampTick { get; set; }

	public PrivateKey(byte[] keyBytes, long? keyTimeStampTick = null)
	{
		KeyBytes = keyBytes;
		EncryptionKeyTimeStampTick = keyTimeStampTick;
	}

	public void ChangeToUnencryptedReadPrivateKey()
	{
		EncryptionKeyTimeStampTick = null;
	}

	public void ChangeToEncryptedReadPrivateKey(EncryptionKey encryptionKey)
	{
		EncryptionKeyTimeStampTick = encryptionKey.TimeStampTick;
	}
}
