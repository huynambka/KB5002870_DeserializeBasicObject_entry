using System.IO;

namespace Microsoft.Office.Web.Common.Encryption;

public interface IOutputStreamFactory
{
	Stream CreateStream(int length);

	Stream PrepareForUse(Stream stream);
}
