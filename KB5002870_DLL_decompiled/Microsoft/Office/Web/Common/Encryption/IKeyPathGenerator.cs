namespace Microsoft.Office.Web.Common.Encryption;

public interface IKeyPathGenerator
{
	PrivateKey KeyFromBaseName(string fileNameWithExtension);

	string PathFromKey(PrivateKey key);

	string[] MakeDirectoryList();
}
