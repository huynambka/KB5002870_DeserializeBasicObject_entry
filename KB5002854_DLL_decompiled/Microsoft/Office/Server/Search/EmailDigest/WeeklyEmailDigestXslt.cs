using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.EmailDigest.Common;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class WeeklyEmailDigestXslt : EmailXsltBase
{
	private const string XsltFilename = "EmailDigestTemplate.xslt";

	private const string ULSPrefix = "WeeklyEmailDigestXslt";

	public WeeklyEmailDigestXslt()
		: base("EmailDigestTemplate.xslt", "WeeklyEmailDigestXslt")
	{
	}
}
