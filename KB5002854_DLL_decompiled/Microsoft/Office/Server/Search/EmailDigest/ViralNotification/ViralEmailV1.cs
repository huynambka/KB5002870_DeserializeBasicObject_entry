using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.EmailDigest.Common;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

[DataContract]
internal class ViralEmailV1 : EmailXsltBase
{
	private const string XsltFilename = "ViralEmailV1.xslt";

	private const string ULSPrefix = "ViralEmailV1";

	public ViralEmailV1()
		: base("ViralEmailV1.xslt", "ViralEmailV1")
	{
	}
}
