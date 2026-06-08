namespace Microsoft.Office.Web.Common.Encryption;

public interface IEncryptionKeyManagementService
{
	bool IsReadEncryptedEnabled { get; }

	bool IsWriteEncryptedEnabled { get; }

	bool IsReadUnencryptedEnabled { get; }

	EncryptionKey GetEncryptionKey();
}
