using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.EmailDigest.Common;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

[DataContract]
internal class ViralNotificationXsltTypeA : EmailXsltBase
{
	private const string XsltFilename = "ViralNotificationXsltTypeA.xslt";

	private const string ULSPrefix = "ViralNotificationXsltTypeA";

	public ViralNotificationXsltTypeA()
		: base("ViralNotificationXsltTypeA.xslt", "ViralNotificationXsltTypeA")
	{
	}
}
