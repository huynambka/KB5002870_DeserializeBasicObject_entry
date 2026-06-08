namespace Microsoft.Office.Web.Common.Util;

public interface IHashGenerator
{
	bool TryGenerateSha256Hash(string input, out byte[] hash);
}
