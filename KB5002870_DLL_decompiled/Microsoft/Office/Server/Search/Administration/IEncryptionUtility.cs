namespace Microsoft.Office.Server.Search.Administration;

internal interface IEncryptionUtility
{
	byte[] Encrypt(byte[] buffer);

	byte[] Decrypt(byte[] buffer);

	string Encrypt(string clearText);

	string Decrypt(string blurryText);
}
