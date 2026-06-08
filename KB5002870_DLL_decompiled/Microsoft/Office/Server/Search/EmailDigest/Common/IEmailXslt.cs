using System.IO;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

internal interface IEmailXslt
{
	string GetHtml(Stream xmlStream);
}
