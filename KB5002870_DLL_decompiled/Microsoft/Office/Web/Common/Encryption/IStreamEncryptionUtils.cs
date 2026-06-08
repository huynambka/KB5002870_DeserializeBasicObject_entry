using System.IO;

namespace Microsoft.Office.Web.Common.Encryption;

public interface IStreamEncryptionUtils
{
	Stream DecryptStream(PrivateKey privateKey, int encryptedStreamLength, Stream encryptedStream, EncryptionKey key, StreamDecryptionMetadata streamDecryptionMetadata);

	Stream EncryptStream(PrivateKey privateKey, Stream unencryptedStream, int unencryptedStreamLength);

	StreamDecryptionMetadata GetStreamDecryptionMetadata(long offset, int length, long fileSize);
}
